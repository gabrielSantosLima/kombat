using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;

namespace kombat.Common
{
	public static class KombatNpcDrawing
	{
		public static void DrawNpc(SpriteBatch spriteBatch, int type, Rectangle destination)
		{
			if (type <= 0)
				return;

			Main.instance.LoadNPC(type);

			Texture2D texture = TextureAssets.Npc[type].Value;
			if (texture == null)
				return;

			int frameCount = Math.Max(1, Main.npcFrameCount[type]);
			Rectangle source = new Rectangle(0, 0, texture.Width, texture.Height / frameCount);
			float scale = Math.Min((float)destination.Width / source.Width, (float)destination.Height / source.Height);
			Vector2 size = new Vector2(source.Width, source.Height) * scale;
			Vector2 position = new Vector2(
				destination.X + (destination.Width - size.X) / 2f,
				destination.Y + (destination.Height - size.Y) / 2f);

			spriteBatch.Draw(texture, position, source, Color.White, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
		}

		public static void DrawSlot(SpriteBatch spriteBatch, Rectangle rect, bool selected, bool hovered)
		{
			Color outer = selected
				? Color.White
				: hovered
					? new Color(255, 220, 160)
					: new Color(90, 120, 190);

			Color inner = selected
				? new Color(72, 92, 155)
				: new Color(38, 52, 98);

			spriteBatch.Draw(TextureAssets.MagicPixel.Value, rect, outer);

			Rectangle innerRect = new Rectangle(rect.X + 2, rect.Y + 2, rect.Width - 4, rect.Height - 4);
			spriteBatch.Draw(TextureAssets.MagicPixel.Value, innerRect, inner);
		}

		public static void DrawBorder(SpriteBatch spriteBatch, Rectangle rect, Color color)
		{
			Texture2D pixel = TextureAssets.MagicPixel.Value;
			spriteBatch.Draw(pixel, new Rectangle(rect.X, rect.Y, rect.Width, 1), color);
			spriteBatch.Draw(pixel, new Rectangle(rect.X, rect.Bottom - 1, rect.Width, 1), color);
			spriteBatch.Draw(pixel, new Rectangle(rect.X, rect.Y, 1, rect.Height), color);
			spriteBatch.Draw(pixel, new Rectangle(rect.Right - 1, rect.Y, 1, rect.Height), color);
		}
	}
}
