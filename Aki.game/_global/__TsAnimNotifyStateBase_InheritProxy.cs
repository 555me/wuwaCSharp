using UnrealEngine;
using UnrealEngine.Utils;

public class __TsAnimNotifyStateBase_InheritProxy : TsAnimNotifyStateBase
{
	public __TsAnimNotifyStateBase_InheritProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(TsAnimNotifyStateBase.StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected __TsAnimNotifyStateBase_InheritProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe override void __CPPCALL_K2_NotifyBeginConditionCheck_Implementation(__K2_NotifyBeginConditionCheck_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyBeginConditionCheck_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyBeginConditionCheck_FunctionParams)__Params).Animation);
		((__K2_NotifyBeginConditionCheck_FunctionParams)__Params).__Result = base.K2_NotifyBeginConditionCheck(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyBeginConditionCheck_FunctionParams)__Params).TotalDuration);
	}

	protected unsafe override void __CPPCALL_K2_NotifyTickConditionCheck_Implementation(__K2_NotifyTickConditionCheck_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyTickConditionCheck_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyTickConditionCheck_FunctionParams)__Params).Animation);
		((__K2_NotifyTickConditionCheck_FunctionParams)__Params).__Result = base.K2_NotifyTickConditionCheck(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyTickConditionCheck_FunctionParams)__Params).FrameDeltaTime);
	}

	protected unsafe override void __CPPCALL_K2_NotifyEndConditionCheck_Implementation(__K2_NotifyEndConditionCheck_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyEndConditionCheck_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyEndConditionCheck_FunctionParams)__Params).Animation);
		((__K2_NotifyEndConditionCheck_FunctionParams)__Params).__Result = base.K2_NotifyEndConditionCheck(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}
}
