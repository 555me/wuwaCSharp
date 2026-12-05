using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/SSequenceCamera_Settings.SSequenceCamera_Settings")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SSequenceCamera_Settings : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/Camera/SSequenceCamera_Settings.SSequenceCamera_Settings";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_BlendInTime;

	internal static int __PropertyOffset_BlendOutTime;

	internal static int __PropertyOffset_CameraSequence;

	internal static int __PropertyOffset_IsHideHud;

	internal static int __PropertyOffset_VisibleChild;

	private TArray<TEnumAsByte<EBattleUIChild>>? _VisibleChild;

	internal static int __PropertyOffset_HideHudTime;

	internal static int __PropertyOffset_EnableSpecificSequenceTime;

	internal static int __PropertyOffset_SpecificSequenceTime;

	internal static int __PropertyOffset_NeedWaitInPlot;

	internal static int __PropertyOffset_FrameAbstract;

	internal static int __PropertyOffset_IsStopModify;

	internal static int __PropertyOffset_IsFinishBySkillInterrupt;

	public unsafe float BlendInTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendInTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendInTime) = value;
		}
	}

	public unsafe float BlendOutTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendOutTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendOutTime) = value;
		}
	}

	public unsafe ULevelSequence? CameraSequence
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULevelSequence>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraSequence));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraSequence), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool IsHideHud
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsHideHud);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsHideHud) = value;
		}
	}

	public TArray<TEnumAsByte<EBattleUIChild>> VisibleChild
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _VisibleChild ?? (_VisibleChild = new TArray<TEnumAsByte<EBattleUIChild>>(((UnrealObject)this).NativePtr + __PropertyOffset_VisibleChild, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<TEnumAsByte<EBattleUIChild>>(VisibleChild, value);
		}
	}

	public unsafe float HideHudTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_HideHudTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_HideHudTime) = value;
		}
	}

	public unsafe bool EnableSpecificSequenceTime
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableSpecificSequenceTime);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableSpecificSequenceTime) = value;
		}
	}

	public unsafe float SpecificSequenceTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SpecificSequenceTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SpecificSequenceTime) = value;
		}
	}

	public unsafe bool NeedWaitInPlot
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NeedWaitInPlot);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NeedWaitInPlot) = value;
		}
	}

	public unsafe SFrameAbstractData FrameAbstract
	{
		get
		{
			return *(SFrameAbstractData*)(((UnrealObject)this).NativePtr + __PropertyOffset_FrameAbstract);
		}
		set
		{
			*(SFrameAbstractData*)(((UnrealObject)this).NativePtr + __PropertyOffset_FrameAbstract) = value;
		}
	}

	public unsafe bool IsStopModify
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsStopModify);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsStopModify) = value;
		}
	}

	public unsafe bool IsFinishBySkillInterrupt
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsFinishBySkillInterrupt);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsFinishBySkillInterrupt) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/Camera/SSequenceCamera_Settings.SSequenceCamera_Settings", ref _ScriptStructPtr));
	}

	public SSequenceCamera_Settings()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SSequenceCamera_Settings(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SSequenceCamera_Settings(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SSequenceCamera_Settings(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SSequenceCamera_Settings(Pointer, MemoryOwner);
	}
}
