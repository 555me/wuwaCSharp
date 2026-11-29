using System;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using AkiClient.Game.Aki.Render.RuntimeBP.ScreenEffect.Data;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Qte;

[UnrealObjectPath("/Game/Aki/Data/Qte/SCommonQte_Extra.SCommonQte_Extra")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SCommonQte_Extra : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Qte/SCommonQte_Extra.SCommonQte_Extra";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_IsBlockFightInput;

	internal static int __PropertyOffset_HideAllBattleUi;

	internal static int __PropertyOffset_ShowMouseCursor;

	internal static int __PropertyOffset_HideUIElement;

	private TArray<TEnumAsByte<EBattleUIChild>>? _HideUIElement;

	internal static int __PropertyOffset_ScreenEffectType1;

	internal static int __PropertyOffset_ScreenEffectType2;

	internal static int __PropertyOffset_CameraShake;

	internal static int __PropertyOffset_GamepadShake;

	internal static int __PropertyOffset_UiScaleCurve;

	public unsafe bool IsBlockFightInput
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsBlockFightInput);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsBlockFightInput) = value;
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

	public unsafe bool ShowMouseCursor
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShowMouseCursor);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShowMouseCursor) = value;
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

	public TSoftObjectPtr<EffectScreenPlayData_C> ScreenEffectType1
	{
		get
		{
			return new TSoftObjectPtr<EffectScreenPlayData_C>(((UnrealObject)this).NativePtr + __PropertyOffset_ScreenEffectType1, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_ScreenEffectType1, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<EffectModelPostProcess> ScreenEffectType2
	{
		get
		{
			return new TSoftObjectPtr<EffectModelPostProcess>(((UnrealObject)this).NativePtr + __PropertyOffset_ScreenEffectType2, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_ScreenEffectType2, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftClassPtr<UMatineeCameraShake> CameraShake
	{
		get
		{
			return new TSoftClassPtr<UMatineeCameraShake>(((UnrealObject)this).NativePtr + __PropertyOffset_CameraShake, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_CameraShake, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UKuroForceFeedbackEffect> GamepadShake
	{
		get
		{
			return new TSoftObjectPtr<UKuroForceFeedbackEffect>(((UnrealObject)this).NativePtr + __PropertyOffset_GamepadShake, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_GamepadShake, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UCurveFloat> UiScaleCurve
	{
		get
		{
			return new TSoftObjectPtr<UCurveFloat>(((UnrealObject)this).NativePtr + __PropertyOffset_UiScaleCurve, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_UiScaleCurve, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Qte/SCommonQte_Extra.SCommonQte_Extra", ref _ScriptStructPtr));
	}

	public SCommonQte_Extra()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SCommonQte_Extra(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SCommonQte_Extra(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SCommonQte_Extra(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SCommonQte_Extra(Pointer, MemoryOwner);
	}
}
