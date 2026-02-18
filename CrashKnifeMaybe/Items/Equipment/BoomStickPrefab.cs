using BepInEx;
using CrashKnifeMaybe.Items.Minerals;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using Nautilus.Extensions;
using Nautilus.Handlers;
using Nautilus.Utility;
using System.Collections;
using System.IO;
using UnityEngine;

namespace CrashKnifeMaybe.Items.Equipment
{
    public class BoomStickPrefab
    {
        // Initializes info variable
        public static PrefabInfo Info { get; private set; }

        public static void Register()
        {
            // Path for PDA icon
            string iconPath = Path.Combine(Paths.PluginPath, "CrashKnifeMaybe", "ItemIcons", "BoomStick.png");

            // Assigns to static property instead because other method was being dumb (Thanks Obama)
            Info = PrefabInfo.WithTechType(
                "BoomStick",
                "Boom Stick",
                "I'm gonna crash out"
            ).WithIcon(ImageUtils.LoadSpriteFromFile(iconPath));

            var customPrefab = new CustomPrefab(Info);

            // Clones thermoblade prefab template because not doing that resulted in Nautilus refusing to let
            // my other template into its lovely home
            var clone = new CloneTemplate(Info, TechType.HeatBlade);
            clone.ModifyPrefab += obj =>
            {
                var heatBlade = obj.GetComponent<HeatBlade>();
                var boomStick = obj.AddComponent<BoomStick>().CopyComponent(heatBlade);
                Object.DestroyImmediate(heatBlade);
                boomStick.damage *= 2f;
            };

            customPrefab.SetGameObject(clone);

            // Sanka, you dead?
            var recipe = new RecipeData(
                new Ingredient(TechType.Titanium, 2),
                new Ingredient(JamaicanBobsledPrefab.jamaicanBobsledInfo.TechType, 1)
            );

            // Sets Boom Stick recipe to be made at modification station
            customPrefab.SetRecipe(recipe)
                        .WithFabricatorType(CraftTree.Type.Workbench);

            customPrefab.SetEquipment(EquipmentType.Hand);

            // Unlocks blueprint on start of game
            KnownTechHandler.UnlockOnStart(Info.TechType);

            // registers the prefab
            customPrefab.Register();
        }
    }

    public class BoomStick : HeatBlade
    {
        public float hitForce = 25f;
        public ForceMode forceMode = ForceMode.Impulse;

        public override string animToolName { get; } = TechType.HeatBlade.AsString(true);

        // Reenables crashfish AI with delay
        private IEnumerator ReenableCreature(GameObject obj, float delay)
        {
            yield return new WaitForSeconds(delay);
            var creature = obj.GetComponent<Creature>();
            if (creature != null)
                creature.enabled = true;
        }


        // Crashfish launcher function
        private IEnumerator YeetBoom()
        {
            // Fetches Crashfish prefab
            CoroutineTask<GameObject> task = CraftData.GetPrefabForTechTypeAsync(TechType.Crash);
            // Waits for task to complete
            yield return task;

            // Gets the prefab
            GameObject prefab = task.GetResult();

            // Initialize spawn variables
            Transform cam = MainCamera.camera.transform;
            Vector3 spawnPosition = cam.position + cam.forward * 2f;
            Quaternion spawnRotation = Quaternion.LookRotation(cam.forward);

            // Spawns the crashfish with random rutation 2 meters in front of camera
            GameObject crashfish = Instantiate(prefab, spawnPosition, spawnRotation);

            // Insures crashfish fully initializes before blast off
            crashfish.SetActive(true);
            crashfish.SendMessage("OnEnable", SendMessageOptions.DontRequireReceiver);
            // Disables AI
            var creature = crashfish.GetComponent<Creature>();
            if (creature != null)
            {
                creature.enabled = false;
            }


            // Prevents immediate suicide by boom fish
            crashfish.GetComponent<Crash>()?.Invoke("Startle", 0.1f);

            // Ensure crashfish's physics exist
            var worldForces = crashfish.GetComponent<WorldForces>();
            Rigidbody rb = crashfish.GetComponent<Rigidbody>();
            if (!rb)
                rb = crashfish.AddComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = false;
            }

            // Initializes crashfish motion vector
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            // Launch le crashfish as projectile (named boom stick for a reason)
            rb.useGravity = false;
            rb.drag = 0f;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            Vector3 launchVelocity = cam.forward * hitForce;
            if (rb != null)
            {
                rb.velocity = launchVelocity;
            }
            StartCoroutine(ReenableCreature(crashfish, 1.5f));


            // Deletes le crashfish after some time to prevent survival of the species
            Destroy(crashfish, 10f);
        }

        public override void OnToolUseAnim(GUIHand hand)
        {
            base.OnToolUseAnim(hand);

            StartCoroutine(YeetBoom());

            /*
            GameObject hitObj = null;
            Vector3 hitPosition = default;
            UWE.Utils.TraceFPSTargetPosition(Player.main.gameObject, attackDist, ref hitObj, ref hitPosition);
            if (!hitObj)
            {
                // Nothing is in our attack range. Exit method.
                return;
            }

            var liveMixin = hitObj.GetComponentInParent<LiveMixin>();
            if (liveMixin && IsValidTarget(liveMixin))
            {
                var rigidbody = hitObj.GetComponentInParent<Rigidbody>();

                if (rigidbody)
                {
                    rigidbody.AddForce(MainCamera.camera.transform.forward * hitForce, forceMode);
                }
            }
            */
        }
    }
}