using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Core.Fight;

[UnrealObjectPath("/Game/Aki/Core/Fight/SReBulletDataExe.SReBulletDataExe")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SReBulletDataExe : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Core/Fight/SReBulletDataExe.SReBulletDataExe";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_生成时对攻击者发射GameplayEvent标签;

	internal static int __PropertyOffset_命中后对攻击者发射GameplayEvent标签;

	internal static int __PropertyOffset_命中后对受击者发射GameplayEvent标签;

	internal static int __PropertyOffset_结束时对攻击者发射GameplayEvent标签;

	internal static int __PropertyOffset_命中后对攻击者应用GE的Id;

	private TArray<long>? _命中后对攻击者应用GE的Id;

	internal static int __PropertyOffset_命中后对受击者应用GE的Id;

	private TArray<long>? _命中后对受击者应用GE的Id;

	internal static int __PropertyOffset_能量恢复类GE数组的Id;

	private TArray<long>? _能量恢复类GE数组的Id;

	internal static int __PropertyOffset_命中后对在场上角色应用的GE的Id;

	private TArray<long>? _命中后对在场上角色应用的GE的Id;

	internal static int __PropertyOffset_受击对象进入应用的GE的Id;

	private TArray<long>? _受击对象进入应用的GE的Id;

	internal static int __PropertyOffset_等待回包过程中不重复触发进入GE;

	internal static int __PropertyOffset_受击对象进入添加Tag;

	private FGameplayTagContainer? _受击对象进入添加Tag;

	internal static int __PropertyOffset_GB组;

	public unsafe FGameplayTag 生成时对攻击者发射GameplayEvent标签
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_生成时对攻击者发射GameplayEvent标签));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_生成时对攻击者发射GameplayEvent标签), value);
		}
	}

	public unsafe FGameplayTag 命中后对攻击者发射GameplayEvent标签
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_命中后对攻击者发射GameplayEvent标签));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_命中后对攻击者发射GameplayEvent标签), value);
		}
	}

	public unsafe FGameplayTag 命中后对受击者发射GameplayEvent标签
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_命中后对受击者发射GameplayEvent标签));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_命中后对受击者发射GameplayEvent标签), value);
		}
	}

	public unsafe FGameplayTag 结束时对攻击者发射GameplayEvent标签
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_结束时对攻击者发射GameplayEvent标签));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_结束时对攻击者发射GameplayEvent标签), value);
		}
	}

	public TArray<long> 命中后对攻击者应用GE的Id
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _命中后对攻击者应用GE的Id ?? (_命中后对攻击者应用GE的Id = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_命中后对攻击者应用GE的Id, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(命中后对攻击者应用GE的Id, value);
		}
	}

	public TArray<long> 命中后对受击者应用GE的Id
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _命中后对受击者应用GE的Id ?? (_命中后对受击者应用GE的Id = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_命中后对受击者应用GE的Id, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(命中后对受击者应用GE的Id, value);
		}
	}

	public TArray<long> 能量恢复类GE数组的Id
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _能量恢复类GE数组的Id ?? (_能量恢复类GE数组的Id = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_能量恢复类GE数组的Id, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(能量恢复类GE数组的Id, value);
		}
	}

	public TArray<long> 命中后对在场上角色应用的GE的Id
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _命中后对在场上角色应用的GE的Id ?? (_命中后对在场上角色应用的GE的Id = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_命中后对在场上角色应用的GE的Id, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(命中后对在场上角色应用的GE的Id, value);
		}
	}

	public TArray<long> 受击对象进入应用的GE的Id
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _受击对象进入应用的GE的Id ?? (_受击对象进入应用的GE的Id = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_受击对象进入应用的GE的Id, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(受击对象进入应用的GE的Id, value);
		}
	}

	public unsafe bool 等待回包过程中不重复触发进入GE
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_等待回包过程中不重复触发进入GE);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_等待回包过程中不重复触发进入GE) = value;
		}
	}

	public FGameplayTagContainer 受击对象进入添加Tag
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _受击对象进入添加Tag;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_受击对象进入添加Tag, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FGameplayTagContainer val2 = val;
				_受击对象进入添加Tag = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_受击对象进入添加Tag, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public TSoftObjectPtr<UKuroBpDataAssetGroup> GB组
	{
		get
		{
			return new TSoftObjectPtr<UKuroBpDataAssetGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_GB组, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_GB组, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Core/Fight/SReBulletDataExe.SReBulletDataExe", ref _ScriptStructPtr));
	}

	public SReBulletDataExe()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SReBulletDataExe(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SReBulletDataExe(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SReBulletDataExe(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SReBulletDataExe(Pointer, MemoryOwner);
	}
}
