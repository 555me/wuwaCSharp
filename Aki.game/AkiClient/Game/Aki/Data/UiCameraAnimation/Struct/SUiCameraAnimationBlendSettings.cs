using System;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Enum;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.UiCameraAnimation.Struct;

[UnrealObjectPath("/Game/Aki/Data/UiCameraAnimation/Struct/SUiCameraAnimationBlendSettings.SUiCameraAnimationBlendSettings")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SUiCameraAnimationBlendSettings : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/UiCameraAnimation/Struct/SUiCameraAnimationBlendSettings.SUiCameraAnimationBlendSettings";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Time;

	internal static int __PropertyOffset_LevelSequence;

	internal static int __PropertyOffset_PlayRate;

	internal static int __PropertyOffset_bReverse;

	internal static int __PropertyOffset_CommonCurve;

	internal static int __PropertyOffset_CurveMap;

	private TMap<TEnumAsByte<EUiCameraAnimationAttributeType>, TSoftObjectPtr<UCurveFloat>>? _CurveMap;

	public unsafe float Time
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Time);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Time) = value;
		}
	}

	public TSoftObjectPtr<ULevelSequence> LevelSequence
	{
		get
		{
			return new TSoftObjectPtr<ULevelSequence>(((UnrealObject)this).NativePtr + __PropertyOffset_LevelSequence, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_LevelSequence, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe float PlayRate
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayRate);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayRate) = value;
		}
	}

	public unsafe bool bReverse
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bReverse);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bReverse) = value;
		}
	}

	public TSoftObjectPtr<UCurveFloat> CommonCurve
	{
		get
		{
			return new TSoftObjectPtr<UCurveFloat>(((UnrealObject)this).NativePtr + __PropertyOffset_CommonCurve, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_CommonCurve, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TMap<TEnumAsByte<EUiCameraAnimationAttributeType>, TSoftObjectPtr<UCurveFloat>> CurveMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CurveMap ?? (_CurveMap = new TMap<TEnumAsByte<EUiCameraAnimationAttributeType>, TSoftObjectPtr<UCurveFloat>>(((UnrealObject)this).NativePtr + __PropertyOffset_CurveMap, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EUiCameraAnimationAttributeType>, TSoftObjectPtr<UCurveFloat>>(CurveMap, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/UiCameraAnimation/Struct/SUiCameraAnimationBlendSettings.SUiCameraAnimationBlendSettings", ref _ScriptStructPtr));
	}

	public SUiCameraAnimationBlendSettings()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SUiCameraAnimationBlendSettings(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SUiCameraAnimationBlendSettings(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SUiCameraAnimationBlendSettings(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SUiCameraAnimationBlendSettings(Pointer, MemoryOwner);
	}
}
