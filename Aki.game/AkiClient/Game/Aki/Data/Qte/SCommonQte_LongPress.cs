using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Qte;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Data/Qte/SCommonQte_LongPress.SCommonQte_LongPress")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SCommonQte_LongPress : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Qte/SCommonQte_LongPress.SCommonQte_LongPress";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ViewType;

	internal static int __PropertyOffset_UIConfig;

	private SCommonQteButton? _UIConfig;

	internal static int __PropertyOffset_InteractiveTiming;

	internal static int __PropertyOffset_InitProgress;

	internal static int __PropertyOffset_MaxProgress;

	internal static int __PropertyOffset_TargetProgress;

	internal static int __PropertyOffset_IncreaseSpeed;

	internal static int __PropertyOffset_DecreaseSpeed;

	internal static int __PropertyOffset_IsAttachToActor;

	internal static int __PropertyOffset_AttachConfig;

	internal static int __PropertyOffset_IsCheckOnRelease;

	public unsafe TEnumAsByte<ECommonQteViewType_SingleButtonLongPress> ViewType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECommonQteViewType_SingleButtonLongPress>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ViewType));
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

	public unsafe float InitProgress
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitProgress);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitProgress) = value;
		}
	}

	public unsafe float MaxProgress
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxProgress);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxProgress) = value;
		}
	}

	public unsafe float TargetProgress
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetProgress);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetProgress) = value;
		}
	}

	public unsafe float IncreaseSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_IncreaseSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_IncreaseSpeed) = value;
		}
	}

	public unsafe float DecreaseSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DecreaseSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DecreaseSpeed) = value;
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

	public unsafe bool IsCheckOnRelease
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsCheckOnRelease);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsCheckOnRelease) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Qte/SCommonQte_LongPress.SCommonQte_LongPress", ref _ScriptStructPtr));
	}

	public SCommonQte_LongPress()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SCommonQte_LongPress(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SCommonQte_LongPress(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SCommonQte_LongPress(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SCommonQte_LongPress(Pointer, MemoryOwner);
	}
}
