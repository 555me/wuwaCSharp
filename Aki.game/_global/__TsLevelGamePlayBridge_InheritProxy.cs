using UnrealEngine;
using UnrealEngine.Utils;

public class __TsLevelGamePlayBridge_InheritProxy : TsLevelGamePlayBridge
{
	public __TsLevelGamePlayBridge_InheritProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(TsLevelGamePlayBridge.StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected __TsLevelGamePlayBridge_InheritProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe override void __CPPCALL_UpdateGamePlayTimerBridge_Implementation(__UpdateGamePlayTimerBridge_FunctionParams* __Params)
	{
		UpdateGamePlayTimerBridge_Implementation(__Params->inGamePlayTimerId, __Params->inActivate);
	}

	protected unsafe override void __CPPCALL_GetDragonPoolState_Implementation(__GetDragonPoolState_FunctionParams* __Params)
	{
		__Params->__Result = GetDragonPoolState_Implementation(__Params->inDragonId);
	}

	protected unsafe override void __CPPCALL_ApplyScanEffect_Implementation(__ApplyScanEffect_FunctionParams* __Params)
	{
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->inActor);
		ApplyScanEffect_Implementation(orCreateUObjectByNativePointer);
	}

	protected override void __CPPCALL_ClearAllScanEffects_Implementation()
	{
		ClearAllScanEffects_Implementation();
	}
}
