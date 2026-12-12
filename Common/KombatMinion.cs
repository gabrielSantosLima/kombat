using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace kombat.Common
{
	public class KombatMinion : GlobalNPC
	{
		public override bool InstancePerEntity => true;

		public bool IsMinion;
		public int Team;
		public int OwnerNPC = -1;
		public int BaseDamage;

		private readonly List<(int index, Vector2 position, Vector2 velocity)> _savedPlayers = new();
		private bool _playerTargetActive;
		private bool _loggedPlayerTarget;
		private bool _loggedFallback;

		public override void OnSpawn(NPC npc, IEntitySource source)
		{
			if (KombatArenaSystem.SpawningFighter)
				return;

			if (source is not EntitySource_Parent parent)
				return;

			if (parent.Entity is NPC owner)
			{
				KombatFighter fighter = owner.GetGlobalNPC<KombatFighter>();
				if (fighter.IsFighter)
				{
					Mark(npc, fighter.Team, owner.whoAmI);
					return;
				}

				KombatMinion minion = owner.GetGlobalNPC<KombatMinion>();
				if (minion.IsMinion)
				{
					Mark(npc, minion.Team, minion.OwnerNPC);
					return;
				}
			}

			if (parent.Entity is Projectile projectile)
			{
				KombatProjectile controlled = projectile.GetGlobalProjectile<KombatProjectile>();
				if (controlled.Controlled)
					Mark(npc, controlled.Team, -1);
			}
		}

		private void Mark(NPC npc, int team, int owner)
		{
			IsMinion = true;
			Team = team;
			OwnerNPC = owner;
			BaseDamage = Math.Max(1, npc.damage);
			npc.damage = 0;
			npc.friendly = false;
			KombatLog.Write($"Minion spawn type={npc.type} team={team} owner={owner} baseDamage={BaseDamage}");
		}

		public override bool PreAI(NPC npc)
		{
			if (!IsMinion)
				return true;

			npc.timeLeft = 60 * 60;

			if (!KombatArenaSystem.TryGetMinionTarget(OwnerNPC, Team, out NPC target))
			{
				npc.damage = 0;
				npc.velocity *= 0.95f;
				return false;
			}

			npc.damage = BaseDamage;

			if (KombatArenaSystem.BeginPlayerTarget(npc, target, _savedPlayers, out int targetPlayer))
			{
				npc.target = targetPlayer;
				_playerTargetActive = true;

				if (!_loggedPlayerTarget)
				{
					_loggedPlayerTarget = true;
					KombatLog.Write($"Minion player-target type={npc.type} target={target.type} player={targetPlayer}");
				}

				return true;
			}

			if (!_loggedFallback)
			{
				_loggedFallback = true;
				KombatLog.Write($"Minion fallback type={npc.type} no active player");
			}

			npc.damage = 0;
			return false;
		}

		public override void PostAI(NPC npc)
		{
			if (!IsMinion)
				return;

			npc.damage = 0;
			npc.timeLeft = 60 * 60;

			if (!_playerTargetActive)
				return;

			KombatArenaSystem.EndPlayerTarget(_savedPlayers);
			_playerTargetActive = false;
		}

		public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
		{
			binaryWriter.Write(IsMinion);

			if (!IsMinion)
				return;

			binaryWriter.Write((byte)Team);
			binaryWriter.Write((short)OwnerNPC);
			binaryWriter.Write(BaseDamage);
		}

		public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
		{
			IsMinion = binaryReader.ReadBoolean();

			if (!IsMinion)
				return;

			Team = binaryReader.ReadByte();
			OwnerNPC = binaryReader.ReadInt16();
			BaseDamage = binaryReader.ReadInt32();
		}
	}
}
