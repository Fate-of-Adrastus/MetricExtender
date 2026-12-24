using Mono.Cecil;
using MonoMod;
using MonoMod.Cil;
using MonoMod.InlineRT;
using System.Linq;

internal class patch_GameLogic {

    [MonoModILInject("GameLoop")]
    static void PatchConfigSave(MethodDefinition method, CustomAttribute attribute){

        ILCursor cursor = new(new ILContext(method));
        MethodDefinition toCall = MonoModRule.Modder.FindType("MetricExtender.CustomScoresData").Resolve().Methods.First(f => f.Name.Equals("Write"));

        cursor.GotoNext(MoveType.After, instr => instr.MatchLdfld("SaveData", "configFile"), instr => instr.MatchCallvirt("ConfigFile", "WriteFile"));

        cursor.EmitCall(toCall);
    }
}
