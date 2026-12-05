using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.QuickTimeAction.Customization;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Data/QuickTimeAction/Customization/SQtaCustomizationParam_BgBar.SQtaCustomizationParam_BgBar")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SQtaCustomizationParam_BgBar : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/QuickTimeAction/Customization/SQtaCustomizationParam_BgBar.SQtaCustomizationParam_BgBar";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Angle;

	internal static int __PropertyOffset_Anchor;

	internal static int __PropertyOffset_Progress;

	private SQtaCustomizationParam_Progress? _Progress;

	public unsafe float Angle
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Angle);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Angle) = value;
		}
	}

	public unsafe FLinearColor Anchor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Anchor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Anchor), value);
		}
	}

	public SQtaCustomizationParam_Progress Progress
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Progress ?? (_Progress = new SQtaCustomizationParam_Progress(((UnrealObject)this).NativePtr + __PropertyOffset_Progress, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SQtaCustomizationParam_Progress.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_Progress, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/QuickTimeAction/Customization/SQtaCustomizationParam_BgBar.SQtaCustomizationParam_BgBar", ref _ScriptStructPtr));
	}

	public SQtaCustomizationParam_BgBar()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SQtaCustomizationParam_BgBar(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SQtaCustomizationParam_BgBar(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SQtaCustomizationParam_BgBar(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SQtaCustomizationParam_BgBar(Pointer, MemoryOwner);
	}
}
