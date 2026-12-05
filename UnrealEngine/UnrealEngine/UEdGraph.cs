#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.EdGraph")]
[UnrealStructLayout(176, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 176)]
public class UEdGraph : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.EdGraph";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Nodes;

	private TArray<UEdGraphNode>? _Nodes;

	internal static int __PropertyOffset_bEditable;

	internal static byte __PropertyMask_bEditable;

	internal static int __PropertyOffset_bAllowDeletion;

	internal static byte __PropertyMask_bAllowDeletion;

	internal static int __PropertyOffset_bAllowRenaming;

	internal static byte __PropertyMask_bAllowRenaming;

	public TArray<UEdGraphNode> Nodes
	{
		get
		{
			FastCheckIsValid();
			return _Nodes ?? (_Nodes = new TArray<UEdGraphNode>(NativePtr + __PropertyOffset_Nodes, this));
		}
		set
		{
			Nodes.CopyAssign(value);
		}
	}

	public unsafe bool bEditable
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEditable) & __PropertyMask_bEditable) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEditable) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEditable) & ~__PropertyMask_bEditable) | (value ? __PropertyMask_bEditable : 0));
		}
	}

	public unsafe bool bAllowDeletion
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAllowDeletion) & __PropertyMask_bAllowDeletion) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAllowDeletion) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAllowDeletion) & ~__PropertyMask_bAllowDeletion) | (value ? __PropertyMask_bAllowDeletion : 0));
		}
	}

	public unsafe bool bAllowRenaming
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAllowRenaming) & __PropertyMask_bAllowRenaming) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAllowRenaming) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAllowRenaming) & ~__PropertyMask_bAllowRenaming) | (value ? __PropertyMask_bAllowRenaming : 0));
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UEdGraph()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UEdGraph(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UEdGraph()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.EdGraph");
	}

	protected UEdGraph(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
