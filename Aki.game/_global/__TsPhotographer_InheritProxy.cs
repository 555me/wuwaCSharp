using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Utils;

public class __TsPhotographer_InheritProxy : TsPhotographer
{
	public __TsPhotographer_InheritProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(TsPhotographer.StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected __TsPhotographer_InheritProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected override void __CPPCALL_Initialize_Implementation()
	{
		Initialize_Implementation();
	}

	protected override void __CPPCALL_ReceiveDestroyed_Implementation()
	{
		base.ReceiveDestroyed_Implementation();
	}

	protected unsafe override void __CPPCALL_ReceiveTick_Implementation(__ReceiveTick_FunctionParams* __Params)
	{
		base.ReceiveTick_Implementation(((__ReceiveTick_FunctionParams)__Params).DeltaSeconds);
	}

	protected override void __CPPCALL_RefreshPlayerLocation_Implementation()
	{
		RefreshPlayerLocation_Implementation();
	}

	protected unsafe override void __CPPCALL_SetPlayerSourceLocation_Implementation(__SetPlayerSourceLocation_FunctionParams* __Params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		SetPlayerSourceLocation_Implementation(__Params->location);
	}

	protected unsafe override void __CPPCALL_SetCameraInitializeTransform_Implementation(__SetCameraInitializeTransform_FunctionParams* __Params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		SetCameraInitializeTransform_Implementation(__Params->transform);
	}

	protected unsafe override void __CPPCALL_GetCameraInitializeTransform_Implementation(__GetCameraInitializeTransform_FunctionParams* __Params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, GetCameraInitializeTransform_Implementation());
	}

	protected unsafe override void __CPPCALL_SetCameraInitializeFov_Implementation(__SetCameraInitializeFov_FunctionParams* __Params)
	{
		SetCameraInitializeFov_Implementation(__Params->fov);
	}

	protected unsafe override void __CPPCALL_GetCameraInitializeFov_Implementation(__GetCameraInitializeFov_FunctionParams* __Params)
	{
		__Params->__Result = GetCameraInitializeFov_Implementation();
	}

	protected unsafe override void __CPPCALL_SetCameraArmTargetOffset_Implementation(__SetCameraArmTargetOffset_FunctionParams* __Params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		SetCameraArmTargetOffset_Implementation(__Params->cameraLocation, __Params->isInit);
	}

	protected unsafe override void __CPPCALL_MoveUp_Implementation(__MoveUp_FunctionParams* __Params)
	{
		MoveUp_Implementation(__Params->addValue);
	}

	protected unsafe override void __CPPCALL_MoveRight_Implementation(__MoveRight_FunctionParams* __Params)
	{
		MoveRight_Implementation(__Params->addValue);
	}

	protected unsafe override void __CPPCALL_MoveForward_Implementation(__MoveForward_FunctionParams* __Params)
	{
		MoveForward_Implementation(__Params->addValue);
	}

	protected unsafe override void __CPPCALL_SetFov_Implementation(__SetFov_FunctionParams* __Params)
	{
		SetFov_Implementation(__Params->fov);
	}

	protected unsafe override void __CPPCALL_GetFov_Implementation(__GetFov_FunctionParams* __Params)
	{
		__Params->__Result = GetFov_Implementation();
	}

	protected override void __CPPCALL_ResetCamera_Implementation()
	{
		ResetCamera_Implementation();
	}

	protected unsafe override void __CPPCALL_SetCameraLUT_Implementation(__SetCameraLUT_FunctionParams* __Params)
	{
		string cameraLUT_Implementation = FString.ToString((void*)(&__Params->texturePath));
		SetCameraLUT_Implementation(cameraLUT_Implementation);
	}
}
