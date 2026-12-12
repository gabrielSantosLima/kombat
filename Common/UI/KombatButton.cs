using Microsoft.Xna.Framework;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;

namespace kombat.Common
{
	public class KombatButton : UITextPanel<string>
	{
		private Color _baseColor = new Color(52, 66, 120);

		public KombatButton(string text, float textScale = 0.8f) : base(text, textScale)
		{
		}

		public void SetBaseColor(Color color)
		{
			_baseColor = color;
			BackgroundColor = color;
		}

		public override void MouseOver(UIMouseEvent evt)
		{
			base.MouseOver(evt);
			BackgroundColor = new Color(78, 100, 160);
		}

		public override void MouseOut(UIMouseEvent evt)
		{
			base.MouseOut(evt);
			BackgroundColor = _baseColor;
		}

		public override void LeftMouseDown(UIMouseEvent evt)
		{
			base.LeftMouseDown(evt);
			BackgroundColor = new Color(100, 125, 190);
		}

		public override void LeftMouseUp(UIMouseEvent evt)
		{
			base.LeftMouseUp(evt);
			BackgroundColor = IsMouseHovering ? new Color(78, 100, 160) : _baseColor;
		}
	}
}
