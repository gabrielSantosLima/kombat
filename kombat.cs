using System.IO;
using kombat.Common;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace kombat
{
	public class Kombat : Mod
	{
		public override void HandlePacket(BinaryReader reader, int whoAmI)
		{
			KombatPacketType type = (KombatPacketType)reader.ReadByte();
			KombatLog.Write($"Packet {type} from={whoAmI} net={Main.netMode}");

			switch (type)
			{
				case KombatPacketType.SpawnEnemy:
				{
					int npcType = reader.ReadInt32();
					int team = reader.ReadByte();
					float x = reader.ReadSingle();
					float y = reader.ReadSingle();

					if (Main.netMode == NetmodeID.Server)
						KombatArenaSystem.HandleSpawnRequest(whoAmI, npcType, team, new Vector2(x, y));

					break;
				}
				case KombatPacketType.ClearFighters:
					if (Main.netMode == NetmodeID.Server)
						KombatArenaSystem.HandleClear(whoAmI);

					break;
				case KombatPacketType.StartFight:
					if (Main.netMode == NetmodeID.Server)
						KombatArenaSystem.HandleStart(whoAmI);

					break;
				case KombatPacketType.StopFight:
					if (Main.netMode == NetmodeID.Server)
						KombatArenaSystem.HandleStop(whoAmI);

					break;
				case KombatPacketType.RequestState:
					if (Main.netMode == NetmodeID.Server)
						KombatArenaSystem.SyncFightStateTo(whoAmI);

					break;
				case KombatPacketType.FightState:
					if (Main.netMode == NetmodeID.MultiplayerClient)
						KombatArenaSystem.ClientFightActive = reader.ReadBoolean();

					break;
			}
		}
	}
}
