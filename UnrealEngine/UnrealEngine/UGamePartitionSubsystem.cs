#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGamePartition.GamePartitionSubsystem")]
[UnrealStructLayout(72, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 72)]
public class UGamePartitionSubsystem : UWorldSubsystem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGamePartition.GamePartitionSubsystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_GamePartition;

	private TFixedArray<UGamePartition>? _GamePartition;

	public TFixedArray<UGamePartition> GamePartition
	{
		get
		{
			FastCheckIsValid();
			return _GamePartition ?? (_GamePartition = new TFixedArray<UGamePartition>(NativePtr + __PropertyOffset_GamePartition, 2, this));
		}
		set
		{
			GamePartition.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UGamePartitionSubsystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UGamePartitionSubsystem(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public UGamePartition? GetGamePartition(EGamePartitionCellSizeType CellSizeType = EGamePartitionCellSizeType.Default)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UGamePartition>(__GetGamePartition_Internal(NativePtr, CellSizeType));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetGamePartition_Internal(nint @this, EGamePartitionCellSizeType CellSizeType);

	static UGamePartitionSubsystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGamePartition.GamePartitionSubsystem");
	}

	protected UGamePartitionSubsystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
