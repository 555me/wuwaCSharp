using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Interaction.Struct;

[UnrealObjectPath("/Game/Aki/Data/Interaction/Struct/SInteractionConfig.SInteractionConfig")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SInteractionConfig : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Interaction/Struct/SInteractionConfig.SInteractionConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ID;

	internal static int __PropertyOffset_组ID;

	internal static int __PropertyOffset_是否自动触发;

	internal static int __PropertyOffset_交互选项组;

	private TArray<SInteractionOption>? _交互选项组;

	internal static int __PropertyOffset_交互SequenceNetwrokID;

	internal static int __PropertyOffset_交互SequenceNetwrok;

	internal static int __PropertyOffset_交互条件组ID;

	internal static int __PropertyOffset_交互范围;

	internal static int __PropertyOffset_描述;

	private FText? _描述;

	internal static int __PropertyOffset_图标路径;

	internal static int __PropertyOffset_是否添加离开选项;

	public unsafe FName ID
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ID));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ID), value);
		}
	}

	public unsafe FName 组ID
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_组ID));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_组ID), value);
		}
	}

	public unsafe bool 是否自动触发
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否自动触发);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否自动触发) = value;
		}
	}

	public TArray<SInteractionOption> 交互选项组
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _交互选项组 ?? (_交互选项组 = new TArray<SInteractionOption>(((UnrealObject)this).NativePtr + __PropertyOffset_交互选项组, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SInteractionOption>(交互选项组, value);
		}
	}

	public unsafe FName 交互SequenceNetwrokID
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_交互SequenceNetwrokID));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_交互SequenceNetwrokID), value);
		}
	}

	public TSoftObjectPtr<UDataTable> 交互SequenceNetwrok
	{
		get
		{
			return new TSoftObjectPtr<UDataTable>(((UnrealObject)this).NativePtr + __PropertyOffset_交互SequenceNetwrok, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_交互SequenceNetwrok, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe FName 交互条件组ID
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_交互条件组ID));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_交互条件组ID), value);
		}
	}

	public unsafe float 交互范围
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_交互范围);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_交互范围) = value;
		}
	}

	public unsafe FText 描述
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FText obj = _描述;
			if (obj == null)
			{
				FText val = new FText(((UnrealObject)this).NativePtr + __PropertyOffset_描述, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FText val2 = val;
				_描述 = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			FText.NativeCopy((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_描述), (void*)((UnrealObject)value).NativePtr, 1);
		}
	}

	public TSoftObjectPtr<UTexture2D> 图标路径
	{
		get
		{
			return new TSoftObjectPtr<UTexture2D>(((UnrealObject)this).NativePtr + __PropertyOffset_图标路径, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_图标路径, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe bool 是否添加离开选项
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否添加离开选项);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否添加离开选项) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Interaction/Struct/SInteractionConfig.SInteractionConfig", ref _ScriptStructPtr));
	}

	public SInteractionConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SInteractionConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SInteractionConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SInteractionConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SInteractionConfig(Pointer, MemoryOwner);
	}
}
