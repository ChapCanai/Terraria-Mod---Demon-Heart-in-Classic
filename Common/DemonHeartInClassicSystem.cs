using System.Reflection;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;
using Terraria;
using Terraria.ModLoader;

namespace DemonHeartInClassic.Common
{
    public class DemonHeartInClassicSystem : ModSystem
    {
        void Log(string msg, string prefix = $"{nameof(DemonHeartInClassicSystem)}: ") => Mod.Logger.Info(prefix + msg);
        void LogError(string msg, string prefix = $"{nameof(DemonHeartInClassicSystem)}: ") => Mod.Logger.Error(prefix + msg);

        // =======================================================================================

        bool TryValidate<T>(T what, string error_msg)
        {
            if (what is null)
            {
                LogError(error_msg);
                return false;
            }
            return true;
        }

        bool TryGetPlayerMethod(string method_name, out MethodInfo method)
        {
            method = typeof(Player).GetMethod(
                method_name,
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance
            );

            if (!TryValidate(method, $"Could not find {method_name}")) return false;
            return true;
        }

        // =======================================================================================

        ILHook canUseHook;
        ILHook demonHeartHook;
        ILHook accessorySlotHook;

        public override void Load()
        {
            if (!TryGetPlayerMethod("ItemCheck_CheckCanUse", out var can_use_method)) return;
            if (!TryGetPlayerMethod("ItemCheck_UseDemonHeart", out var demon_heart_method)) return;
            if (!TryGetPlayerMethod("IsItemSlotUnlockedAndUsable", out var acc_slot_method)) return;

            canUseHook = new(can_use_method, RemoveExpertModeCheck);
            demonHeartHook = new(demon_heart_method, RemoveExpertModeCheck);
            accessorySlotHook = new(acc_slot_method, RemoveExpertModeCheck);
        }

        public override void Unload()
        {
            canUseHook?.Dispose();
            canUseHook = null;

            demonHeartHook?.Dispose();
            demonHeartHook = null;

            accessorySlotHook?.Dispose();
            accessorySlotHook = null;
        }

        // =======================================================================================

        bool TryGetPropertyGetter(string prop_name, out MethodInfo getter)
        {
            getter = typeof(Main).GetProperty(
                prop_name,
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static
            )?.GetMethod;

            if (!TryValidate(getter, $"Could not find {prop_name}")) return false;
            return true;
        }

        bool HasExpertModeCheck(ILCursor cursor, ILContext il)
        {
            if (!TryGetPropertyGetter(nameof(Main.expertMode), out var expert_getter)) return false;

            bool expert_check = cursor.TryGotoNext(i => i.MatchCall(expert_getter));

            if (!expert_check)
            {
                LogError("Could not find expert mode check");
                MonoModHooks.DumpIL(Mod, il);
            }
            return expert_check;
        }

        void RemoveExpertModeCheck(ILContext il)
        {
            ILCursor cursor = new(il);

            if (HasExpertModeCheck(cursor, il))
            {
                // replace Main.expertMode with true
                cursor.Next.OpCode = OpCodes.Ldc_I4_1;
                cursor.Next.Operand = null;
                Log("Removed expert mode check");
            }
            MonoModHooks.DumpIL(Mod, il);
        }
    }
}