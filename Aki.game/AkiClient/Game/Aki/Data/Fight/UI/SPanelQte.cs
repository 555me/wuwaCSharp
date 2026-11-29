using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Fight.UI;

[UnrealObjectPath("/Game/Aki/Data/Fight/UI/SPanelQte.SPanelQte")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SPanelQte : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Fight/UI/SPanelQte.SPanelQte";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ViewType;

	internal static int __PropertyOffset_Duration;

	internal static int __PropertyOffset_WorldTimeDilation;

	internal static int __PropertyOffset_MinSuccessCount;

	internal static int __PropertyOffset_MaxSuccessCount;

	internal static int __PropertyOffset_HideAllBattleUi;

	internal static int __PropertyOffset_HideUIElement;

	private TArray<TEnumAsByte<EBattleUIChild>>? _HideUIElement;

	internal static int __PropertyOffset_SuccessActions;

	private TArray<SPanelQteAction>? _SuccessActions;

	internal static int __PropertyOffset_FailActions;

	private TArray<SPanelQteAction>? _FailActions;

	internal static int __PropertyOffset_BuffOnInput;

	internal static int __PropertyOffset_BuffCd;

	internal static int __PropertyOffset_CameraShakeOnInput;

	internal static int __PropertyOffset_CameraShakeType;

	internal static int __PropertyOffset_Action;

	internal static int __PropertyOffset_Icon;

	public unsafe TEnumAsByte<EPanelQteViewType> ViewType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EPanelQteViewType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ViewType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ViewType), value);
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

	public unsafe float WorldTimeDilation
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WorldTimeDilation);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WorldTimeDilation) = value;
		}
	}

	public unsafe int MinSuccessCount
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinSuccessCount);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinSuccessCount) = value;
		}
	}

	public unsafe int MaxSuccessCount
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxSuccessCount);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxSuccessCount) = value;
		}
	}

	public unsafe bool HideAllBattleUi
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HideAllBattleUi);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HideAllBattleUi) = value;
		}
	}

	public TArray<TEnumAsByte<EBattleUIChild>> HideUIElement
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _HideUIElement ?? (_HideUIElement = new TArray<TEnumAsByte<EBattleUIChild>>(((UnrealObject)this).NativePtr + __PropertyOffset_HideUIElement, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<TEnumAsByte<EBattleUIChild>>(HideUIElement, value);
		}
	}

	public TArray<SPanelQteAction> SuccessActions
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SuccessActions ?? (_SuccessActions = new TArray<SPanelQteAction>(((UnrealObject)this).NativePtr + __PropertyOffset_SuccessActions, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SPanelQteAction>(SuccessActions, value);
		}
	}

	public TArray<SPanelQteAction> FailActions
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _FailActions ?? (_FailActions = new TArray<SPanelQteAction>(((UnrealObject)this).NativePtr + __PropertyOffset_FailActions, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SPanelQteAction>(FailActions, value);
		}
	}

	public unsafe long BuffOnInput
	{
		get
		{
			return *(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_BuffOnInput);
		}
		set
		{
			*(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_BuffOnInput) = value;
		}
	}

	public unsafe float BuffCd
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BuffCd);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BuffCd) = value;
		}
	}

	public unsafe bool CameraShakeOnInput
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraShakeOnInput);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraShakeOnInput) = value;
		}
	}

	public TSoftClassPtr<UMatineeCameraShake> CameraShakeType
	{
		get
		{
			return new TSoftClassPtr<UMatineeCameraShake>(((UnrealObject)this).NativePtr + __PropertyOffset_CameraShakeType, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_CameraShakeType, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe string Action
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Action));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Action), value);
		}
	}

	public TSoftObjectPtr<ULGUITexturePackerSpriteData> Icon
	{
		get
		{
			return new TSoftObjectPtr<ULGUITexturePackerSpriteData>(((UnrealObject)this).NativePtr + __PropertyOffset_Icon, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_Icon, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Fight/UI/SPanelQte.SPanelQte", ref _ScriptStructPtr));
	}

	public SPanelQte()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SPanelQte(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SPanelQte(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SPanelQte(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SPanelQte(Pointer, MemoryOwner);
	}
}
