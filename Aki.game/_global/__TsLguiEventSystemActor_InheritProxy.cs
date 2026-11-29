using UnrealEngine;
using UnrealEngine.Utils;

public class __TsLguiEventSystemActor_InheritProxy : TsLguiEventSystemActor
{
	public __TsLguiEventSystemActor_InheritProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(TsLguiEventSystemActor.StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected __TsLguiEventSystemActor_InheritProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe override void __CPPCALL_InputTrigger_Implementation(__InputTrigger_FunctionParams* __Params)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		EMouseButtonType mouseButtonType = (EMouseButtonType)__Params->mouseButtonType;
		InputTrigger_Implementation(__Params->triggerPress, mouseButtonType);
	}

	protected unsafe override void __CPPCALL_InputNavigation_Implementation(__InputNavigation_FunctionParams* __Params)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		ELGUINavigationDirection direction = (ELGUINavigationDirection)__Params->direction;
		InputNavigation_Implementation(direction, __Params->pressOrRelease, __Params->forceNavigation);
	}

	protected unsafe override void __CPPCALL_InputTriggerForNavigation_Implementation(__InputTriggerForNavigation_FunctionParams* __Params)
	{
		InputTriggerForNavigation_Implementation(__Params->triggerPress);
	}

	protected unsafe override void __CPPCALL_InputScroll_Implementation(__InputScroll_FunctionParams* __Params)
	{
		InputScroll_Implementation(__Params->axisValue);
	}

	protected unsafe override void __CPPCALL_InputTouchTrigger_Implementation(__InputTouchTrigger_FunctionParams* __Params)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		InputTouchTrigger_Implementation(__Params->touchPress, __Params->touchId, __Params->touchPointPosition);
	}

	protected unsafe override void __CPPCALL_InputTouchMove_Implementation(__InputTouchMove_FunctionParams* __Params)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		InputTouchMove_Implementation(__Params->touchId, __Params->touchPointPosition);
	}

	protected unsafe override void __CPPCALL_GetNowHitComponent_Implementation(__GetNowHitComponent_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		UUIItem? nowHitComponent_Implementation = GetNowHitComponent_Implementation();
		*num = ((nowHitComponent_Implementation != null) ? ((UnrealObject)nowHitComponent_Implementation).NativePtr : 0);
	}

	protected unsafe override void __CPPCALL_GetPointerEventData_Implementation(__GetPointerEventData_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		ULGUIPointerEventData? pointerEventData_Implementation = GetPointerEventData_Implementation(__Params->pointerId, __Params->createIfNotExist);
		*num = ((pointerEventData_Implementation != null) ? ((UnrealObject)pointerEventData_Implementation).NativePtr : 0);
	}

	protected unsafe override void __CPPCALL_IsPointerEventDataLineTrace_Implementation(__IsPointerEventDataLineTrace_FunctionParams* __Params)
	{
		ULGUIPointerEventData orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<ULGUIPointerEventData>(__Params->pointerEventData);
		__Params->__Result = IsPointerEventDataLineTrace_Implementation(orCreateUObjectByNativePointer);
	}

	protected unsafe override void __CPPCALL_SetClickThresholdWithInputKeyType_Implementation(__SetClickThresholdWithInputKeyType_FunctionParams* __Params)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		EInputKeyType clickThresholdWithInputKeyType_Implementation = (EInputKeyType)__Params->inputKeyType;
		SetClickThresholdWithInputKeyType_Implementation(clickThresholdWithInputKeyType_Implementation);
	}
}
