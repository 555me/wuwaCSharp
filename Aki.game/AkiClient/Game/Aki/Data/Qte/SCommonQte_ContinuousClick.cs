using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Qte;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Data/Qte/SCommonQte_ContinuousClick.SCommonQte_ContinuousClick")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SCommonQte_ContinuousClick : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Qte/SCommonQte_ContinuousClick.SCommonQte_ContinuousClick";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ViewType;

	internal static int __PropertyOffset_UIConfig;

	private SCommonQteButton? _UIConfig;

	internal static int __PropertyOffset_InteractiveTiming;

	internal static int __PropertyOffset_IsShowBorder;

	internal static int __PropertyOffset_IsShowTip;

	internal static int __PropertyOffset_TipTextId;

	internal static int __PropertyOffset_InitialEnergyPercent;

	internal static int __PropertyOffset_TargetEnergyPercent;

	internal static int __PropertyOffset_DeltaEnergyPercentPerSecond;

	internal static int __PropertyOffset_DeltaEnergyPercentPerClick;

	internal static int __PropertyOffset_PerformInterpSpeedForEnergyPercent;

	internal static int __PropertyOffset_IsAttachToActor;

	internal static int __PropertyOffset_AttachConfig;

	internal static int __PropertyOffset_HideProgressBar;

	internal static int __PropertyOffset_ProgressOnBegin;

	internal static int __PropertyOffset_MaxComboInterval;

	internal static int __PropertyOffset_InterpSpeedForEnergyPercent;

	internal static int __PropertyOffset_EnableForceFailMode;

	internal static int __PropertyOffset_ForceFailSequenceTriggerEnergyPercent;

	internal static int __PropertyOffset_ForceFailUiAnimationTriggerFrame;

	public unsafe TEnumAsByte<ECommonQteViewType_SingleButtonContinuousClick> ViewType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECommonQteViewType_SingleButtonContinuousClick>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ViewType));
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

	public unsafe bool IsShowTip
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsShowTip);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsShowTip) = value;
		}
	}

	public unsafe string TipTextId
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TipTextId));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TipTextId), value);
		}
	}

	public unsafe float InitialEnergyPercent
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitialEnergyPercent);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitialEnergyPercent) = value;
		}
	}

	public unsafe float TargetEnergyPercent
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetEnergyPercent);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetEnergyPercent) = value;
		}
	}

	public unsafe float DeltaEnergyPercentPerSecond
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DeltaEnergyPercentPerSecond);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DeltaEnergyPercentPerSecond) = value;
		}
	}

	public unsafe float DeltaEnergyPercentPerClick
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DeltaEnergyPercentPerClick);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DeltaEnergyPercentPerClick) = value;
		}
	}

	public unsafe float PerformInterpSpeedForEnergyPercent
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PerformInterpSpeedForEnergyPercent);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PerformInterpSpeedForEnergyPercent) = value;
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

	public unsafe bool HideProgressBar
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HideProgressBar);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HideProgressBar) = value;
		}
	}

	public unsafe bool ProgressOnBegin
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ProgressOnBegin);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ProgressOnBegin) = value;
		}
	}

	public unsafe float MaxComboInterval
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxComboInterval);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxComboInterval) = value;
		}
	}

	public unsafe float InterpSpeedForEnergyPercent
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InterpSpeedForEnergyPercent);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InterpSpeedForEnergyPercent) = value;
		}
	}

	public unsafe bool EnableForceFailMode
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableForceFailMode);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableForceFailMode) = value;
		}
	}

	public unsafe float ForceFailSequenceTriggerEnergyPercent
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForceFailSequenceTriggerEnergyPercent);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForceFailSequenceTriggerEnergyPercent) = value;
		}
	}

	public unsafe int ForceFailUiAnimationTriggerFrame
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForceFailUiAnimationTriggerFrame);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForceFailUiAnimationTriggerFrame) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Qte/SCommonQte_ContinuousClick.SCommonQte_ContinuousClick", ref _ScriptStructPtr));
	}

	public SCommonQte_ContinuousClick()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SCommonQte_ContinuousClick(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SCommonQte_ContinuousClick(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SCommonQte_ContinuousClick(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SCommonQte_ContinuousClick(Pointer, MemoryOwner);
	}
}
