using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Render.RuntimeBP.UI.UISceneView;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Gameplay.PianoGameplay;

[UnrealObjectPath("/Game/Aki/Data/Gameplay/PianoGameplay/BP_PianoGameplaySetting.BP_PianoGameplaySetting_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_PianoGameplaySetting_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Gameplay/PianoGameplay/BP_PianoGameplaySetting.BP_PianoGameplaySetting_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SplitScreenView;

	internal static int __PropertyOffset_SplitScreenUIMaterial;

	internal static int __PropertyOffset_CaptureOffsetLocation;

	internal static int __PropertyOffset_CaptureOffsetRotation;

	internal static int __PropertyOffset_FlowMaskCenterOffsetX;

	internal static int __PropertyOffset_FlowMaskCenterOffsetY;

	internal static int __PropertyOffset_Fov;

	internal static int __PropertyOffset_KeyDelay;

	internal static int __PropertyOffset_AutoPlayDelay;

	internal static int __PropertyOffset_JudgeTime;

	internal static int __PropertyOffset_FlowMaskAlphaPositionCurve;

	internal static int __PropertyOffset_EnableFlowMaskRealtimeTuning;

	internal static int __PropertyOffset_MusicFadeOutTime;

	internal static int __PropertyOffset_MusicStartRecoverTime;

	internal static int __PropertyOffset_MusicRecoverTime;

	internal static int __PropertyOffset_HelpID;

	public TSoftClassPtr<BP_UISceneView_C> SplitScreenView
	{
		get
		{
			return new TSoftClassPtr<BP_UISceneView_C>(((UnrealObject)this).NativePtr + __PropertyOffset_SplitScreenView, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_SplitScreenView, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UMaterial> SplitScreenUIMaterial
	{
		get
		{
			return new TSoftObjectPtr<UMaterial>(((UnrealObject)this).NativePtr + __PropertyOffset_SplitScreenUIMaterial, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_SplitScreenUIMaterial, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe FVectorDouble CaptureOffsetLocation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVectorDouble>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CaptureOffsetLocation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CaptureOffsetLocation), value);
		}
	}

	public unsafe FRotator CaptureOffsetRotation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CaptureOffsetRotation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CaptureOffsetRotation), value);
		}
	}

	public unsafe float FlowMaskCenterOffsetX
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlowMaskCenterOffsetX);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlowMaskCenterOffsetX) = value;
		}
	}

	public unsafe float FlowMaskCenterOffsetY
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlowMaskCenterOffsetY);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlowMaskCenterOffsetY) = value;
		}
	}

	public unsafe float Fov
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Fov);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Fov) = value;
		}
	}

	public unsafe float KeyDelay
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_KeyDelay);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_KeyDelay) = value;
		}
	}

	public unsafe float AutoPlayDelay
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutoPlayDelay);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutoPlayDelay) = value;
		}
	}

	public unsafe float JudgeTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_JudgeTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_JudgeTime) = value;
		}
	}

	public unsafe UCurveFloat? FlowMaskAlphaPositionCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FlowMaskAlphaPositionCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FlowMaskAlphaPositionCurve), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool EnableFlowMaskRealtimeTuning
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableFlowMaskRealtimeTuning);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableFlowMaskRealtimeTuning) = value;
		}
	}

	public unsafe float MusicFadeOutTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MusicFadeOutTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MusicFadeOutTime) = value;
		}
	}

	public unsafe float MusicStartRecoverTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MusicStartRecoverTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MusicStartRecoverTime) = value;
		}
	}

	public unsafe float MusicRecoverTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MusicRecoverTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MusicRecoverTime) = value;
		}
	}

	public unsafe int HelpID
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_HelpID);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_HelpID) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Gameplay/PianoGameplay/BP_PianoGameplaySetting.BP_PianoGameplaySetting_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_PianoGameplaySetting_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_PianoGameplaySetting_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_PianoGameplaySetting_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
