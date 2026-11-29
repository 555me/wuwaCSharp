using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera.MovieCamera;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/MovieCamera/SMovieCameraConfigItem_SequenceSetting.SMovieCameraConfigItem_SequenceSetting")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SMovieCameraConfigItem_SequenceSetting : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/Camera/MovieCamera/SMovieCameraConfigItem_SequenceSetting.SMovieCameraConfigItem_SequenceSetting";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_SequenceAsset;

	internal static int __PropertyOffset_BlendInTime;

	internal static int __PropertyOffset_BlendOutTime;

	internal static int __PropertyOffset_BindTargetSetting;

	private SMovieCameraConfigItem_SequenceSetting_BindTarget? _BindTargetSetting;

	internal static int __PropertyOffset_FollowTargetSetting;

	private SMovieCameraConfigItem_SequenceSetting_FollowTarget? _FollowTargetSetting;

	public TSoftObjectPtr<ULevelSequence> SequenceAsset
	{
		get
		{
			return new TSoftObjectPtr<ULevelSequence>(((UnrealObject)this).NativePtr + __PropertyOffset_SequenceAsset, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_SequenceAsset, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe float BlendInTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendInTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendInTime) = value;
		}
	}

	public unsafe float BlendOutTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendOutTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendOutTime) = value;
		}
	}

	public SMovieCameraConfigItem_SequenceSetting_BindTarget BindTargetSetting
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BindTargetSetting ?? (_BindTargetSetting = new SMovieCameraConfigItem_SequenceSetting_BindTarget(((UnrealObject)this).NativePtr + __PropertyOffset_BindTargetSetting, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMovieCameraConfigItem_SequenceSetting_BindTarget.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_BindTargetSetting, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SMovieCameraConfigItem_SequenceSetting_FollowTarget FollowTargetSetting
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _FollowTargetSetting ?? (_FollowTargetSetting = new SMovieCameraConfigItem_SequenceSetting_FollowTarget(((UnrealObject)this).NativePtr + __PropertyOffset_FollowTargetSetting, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMovieCameraConfigItem_SequenceSetting_FollowTarget.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_FollowTargetSetting, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/Camera/MovieCamera/SMovieCameraConfigItem_SequenceSetting.SMovieCameraConfigItem_SequenceSetting", ref _ScriptStructPtr));
	}

	public SMovieCameraConfigItem_SequenceSetting()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SMovieCameraConfigItem_SequenceSetting(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SMovieCameraConfigItem_SequenceSetting(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SMovieCameraConfigItem_SequenceSetting(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SMovieCameraConfigItem_SequenceSetting(Pointer, MemoryOwner);
	}
}
