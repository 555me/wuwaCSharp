using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroEffectContext")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 48)]
public class FKuroEffectContext : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroGameplay.KuroEffectContext";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_EntityId;

	internal static int __PropertyOffset_SourceObject;

	internal static int __PropertyOffset_DisablePostProcess;

	internal static int __PropertyOffset_CreateFromType;

	internal static int __PropertyOffset_PlayFlag;

	internal static int __PropertyOffset_EndInnerAnimNotifyStatesOnStop;

	internal static int __PropertyOffset_CreateFromBpEffectActor;

	internal static int __PropertyOffset_ContextType;

	internal static int __PropertyOffset_HitEffectType;

	internal static int __PropertyOffset_AnsSlotName;

	public unsafe int EntityId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_EntityId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_EntityId) = value;
		}
	}

	public unsafe UObject? SourceObject
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UObject>((void**)(NativePtr + __PropertyOffset_SourceObject));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SourceObject), value);
		}
	}

	public unsafe bool DisablePostProcess
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_DisablePostProcess);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_DisablePostProcess) = value;
		}
	}

	public unsafe int CreateFromType
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_CreateFromType);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_CreateFromType) = value;
		}
	}

	public unsafe int PlayFlag
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_PlayFlag);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_PlayFlag) = value;
		}
	}

	public unsafe bool EndInnerAnimNotifyStatesOnStop
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_EndInnerAnimNotifyStatesOnStop);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_EndInnerAnimNotifyStatesOnStop) = value;
		}
	}

	public unsafe bool CreateFromBpEffectActor
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_CreateFromBpEffectActor);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_CreateFromBpEffectActor) = value;
		}
	}

	public unsafe byte ContextType
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_ContextType);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_ContextType) = value;
		}
	}

	public unsafe int HitEffectType
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_HitEffectType);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_HitEffectType) = value;
		}
	}

	public unsafe FName AnsSlotName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_AnsSlotName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_AnsSlotName) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroGameplay.KuroEffectContext", ref _ScriptStructPtr);
	}

	public FKuroEffectContext()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroEffectContext(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroEffectContext(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroEffectContext(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroEffectContext(Pointer, MemoryOwner);
	}
}
