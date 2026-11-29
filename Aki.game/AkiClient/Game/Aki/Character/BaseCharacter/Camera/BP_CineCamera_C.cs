using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/BP_CineCamera.BP_CineCamera_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_CineCamera_C : ACineCameraActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __BeginAutoTransform_FunctionParams
	{
		[FieldOffset(0)]
		public float TimeLength;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/Camera/BP_CineCamera.BP_CineCamera_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ResolutionAdaptFactor;

	internal static int __PropertyOffset_IsAutoTransform;

	internal static int __PropertyOffset_OffsetTime;

	internal static int __PropertyOffset_MaxOffsetTime;

	internal static int __PropertyOffset_Filmback;

	private FCameraFilmbackSettings? _Filmback;

	internal static int __PropertyOffset_Constrain_Aspect_Ratio;

	internal static int __PropertyOffset_Current_Focal_Length;

	internal static int __PropertyOffset_Current_Aperture;

	internal static int __PropertyOffset_Focus_Settings;

	private FCameraFocusSettings? _Focus_Settings;

	internal static int __PropertyOffset_Lens_Settings;

	private FCameraLensSettings? _Lens_Settings;

	internal static int __PropertyOffset_FocalRegion;

	private static nint __ResetSeqCineCamSetting_NativeFunctionPtr;

	private static nint __ApplyUiCameraSettings_NativeFunctionPtr;

	private static nint __BeginAutoTransform_NativeFunctionPtr;

	private static nint __EndAutoTransform_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	public unsafe float ResolutionAdaptFactor
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ResolutionAdaptFactor);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ResolutionAdaptFactor) = value;
		}
	}

	public unsafe bool IsAutoTransform
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsAutoTransform);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsAutoTransform) = value;
		}
	}

	public unsafe float OffsetTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OffsetTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OffsetTime) = value;
		}
	}

	public unsafe float MaxOffsetTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxOffsetTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxOffsetTime) = value;
		}
	}

	public FCameraFilmbackSettings Filmback
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FCameraFilmbackSettings obj = _Filmback;
			if (obj == null)
			{
				FCameraFilmbackSettings val = new FCameraFilmbackSettings(((UnrealObject)this).NativePtr + __PropertyOffset_Filmback, (UnrealObject)(object)this);
				FCameraFilmbackSettings val2 = val;
				_Filmback = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FCameraFilmbackSettings.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_Filmback, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool Constrain_Aspect_Ratio
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Constrain_Aspect_Ratio);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Constrain_Aspect_Ratio) = value;
		}
	}

	public unsafe float Current_Focal_Length
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Current_Focal_Length);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Current_Focal_Length) = value;
		}
	}

	public unsafe float Current_Aperture
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Current_Aperture);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Current_Aperture) = value;
		}
	}

	public FCameraFocusSettings Focus_Settings
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FCameraFocusSettings obj = _Focus_Settings;
			if (obj == null)
			{
				FCameraFocusSettings val = new FCameraFocusSettings(((UnrealObject)this).NativePtr + __PropertyOffset_Focus_Settings, (UnrealObject)(object)this);
				FCameraFocusSettings val2 = val;
				_Focus_Settings = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FCameraFocusSettings.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_Focus_Settings, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public FCameraLensSettings Lens_Settings
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FCameraLensSettings obj = _Lens_Settings;
			if (obj == null)
			{
				FCameraLensSettings val = new FCameraLensSettings(((UnrealObject)this).NativePtr + __PropertyOffset_Lens_Settings, (UnrealObject)(object)this);
				FCameraLensSettings val2 = val;
				_Lens_Settings = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FCameraLensSettings.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_Lens_Settings, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe float FocalRegion
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FocalRegion);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FocalRegion) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/BaseCharacter/Camera/BP_CineCamera.BP_CineCamera_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_CineCamera_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_CineCamera_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void ResetSeqCineCamSetting()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ResetSeqCineCamSetting_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void ApplyUiCameraSettings()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ApplyUiCameraSettings_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void BeginAutoTransform(float TimeLength)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__BeginAutoTransform_FunctionParams* ptr = (__BeginAutoTransform_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__BeginAutoTransform_NativeFunctionPtr), (void*)ptr, 1);
		ptr->TimeLength = TimeLength;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BeginAutoTransform_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void BeginAutoTransform_Implementation(float TimeLength)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__BeginAutoTransform_FunctionParams* ptr = (__BeginAutoTransform_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__BeginAutoTransform_NativeFunctionPtr), (void*)ptr, 1);
		ptr->TimeLength = TimeLength;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __BeginAutoTransform_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void EndAutoTransform()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EndAutoTransform_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void EndAutoTransform_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __EndAutoTransform_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveTick(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveTick_Implementation(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveTick_NativeFunctionPtr, (void*)ptr);
	}

	protected BP_CineCamera_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
