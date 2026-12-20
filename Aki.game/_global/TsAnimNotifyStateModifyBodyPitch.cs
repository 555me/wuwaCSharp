using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Game;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateModifyBodyPitch.TsAnimNotifyStateModifyBodyPitch_C")]
public class TsAnimNotifyStateModifyBodyPitch : TsAnimNotifyStateBase, IUnrealUObject, IUnrealObject
{
	private class ModifyBodyPitchParams
	{
		public bool FollowCamera;

		public float PitchValue;

		public float FadeInTime;

		public SBaseCurve? FadeInCurve;

		public float FadeOutTime;

		public SBaseCurve? FadeOutCurve;
	}

	private Dictionary<AActor, ModifyBodyPitchParams> CacheParamsMap = new Dictionary<AActor, ModifyBodyPitchParams>();

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateModifyBodyPitch.TsAnimNotifyStateModifyBodyPitch_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_FollowCamera;

	private static int __PropertyOffset_PitchValue;

	private static int __PropertyOffset_淡入时间;

	private static int __PropertyOffset_淡入曲线;

	private SBaseCurve? _淡入曲线;

	private static int __PropertyOffset_淡出时间;

	private static int __PropertyOffset_淡出曲线;

	private SBaseCurve? _淡出曲线;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool FollowCamera
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowCamera);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowCamera) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float PitchValue
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PitchValue);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PitchValue) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 淡入时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_淡入时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_淡入时间) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public SBaseCurve 淡入曲线
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _淡入曲线 ?? (_淡入曲线 = new SBaseCurve(((UnrealObject)this).NativePtr + __PropertyOffset_淡入曲线, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SBaseCurve.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_淡入曲线, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 淡出时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_淡出时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_淡出时间) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public SBaseCurve 淡出曲线
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _淡出曲线 ?? (_淡出曲线 = new SBaseCurve(((UnrealObject)this).NativePtr + __PropertyOffset_淡出曲线, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SBaseCurve.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_淡出曲线, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyBegin(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float totalDuration)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateModifyBodyPitch) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyBegin"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyBegin_Implementation(meshComp, animation, totalDuration);
		}
		__K2_NotifyBegin_FunctionParams* ptr = (__K2_NotifyBegin_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyBegin_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyBegin_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		((__K2_NotifyBegin_FunctionParams)ptr).TotalDuration = totalDuration;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyBegin_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyBegin_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float totalDuration)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		AActor cacheKey = GetCacheKey(meshComp);
		if (cacheKey == null)
		{
			return true;
		}
		ModifyBodyPitchParams modifyBodyPitchParams = new ModifyBodyPitchParams
		{
			FollowCamera = FollowCamera,
			PitchValue = PitchValue,
			FadeInTime = 淡入时间,
			FadeInCurve = 淡入曲线,
			FadeOutTime = 淡出时间,
			FadeOutCurve = 淡出曲线
		};
		CacheParamsMap[cacheKey] = modifyBodyPitchParams;
		float num = modifyBodyPitchParams.PitchValue;
		if (modifyBodyPitchParams.FollowCamera)
		{
			FRotator cameraRotation = Global.CharacterCameraManager.GetCameraRotation();
			num += cameraRotation.Pitch;
		}
		SetBodyPitch(meshComp, num, modifyBodyPitchParams.FadeInTime, modifyBodyPitchParams.FadeInCurve);
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyTick(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float frameDeltaTime)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateModifyBodyPitch) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyTick"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyTick_Implementation(meshComp, animation, frameDeltaTime);
		}
		__K2_NotifyTick_FunctionParams* ptr = (__K2_NotifyTick_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyTick_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyTick_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		((__K2_NotifyTick_FunctionParams)ptr).FrameDeltaTime = frameDeltaTime;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyTick_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyTick_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float frameDeltaTime)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		AActor cacheKey = GetCacheKey(meshComp);
		if (cacheKey == null || !CacheParamsMap.TryGetValue(cacheKey, out ModifyBodyPitchParams value))
		{
			return true;
		}
		if (value.FollowCamera)
		{
			FRotator cameraRotation = Global.CharacterCameraManager.GetCameraRotation();
			SetBodyPitch(meshComp, cameraRotation.Pitch + value.PitchValue, value.FadeInTime, value.FadeInCurve);
		}
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyEnd(USkeletalMeshComponent meshComp, UAnimSequenceBase animation)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateModifyBodyPitch) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyEnd"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyEnd_Implementation(meshComp, animation);
		}
		__K2_NotifyEnd_FunctionParams* ptr = (__K2_NotifyEnd_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyEnd_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyEnd_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyEnd_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyEnd_Implementation(USkeletalMeshComponent meshComp, UAnimSequenceBase animation)
	{
		AActor cacheKey = GetCacheKey(meshComp);
		if (cacheKey == null || !CacheParamsMap.TryGetValue(cacheKey, out ModifyBodyPitchParams value))
		{
			return true;
		}
		SetBodyPitch(meshComp, 0f, value.FadeOutTime, value.FadeOutCurve);
		CacheParamsMap.Remove(cacheKey);
		return true;
	}

	private AActor? GetCacheKey(USkeletalMeshComponent? meshComp)
	{
		AActor val = ((meshComp != null) ? ((UActorComponent)meshComp).GetOwner() : null);
		if (!(val is TsBaseCharacter))
		{
			return null;
		}
		return val;
	}

	private void SetBodyPitch(USkeletalMeshComponent? meshComp, float targetPitch, float time, SBaseCurve? curve)
	{
		AActor val = ((meshComp != null) ? ((UActorComponent)meshComp).GetOwner() : null);
		if (val is TsBaseCharacter)
		{
			CharacterActorComponent? characterActorComponent = (val as TsBaseCharacter)?.CharacterActorComponent;
			Entity obj = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
			if (((obj != null) ? obj.GetComponent<CharacterAnimationComponent>() : null)?.GetAnimInstance() is IBPI_Animation_C iBPI_Animation_C)
			{
				iBPI_Animation_C.InterfaceSetBodyPitch(targetPitch, time, curve);
			}
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateModifyBodyPitch.TsAnimNotifyStateModifyBodyPitch_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyStateModifyBodyPitch()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyStateModifyBodyPitch(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyStateModifyBodyPitch(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyBegin_Implementation(__K2_NotifyBegin_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyBegin_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyBegin_FunctionParams)__Params).Animation);
		((__K2_NotifyBegin_FunctionParams)__Params).__Result = K2_NotifyBegin_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyBegin_FunctionParams)__Params).TotalDuration);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyTick_Implementation(__K2_NotifyTick_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyTick_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyTick_FunctionParams)__Params).Animation);
		((__K2_NotifyTick_FunctionParams)__Params).__Result = K2_NotifyTick_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyTick_FunctionParams)__Params).FrameDeltaTime);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyEnd_Implementation(__K2_NotifyEnd_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyEnd_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyEnd_FunctionParams)__Params).Animation);
		((__K2_NotifyEnd_FunctionParams)__Params).__Result = K2_NotifyEnd_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}
}
