using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Module.Battle;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifySwitchSequenceCamera.TsAnimNotifySwitchSequenceCamera_C")]
public class TsAnimNotifySwitchSequenceCamera : TsAnimNotifyBase, IUnrealUObject, IUnrealObject
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static TTimerAction _003C_003E9__54_1;

		internal void _003CK2_Notify_Implementation_003Eb__54_1(float _)
		{
			UKuroRenderingRuntimeBPPluginBPLibrary.ReleaseGetSceneColorShotBefore();
		}
	}

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifySwitchSequenceCamera.TsAnimNotifySwitchSequenceCamera_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_生效客户端;

	private static int __PropertyOffset_特写镜头配置;

	private SSequenceCamera_Settings? _特写镜头配置;

	private static int __PropertyOffset_bResetLockOnCamera;

	private static int __PropertyOffset_AdditiveRotation;

	private static int __PropertyOffset_CameraAttachSocket;

	private static int __PropertyOffset_CameraDetectSocket;

	private static int __PropertyOffset_强制播放Sequence;

	private static int __PropertyOffset_ExtraDetectSphereRadius;

	private static int __PropertyOffset_ExtraSphereLocation;

	private static int __PropertyOffset_IsShowExtraSphere;

	private static int __PropertyOffset_IsIgnoreCharacterCollision;

	private static int __PropertyOffset_DisableMovementInput;

	private static int __PropertyOffset_DisableLookAtInput;

	private static int __PropertyOffset_DisableMotionBlur;

	private static int __PropertyOffset_启用特定功能下的镜头配置;

	private static int __PropertyOffset_特定功能下的镜头配置;

	private TArray<SSequenceCamera_SpecificConfig>? _特定功能下的镜头配置;

	private static int __PropertyOffset_ShotBeforePlaying;

	private static int __PropertyOffset_ShotDuration;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe ESequenceCameraAnsEffectiveClientType 生效客户端
	{
		get
		{
			return *(ESequenceCameraAnsEffectiveClientType*)(((UnrealObject)this).NativePtr + __PropertyOffset_生效客户端);
		}
		set
		{
			*(ESequenceCameraAnsEffectiveClientType*)(((UnrealObject)this).NativePtr + __PropertyOffset_生效客户端) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public SSequenceCamera_Settings 特写镜头配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _特写镜头配置 ?? (_特写镜头配置 = new SSequenceCamera_Settings(((UnrealObject)this).NativePtr + __PropertyOffset_特写镜头配置, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SSequenceCamera_Settings.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_特写镜头配置, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool bResetLockOnCamera
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bResetLockOnCamera);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bResetLockOnCamera) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FRotator AdditiveRotation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AdditiveRotation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AdditiveRotation), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string CameraAttachSocket
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraAttachSocket));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraAttachSocket), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string CameraDetectSocket
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraDetectSocket));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraDetectSocket), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 强制播放Sequence
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_强制播放Sequence);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_强制播放Sequence) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float ExtraDetectSphereRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExtraDetectSphereRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExtraDetectSphereRadius) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FVector ExtraSphereLocation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExtraSphereLocation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExtraSphereLocation), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool IsShowExtraSphere
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsShowExtraSphere);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsShowExtraSphere) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool IsIgnoreCharacterCollision
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsIgnoreCharacterCollision);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsIgnoreCharacterCollision) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool DisableMovementInput
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisableMovementInput);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisableMovementInput) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool DisableLookAtInput
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisableLookAtInput);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisableLookAtInput) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool DisableMotionBlur
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisableMotionBlur);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisableMotionBlur) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 启用特定功能下的镜头配置
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用特定功能下的镜头配置);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用特定功能下的镜头配置) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<SSequenceCamera_SpecificConfig> 特定功能下的镜头配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _特定功能下的镜头配置 ?? (_特定功能下的镜头配置 = new TArray<SSequenceCamera_SpecificConfig>(((UnrealObject)this).NativePtr + __PropertyOffset_特定功能下的镜头配置, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool ShotBeforePlaying
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShotBeforePlaying);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShotBeforePlaying) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float ShotDuration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShotDuration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShotDuration) = value;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_Notify(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifySwitchSequenceCamera) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_Notify"), StaticClass(), ref num, ref num2))
		{
			return K2_Notify_Implementation(meshComp, animation);
		}
		__K2_Notify_FunctionParams* ptr = (__K2_Notify_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_Notify_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_Notify_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_Notify_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_Notify_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Expected Obj, but got Unknown
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Expected Obj, but got Unknown
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		TsBaseCharacter tsBaseCharacter = owner as TsBaseCharacter;
		if (tsBaseCharacter == null)
		{
			return false;
		}
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(tsBaseCharacter.EntityId);
		if (entityById == null || !entityById.Valid)
		{
			return false;
		}
		if (!CharacterUtils.CanCharacterMonsterOrSummonedDisplayEffect(entityById))
		{
			return false;
		}
		SSequenceCamera_SpecificConfig specificConfig = null;
		ESequenceCameraAnsEffectiveClientType eSequenceCameraAnsEffectiveClientType = 生效客户端;
		if (启用特定功能下的镜头配置)
		{
			specificConfig = GetSpecificConfig();
			if ((UnrealScriptStructProxy)(object)specificConfig != (UnrealScriptStructProxy)null)
			{
				eSequenceCameraAnsEffectiveClientType = TEnumAsByte<ESequenceCameraAnsEffectiveClientType>.op_Implicit(specificConfig.OverrideCondition);
			}
		}
		if (!CameraUtility.CheckCameraSequenceCondition(tsBaseCharacter, eSequenceCameraAnsEffectiveClientType))
		{
			return false;
		}
		if (!BattleLinkController.Instance.TryPrepareAnSequenceCameraHandoff())
		{
			if (BattleLinkModel.Instance.CheckInAnLink())
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("entityId", tsBaseCharacter.EntityId);
				ref(string, object) reference = ref buffer[1];
				WorldEntity? entity = entityById.Entity;
				reference = ("skillId", (entity == null) ? ((int?)null) : ((Entity)entity).GetComponent<BaseSkillComponent>()?.CurrentSkill?.SkillId);
				buffer[2] = ("condition", eSequenceCameraAnsEffectiveClientType);
				buffer[3] = ("shotBeforePlaying", ShotBeforePlaying);
				instance.Warn((ELogModule)35, (ELogAuthor)18, "[特写镜头][BattleLinkHandoff]AN Link相机交接准备失败，跳过本次特写播放", (ReadOnlySpan<(string, object)>)buffer);
			}
			return false;
		}
		WorldEntity? entity2 = entityById.Entity;
		Skill skill = ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseSkillComponent>() : null)?.CurrentSkill;
		int? skillEntityId = ((skill != null) ? new int?(tsBaseCharacter.EntityId) : ((int?)null));
		long? skillId = skill?.SkillId;
		if (ShotBeforePlaying)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.GetSceneColorShotBeforeTonemapNow 1", (APlayerController)null);
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				TryPlayCameraSequence(tsBaseCharacter, specificConfig, skillEntityId, skillId);
			}), (Stat)null, (string)null);
			TimerSystemInstance instance2 = TimerSystem.Instance;
			TTimerAction val = _003C_003Ec._003C_003E9__54_1;
			if (val == null)
			{
				TTimerAction val2 = (float _) =>
				{
					UKuroRenderingRuntimeBPPluginBPLibrary.ReleaseGetSceneColorShotBefore();
				};
				_003C_003Ec._003C_003E9__54_1 = val2;
				val = val2;
			}
			instance2.Delay(val, ShotDuration, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			TryPlayCameraSequence(tsBaseCharacter, specificConfig, skillEntityId, skillId);
		}
		return true;
	}

	private bool TryPlayCameraSequence(TsBaseCharacter tsBaseCharacter, SSequenceCamera_SpecificConfig? specificConfig, int? skillEntityId, long? skillId)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		BattleLinkController instance = BattleLinkController.Instance;
		if (!instance.TryPrepareAnSequenceCameraHandoff(prepareForPlayback: true))
		{
			return false;
		}
		bool flag = false;
		try
		{
			flag = CameraController.Instance.MainModel.SequenceCamera.PlayerComponent.PlayCameraSequence(特写镜头配置, bResetLockOnCamera, AdditiveRotation, tsBaseCharacter, StringUtils.IsEmpty(CameraAttachSocket) ? FNameUtil.EMPTY : FNameUtil.GetDynamicFName(CameraAttachSocket).Value, StringUtils.IsEmpty(CameraDetectSocket) ? FNameUtil.EMPTY : FNameUtil.GetDynamicFName(CameraDetectSocket).Value, ExtraSphereLocation, ExtraDetectSphereRadius, IsShowExtraSphere, IsIgnoreCharacterCollision, DisableMovementInput, DisableLookAtInput, DisableMotionBlur, 强制播放Sequence, specificConfig, skillEntityId, skillId);
			return flag;
		}
		finally
		{
			instance.FinishAnSequenceCameraHandoff(flag);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override string GetNotifyName()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifySwitchSequenceCamera) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
		{
			return ((UAnimNotify)this).GetNotifyName_Implementation();
		}
		__GetNotifyName_FunctionParams* ptr = (__GetNotifyName_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		string result = FString.ToString((void*)(&((__GetNotifyName_FunctionParams)ptr).__Result));
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return result;
	}

	protected override string GetNotifyName_Implementation()
	{
		return "特写镜头";
	}

	private SSequenceCamera_SpecificConfig? GetSpecificConfig()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (特定功能下的镜头配置 == null)
		{
			return null;
		}
		int num = 特定功能下的镜头配置.Num();
		for (int i = 0; i < num; i++)
		{
			SSequenceCamera_SpecificConfig sSequenceCamera_SpecificConfig = 特定功能下的镜头配置.Get(i);
			if (!((UnrealScriptStructProxy)(object)sSequenceCamera_SpecificConfig == (UnrealScriptStructProxy)null) && !(sSequenceCamera_SpecificConfig.SpecificType == TEnumAsByte<ESequenceCameraSpecificType>.op_Implicit(ESequenceCameraSpecificType.无)) && sSequenceCamera_SpecificConfig.SpecificType == TEnumAsByte<ESequenceCameraSpecificType>.op_Implicit(ESequenceCameraSpecificType.梦境链接))
			{
				BattleLinkModel instance = BattleLinkModel.Instance;
				if (instance != null && instance.CheckInDreamLink())
				{
					return sSequenceCamera_SpecificConfig;
				}
			}
		}
		return null;
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifySwitchSequenceCamera.TsAnimNotifySwitchSequenceCamera_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifySwitchSequenceCamera()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifySwitchSequenceCamera(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifySwitchSequenceCamera(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_Notify_Implementation(__K2_Notify_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_Notify_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_Notify_FunctionParams)__Params).Animation);
		((__K2_Notify_FunctionParams)__Params).__Result = K2_Notify_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotify)this).GetNotifyName_Implementation());
	}
}
