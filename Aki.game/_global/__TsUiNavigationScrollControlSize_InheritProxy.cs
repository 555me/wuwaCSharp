using UnrealEngine;
using UnrealEngine.Utils;

public class __TsUiNavigationScrollControlSize_InheritProxy : TsUiNavigationScrollControlSize
{
	public __TsUiNavigationScrollControlSize_InheritProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(TsUiNavigationScrollControlSize.StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected __TsUiNavigationScrollControlSize_InheritProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected override void __CPPCALL_AwakeBP_Implementation()
	{
		base.AwakeBP_Implementation();
	}

	protected unsafe override void __CPPCALL_LateUpdateBP_Implementation(__LateUpdateBP_FunctionParams* __Params)
	{
		base.LateUpdateBP_Implementation(((__LateUpdateBP_FunctionParams)__Params).DeltaTime);
	}

	protected override void __CPPCALL_OnDisableBP_Implementation()
	{
		base.OnDisableBP_Implementation();
	}
}
