using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.HotPatch;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/HotPatch/SHotPatchGamepad.SHotPatchGamepad")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SHotPatchGamepad : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/HotPatch/SHotPatchGamepad.SHotPatchGamepad";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ActionName;

	internal static int __PropertyOffset_TextureActor;

	public unsafe string ActionName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ActionName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ActionName), value);
		}
	}

	public unsafe AUITextureActor? TextureActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AUITextureActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_TextureActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_TextureActor), (IUnrealUObject)(object)value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/HotPatch/SHotPatchGamepad.SHotPatchGamepad", ref _ScriptStructPtr));
	}

	public SHotPatchGamepad()
	{
	}

	public SHotPatchGamepad(string ActionName, AUITextureActor TextureActor)
	{
		this.ActionName = ActionName;
		this.TextureActor = TextureActor;
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SHotPatchGamepad(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SHotPatchGamepad(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SHotPatchGamepad(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SHotPatchGamepad(Pointer, MemoryOwner);
	}
}
