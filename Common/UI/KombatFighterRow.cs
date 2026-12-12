using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.UI;

namespace kombat.Common
{
	public class KombatFighterRow : UIElement
	{
		public int NpcIndex;
		public bool Selected;
		public Action<int> OnClick;

		public KombatFighterRow(int npcIndex)
		{
			NpcIndex = npcIndex;
			OnLeftClick += (evt, element) => OnClick?.Invoke(NpcIndex);
		}

		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			if (NpcIndex < 0 || NpcIndex >= Main.npc.Length)
				return;

			NPC npc = Main.npc[NpcIndex];

			if (!npc.active)
				return;

			KombatFighter fighter = npc.GetGlobalNPC<KombatFighter>();

			if (!fighter.IsFighter)
				return;

			CalculatedStyle dimensions = GetDimensions();
			Rectangle rect = new Rectangle(
				(int)dimensions.X,
				(int)dimensions.Y,
				(int)dimensions.Width,
				(int)dimensions.Height);

			KombatNpcDrawing.DrawSlot(spriteBatch, rect, Selected, IsMouseHovering);

			Rectangle iconRect = new Rectangle(rect.X + 4, rect.Y + 5, 30, 30);
			KombatNpcDrawing.DrawNpc(spriteBatch, npc.type, iconRect);

			Color teamColor = fighter.Team == 0 ? new Color(230, 60, 60) : new Color(70, 130, 255);
			spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(rect.X + 40, rect.Y + 8, 8, 8), teamColor);

			Utils.DrawBorderString(
				spriteBatch,
				KombatNpcCatalog.GetName(npc.type),
				new Vector2(rect.X + 52, rect.Y + 2),
				Color.White,
				0.72f);

			Utils.DrawBorderString(
				spriteBatch,
				fighter.Team == 0 ? "Red" : "Blue",
				new Vector2(rect.X + 52, rect.Y + 20),
				teamColor,
				0.62f);

			int hpX = rect.X + 150;
			int hpY = rect.Y + 12;
			int hpWidth = 200;
			int hpHeight = 8;
			float hpPercent = npc.lifeMax <= 0 ? 0f : (float)npc.life / npc.lifeMax;

			spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(hpX, hpY, hpWidth, hpHeight), new Color(40, 40, 50));
			spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(hpX, hpY, (int)(hpWidth * hpPercent), hpHeight), new Color(90, 200, 90));

			Utils.DrawBorderString(
				spriteBatch,
				$"{npc.life}/{npc.lifeMax}",
				new Vector2(hpX + hpWidth + 8, rect.Y + 2),
				Color.White,
				0.62f);
		}
	}
}
