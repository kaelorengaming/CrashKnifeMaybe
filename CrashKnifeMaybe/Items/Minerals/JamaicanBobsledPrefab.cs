using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Utility;
using Story;
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BepInEx;
using UnityEngine;
using BiomeData = LootDistributionData.BiomeData;

namespace CrashKnifeMaybe.Items.Minerals
{
    public class JamaicanBobsledPrefab
    {
        // Initializes info variable
        public static PrefabInfo jamaicanBobsledInfo { get; private set; }

        // Method to register prefab
        public static void Register()
        {
            // Initializes prefab info
            string iconPath = Path.Combine(Paths.PluginPath, "CrashKnifeMaybe", "ItemIcons", "JamaicanBobsled.png");

            // ASSIGN to static property (not local variable)
            jamaicanBobsledInfo = PrefabInfo.WithTechType(
                "JamaicanBobsled",
                "Jamaican Bobsled",
                "Feel the rhythm, feel the rhyme, get on up, it's bobsled time!"
            ).WithIcon(ImageUtils.LoadSpriteFromFile(iconPath));

            var prefab = new CustomPrefab(jamaicanBobsledInfo);

            // Clones nickel template because only doing it halfway did NOT work (why did I choose computer science?)
            var clone = new CloneTemplate(jamaicanBobsledInfo, TechType.Nickel);
            prefab.SetGameObject(clone);

            // HOPEFULLY enforces the spawning of jamaican bobsleds around the safe(ish) shallows
            prefab.SetSpawns(
                new BiomeData { biome = BiomeType.SafeShallows_Grass, count = 30, probability = 0.1f },
                new BiomeData { biome = BiomeType.SafeShallows_CaveFloor, count = 1, probability = 0.5f }
            );

            // Calls the register method because it has no other friends who will
            prefab.Register();
        }
    }
}