using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Character/MaterialController/SMaterialControllerColorGroup.SMaterialControllerColorGroup")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SMaterialControllerColorGroup : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Character/MaterialController/SMaterialControllerColorGroup.SMaterialControllerColorGroup";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Start;

	private FKuroCurveLinearColor? _Start;

	internal static int __PropertyOffset_Loop;

	private FKuroCurveLinearColor? _Loop;

	internal static int __PropertyOffset_End;

	private FKuroCurveLinearColor? _End;

	public FKuroCurveLinearColor Start
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveLinearColor obj = _Start;
			if (obj == null)
			{
				FKuroCurveLinearColor val = new FKuroCurveLinearColor(((UnrealObject)this).NativePtr + __PropertyOffset_Start, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FKuroCurveLinearColor val2 = val;
				_Start = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveLinearColor.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_Start, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public FKuroCurveLinearColor Loop
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveLinearColor obj = _Loop;
			if (obj == null)
			{
				FKuroCurveLinearColor val = new FKuroCurveLinearColor(((UnrealObject)this).NativePtr + __PropertyOffset_Loop, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FKuroCurveLinearColor val2 = val;
				_Loop = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveLinearColor.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_Loop, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public FKuroCurveLinearColor End
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveLinearColor obj = _End;
			if (obj == null)
			{
				FKuroCurveLinearColor val = new FKuroCurveLinearColor(((UnrealObject)this).NativePtr + __PropertyOffset_End, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FKuroCurveLinearColor val2 = val;
				_End = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveLinearColor.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_End, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Render/RuntimeBP/Character/MaterialController/SMaterialControllerColorGroup.SMaterialControllerColorGroup", ref _ScriptStructPtr));
	}

	public SMaterialControllerColorGroup()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SMaterialControllerColorGroup(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SMaterialControllerColorGroup(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SMaterialControllerColorGroup(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SMaterialControllerColorGroup(Pointer, MemoryOwner);
	}
}
