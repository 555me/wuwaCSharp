using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Data.Camera.PhotoCamera.Struct;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Camera.PhotoCamera;

[UnrealObjectPath("/Game/Aki/Data/Camera/PhotoCamera/BP_PhotoCameraConfig.BP_PhotoCameraConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_PhotoCameraConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Camera/PhotoCamera/BP_PhotoCameraConfig.BP_PhotoCameraConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Type;

	internal static int __PropertyOffset_CommonConfig;

	private SPhotoCameraCommonConfig? _CommonConfig;

	internal static int __PropertyOffset_MoveConfig;

	private SPhotoCameraMoveConfig? _MoveConfig;

	internal static int __PropertyOffset_SelfieIkConfig;

	internal static int __PropertyOffset_BodyTypeDeltaConfig;

	private TMap<TEnumAsByte<EPhotoCameraBodyType>, SPhotoCameraMorphDeltaConfig>? _BodyTypeDeltaConfig;

	internal static int __PropertyOffset_IsTemplate;

	internal static int __PropertyOffset_IsOpenDebugChangeConfigPreview;

	internal static int __PropertyOffset_CompositionConfig;

	private SPhotoCameraCompositionConfig? _CompositionConfig;

	internal static int __PropertyOffset_CharacterMoveSpeed;

	internal static int __PropertyOffset_NeedLeaveSitDownBeforeEnter;

	internal static int __PropertyOffset_Tags;

	private TArray<string>? _Tags;

	public unsafe TEnumAsByte<PhotoCameraType> Type
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<PhotoCameraType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Type));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Type), value);
		}
	}

	public SPhotoCameraCommonConfig CommonConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CommonConfig ?? (_CommonConfig = new SPhotoCameraCommonConfig(((UnrealObject)this).NativePtr + __PropertyOffset_CommonConfig, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SPhotoCameraCommonConfig.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_CommonConfig, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SPhotoCameraMoveConfig MoveConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _MoveConfig ?? (_MoveConfig = new SPhotoCameraMoveConfig(((UnrealObject)this).NativePtr + __PropertyOffset_MoveConfig, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SPhotoCameraMoveConfig.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_MoveConfig, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe SPhotoCameraSelfieIkConfig SelfieIkConfig
	{
		get
		{
			return Unsafe.Read<SPhotoCameraSelfieIkConfig>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SelfieIkConfig));
		}
		set
		{
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SelfieIkConfig), value);
		}
	}

	public TMap<TEnumAsByte<EPhotoCameraBodyType>, SPhotoCameraMorphDeltaConfig> BodyTypeDeltaConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BodyTypeDeltaConfig ?? (_BodyTypeDeltaConfig = new TMap<TEnumAsByte<EPhotoCameraBodyType>, SPhotoCameraMorphDeltaConfig>(((UnrealObject)this).NativePtr + __PropertyOffset_BodyTypeDeltaConfig, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EPhotoCameraBodyType>, SPhotoCameraMorphDeltaConfig>(BodyTypeDeltaConfig, value);
		}
	}

	public unsafe bool IsTemplate
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsTemplate);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsTemplate) = value;
		}
	}

	public unsafe bool IsOpenDebugChangeConfigPreview
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsOpenDebugChangeConfigPreview);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsOpenDebugChangeConfigPreview) = value;
		}
	}

	public SPhotoCameraCompositionConfig CompositionConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CompositionConfig ?? (_CompositionConfig = new SPhotoCameraCompositionConfig(((UnrealObject)this).NativePtr + __PropertyOffset_CompositionConfig, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SPhotoCameraCompositionConfig.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_CompositionConfig, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe float CharacterMoveSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharacterMoveSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharacterMoveSpeed) = value;
		}
	}

	public unsafe bool NeedLeaveSitDownBeforeEnter
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NeedLeaveSitDownBeforeEnter);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NeedLeaveSitDownBeforeEnter) = value;
		}
	}

	public TArray<string> Tags
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Tags ?? (_Tags = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_Tags, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<string>(Tags, value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Camera/PhotoCamera/BP_PhotoCameraConfig.BP_PhotoCameraConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_PhotoCameraConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_PhotoCameraConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_PhotoCameraConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
