using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

namespace kombat.Common
{
	[Autoload(Side = ModSide.Client)]
	public class KombatUISystem : ModSystem
	{
		private UserInterface _interface;

		public KombatUIState UI { get; private set; }
		public int SelectedType;
		public int SelectedTeam;
		public bool PlacementMode;

		public override void PostSetupContent()
		{
			KombatNpcCatalog.EnsureLoaded();

			_interface = new UserInterface();
			UI = new KombatUIState();
			UI.Activate();
		}

		public override void OnWorldUnload()
		{
			HideUI();
			PlacementMode = false;
			SelectedType = 0;
			SelectedTeam = 0;
		}

		public override void UpdateUI(GameTime gameTime)
		{
			if (Main.gameMenu)
			{
				HideUI();
				return;
			}

			if (_interface?.CurrentState != null)
				_interface.Update(gameTime);
		}

		public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
		{
			int mouseTextIndex = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Mouse Text"));

			if (mouseTextIndex == -1)
				return;

			layers.Insert(mouseTextIndex, new LegacyGameInterfaceLayer(
				"kombat: Control Panel",
				delegate
				{
					if (_interface?.CurrentState != null)
						_interface.Draw(Main.spriteBatch, new GameTime());

					return true;
				},
				InterfaceScaleType.UI));
		}

		public void ShowUI()
		{
			KombatNpcCatalog.EnsureLoaded();
			KombatLog.Write("UI Show");
			_interface?.SetState(UI);
			KombatNet.RequestState();
		}

		public void HideUI()
		{
			KombatLog.Write("UI Hide");
			_interface?.SetState(null);
		}

		public void ToggleUI()
		{
			if (_interface?.CurrentState == null)
				ShowUI();
			else
				HideUI();
		}

		public void BeginPlacement()
		{
			PlacementMode = true;
			KombatLog.Write($"BeginPlacement type={SelectedType} team={SelectedTeam}");
			HideUI();

			string hint = Language.GetTextValue("Mods.kombat.ui.PlacementHint");
			if (hint.StartsWith("Mods.kombat.", StringComparison.Ordinal))
				hint = "Clique esquerdo no mundo para posicionar o inimigo selecionado.";

			Main.NewText(hint, Color.Orange);
		}

		public void CancelPlacement()
		{
			PlacementMode = false;
		}
	}
}
