using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.QuickTimeAction;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Data/QuickTimeAction/SQtaPrompt.SQtaPrompt")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SQtaPrompt : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/QuickTimeAction/SQtaPrompt.SQtaPrompt";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_PromptType;

	internal static int __PropertyOffset_PromptContent;

	private SQtaPrompt_Content? _PromptContent;

	public unsafe TEnumAsByte<EQtaPromptType> PromptType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EQtaPromptType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PromptType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PromptType), value);
		}
	}

	public SQtaPrompt_Content PromptContent
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _PromptContent ?? (_PromptContent = new SQtaPrompt_Content(((UnrealObject)this).NativePtr + __PropertyOffset_PromptContent, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SQtaPrompt_Content.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_PromptContent, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/QuickTimeAction/SQtaPrompt.SQtaPrompt", ref _ScriptStructPtr));
	}

	public SQtaPrompt()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SQtaPrompt(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SQtaPrompt(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SQtaPrompt(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SQtaPrompt(Pointer, MemoryOwner);
	}
}
