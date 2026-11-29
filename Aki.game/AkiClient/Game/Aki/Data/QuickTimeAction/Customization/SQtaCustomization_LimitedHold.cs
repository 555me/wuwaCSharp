using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.QuickTimeAction.Customization;

[UnrealObjectPath("/Game/Aki/Data/QuickTimeAction/Customization/SQtaCustomization_LimitedHold.SQtaCustomization_LimitedHold")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SQtaCustomization_LimitedHold : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/QuickTimeAction/Customization/SQtaCustomization_LimitedHold.SQtaCustomization_LimitedHold";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_TimeoutOnPress;

	internal static int __PropertyOffset_TimeoutOnIdle;

	internal static int __PropertyOffset_TimesLimit;

	internal static int __PropertyOffset_MainProgressResetType;

	internal static int __PropertyOffset_MainProgress;

	private SQtaCustomizationParam_Progress? _MainProgress;

	internal static int __PropertyOffset_ProgressList;

	private TArray<SQtaCustomizationParam_BgBar>? _ProgressList;

	internal static int __PropertyOffset_SpeedTriggerList;

	private TArray<SQtaCustomizationParam_Event>? _SpeedTriggerList;

	public unsafe float TimeoutOnPress
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TimeoutOnPress);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TimeoutOnPress) = value;
		}
	}

	public unsafe float TimeoutOnIdle
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TimeoutOnIdle);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TimeoutOnIdle) = value;
		}
	}

	public unsafe int TimesLimit
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_TimesLimit);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_TimesLimit) = value;
		}
	}

	public unsafe TEnumAsByte<EQtaCustomization_ProgressResetType> MainProgressResetType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EQtaCustomization_ProgressResetType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MainProgressResetType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MainProgressResetType), value);
		}
	}

	public SQtaCustomizationParam_Progress MainProgress
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _MainProgress ?? (_MainProgress = new SQtaCustomizationParam_Progress(((UnrealObject)this).NativePtr + __PropertyOffset_MainProgress, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SQtaCustomizationParam_Progress.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_MainProgress, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public TArray<SQtaCustomizationParam_BgBar> ProgressList
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ProgressList ?? (_ProgressList = new TArray<SQtaCustomizationParam_BgBar>(((UnrealObject)this).NativePtr + __PropertyOffset_ProgressList, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SQtaCustomizationParam_BgBar>(ProgressList, value);
		}
	}

	public TArray<SQtaCustomizationParam_Event> SpeedTriggerList
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SpeedTriggerList ?? (_SpeedTriggerList = new TArray<SQtaCustomizationParam_Event>(((UnrealObject)this).NativePtr + __PropertyOffset_SpeedTriggerList, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SQtaCustomizationParam_Event>(SpeedTriggerList, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/QuickTimeAction/Customization/SQtaCustomization_LimitedHold.SQtaCustomization_LimitedHold", ref _ScriptStructPtr));
	}

	public SQtaCustomization_LimitedHold()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SQtaCustomization_LimitedHold(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SQtaCustomization_LimitedHold(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SQtaCustomization_LimitedHold(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SQtaCustomization_LimitedHold(Pointer, MemoryOwner);
	}
}
