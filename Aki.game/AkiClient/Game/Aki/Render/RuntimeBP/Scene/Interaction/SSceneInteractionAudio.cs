using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Scene.Interaction;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Scene/Interaction/SSceneInteractionAudio.SSceneInteractionAudio")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SSceneInteractionAudio : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Scene/Interaction/SSceneInteractionAudio.SSceneInteractionAudio";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_AkEvent;

	internal static int __PropertyOffset_IsFollow;

	internal static int __PropertyOffset_AutoMerge;

	public unsafe UAkAudioEvent? AkEvent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAkAudioEvent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AkEvent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AkEvent), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool IsFollow
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsFollow);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsFollow) = value;
		}
	}

	public unsafe bool AutoMerge
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutoMerge);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutoMerge) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Render/RuntimeBP/Scene/Interaction/SSceneInteractionAudio.SSceneInteractionAudio", ref _ScriptStructPtr));
	}

	public SSceneInteractionAudio()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SSceneInteractionAudio(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SSceneInteractionAudio(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SSceneInteractionAudio(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SSceneInteractionAudio(Pointer, MemoryOwner);
	}
}
