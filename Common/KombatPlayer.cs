using kombat.Content.Items;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace kombat.Common
{
	public class KombatPlayer : ModPlayer
	{
		public override void OnEnterWorld()
		{
			if (Player.whoAmI != Main.myPlayer)
				return;

			if (!Player.HasItem(ModContent.ItemType<KombatRemote>()))
			{
				Player.QuickSpawnItem(
					new EntitySource_Misc("Kombat"),
					ModContent.ItemType<KombatRemote>());
			}

			if (!Player.HasItem(ModContent.ItemType<KombatCamera>()))
			{
				Player.QuickSpawnItem(
					new EntitySource_Misc("Kombat"),
					ModContent.ItemType<KombatCamera>());
			}
		}
	}
}
