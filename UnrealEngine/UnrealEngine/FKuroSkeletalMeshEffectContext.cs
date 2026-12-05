using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroSkeletalMeshEffectContext")]
[UnrealStructLayout(64, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 64)]
public class FKuroSkeletalMeshEffectContext : FKuroEffectContext, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.KuroSkeletalMeshEffectContext";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_SkeletalMeshComponent;

	internal static int __PropertyOffset_IsSyncTimeDilation;

	internal static int __PropertyOffset_IsSyncEventTimeToEffectTime;

	public unsafe USkeletalMeshComponent? SkeletalMeshComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(NativePtr + __PropertyOffset_SkeletalMeshComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SkeletalMeshComponent), value);
		}
	}

	public unsafe bool IsSyncTimeDilation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsSyncTimeDilation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsSyncTimeDilation) = value;
		}
	}

	public unsafe bool IsSyncEventTimeToEffectTime
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsSyncEventTimeToEffectTime);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsSyncEventTimeToEffectTime) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroGameplay.KuroSkeletalMeshEffectContext", ref _ScriptStructPtr);
	}

	public FKuroSkeletalMeshEffectContext()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroSkeletalMeshEffectContext(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroSkeletalMeshEffectContext(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroSkeletalMeshEffectContext(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroSkeletalMeshEffectContext(Pointer, MemoryOwner);
	}
}
