using UnrealEngine;
using UnrealEngine.Utils;

public class __TsUiBlur_InheritProxy : TsUiBlur
{
	public __TsUiBlur_InheritProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(TsUiBlur.StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected __TsUiBlur_InheritProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe override void __CPPCALL_SetEnableUiBlur_Implementation(__SetEnableUiBlur_FunctionParams* __Params)
	{
		SetEnableUiBlur_Implementation(__Params->value);
	}
}
