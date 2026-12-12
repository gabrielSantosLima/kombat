using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;

namespace kombat.Common
{
	public static class KombatNpcCatalog
	{
		public static readonly List<int> Enemies = new();
		public static readonly List<int> Bosses = new();

		private static bool _loaded;

		public static void EnsureLoaded()
		{
			if (_loaded || ContentSamples.NpcsByNetId == null)
				return;

			for (int type = 1; type < NPCID.Count; type++)
			{
				if (type == NPCID.None)
					continue;

				NPC sample = ContentSamples.NpcsByNetId[type];
				if (sample == null || sample.lifeMax <= 0)
					continue;

				if (sample.friendly ||
					NPCID.Sets.CountsAsCritter[type] ||
					NPCID.Sets.ProjectileNPC[type] ||
					NPCID.Sets.ActsLikeTownNPC[type])
					continue;

				if (NPCID.Sets.BossHeadTextures[type] >= 0)
					Bosses.Add(type);
				else
					Enemies.Add(type);
			}

			if (Enemies.Count == 0 && Bosses.Count == 0)
				return;

			Sort(Enemies);
			Sort(Bosses);
			_loaded = true;
		}

		private static void Sort(List<int> list)
		{
			list.Sort((a, b) => string.Compare(
				Lang.GetNPCNameValue(a),
				Lang.GetNPCNameValue(b),
				StringComparison.OrdinalIgnoreCase));
		}

		public static bool IsAllowed(int type)
		{
			EnsureLoaded();
			return Enemies.Contains(type) || Bosses.Contains(type);
		}

		public static string GetName(int type)
		{
			return Lang.GetNPCNameValue(type);
		}

		public static KombatMovement GetMovement(int type)
		{
			NPC sample = ContentSamples.NpcsByNetId[type];
			if (sample == null)
				return KombatMovement.Ground;

			if (sample.aiStyle == NPCAIStyleID.Slime || sample.aiStyle == NPCAIStyleID.KingSlime)
				return KombatMovement.Hopper;

			if (sample.noGravity ||
				sample.aiStyle == NPCAIStyleID.Flying ||
				sample.aiStyle == NPCAIStyleID.DemonEye ||
				sample.aiStyle == NPCAIStyleID.Bat ||
				sample.aiStyle == NPCAIStyleID.EyeOfCthulhu)
				return KombatMovement.Flyer;

			return KombatMovement.Ground;
		}
	}
}
