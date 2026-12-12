using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.UI;

namespace kombat.Common
{
	public class KombatNpcIcon : UIElement
	{
		public int NpcType;
		public bool Selected;
		public Action<int> OnClick;

		public KombatNpcIcon(int npcType)
		{
			NpcType = npcType;
			Main.instance.LoadNPC(NpcType);
			OnLeftClick += (evt, element) => OnClick?.Invoke(NpcType);
		}

		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			CalculatedStyle dimensions = GetDimensions();
			Rectangle rect = new Rectangle(
				(int)dimensions.X,
				(int)dimensions.Y,
				(int)dimensions.Width,
				(int)dimensions.Height);

			KombatNpcDrawing.DrawSlot(spriteBatch, rect, Selected, IsMouseHovering);
			KombatNpcDrawing.DrawNpc(
				spriteBatch,
				NpcType,
				new Rectangle(rect.X + 4, rect.Y + 4, rect.Width - 8, rect.Height - 8));
		}
	}
}
