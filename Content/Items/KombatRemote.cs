using kombat.Common;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace kombat.Content.Items
{
	public class KombatRemote : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 24;
			Item.height = 24;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useTime = 20;
			Item.useAnimation = 20;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = false;
			Item.maxStack = 1;
			Item.value = 0;
			Item.rare = ItemRarityID.Blue;
			Item.noMelee = true;
		}

		public override bool AltFunctionUse(Player player) => true;

		public override bool? UseItem(Player player)
		{
			if (Main.netMode == NetmodeID.Server || player.whoAmI != Main.myPlayer)
				return null;

			KombatUISystem ui = ModContent.GetInstance<KombatUISystem>();
			KombatLog.Write($"Remote use alt={player.altFunctionUse} type={ui.SelectedType} team={ui.SelectedTeam} net={Main.netMode} mouse={Main.MouseWorld}");

			if (player.altFunctionUse == 2)
			{
				ui.ToggleUI();
				return true;
			}

			if (ui.SelectedType <= 0)
			{
				KombatLog.Write("Remote use: no type selected, opening UI");
				ui.ShowUI();
				return true;
			}

			KombatLog.Write($"Remote spawn request type={ui.SelectedType} team={ui.SelectedTeam}");
			KombatNet.RequestSpawnEnemy(ui.SelectedType, ui.SelectedTeam, Main.MouseWorld);
			ui.CancelPlacement();
			return true;
		}
	}
}
