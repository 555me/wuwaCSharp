using UnrealEngine;
using UnrealEngine.Utils;

public class __AnimNotifyEffect_InheritProxy : AnimNotifyEffect
{
	public __AnimNotifyEffect_InheritProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(AnimNotifyEffect.StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected __AnimNotifyEffect_InheritProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe override void __CPPCALL_K2_ValidateAssets_Implementation(__K2_ValidateAssets_FunctionParams* __Params)
	{
		((__K2_ValidateAssets_FunctionParams)__Params).__Result = base.K2_ValidateAssets_Implementation();
	}

	protected unsafe override void __CPPCALL_K2_Notify_Implementation(__K2_Notify_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_Notify_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_Notify_FunctionParams)__Params).Animation);
		((__K2_Notify_FunctionParams)__Params).__Result = base.K2_Notify_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe override void __CPPCALL_K2_PostChangeProperty_Implementation(__K2_PostChangeProperty_FunctionParams* __Params)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		((__K2_PostChangeProperty_FunctionParams)__Params).__Result = base.K2_PostChangeProperty_Implementation(((__K2_PostChangeProperty_FunctionParams)__Params).PropertyName);
	}

	protected unsafe override void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), base.GetNotifyName_Implementation());
	}
}
