#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroBulletCore.EmitterNode")]
[UnrealStructLayout(40, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 40)]
public class FEmitterNode : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroBulletCore.EmitterNode";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_NodeName;

	internal static int __PropertyOffset_SpawnRule;

	private FEmitterSpawnRule? _SpawnRule;

	internal static int __PropertyOffset_EmitterConfig;

	public unsafe FName NodeName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_NodeName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_NodeName) = value;
		}
	}

	public FEmitterSpawnRule SpawnRule
	{
		get
		{
			FastCheckIsValid();
			return _SpawnRule ?? (_SpawnRule = new FEmitterSpawnRule(NativePtr + __PropertyOffset_SpawnRule, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FEmitterSpawnRule.StaticStruct(), NativePtr + __PropertyOffset_SpawnRule, value.NativePtr);
		}
	}

	public unsafe UKuroBulletEmitterConfig? EmitterConfig
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroBulletEmitterConfig>((void**)(NativePtr + __PropertyOffset_EmitterConfig));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_EmitterConfig), value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroBulletCore.EmitterNode", ref _ScriptStructPtr);
	}

	public FEmitterNode()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FEmitterNode(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FEmitterNode(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FEmitterNode(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FEmitterNode(Pointer, MemoryOwner);
	}
}
