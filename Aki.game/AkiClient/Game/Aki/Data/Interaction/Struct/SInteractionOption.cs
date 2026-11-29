using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Interaction.Struct;

[UnrealObjectPath("/Game/Aki/Data/Interaction/Struct/SInteractionOption.SInteractionOption")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SInteractionOption : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Interaction/Struct/SInteractionOption.SInteractionOption";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_选项内容;

	private FText? _选项内容;

	internal static int __PropertyOffset_解锁条件组ID;

	internal static int __PropertyOffset_剧情ID;

	internal static int __PropertyOffset_剧情资源;

	internal static int __PropertyOffset_Plot;

	internal static int __PropertyOffset_事件ID;

	internal static int __PropertyOffset_是否关闭交互界面;

	internal static int __PropertyOffset_图标路径;

	public unsafe FText 选项内容
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FText obj = _选项内容;
			if (obj == null)
			{
				FText val = new FText(((UnrealObject)this).NativePtr + __PropertyOffset_选项内容, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FText val2 = val;
				_选项内容 = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			FText.NativeCopy((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_选项内容), (void*)((UnrealObject)value).NativePtr, 1);
		}
	}

	public unsafe FName 解锁条件组ID
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_解锁条件组ID));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_解锁条件组ID), value);
		}
	}

	public unsafe FName 剧情ID
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_剧情ID));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_剧情ID), value);
		}
	}

	public TSoftObjectPtr<UDataTable> 剧情资源
	{
		get
		{
			return new TSoftObjectPtr<UDataTable>(((UnrealObject)this).NativePtr + __PropertyOffset_剧情资源, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_剧情资源, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe string Plot
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Plot));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Plot), value);
		}
	}

	public unsafe FName 事件ID
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_事件ID));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_事件ID), value);
		}
	}

	public unsafe bool 是否关闭交互界面
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否关闭交互界面);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否关闭交互界面) = value;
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

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Interaction/Struct/SInteractionOption.SInteractionOption", ref _ScriptStructPtr));
	}

	public SInteractionOption()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SInteractionOption(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SInteractionOption(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SInteractionOption(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SInteractionOption(Pointer, MemoryOwner);
	}
}
