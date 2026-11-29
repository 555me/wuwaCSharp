using UnrealEngine;
using UnrealEngine.Utils;

public class __TsUiNavigationTextChangeListener_InheritProxy : TsUiNavigationTextChangeListener
{
	public __TsUiNavigationTextChangeListener_InheritProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(TsUiNavigationTextChangeListener.StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected __TsUiNavigationTextChangeListener_InheritProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected override void __CPPCALL_AwakeBP_Implementation()
	{
		base.AwakeBP_Implementation();
	}

	protected override void __CPPCALL_StartBP_Implementation()
	{
		base.StartBP_Implementation();
	}

	protected unsafe override void __CPPCALL_OnNotifyTextChangeBP_Implementation(__OnNotifyTextChangeBP_FunctionParams* __Params)
	{
		string notifyText = FString.ToString((void*)(&((__OnNotifyTextChangeBP_FunctionParams)__Params).NotifyText));
		base.OnNotifyTextChangeBP_Implementation(notifyText);
	}
}
