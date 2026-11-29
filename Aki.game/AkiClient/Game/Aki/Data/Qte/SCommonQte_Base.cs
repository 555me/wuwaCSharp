using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Qte;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Data/Qte/SCommonQte_Base.SCommonQte_Base")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SCommonQte_Base : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Qte/SCommonQte_Base.SCommonQte_Base";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_QteType;

	internal static int __PropertyOffset_Duration;

	internal static int __PropertyOffset_LeastDuration;

	internal static int __PropertyOffset_TimeDilation;

	internal static int __PropertyOffset_SingleClickConfig;

	private SCommonQte_SingleClick? _SingleClickConfig;

	internal static int __PropertyOffset_ContinuousClickConfig;

	private SCommonQte_ContinuousClick? _ContinuousClickConfig;

	internal static int __PropertyOffset_DragConfig;

	private SCommonQte_Drag? _DragConfig;

	internal static int __PropertyOffset_LongPressConfig;

	private SCommonQte_LongPress? _LongPressConfig;

	internal static int __PropertyOffset_SelectOptionConfig;

	private SCommonQte_SelectOption? _SelectOptionConfig;

	internal static int __PropertyOffset_ContinuousInputConfig;

	private SCommonQte_ContinuousInput? _ContinuousInputConfig;

	public unsafe TEnumAsByte<ECommonQteType> QteType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECommonQteType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_QteType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_QteType), value);
		}
	}

	public unsafe float Duration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Duration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Duration) = value;
		}
	}

	public unsafe float LeastDuration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LeastDuration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LeastDuration) = value;
		}
	}

	public unsafe float TimeDilation
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TimeDilation);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TimeDilation) = value;
		}
	}

	public SCommonQte_SingleClick SingleClickConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SingleClickConfig ?? (_SingleClickConfig = new SCommonQte_SingleClick(((UnrealObject)this).NativePtr + __PropertyOffset_SingleClickConfig, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SCommonQte_SingleClick.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_SingleClickConfig, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SCommonQte_ContinuousClick ContinuousClickConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ContinuousClickConfig ?? (_ContinuousClickConfig = new SCommonQte_ContinuousClick(((UnrealObject)this).NativePtr + __PropertyOffset_ContinuousClickConfig, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SCommonQte_ContinuousClick.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_ContinuousClickConfig, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SCommonQte_Drag DragConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DragConfig ?? (_DragConfig = new SCommonQte_Drag(((UnrealObject)this).NativePtr + __PropertyOffset_DragConfig, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SCommonQte_Drag.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_DragConfig, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SCommonQte_LongPress LongPressConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _LongPressConfig ?? (_LongPressConfig = new SCommonQte_LongPress(((UnrealObject)this).NativePtr + __PropertyOffset_LongPressConfig, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SCommonQte_LongPress.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_LongPressConfig, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SCommonQte_SelectOption SelectOptionConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SelectOptionConfig ?? (_SelectOptionConfig = new SCommonQte_SelectOption(((UnrealObject)this).NativePtr + __PropertyOffset_SelectOptionConfig, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SCommonQte_SelectOption.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_SelectOptionConfig, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SCommonQte_ContinuousInput ContinuousInputConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ContinuousInputConfig ?? (_ContinuousInputConfig = new SCommonQte_ContinuousInput(((UnrealObject)this).NativePtr + __PropertyOffset_ContinuousInputConfig, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SCommonQte_ContinuousInput.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_ContinuousInputConfig, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Qte/SCommonQte_Base.SCommonQte_Base", ref _ScriptStructPtr));
	}

	public SCommonQte_Base()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SCommonQte_Base(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SCommonQte_Base(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SCommonQte_Base(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SCommonQte_Base(Pointer, MemoryOwner);
	}
}
