using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.UI;

namespace kombat.Common
{
	[Autoload(Side = ModSide.Client)]
	public class KombatCameraSystem : ModSystem
	{
		public int TargetNPC = -1;

		public bool Active =>
			TargetNPC >= 0 &&
			TargetNPC < Main.npc.Length &&
			Main.npc[TargetNPC].active &&
			Main.npc[TargetNPC].GetGlobalNPC<KombatFighter>().IsFighter;

		public void Cycle()
		{
			List<int> fighters = new();

			for (int i = 0; i < Main.npc.Length; i++)
			{
				NPC npc = Main.npc[i];
				if (npc.active && npc.GetGlobalNPC<KombatFighter>().IsFighter)
					fighters.Add(i);
			}

			if (fighters.Count == 0)
			{
				Main.NewText("KOMBAT CAM: no fighters to spectate.", Color.Orange);
				return;
			}

			int current = fighters.IndexOf(TargetNPC);
			int next = current < 0 ? 0 : (current + 1) % fighters.Count;
			TargetNPC = fighters[next];

			NPC target = Main.npc[TargetNPC];
			KombatFighter fighter = target.GetGlobalNPC<KombatFighter>();
			Main.NewText($"KOMBAT CAM: {KombatNpcCatalog.GetName(target.type)} ({TeamName(fighter.Team)})", Color.Orange);
		}

		public void Exit()
		{
			if (TargetNPC < 0)
				return;

			TargetNPC = -1;
			Main.NewText("KOMBAT CAM: returned to your view.", Color.Orange);
		}

		public override void OnWorldUnload()
		{
			TargetNPC = -1;
		}

		public override void ModifyScreenPosition()
		{
			if (!Active)
				return;

			NPC target = Main.npc[TargetNPC];
			float x = MathHelper.Clamp(
				target.Center.X - Main.screenWidth / 2f,
				0f,
				Main.maxTilesX * 16f - Main.screenWidth);
			float y = MathHelper.Clamp(
				target.Center.Y - Main.screenHeight / 2f,
				0f,
				Main.maxTilesY * 16f - Main.screenHeight);

			Main.screenPosition = new Vector2(x, y);
		}

		public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
		{
			int index = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Mouse Text"));

			if (index == -1)
				return;

			layers.Insert(index, new LegacyGameInterfaceLayer(
				"kombat: Spectator HUD",
				delegate
				{
					if (!Active)
						return true;

					NPC target = Main.npc[TargetNPC];
					KombatFighter fighter = target.GetGlobalNPC<KombatFighter>();
					string text = $"KOMBAT CAM: {KombatNpcCatalog.GetName(target.type)} ({TeamName(fighter.Team)})  LMB next | RMB exit";
					Vector2 size = FontAssets.MouseText.Value.MeasureString(text);
					Vector2 position = new Vector2((Main.screenWidth - size.X) / 2f, 8f);

					Utils.DrawBorderString(Main.spriteBatch, text, position, Color.White, 0.8f);
					return true;
				},
				InterfaceScaleType.UI));
		}

		private static string TeamName(int team) => team == 0 ? "Red" : "Blue";
	}
}
