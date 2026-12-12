using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace kombat.Common
{
	public enum KombatPacketType : byte
	{
		SpawnEnemy,
		ClearFighters,
		StartFight,
		StopFight,
		RequestState,
		FightState
	}

	public static class KombatNet
	{
		public static void RequestSpawnEnemy(int type, int team, Vector2 position)
		{
			KombatLog.Write($"RequestSpawnEnemy type={type} team={team} pos={position} net={Main.netMode}");

			if (Main.netMode == NetmodeID.SinglePlayer)
			{
				KombatArenaSystem.SpawnEnemy(type, team, position);
				return;
			}

			if (Main.netMode == NetmodeID.MultiplayerClient)
				SendSpawnEnemy(type, team, position);
		}

		public static void RequestClear()
		{
			KombatLog.Write($"RequestClear net={Main.netMode}");

			if (Main.netMode == NetmodeID.SinglePlayer)
			{
				KombatArenaSystem.ClearFighters();
				return;
			}

			if (Main.netMode == NetmodeID.MultiplayerClient)
				SendClear();
		}

		public static void RequestStart()
		{
			KombatLog.Write($"RequestStart net={Main.netMode}");

			if (Main.netMode == NetmodeID.SinglePlayer)
			{
				KombatArenaSystem.StartFight();
				return;
			}

			if (Main.netMode == NetmodeID.MultiplayerClient)
				SendStart();
		}

		public static void RequestStop()
		{
			KombatLog.Write($"RequestStop net={Main.netMode}");

			if (Main.netMode == NetmodeID.SinglePlayer)
			{
				KombatArenaSystem.StopFight();
				return;
			}

			if (Main.netMode == NetmodeID.MultiplayerClient)
				SendStop();
		}

		public static void RequestState()
		{
			if (Main.netMode == NetmodeID.MultiplayerClient)
				SendRequestState();
		}

		private static void SendSpawnEnemy(int type, int team, Vector2 position)
		{
			ModPacket packet = ModLoader.GetMod("kombat").GetPacket();
			packet.Write((byte)KombatPacketType.SpawnEnemy);
			packet.Write(type);
			packet.Write((byte)team);
			packet.Write(position.X);
			packet.Write(position.Y);
			packet.Send();
		}

		private static void SendClear()
		{
			ModPacket packet = ModLoader.GetMod("kombat").GetPacket();
			packet.Write((byte)KombatPacketType.ClearFighters);
			packet.Send();
		}

		private static void SendStart()
		{
			ModPacket packet = ModLoader.GetMod("kombat").GetPacket();
			packet.Write((byte)KombatPacketType.StartFight);
			packet.Send();
		}

		private static void SendStop()
		{
			ModPacket packet = ModLoader.GetMod("kombat").GetPacket();
			packet.Write((byte)KombatPacketType.StopFight);
			packet.Send();
		}

		private static void SendRequestState()
		{
			ModPacket packet = ModLoader.GetMod("kombat").GetPacket();
			packet.Write((byte)KombatPacketType.RequestState);
			packet.Send();
		}
	}
}
