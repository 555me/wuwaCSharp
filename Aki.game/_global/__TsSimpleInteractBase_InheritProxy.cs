using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Utils;

public class __TsSimpleInteractBase_InheritProxy : TsSimpleInteractBase
{
	public __TsSimpleInteractBase_InheritProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(TsSimpleInteractBase.StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected __TsSimpleInteractBase_InheritProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected override void __CPPCALL_ReceiveBeginPlay_Implementation()
	{
		base.ReceiveBeginPlay_Implementation();
	}

	protected unsafe override void __CPPCALL_ReceiveEndPlay_Implementation(__ReceiveEndPlay_FunctionParams* __Params)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		EEndPlayReason endPlayReason = TEnumAsByte<EEndPlayReason>.op_Implicit(((__ReceiveEndPlay_FunctionParams)__Params).EndPlayReason);
		base.ReceiveEndPlay_Implementation(endPlayReason);
	}

	protected override void __CPPCALL_EditorInit_Implementation()
	{
		base.EditorInit_Implementation();
	}

	protected unsafe override void __CPPCALL_EditorTick_Implementation(__EditorTick_FunctionParams* __Params)
	{
		base.EditorTick_Implementation(((__EditorTick_FunctionParams)__Params).DeltaSeconds);
	}

	protected unsafe override void __CPPCALL_GetBestTransform_Implementation(__GetBestTransform_FunctionParams* __Params)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->actor);
		Unsafe.Write(&__Params->__Result, GetBestTransform_Implementation(orCreateUObjectByNativePointer, __Params->moveOffset, __Params->halfHeight, __Params->radius));
	}

	protected override void __CPPCALL_Draw_Implementation()
	{
		Draw_Implementation();
	}
}
