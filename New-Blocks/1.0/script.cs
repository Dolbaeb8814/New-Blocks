using UnityEngine;

namespace Mod
{
    public class Mod
    {
        public static void Main()
        {
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Brick"),
                    NameOverride = "Stone Block",
                    DescriptionOverride = "Just a Stone Block",
                    CategoryOverride = ModAPI.FindCategory("Misc."),
                    ThumbnailOverride = ModAPI.LoadSprite("Stone.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var renderer = Instance.GetComponent<SpriteRenderer>();
                        renderer.sprite = ModAPI.LoadSprite("Stone.png");
                        Instance.FixColliders();
                    }
                }
            );
        

            ModAPI.Register(
                   new Modification()
                   {
                     OriginalItem = ModAPI.FindSpawnable("Wooden Pillar"),
                     NameOverride = "Wood Block",
                     DescriptionOverride = "Ilya wood",
                     CategoryOverride = ModAPI.FindCategory("Misc."),
                     ThumbnailOverride = ModAPI.LoadSprite("Wood.png"),
                     AfterSpawn = (Instance) =>
                     {
                        var renderer = Instance.GetComponent<SpriteRenderer>();
                        renderer.sprite = ModAPI.LoadSprite("Wood.png");
                        Instance.FixColliders();
                     }
                   }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Metal Pole"),
                    NameOverride = "Iron Block",
                    DescriptionOverride = "Just a Iron Block",
                    CategoryOverride = ModAPI.FindCategory("Misc."),
                    ThumbnailOverride = ModAPI.LoadSprite("Iron.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var renderer = Instance.GetComponent<SpriteRenderer>();
                        renderer.sprite = ModAPI.LoadSprite("Iron.png");
                        Instance.FixColliders();
                    }
                }
            );
        }
    }
}
