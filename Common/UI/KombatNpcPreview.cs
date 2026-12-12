using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.UI;

namespace kombat.Common
{
	public class KombatNpcPreview : UIElement
	{
		public int NpcType;

		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			CalculatedStyle dimensions = GetDimensions();
			Rectangle rect = new Rectangle(
				(int)dimensions.X,
				(int)dimensions.Y,
				(int)dimensions.Width,
				(int)dimensions.Height);

			spriteBatch.Draw(TextureAssets.MagicPixel.Value, rect, new Color(30, 42, 80));
			KombatNpcDrawing.DrawBorder(spriteBatch, rect, new Color(90, 120, 190));
			KombatNpcDrawing.DrawNpc(
				spriteBatch,
				NpcType,
				new Rectangle(rect.X + 6, rect.Y + 6, rect.Width - 12, rect.Height - 12));
		}
	}
}
