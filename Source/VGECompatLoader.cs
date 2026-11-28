using CombatExtended.Loader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Verse;

namespace VGECompatLoader
{
    [StaticConstructorOnStartup]
    internal class VGECompatLoader : Mod
    {
        public VGECompatLoader(ModContentPack content) : base(content)
        {
            Queue<Assembly> toProcess = new Queue<Assembly>(content.assemblies.loadedAssemblies);
            List<IModPart> modParts = new List<IModPart>();
            while (toProcess.Any())
            {
                Assembly assembly = toProcess.Dequeue();

                foreach (Type t in assembly.GetTypes().Where(x => typeof(IModPart).IsAssignableFrom(x) && !x.IsAbstract))
                {
                    IModPart imp = ((IModPart)t.GetConstructor(new Type[] { }).Invoke(new object[] { }));
                    modParts.Add(imp);
                }
            }
            List<IModPart> toLoad = new List<IModPart>();
            foreach (IModPart modPart in modParts)
            {
                switch(modPart.GetType().Name)
                {
                    case "VGECompat":
                        if (ModLister.GetActiveModWithIdentifier("vanillaexpanded.gravship") != null) toLoad.Add(modPart);
                        break;
                    case "VGE2Compat":
                        if (ModLister.GetActiveModWithIdentifier("vanillaexpanded.gravship2") != null) toLoad.Add(modPart);
                        break;
                    default:
                        break;
                }
            }

            foreach (IModPart modPart in toLoad)
            {
                Log.Message("VGECompat: Loading Mod Part" + " - " + modPart.GetType().Name);
                modPart.PostLoad(content, null);
            }
        }
    }
}
