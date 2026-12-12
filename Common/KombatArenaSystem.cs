using System.Collections.Generic;
using kombat.Content.Items;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace kombat.Common
{
	public class KombatArenaSystem : ModSystem
	{
		public const int MaxFighters = 10;

		public static bool SpawningFighter;

		public static readonly List<int> Fighters = new();
		public static bool FightActive;
		public static bool ClientFightActive;

		public static bool IsFightActive => Main.netMode == NetmodeID.MultiplayerClient ? ClientFightActive : FightActive;

		public override void OnWorldUnload()
		{
			Fighters.Clear();
			FightActive = false;
			ClientFightActive = false;
		}

		public override void PostUpdateNPCs()
		{
			if (Main.netMode == NetmodeID.MultiplayerClient || Main.gameMenu)
				return;

			UpdateFight();
		}

		private static void UpdateFight()
		{
			Fighters.RemoveAll(index =>
				index < 0 ||
				index >= Main.npc.Length ||
				!Main.npc[index].active ||
				!Main.npc[index].GetGlobalNPC<KombatFighter>().IsFighter);

			if (Fighters.Count == 0)
			{
				FightActive = false;
				return;
			}

			foreach (int index in Fighters)
			{
				NPC npc = Main.npc[index];
				KombatFighter fighter = npc.GetGlobalNPC<KombatFighter>();
				npc.timeLeft = 60 * 60;
				npc.damage = 0;

				if (!FightActive)
				{
					if (fighter.TargetNPC != -1)
					{
						fighter.TargetNPC = -1;
						npc.netUpdate = true;
					}

					continue;
				}

				int newTarget = FindNearestOpponent(npc, fighter);

				if (newTarget != fighter.TargetNPC)
				{
					fighter.TargetNPC = newTarget;
					npc.netUpdate = true;
				}

				if (fighter.DamageCooldown > 0)
					fighter.DamageCooldown--;

				if (!IsValidOpponent(npc, fighter, fighter.TargetNPC))
					continue;

				NPC target = Main.npc[fighter.TargetNPC];

				if (fighter.DamageCooldown <= 0 && npc.Hitbox.Intersects(target.Hitbox))
				{
					int direction = target.Center.X > npc.Center.X ? 1 : -1;
					npc.StrikeOtherNPC(target, fighter.ContactDamage, 4f, direction, false, true);
					fighter.DamageCooldown = 30;
				}
			}
		}

		private static int FindNearestOpponent(NPC npc, KombatFighter fighter)
		{
			int nearest = -1;
			float nearestDistance = float.MaxValue;

			foreach (int otherIndex in Fighters)
			{
				if (otherIndex == npc.whoAmI || otherIndex < 0 || otherIndex >= Main.npc.Length)
					continue;

				NPC other = Main.npc[otherIndex];
				if (!other.active)
					continue;

				KombatFighter otherFighter = other.GetGlobalNPC<KombatFighter>();
				if (!otherFighter.IsFighter || otherFighter.Team == fighter.Team)
					continue;

				float distance = Vector2.DistanceSquared(npc.Center, other.Center);
				if (distance >= nearestDistance)
					continue;

				nearestDistance = distance;
				nearest = otherIndex;
			}

			return nearest;
		}

		private static bool IsValidOpponent(NPC npc, KombatFighter fighter, int targetIndex)
		{
			if (targetIndex < 0 || targetIndex >= Main.npc.Length)
				return false;

			NPC target = Main.npc[targetIndex];
			if (!target.active || target.whoAmI == npc.whoAmI)
				return false;

			KombatFighter targetFighter = target.GetGlobalNPC<KombatFighter>();
			return targetFighter.IsFighter && targetFighter.Team != fighter.Team;
		}

		public static bool BeginPlayerTarget(
			NPC npc,
			NPC target,
			List<(int index, Vector2 position, Vector2 velocity)> savedPlayers,
			out int targetPlayer)
		{
			savedPlayers.Clear();
			targetPlayer = -1;

			float bestDistance = float.MaxValue;
			Vector2 targetCenter = target.Center;

			for (int i = 0; i < Main.maxPlayers; i++)
			{
				Player player = Main.player[i];
				if (!player.active)
					continue;

				float distance = Vector2.DistanceSquared(npc.Center, player.Center);
				if (distance >= bestDistance)
					continue;

				bestDistance = distance;
				targetPlayer = i;
			}

			if (targetPlayer < 0)
				return false;

			for (int i = 0; i < Main.maxPlayers; i++)
			{
				Player player = Main.player[i];
				if (!player.active)
					continue;

				savedPlayers.Add((i, player.position, player.velocity));
				player.position = targetCenter - new Vector2(player.width / 2f, player.height / 2f);
				player.velocity = Vector2.Zero;
			}

			return true;
		}

		public static void EndPlayerTarget(List<(int index, Vector2 position, Vector2 velocity)> savedPlayers)
		{
			foreach (var saved in savedPlayers)
			{
				if (saved.index < 0 || saved.index >= Main.maxPlayers)
					continue;

				Player player = Main.player[saved.index];
				player.position = saved.position;
				player.velocity = saved.velocity;
			}

			savedPlayers.Clear();
		}

		public static bool TryGetMinionTarget(int ownerIndex, int team, out NPC target)
		{
			target = null;

			if (ownerIndex < 0 || ownerIndex >= Main.npc.Length || !Main.npc[ownerIndex].active)
				return false;

			KombatFighter owner = Main.npc[ownerIndex].GetGlobalNPC<KombatFighter>();

			if (!owner.IsFighter)
				return false;

			int targetIndex = owner.TargetNPC;

			if (targetIndex < 0 || targetIndex >= Main.npc.Length)
				return false;

			NPC candidate = Main.npc[targetIndex];
			if (!candidate.active)
				return false;

			KombatFighter targetFighter = candidate.GetGlobalNPC<KombatFighter>();
			if (!targetFighter.IsFighter || targetFighter.Team == team)
				return false;

			target = candidate;
			return true;
		}

		public static bool SpawnEnemy(int type, int team, Vector2 position)
		{
			bool allowed = KombatNpcCatalog.IsAllowed(type);
			KombatLog.Write($"SpawnEnemy type={type} team={team} pos={position} fighters={Fighters.Count} allowed={allowed}");

			if (Fighters.Count >= MaxFighters)
			{
				KombatLog.Write("SpawnEnemy blocked: max fighters");
				return false;
			}

			if (!allowed)
			{
				KombatLog.Write("SpawnEnemy blocked: type not allowed");
				return false;
			}

			KombatMovement movement = KombatNpcCatalog.GetMovement(type);
			return SpawnFighter(type, position, team, movement) >= 0;
		}

		public static int SpawnFighter(int type, Vector2 position, int team, KombatMovement movement)
		{
			int index;

			SpawningFighter = true;

			try
			{
				index = NPC.NewNPC(new EntitySource_Misc("Kombat"), (int)position.X, (int)position.Y, type);
			}
			finally
			{
				SpawningFighter = false;
			}

			if (index < 0 || index >= Main.npc.Length)
			{
				KombatLog.Write($"SpawnFighter failed: invalid index={index} type={type}");
				return -1;
			}

			KombatLog.Write($"SpawnFighter type={type} index={index} team={team} movement={movement}");
			NPC npc = Main.npc[index];
			KombatFighter fighter = npc.GetGlobalNPC<KombatFighter>();

			fighter.IsFighter = true;
			fighter.Team = team;
			fighter.TargetNPC = -1;
			fighter.Movement = movement;
			fighter.ContactDamage = System.Math.Max(1, npc.damage);
			fighter.DamageCooldown = 0;

			npc.damage = 0;
			npc.friendly = false;
			npc.target = 255;
			npc.timeLeft = 60 * 60;
			npc.netUpdate = true;

			Fighters.Add(index);
			return index;
		}

		public static void StartFight()
		{
			KombatLog.Write($"StartFight fighters={Fighters.Count}");

			if (Fighters.Count == 0)
				return;

			FightActive = true;
			SyncFightState();
		}

		public static void StopFight()
		{
			KombatLog.Write($"StopFight fighters={Fighters.Count}");
			FightActive = false;

			foreach (int index in Fighters)
			{
				if (!IsFighterIndex(index))
					continue;

				NPC npc = Main.npc[index];
				KombatFighter fighter = npc.GetGlobalNPC<KombatFighter>();
				fighter.TargetNPC = -1;
				npc.netUpdate = true;
			}

			SyncFightState();
		}

		public static void ClearFighters()
		{
			KombatLog.Write($"ClearFighters fighters={Fighters.Count}");

			foreach (int index in Fighters)
			{
				if (index < 0 || index >= Main.npc.Length)
					continue;

				NPC npc = Main.npc[index];
				if (npc.active)
					npc.StrikeInstantKill();
			}

			Fighters.Clear();
			FightActive = false;
			SyncFightState();
		}

		public static void HandleSpawnRequest(int whoAmI, int type, int team, Vector2 position)
		{
			bool hasRemote = HasRemote(whoAmI);
			KombatLog.Write($"HandleSpawnRequest who={whoAmI} type={type} team={team} pos={position} hasRemote={hasRemote}");

			if (!hasRemote)
				return;

			Player player = Main.player[whoAmI];
			if (Vector2.DistanceSquared(player.Center, position) > 1200f * 1200f)
			{
				KombatLog.Write("HandleSpawnRequest blocked: too far");
				return;
			}

			SpawnEnemy(type, team, position);
		}

		public static void HandleClear(int whoAmI)
		{
			if (HasRemote(whoAmI))
				ClearFighters();
		}

		public static void HandleStart(int whoAmI)
		{
			if (HasRemote(whoAmI))
				StartFight();
		}

		public static void HandleStop(int whoAmI)
		{
			if (HasRemote(whoAmI))
				StopFight();
		}

		public static void SyncFightState()
		{
			if (Main.netMode != NetmodeID.Server)
				return;

			KombatLog.Write($"SyncFightState active={FightActive}");
			ModPacket packet = ModLoader.GetMod("kombat").GetPacket();
			packet.Write((byte)KombatPacketType.FightState);
			packet.Write(FightActive);
			packet.Send();
		}

		public static void SyncFightStateTo(int whoAmI)
		{
			if (Main.netMode != NetmodeID.Server)
				return;

			ModPacket packet = ModLoader.GetMod("kombat").GetPacket();
			packet.Write((byte)KombatPacketType.FightState);
			packet.Write(FightActive);
			packet.Send(toClient: whoAmI);
		}

		private static bool HasRemote(int whoAmI)
		{
			if (whoAmI < 0 || whoAmI >= Main.maxPlayers)
				return false;

			Player player = Main.player[whoAmI];
			return player.active && player.HasItem(ModContent.ItemType<KombatRemote>());
		}

		private static bool IsFighterIndex(int index)
		{
			return index >= 0 &&
				index < Main.npc.Length &&
				Main.npc[index].active &&
				Main.npc[index].GetGlobalNPC<KombatFighter>().IsFighter;
		}
	}
}
