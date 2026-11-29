using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Camera.DynamicCamera;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Data/Camera/DynamicCamera/SCameraParameterTransition.SCameraParameterTransition")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SCameraParameterTransition : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Camera/DynamicCamera/SCameraParameterTransition.SCameraParameterTransition";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Enabled;

	internal static int __PropertyOffset_Duration;

	internal static int __PropertyOffset_Curve;

	private SBaseCurve? _Curve;

	internal static int __PropertyOffset_UseAbsoluteValue;

	internal static int __PropertyOffset_AbsoluteCurve;

	public unsafe bool Enabled
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Enabled);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Enabled) = value;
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

	public SBaseCurve Curve
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Curve ?? (_Curve = new SBaseCurve(((UnrealObject)this).NativePtr + __PropertyOffset_Curve, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SBaseCurve.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_Curve, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool UseAbsoluteValue
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseAbsoluteValue);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseAbsoluteValue) = value;
		}
	}

	public unsafe UCurveFloat? AbsoluteCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AbsoluteCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AbsoluteCurve), (IUnrealUObject)(object)value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Camera/DynamicCamera/SCameraParameterTransition.SCameraParameterTransition", ref _ScriptStructPtr));
	}

	public SCameraParameterTransition()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SCameraParameterTransition(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SCameraParameterTransition(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SCameraParameterTransition(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SCameraParameterTransition(Pointer, MemoryOwner);
	}
}
