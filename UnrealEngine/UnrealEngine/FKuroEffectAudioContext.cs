using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroEffectAudioContext")]
[UnrealStructLayout(56, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 56)]
public class FKuroEffectAudioContext : FKuroEffectContext, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.KuroEffectAudioContext";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_FromPrimaryRole;

	public unsafe bool FromPrimaryRole
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_FromPrimaryRole);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_FromPrimaryRole) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroGameplay.KuroEffectAudioContext", ref _ScriptStructPtr);
	}

	public FKuroEffectAudioContext()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroEffectAudioContext(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroEffectAudioContext(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroEffectAudioContext(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroEffectAudioContext(Pointer, MemoryOwner);
	}
}
