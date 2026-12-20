using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Qte;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Data/Qte/SCommonQte_Drag.SCommonQte_Drag")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SCommonQte_Drag : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Qte/SCommonQte_Drag.SCommonQte_Drag";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ViewType;

	internal static int __PropertyOffset_InteractiveTiming;

	internal static int __PropertyOffset_Direction;

	internal static int __PropertyOffset_SlideLength;

	internal static int __PropertyOffset_ToleranceAngle;

	internal static int __PropertyOffset_CompassSpeed;

	internal static int __PropertyOffset_DragBounds;

	internal static int __PropertyOffset_DragLength;

	internal static int __PropertyOffset_LerpSpeed;

	internal static int __PropertyOffset_UIConfig;

	private SCommonQteButton? _UIConfig;

	internal static int __PropertyOffset_IsAttachToActor;

	internal static int __PropertyOffset_AttachConfig;

	internal static int __PropertyOffset_CheckByRealTimeInput;

	internal static int __PropertyOffset_LeftSlideLength;

	internal static int __PropertyOffset_RightSlideLength;

	internal static int __PropertyOffset_SlideAngleTolerance;

	internal static int __PropertyOffset_IsLeftSuccess;

	internal static int __PropertyOffset_BackwardWhenFail;

	internal static int __PropertyOffset_RewardSpeed;

	internal static int __PropertyOffset_DragCenterPivot;

	internal static int __PropertyOffset_FailRange;

	public unsafe TEnumAsByte<ECommonQteViewType_Drag> ViewType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECommonQteViewType_Drag>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ViewType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ViewType), value);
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

	public unsafe int Direction
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Direction);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Direction) = value;
		}
	}

	public unsafe float SlideLength
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SlideLength);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SlideLength) = value;
		}
	}

	public unsafe float ToleranceAngle
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ToleranceAngle);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ToleranceAngle) = value;
		}
	}

	public unsafe float CompassSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CompassSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CompassSpeed) = value;
		}
	}

	public unsafe float DragBounds
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DragBounds);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DragBounds) = value;
		}
	}

	public unsafe float DragLength
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DragLength);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DragLength) = value;
		}
	}

	public unsafe float LerpSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LerpSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LerpSpeed) = value;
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

	public unsafe bool CheckByRealTimeInput
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckByRealTimeInput);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckByRealTimeInput) = value;
		}
	}

	public unsafe float LeftSlideLength
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LeftSlideLength);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LeftSlideLength) = value;
		}
	}

	public unsafe float RightSlideLength
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RightSlideLength);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RightSlideLength) = value;
		}
	}

	public unsafe float SlideAngleTolerance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SlideAngleTolerance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SlideAngleTolerance) = value;
		}
	}

	public unsafe bool IsLeftSuccess
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsLeftSuccess);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsLeftSuccess) = value;
		}
	}

	public unsafe bool BackwardWhenFail
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_BackwardWhenFail);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_BackwardWhenFail) = value;
		}
	}

	public unsafe float RewardSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RewardSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RewardSpeed) = value;
		}
	}

	public unsafe FVector2D DragCenterPivot
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DragCenterPivot));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DragCenterPivot), value);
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
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Qte/SCommonQte_Drag.SCommonQte_Drag", ref _ScriptStructPtr));
	}

	public SCommonQte_Drag()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SCommonQte_Drag(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SCommonQte_Drag(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SCommonQte_Drag(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SCommonQte_Drag(Pointer, MemoryOwner);
	}
}
