using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader;
using Terraria.UI;

namespace kombat.Common
{
	public class KombatUIState : UIState
	{
		private const int PanelWidth = 1040;
		private const int PanelHeight = 620;
		private const int HeaderHeight = 56;
		private const int ContentTop = 56;
		private const int LeftWidth = 500;
		private const int RightLeft = 524;
		private const int RightWidth = 500;
		private const int ContentPanelHeight = 480;
		private const int BottomTop = 500;
		private const int BottomHeight = 52;
		private const int GridColumns = 8;
		private const int GridRows = 6;
		private const int SlotSize = 54;
		private const int SlotSpacing = 60;
		private const int FighterRowHeight = 42;

		public UIPanel MainPanel;

		private UIPanel _headerPanel;
		private UIPanel _leftPanel;
		private UIPanel _rightPanel;
		private UIPanel _bottomPanel;
		private UIElement _content;
		private UIElement _gridContainer;
		private UIElement _fighterContainer;
		private UIText _selectedText;
		private UIText _pageText;
		private UIText _statusText;
		private UITextPanel<string> _spawnTabButton;
		private UITextPanel<string> _fightersTabButton;
		private KombatNpcPreview _previewIcon;
		private readonly List<KombatNpcIcon> _icons = new();
		private readonly List<KombatFighterRow> _rows = new();
		private readonly List<int> _lastFighterIds = new();

		private int _page;
		private bool _bossTab;
		private int _activeTab;
		private int _selectedAttacker = -1;
		private int _refreshTimer;

		public override void OnInitialize()
		{
			MainPanel = new UIPanel();
			MainPanel.Width.Set(PanelWidth, 0f);
			MainPanel.Height.Set(PanelHeight, 0f);
			MainPanel.HAlign = 0.5f;
			MainPanel.VAlign = 0.5f;
			MainPanel.BackgroundColor = new Color(26, 36, 72);
			MainPanel.BorderColor = new Color(90, 120, 190);
			MainPanel.SetPadding(0f);
			Append(MainPanel);

			_headerPanel = new UIPanel();
			_headerPanel.Width.Set(0f, 1f);
			_headerPanel.Height.Set(HeaderHeight, 0f);
			_headerPanel.BackgroundColor = new Color(42, 57, 108);
			_headerPanel.BorderColor = new Color(90, 120, 190);
			_headerPanel.SetPadding(0f);
			MainPanel.Append(_headerPanel);

			UIText title = new UIText("KOMBAT", 1.0f, true);
			title.Left.Set(18f, 0f);
			title.Top.Set(8f, 0f);
			title.Width.Set(160f, 0f);
			title.Height.Set(36f, 0f);
			_headerPanel.Append(title);

			_spawnTabButton = MakeButton(_headerPanel, "Spawn", 180f, 12f, 100f, 30f, () => SetTab(0));
			_fightersTabButton = MakeButton(_headerPanel, "Fighters", 290f, 12f, 100f, 30f, () => SetTab(1));
			MakeButton(_headerPanel, "X", PanelWidth - 48f, 12f, 34f, 30f, () => ModContent.GetInstance<KombatUISystem>().HideUI());

			_content = new UIElement();
			_content.Left.Set(0f, 0f);
			_content.Top.Set(ContentTop, 0f);
			_content.Width.Set(0f, 1f);
			_content.Height.Set(PanelHeight - ContentTop, 0f);
			MainPanel.Append(_content);

			SetTab(0);
		}

		public override void OnActivate()
		{
			_refreshTimer = 0;
			Refresh();
		}

		public override void Update(GameTime gameTime)
		{
			base.Update(gameTime);

			if (MainPanel.IsMouseHovering)
				Main.LocalPlayer.mouseInterface = true;

			if (_activeTab != 1)
				return;

			_refreshTimer++;

			if (_refreshTimer < 30)
				return;

			_refreshTimer = 0;
			_statusText?.SetText(KombatArenaSystem.IsFightActive ? "Fight: active" : "Fight: idle");

			List<int> fighters = GetFighterIndices();

			if (!SameList(fighters, _lastFighterIds))
				Refresh();
			else
				UpdateSelection();
		}

		private void SetTab(int tab)
		{
			_activeTab = tab;
			UpdateTabColors();
			Refresh();
		}

		private void UpdateTabColors()
		{
			Color active = new Color(82, 108, 178);
			Color inactive = new Color(48, 62, 115);

			if (_spawnTabButton != null)
				_spawnTabButton.BackgroundColor = _activeTab == 0 ? active : inactive;

			if (_fightersTabButton != null)
				_fightersTabButton.BackgroundColor = _activeTab == 1 ? active : inactive;
		}

		private void Refresh()
		{
			_content.RemoveAllChildren();
			_icons.Clear();
			_rows.Clear();
			_selectedText = null;
			_pageText = null;
			_statusText = null;
			_previewIcon = null;
			_gridContainer = null;
			_fighterContainer = null;

			CreatePanels();

			if (_activeTab == 0)
				BuildSpawn();
			else
				BuildFighters();
		}

		private void CreatePanels()
		{
			_leftPanel = new UIPanel();
			_leftPanel.Left.Set(12f, 0f);
			_leftPanel.Top.Set(10f, 0f);
			_leftPanel.Width.Set(LeftWidth, 0f);
			_leftPanel.Height.Set(ContentPanelHeight, 0f);
			_leftPanel.BackgroundColor = new Color(34, 47, 92);
			_leftPanel.BorderColor = new Color(82, 108, 178);
			_leftPanel.SetPadding(0f);
			_content.Append(_leftPanel);

			_rightPanel = new UIPanel();
			_rightPanel.Left.Set(RightLeft, 0f);
			_rightPanel.Top.Set(10f, 0f);
			_rightPanel.Width.Set(RightWidth, 0f);
			_rightPanel.Height.Set(ContentPanelHeight, 0f);
			_rightPanel.BackgroundColor = new Color(42, 57, 108);
			_rightPanel.BorderColor = new Color(82, 108, 178);
			_rightPanel.SetPadding(0f);
			_content.Append(_rightPanel);

			_bottomPanel = new UIPanel();
			_bottomPanel.Left.Set(12f, 0f);
			_bottomPanel.Top.Set(BottomTop, 0f);
			_bottomPanel.Width.Set(PanelWidth - 24f, 0f);
			_bottomPanel.Height.Set(BottomHeight, 0f);
			_bottomPanel.BackgroundColor = new Color(42, 57, 108);
			_bottomPanel.BorderColor = new Color(82, 108, 178);
			_bottomPanel.SetPadding(0f);
			_content.Append(_bottomPanel);

			MakeButton(_bottomPanel, "Back", (PanelWidth - 24f) / 2f - 80f, 9f, 160f, 34f,
				() => ModContent.GetInstance<KombatUISystem>().HideUI());
		}

		private void BuildSpawn()
		{
			KombatNpcCatalog.EnsureLoaded();
			KombatLog.Write($"BuildSpawn enemies={KombatNpcCatalog.Enemies.Count} bosses={KombatNpcCatalog.Bosses.Count} page={_page}");

			KombatUISystem system = ModContent.GetInstance<KombatUISystem>();

			MakeButton(_leftPanel, "Enemies", 10f, 8f, 110f, 28f, () =>
			{
				_bossTab = false;
				_page = 0;
				Refresh();
			});

			MakeButton(_leftPanel, "Bosses", 130f, 8f, 110f, 28f, () =>
			{
				_bossTab = true;
				_page = 0;
				Refresh();
			});

			List<int> list = _bossTab ? KombatNpcCatalog.Bosses : KombatNpcCatalog.Enemies;
			int perPage = GridColumns * GridRows;
			int pages = Math.Max(1, (list.Count + perPage - 1) / perPage);
			_page = Math.Clamp(_page, 0, pages - 1);

			_gridContainer = new UIElement();
			_gridContainer.Left.Set(10f, 0f);
			_gridContainer.Top.Set(44f, 0f);
			_gridContainer.Width.Set(GridColumns * SlotSpacing, 0f);
			_gridContainer.Height.Set(GridRows * SlotSpacing, 0f);
			_leftPanel.Append(_gridContainer);

			int start = _page * perPage;
			int end = Math.Min(start + perPage, list.Count);

			for (int i = start; i < end; i++)
			{
				int type = list[i];
				KombatNpcIcon icon = new KombatNpcIcon(type)
				{
					OnClick = OnNpcSelected,
					Selected = type == system.SelectedType
				};

				int slot = i - start;
				icon.Left.Set((slot % GridColumns) * SlotSpacing, 0f);
				icon.Top.Set((slot / GridColumns) * SlotSpacing, 0f);
				icon.Width.Set(SlotSize, 0f);
				icon.Height.Set(SlotSize, 0f);
				_gridContainer.Append(icon);
				_icons.Add(icon);
			}

			MakeButton(_leftPanel, "<", 10f, 414f, 30f, 28f, () =>
			{
				_page--;
				Refresh();
			});

			MakeButton(_leftPanel, ">", 460f, 414f, 30f, 28f, () =>
			{
				_page++;
				Refresh();
			});

			_pageText = new UIText($"Page {_page + 1}/{pages}", 0.78f);
			_pageText.Left.Set(50f, 0f);
			_pageText.Top.Set(418f, 0f);
			_pageText.Width.Set(160f, 0f);
			_pageText.Height.Set(24f, 0f);
			_leftPanel.Append(_pageText);

			_previewIcon = new KombatNpcPreview
			{
				NpcType = system.SelectedType
			};
			_previewIcon.Left.Set(20f, 0f);
			_previewIcon.Top.Set(20f, 0f);
			_previewIcon.Width.Set(96f, 0f);
			_previewIcon.Height.Set(96f, 0f);
			_rightPanel.Append(_previewIcon);

			_selectedText = new UIText(GetSelectedDescription(), 0.85f);
			_selectedText.Left.Set(130f, 0f);
			_selectedText.Top.Set(24f, 0f);
			_selectedText.Width.Set(340f, 0f);
			_selectedText.Height.Set(70f, 0f);
			_selectedText.IsWrapped = true;
			_rightPanel.Append(_selectedText);

			UITextPanel<string> red = MakeButton(_rightPanel, "Red", 20f, 130f, 100f, 32f, () =>
			{
				system.SelectedTeam = 0;
				Refresh();
			});
			red.BackgroundColor = system.SelectedTeam == 0 ? new Color(170, 52, 52) : new Color(52, 66, 120);

			UITextPanel<string> blue = MakeButton(_rightPanel, "Blue", 130f, 130f, 100f, 32f, () =>
			{
				system.SelectedTeam = 1;
				Refresh();
			});
			blue.BackgroundColor = system.SelectedTeam == 1 ? new Color(52, 92, 180) : new Color(52, 66, 120);

			MakeButton(_rightPanel, "Spawn at cursor", 20f, 174f, 210f, 36f, () => system.BeginPlacement());

			UIText hint = new UIText(
				"Select an enemy, choose a team, then click Spawn and left-click in the world. Right-click the Remote to reopen this panel.",
				0.72f);
			hint.Left.Set(20f, 0f);
			hint.Top.Set(222f, 0f);
			hint.Width.Set(460f, 0f);
			hint.Height.Set(80f, 0f);
			hint.IsWrapped = true;
			_rightPanel.Append(hint);

			if (_bossTab)
			{
				UIText warning = new UIText(
					"Boss AI is experimental: some bosses may not fight correctly yet.",
					0.72f);
				warning.Left.Set(20f, 0f);
				warning.Top.Set(312f, 0f);
				warning.Width.Set(460f, 0f);
				warning.Height.Set(70f, 0f);
				warning.IsWrapped = true;
				warning.TextColor = new Color(255, 165, 120);
				_rightPanel.Append(warning);
			}
		}

		private void BuildFighters()
		{
			List<int> fighters = GetFighterIndices();

			if (_selectedAttacker >= 0 && !fighters.Contains(_selectedAttacker))
				_selectedAttacker = -1;

			_lastFighterIds.Clear();
			_lastFighterIds.AddRange(fighters);

			_fighterContainer = new UIElement();
			_fighterContainer.Left.Set(10f, 0f);
			_fighterContainer.Top.Set(10f, 0f);
			_fighterContainer.Width.Set(480f, 0f);
			_fighterContainer.Height.Set(460f, 0f);
			_leftPanel.Append(_fighterContainer);

			for (int i = 0; i < fighters.Count && i < 10; i++)
			{
				KombatFighterRow row = new KombatFighterRow(fighters[i])
				{
					OnClick = OnFighterClicked,
					Selected = fighters[i] == _selectedAttacker
				};

				row.Left.Set(0f, 0f);
				row.Top.Set(i * FighterRowHeight, 0f);
				row.Width.Set(480f, 0f);
				row.Height.Set(FighterRowHeight - 2f, 0f);
				_fighterContainer.Append(row);
				_rows.Add(row);
			}

			_statusText = new UIText(
				KombatArenaSystem.IsFightActive ? "Fight: active" : "Fight: idle",
				0.8f);
			_statusText.Left.Set(20f, 0f);
			_statusText.Top.Set(16f, 0f);
			_statusText.Width.Set(300f, 0f);
			_statusText.Height.Set(24f, 0f);
			_rightPanel.Append(_statusText);

			_previewIcon = new KombatNpcPreview
			{
				NpcType = GetSelectedAttackerType()
			};
			_previewIcon.Left.Set(20f, 0f);
			_previewIcon.Top.Set(50f, 0f);
			_previewIcon.Width.Set(96f, 0f);
			_previewIcon.Height.Set(96f, 0f);
			_rightPanel.Append(_previewIcon);

			_selectedText = new UIText(GetAttackerDescription(), 0.8f);
			_selectedText.Left.Set(130f, 0f);
			_selectedText.Top.Set(54f, 0f);
			_selectedText.Width.Set(340f, 0f);
			_selectedText.Height.Set(130f, 0f);
			_selectedText.IsWrapped = true;
			_rightPanel.Append(_selectedText);

			MakeButton(_rightPanel, "Start", 20f, 190f, 140f, 32f, () => KombatNet.RequestStart());
			MakeButton(_rightPanel, "Stop", 170f, 190f, 140f, 32f, () => KombatNet.RequestStop());
			MakeButton(_rightPanel, "Clear", 320f, 190f, 140f, 32f, () => KombatNet.RequestClear());
			MakeButton(_rightPanel, "Auto target", 20f, 232f, 140f, 32f, () =>
			{
				if (_selectedAttacker >= 0)
					KombatNet.RequestSetAuto(_selectedAttacker);
			});
			MakeButton(_rightPanel, "Refresh", 170f, 232f, 140f, 32f, () => Refresh());

			UIText hint = new UIText(
				"Click a fighter on the left, then click an enemy of the other team to set a manual target. Auto target clears the manual target.",
				0.72f);
			hint.Left.Set(20f, 0f);
			hint.Top.Set(282f, 0f);
			hint.Width.Set(460f, 0f);
			hint.Height.Set(80f, 0f);
			hint.IsWrapped = true;
			_rightPanel.Append(hint);
		}

		private void OnNpcSelected(int type)
		{
			KombatUISystem system = ModContent.GetInstance<KombatUISystem>();
			system.SelectedType = type;
			KombatLog.Write($"Selected type={type} name={KombatNpcCatalog.GetName(type)}");

			foreach (KombatNpcIcon icon in _icons)
				icon.Selected = icon.NpcType == type;

			if (_previewIcon != null)
				_previewIcon.NpcType = type;

			if (_selectedText != null)
				_selectedText.SetText(GetSelectedDescription());
		}

		private void OnFighterClicked(int index)
		{
			if (!IsFighter(index))
				return;

			if (_selectedAttacker < 0)
			{
				_selectedAttacker = index;
				UpdateSelection();
				return;
			}

			if (_selectedAttacker == index)
			{
				_selectedAttacker = -1;
				UpdateSelection();
				return;
			}

			if (!IsFighter(_selectedAttacker))
			{
				_selectedAttacker = index;
				UpdateSelection();
				return;
			}

			KombatFighter attacker = Main.npc[_selectedAttacker].GetGlobalNPC<KombatFighter>();
			KombatFighter target = Main.npc[index].GetGlobalNPC<KombatFighter>();

			if (attacker.Team != target.Team)
			{
				KombatNet.RequestSetTarget(_selectedAttacker, index, true);
				_selectedAttacker = -1;
			}
			else
			{
				_selectedAttacker = index;
			}

			UpdateSelection();
		}

		private void UpdateSelection()
		{
			foreach (KombatFighterRow row in _rows)
				row.Selected = row.NpcIndex == _selectedAttacker;

			if (_previewIcon != null)
				_previewIcon.NpcType = GetSelectedAttackerType();

			if (_selectedText != null)
				_selectedText.SetText(GetAttackerDescription());
		}

		private string GetSelectedDescription()
		{
			KombatUISystem system = ModContent.GetInstance<KombatUISystem>();

			if (system.SelectedType <= 0)
				return "Selected: none\nTeam: " + TeamName(system.SelectedTeam);

			return "Selected: " + KombatNpcCatalog.GetName(system.SelectedType) +
				"\nTeam: " + TeamName(system.SelectedTeam);
		}

		private string GetAttackerDescription()
		{
			if (!IsFighter(_selectedAttacker))
				return "Selected attacker: none.\nClick a fighter on the left.";

			NPC npc = Main.npc[_selectedAttacker];
			KombatFighter fighter = npc.GetGlobalNPC<KombatFighter>();

			string target = "none";
			if (fighter.TargetNPC >= 0 && fighter.TargetNPC < Main.npc.Length && Main.npc[fighter.TargetNPC].active)
				target = KombatNpcCatalog.GetName(Main.npc[fighter.TargetNPC].type);

			return "Attacker: " + KombatNpcCatalog.GetName(npc.type) +
				"\nTeam: " + TeamName(fighter.Team) +
				"\nHP: " + npc.life + "/" + npc.lifeMax +
				"\nTarget: " + target +
				"\nMode: " + (fighter.ManualTarget ? "manual" : "auto");
		}

		private int GetSelectedAttackerType()
		{
			if (!IsFighter(_selectedAttacker))
				return 0;

			return Main.npc[_selectedAttacker].type;
		}

		private static string TeamName(int team) => team == 0 ? "Red" : "Blue";

		private static bool IsFighter(int index)
		{
			return index >= 0 &&
				index < Main.npc.Length &&
				Main.npc[index].active &&
				Main.npc[index].GetGlobalNPC<KombatFighter>().IsFighter;
		}

		private static List<int> GetFighterIndices()
		{
			List<int> fighters = new();

			for (int i = 0; i < Main.npc.Length; i++)
			{
				NPC npc = Main.npc[i];
				if (npc.active && npc.GetGlobalNPC<KombatFighter>().IsFighter)
					fighters.Add(i);
			}

			return fighters;
		}

		private static bool SameList(List<int> a, List<int> b)
		{
			if (a.Count != b.Count)
				return false;

			for (int i = 0; i < a.Count; i++)
			{
				if (a[i] != b[i])
					return false;
			}

			return true;
		}

		private static UITextPanel<string> MakeButton(UIElement parent, string text, float left, float top, float width, float height, Action onClick)
		{
			UITextPanel<string> button = new UITextPanel<string>(text, 0.8f);
			button.Left.Set(left, 0f);
			button.Top.Set(top, 0f);
			button.Width.Set(width, 0f);
			button.Height.Set(height, 0f);
			button.BackgroundColor = new Color(52, 66, 120);
			button.OnLeftClick += (evt, element) => onClick();
			parent.Append(button);
			return button;
		}
	}
}
