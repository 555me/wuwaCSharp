using UnrealEngine;
using UnrealEngine.Utils;

public class __TsActionHandle_InheritProxy : TsActionHandle
{
	public __TsActionHandle_InheritProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(TsActionHandle.StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected __TsActionHandle_InheritProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe override void __CPPCALL_OnPressAction_Implementation(__OnPressAction_FunctionParams* __Params)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		FKey key = new FKey((nint)(&__Params->key), true, true);
		OnPressAction_Implementation(key);
	}

	protected unsafe override void __CPPCALL_OnReleaseAction_Implementation(__OnReleaseAction_FunctionParams* __Params)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		FKey key = new FKey((nint)(&__Params->key), true, true);
		OnReleaseAction_Implementation(key);
	}
}
