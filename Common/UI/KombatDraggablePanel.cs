using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;

namespace kombat.Common
{
	public class KombatDraggablePanel : UIPanel
	{
		public UIElement DragArea;

		private Vector2 _offset;
		private bool _dragging;

		public override void LeftMouseDown(UIMouseEvent evt)
		{
			base.LeftMouseDown(evt);

			if (evt.Target == this || evt.Target == DragArea)
			{
				_offset = new Vector2(evt.MousePosition.X - Left.Pixels, evt.MousePosition.Y - Top.Pixels);
				_dragging = true;
			}
		}

		public override void LeftMouseUp(UIMouseEvent evt)
		{
			base.LeftMouseUp(evt);

			if (!_dragging)
				return;

			_dragging = false;
			Left.Set(evt.MousePosition.X - _offset.X, 0f);
			Top.Set(evt.MousePosition.Y - _offset.Y, 0f);
			Recalculate();
		}

		public override void Update(GameTime gameTime)
		{
			base.Update(gameTime);

			if (ContainsPoint(Main.MouseScreen))
				Main.LocalPlayer.mouseInterface = true;

			if (_dragging)
			{
				Left.Set(Main.mouseX - _offset.X, 0f);
				Top.Set(Main.mouseY - _offset.Y, 0f);
				Recalculate();
			}

			if (Parent == null)
				return;

			CalculatedStyle parentStyle = Parent.GetDimensions();
			Rectangle parentRect = new Rectangle(
				(int)parentStyle.X,
				(int)parentStyle.Y,
				(int)parentStyle.Width,
				(int)parentStyle.Height);

			CalculatedStyle ownStyle = GetDimensions();
			Rectangle ownRect = new Rectangle(
				(int)ownStyle.X,
				(int)ownStyle.Y,
				(int)ownStyle.Width,
				(int)ownStyle.Height);

			if (ownRect.Intersects(parentRect))
				return;

			Left.Pixels = Utils.Clamp(Left.Pixels, 0f, parentRect.Width - Width.Pixels);
			Top.Pixels = Utils.Clamp(Top.Pixels, 0f, parentRect.Height - Height.Pixels);
			Recalculate();
		}
	}
}
