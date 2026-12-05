using System.Reflection;
using HarmonyLib;
using Verse;

namespace Lilly.AncientHatchPacking
{
    public sealed class AncientHatchPackingMod : Mod
    {
        public AncientHatchPackingMod(ModContentPack content) : base(content)
        {
            var harmony = new Harmony("lilly.ancienthatchpacking");
            harmony.PatchAll(Assembly.GetExecutingAssembly());
        }
    }
}
