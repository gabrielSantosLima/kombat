using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace kombat.Common
{
	public enum KombatMovement : byte
	{
		Ground,
		Flyer,
		Hopper
	}

	public class KombatFighter : GlobalNPC
	{
		public override bool InstancePerEntity => true;

		public bool IsFighter;
		public int Team;
		public int TargetNPC = -1;
		public KombatMovement Movement;
		public int ContactDamage;
		public int DamageCooldown;
		public bool ManualTarget;

		public override bool PreAI(NPC npc)
		{
			if (!IsFighter)
				return true;

			npc.damage = 0;
			npc.timeLeft = 60 * 60;

			if (TargetNPC < 0 || TargetNPC >= Main.npc.Length || !Main.npc[TargetNPC].active)
			{
				Idle(npc);
				return false;
			}

			NPC target = Main.npc[TargetNPC];
			if (!target.active || target.whoAmI == npc.whoAmI)
			{
				Idle(npc);
				return false;
			}

			int direction = target.Center.X > npc.Center.X ? 1 : -1;
			npc.direction = npc.spriteDirection = direction;

			switch (Movement)
			{
				case KombatMovement.Flyer:
					MoveFlyer(npc, target);
					break;
				case KombatMovement.Hopper:
					MoveHopper(npc, target, direction);
					break;
				default:
					MoveGround(npc, target, direction);
					break;
			}

			return false;
		}

		private void Idle(NPC npc)
		{
			npc.noGravity = true;

			if (Movement == KombatMovement.Flyer)
			{
				npc.noTileCollide = true;
				npc.velocity *= 0.95f;
				return;
			}

			npc.noTileCollide = false;
			npc.velocity.X *= 0.9f;
			npc.velocity.Y += 0.4f;

			if (npc.velocity.Y > 10f)
				npc.velocity.Y = 10f;
		}

		private static void MoveGround(NPC npc, NPC target, int direction)
		{
			npc.noGravity = true;
			npc.noTileCollide = false;
			npc.velocity.X = MathHelper.Lerp(npc.velocity.X, direction * 2.5f, 0.1f);
			npc.velocity.Y += 0.4f;

			if (npc.velocity.Y > 10f)
				npc.velocity.Y = 10f;

			if (npc.collideY && (target.Center.Y < npc.Center.Y - 32f || npc.collideX))
				npc.velocity.Y = -7f;
		}

		private static void MoveFlyer(NPC npc, NPC target)
		{
			npc.noGravity = true;
			npc.noTileCollide = true;

			Vector2 desired = target.Center - npc.Center;
			if (desired.LengthSquared() > 1f)
				desired.Normalize();

			desired *= 4f;
			npc.velocity = Vector2.Lerp(npc.velocity, desired, 0.05f);
		}

		private static void MoveHopper(NPC npc, NPC target, int direction)
		{
			npc.noGravity = true;
			npc.noTileCollide = false;
			npc.velocity.X = MathHelper.Lerp(npc.velocity.X, direction * 2f, 0.1f);
			npc.velocity.Y += 0.4f;

			if (npc.velocity.Y > 10f)
				npc.velocity.Y = 10f;

			npc.ai[0]++;

			if (npc.collideY && npc.ai[0] > 40f)
			{
				npc.velocity.Y = -7f;
				npc.velocity.X = direction * 3f;
				npc.ai[0] = 0f;
			}
		}

		public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
		{
			binaryWriter.Write(IsFighter);

			if (!IsFighter)
				return;

			binaryWriter.Write((byte)Team);
			binaryWriter.Write((short)TargetNPC);
			binaryWriter.Write((byte)Movement);
			binaryWriter.Write(ContactDamage);
			binaryWriter.Write(ManualTarget);
		}

		public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
		{
			IsFighter = binaryReader.ReadBoolean();

			if (!IsFighter)
				return;

			Team = binaryReader.ReadByte();
			TargetNPC = binaryReader.ReadInt16();
			Movement = (KombatMovement)binaryReader.ReadByte();
			ContactDamage = binaryReader.ReadInt32();
			ManualTarget = binaryReader.ReadBoolean();
		}
	}
}
