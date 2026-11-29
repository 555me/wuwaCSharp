using System;
using AkiClient.Game.Aki.Render.RuntimeBP.ScreenEffect.Data;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.QuickTimeAction;

[UnrealObjectPath("/Game/Aki/Data/QuickTimeAction/SQtaPrompt_Content.SQtaPrompt_Content")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SQtaPrompt_Content : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/QuickTimeAction/SQtaPrompt_Content.SQtaPrompt_Content";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Cue;

	private TArray<long>? _Cue;

	internal static int __PropertyOffset_ScreenEffectType1;

	internal static int __PropertyOffset_ScreenEffectType2;

	internal static int __PropertyOffset_CameraShake;

	internal static int __PropertyOffset_GamepadShake;

	internal static int __PropertyOffset_Audio;

	public TArray<long> Cue
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Cue ?? (_Cue = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_Cue, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(Cue, value);
		}
	}

	public TSoftObjectPtr<EffectScreenPlayData_C> ScreenEffectType1
	{
		get
		{
			return new TSoftObjectPtr<EffectScreenPlayData_C>(((UnrealObject)this).NativePtr + __PropertyOffset_ScreenEffectType1, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_ScreenEffectType1, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<EffectModelPostProcess> ScreenEffectType2
	{
		get
		{
			return new TSoftObjectPtr<EffectModelPostProcess>(((UnrealObject)this).NativePtr + __PropertyOffset_ScreenEffectType2, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_ScreenEffectType2, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftClassPtr<UMatineeCameraShake> CameraShake
	{
		get
		{
			return new TSoftClassPtr<UMatineeCameraShake>(((UnrealObject)this).NativePtr + __PropertyOffset_CameraShake, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_CameraShake, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UKuroForceFeedbackEffect> GamepadShake
	{
		get
		{
			return new TSoftObjectPtr<UKuroForceFeedbackEffect>(((UnrealObject)this).NativePtr + __PropertyOffset_GamepadShake, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_GamepadShake, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UAkAudioEvent> Audio
	{
		get
		{
			return new TSoftObjectPtr<UAkAudioEvent>(((UnrealObject)this).NativePtr + __PropertyOffset_Audio, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_Audio, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/QuickTimeAction/SQtaPrompt_Content.SQtaPrompt_Content", ref _ScriptStructPtr));
	}

	public SQtaPrompt_Content()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SQtaPrompt_Content(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SQtaPrompt_Content(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SQtaPrompt_Content(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SQtaPrompt_Content(Pointer, MemoryOwner);
	}
}
