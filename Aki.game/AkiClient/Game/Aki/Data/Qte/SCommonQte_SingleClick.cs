using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Qte;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Data/Qte/SCommonQte_SingleClick.SCommonQte_SingleClick")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SCommonQte_SingleClick : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Qte/SCommonQte_SingleClick.SCommonQte_SingleClick";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ViewType;

	internal static int __PropertyOffset_UIConfig;

	private SCommonQteButton? _UIConfig;

	internal static int __PropertyOffset_InteractiveTiming;

	internal static int __PropertyOffset_IsShowBorder;

	internal static int __PropertyOffset_IsAttachToActor;

	internal static int __PropertyOffset_AttachConfig;

	internal static int __PropertyOffset_ButtonAnchorHAlign;

	internal static int __PropertyOffset_ButtonAnchorVAlign;

	internal static int __PropertyOffset_ButtonOffset;

	internal static int __PropertyOffset_ProgressResponseStart;

	internal static int __PropertyOffset_ProgressResponseEnd;

	internal static int __PropertyOffset_FailRange;

	public unsafe TEnumAsByte<ECommonQteViewType_SingleButton> ViewType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECommonQteViewType_SingleButton>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ViewType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ViewType), value);
		}
	}

	public SCommonQteButton UIConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _UIConfig ?? (_UIConfig = new SCommonQteButton(((UnrealObject)this).NativePtr + __PropertyOffset_UIConfig, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SCommonQteButton.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_UIConfig, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe TEnumAsByte<ECommonQteInteractiveTiming> InteractiveTiming
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECommonQteInteractiveTiming>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InteractiveTiming));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InteractiveTiming), value);
		}
	}

	public unsafe bool IsShowBorder
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsShowBorder);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsShowBorder) = value;
		}
	}

	public unsafe bool IsAttachToActor
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsAttachToActor);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsAttachToActor) = value;
		}
	}

	public unsafe SCommonQte_Attach AttachConfig
	{
		get
		{
			return Unsafe.Read<SCommonQte_Attach>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttachConfig));
		}
		set
		{
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttachConfig), value);
		}
	}

	public unsafe UIAnchorHorizontalAlign ButtonAnchorHAlign
	{
		get
		{
			return (UIAnchorHorizontalAlign)(*(byte*)(((UnrealObject)this).NativePtr + __PropertyOffset_ButtonAnchorHAlign));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Expected I4, but got Unknown
			*(sbyte*)(((UnrealObject)this).NativePtr + __PropertyOffset_ButtonAnchorHAlign) = (sbyte)(int)value;
		}
	}

	public unsafe UIAnchorVerticalAlign ButtonAnchorVAlign
	{
		get
		{
			return (UIAnchorVerticalAlign)(*(byte*)(((UnrealObject)this).NativePtr + __PropertyOffset_ButtonAnchorVAlign));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Expected I4, but got Unknown
			*(sbyte*)(((UnrealObject)this).NativePtr + __PropertyOffset_ButtonAnchorVAlign) = (sbyte)(int)value;
		}
	}

	public unsafe FVector2D ButtonOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ButtonOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ButtonOffset), value);
		}
	}

	public unsafe float ProgressResponseStart
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ProgressResponseStart);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ProgressResponseStart) = value;
		}
	}

	public unsafe float ProgressResponseEnd
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ProgressResponseEnd);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ProgressResponseEnd) = value;
		}
	}

	public unsafe float FailRange
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FailRange);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FailRange) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Qte/SCommonQte_SingleClick.SCommonQte_SingleClick", ref _ScriptStructPtr));
	}

	public SCommonQte_SingleClick()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SCommonQte_SingleClick(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SCommonQte_SingleClick(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SCommonQte_SingleClick(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SCommonQte_SingleClick(Pointer, MemoryOwner);
	}
}
