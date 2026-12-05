using UnrealEngine;
using UnrealEngine.Utils;

public class __TsUiNavigationBehaviorListener_InheritProxy : TsUiNavigationBehaviorListener
{
	public __TsUiNavigationBehaviorListener_InheritProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(TsUiNavigationBehaviorListener.StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected __TsUiNavigationBehaviorListener_InheritProxy(nint NativeObjectPtr)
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

	protected unsafe override void __CPPCALL_OnNotifyNavigationEnterBP_Implementation(__OnNotifyNavigationEnterBP_FunctionParams* __Params)
	{
		ULGUIPointerEventData orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<ULGUIPointerEventData>(((__OnNotifyNavigationEnterBP_FunctionParams)__Params).eventData);
		base.OnNotifyNavigationEnterBP_Implementation(orCreateUObjectByNativePointer);
	}

	protected unsafe override void __CPPCALL_OnNotifyNavigationSelectBP_Implementation(__OnNotifyNavigationSelectBP_FunctionParams* __Params)
	{
		ULGUIPointerEventData orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<ULGUIPointerEventData>(((__OnNotifyNavigationSelectBP_FunctionParams)__Params).eventData);
		base.OnNotifyNavigationSelectBP_Implementation(orCreateUObjectByNativePointer);
	}

	protected unsafe override void __CPPCALL_OnCheckCanSetNavigationBP_Implementation(__OnCheckCanSetNavigationBP_FunctionParams* __Params)
	{
		((__OnCheckCanSetNavigationBP_FunctionParams)__Params).__Result = base.OnCheckCanSetNavigationBP_Implementation();
	}

	protected unsafe override void __CPPCALL_OnCheckLoopScrollChangeNavigationBP_Implementation(__OnCheckLoopScrollChangeNavigationBP_FunctionParams* __Params)
	{
		((__OnCheckLoopScrollChangeNavigationBP_FunctionParams)__Params).__Result = base.OnCheckLoopScrollChangeNavigationBP_Implementation();
	}

	protected override void __CPPCALL_OnEnableBP_Implementation()
	{
		base.OnEnableBP_Implementation();
	}

	protected override void __CPPCALL_OnDisableBP_Implementation()
	{
		base.OnDisableBP_Implementation();
	}

	protected override void __CPPCALL_OnNotifyInteractiveBP_Implementation()
	{
		base.OnNotifyInteractiveBP_Implementation();
	}

	protected override void __CPPCALL_OnNotifyNotInteractiveBP_Implementation()
	{
		base.OnNotifyNotInteractiveBP_Implementation();
	}

	protected override void __CPPCALL_OnPreDestroyBP_Implementation()
	{
		base.OnPreDestroyBP_Implementation();
	}
}
