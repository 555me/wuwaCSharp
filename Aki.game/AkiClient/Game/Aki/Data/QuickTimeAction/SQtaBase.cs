using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using AkiClient.Game.Aki.Data.Qte;
using AkiClient.Game.Aki.Data.QuickTimeAction.Customization;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.QuickTimeAction;

[UnrealObjectPath("/Game/Aki/Data/QuickTimeAction/SQtaBase.SQtaBase")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SQtaBase : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/QuickTimeAction/SQtaBase.SQtaBase";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_IsBlockFightInput;

	internal static int __PropertyOffset_EnableInputDistributeFilter;

	internal static int __PropertyOffset_InputDistributeFilterConfig;

	private SQtaInputDistribute? _InputDistributeFilterConfig;

	internal static int __PropertyOffset_HideAllBattleUi;

	internal static int __PropertyOffset_HideAllBattleUiInMobile;

	internal static int __PropertyOffset_HideUiElement;

	private TArray<TEnumAsByte<EBattleUIChild>>? _HideUiElement;

	internal static int __PropertyOffset_InputConfig;

	private TArray<SCommonQteButton>? _InputConfig;

	internal static int __PropertyOffset_Duration;

	internal static int __PropertyOffset_LeastDuration;

	internal static int __PropertyOffset_TimeDilation;

	internal static int __PropertyOffset_ActiveTags;

	private FGameplayTagContainer? _ActiveTags;

	internal static int __PropertyOffset_QtaType;

	internal static int __PropertyOffset_CustomizationConfig;

	private SQtaCustomization? _CustomizationConfig;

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

	public unsafe bool EnableInputDistributeFilter
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableInputDistributeFilter);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableInputDistributeFilter) = value;
		}
	}

	public SQtaInputDistribute InputDistributeFilterConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _InputDistributeFilterConfig ?? (_InputDistributeFilterConfig = new SQtaInputDistribute(((UnrealObject)this).NativePtr + __PropertyOffset_InputDistributeFilterConfig, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SQtaInputDistribute.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_InputDistributeFilterConfig, ((UnrealObject)value).NativePtr, 1, false);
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

	public unsafe bool HideAllBattleUiInMobile
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HideAllBattleUiInMobile);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HideAllBattleUiInMobile) = value;
		}
	}

	public TArray<TEnumAsByte<EBattleUIChild>> HideUiElement
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _HideUiElement ?? (_HideUiElement = new TArray<TEnumAsByte<EBattleUIChild>>(((UnrealObject)this).NativePtr + __PropertyOffset_HideUiElement, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<TEnumAsByte<EBattleUIChild>>(HideUiElement, value);
		}
	}

	public TArray<SCommonQteButton> InputConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _InputConfig ?? (_InputConfig = new TArray<SCommonQteButton>(((UnrealObject)this).NativePtr + __PropertyOffset_InputConfig, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SCommonQteButton>(InputConfig, value);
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

	public FGameplayTagContainer ActiveTags
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _ActiveTags;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_ActiveTags, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FGameplayTagContainer val2 = val;
				_ActiveTags = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_ActiveTags, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe TEnumAsByte<EQtaType> QtaType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EQtaType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_QtaType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_QtaType), value);
		}
	}

	public SQtaCustomization CustomizationConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CustomizationConfig ?? (_CustomizationConfig = new SQtaCustomization(((UnrealObject)this).NativePtr + __PropertyOffset_CustomizationConfig, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SQtaCustomization.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_CustomizationConfig, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/QuickTimeAction/SQtaBase.SQtaBase", ref _ScriptStructPtr));
	}

	public SQtaBase()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SQtaBase(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SQtaBase(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SQtaBase(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SQtaBase(Pointer, MemoryOwner);
	}
}
