using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace kombat.Common
{
	public class KombatProjectile : GlobalProjectile
	{
		public override bool InstancePerEntity => true;

		public bool Controlled;
		public int Team;
		public int Damage;

		public override void OnSpawn(Projectile projectile, IEntitySource source)
		{
			if (source is not EntitySource_Parent parent)
				return;

			if (parent.Entity is NPC npc)
			{
				KombatFighter fighter = npc.GetGlobalNPC<KombatFighter>();
				if (fighter.IsFighter)
				{
					Mark(projectile, fighter.Team);
					return;
				}

				KombatMinion minion = npc.GetGlobalNPC<KombatMinion>();
				if (minion.IsMinion)
				{
					Mark(projectile, minion.Team);
					return;
				}
			}

			if (parent.Entity is Projectile parentProjectile)
			{
				KombatProjectile controlled = parentProjectile.GetGlobalProjectile<KombatProjectile>();
				if (controlled.Controlled)
					Mark(projectile, controlled.Team);
			}
		}

		private void Mark(Projectile projectile, int team)
		{
			Controlled = true;
			Team = team;
			Damage = projectile.damage;
			projectile.damage = 0;
			KombatLog.Write($"Controlled projectile type={projectile.type} team={team} damage={Damage}");
		}

		public override bool CanHitPlayer(Projectile projectile, Player target)
		{
			return !Controlled;
		}

		public override bool? CanHitNPC(Projectile projectile, NPC target)
		{
			return !Controlled;
		}

		public override bool PreAI(Projectile projectile)
		{
			if (!Controlled || Damage <= 0)
				return true;

			if (Main.netMode == NetmodeID.MultiplayerClient)
				return true;

			for (int i = 0; i < Main.npc.Length; i++)
			{
				NPC npc = Main.npc[i];
				if (!npc.active)
					continue;

				KombatFighter fighter = npc.GetGlobalNPC<KombatFighter>();
				if (!fighter.IsFighter || fighter.Team == Team)
					continue;

				if (!projectile.Hitbox.Intersects(npc.Hitbox))
					continue;

				int direction = npc.Center.X > projectile.Center.X ? 1 : -1;
				npc.SimpleStrikeNPC(Damage, direction, false, 0f, DamageClass.Default, false, 0f, true);
				projectile.Kill();
				break;
			}

			return true;
		}
	}
}
