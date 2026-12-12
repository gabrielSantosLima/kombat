using kombat.Common;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace kombat.Content.Items
{
	public class KombatCamera : ModItem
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

			KombatCameraSystem camera = ModContent.GetInstance<KombatCameraSystem>();

			if (player.altFunctionUse == 2)
				camera.Exit();
			else
				camera.Cycle();

			return true;
		}
	}
}
