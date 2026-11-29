using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/SCameraModifier.SCameraModifier")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SCameraModifier : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/Camera/SCameraModifier.SCameraModifier";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Duration;

	internal static int __PropertyOffset_BlendInTime;

	internal static int __PropertyOffset_BlendOutTime;

	internal static int __PropertyOffset_BreakBlendOutTime;

	internal static int __PropertyOffset_Settings;

	private SCameraModifier_Settings? _Settings;

	internal static int __PropertyOffset_BlendInCurve;

	private SBaseCurve? _BlendInCurve;

	internal static int __PropertyOffset_BlendOutCurve;

	private SBaseCurve? _BlendOutCurve;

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

	public unsafe float BreakBlendOutTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BreakBlendOutTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BreakBlendOutTime) = value;
		}
	}

	public SCameraModifier_Settings Settings
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Settings ?? (_Settings = new SCameraModifier_Settings(((UnrealObject)this).NativePtr + __PropertyOffset_Settings, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SCameraModifier_Settings.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_Settings, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SBaseCurve BlendInCurve
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BlendInCurve ?? (_BlendInCurve = new SBaseCurve(((UnrealObject)this).NativePtr + __PropertyOffset_BlendInCurve, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SBaseCurve.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_BlendInCurve, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SBaseCurve BlendOutCurve
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BlendOutCurve ?? (_BlendOutCurve = new SBaseCurve(((UnrealObject)this).NativePtr + __PropertyOffset_BlendOutCurve, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SBaseCurve.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_BlendOutCurve, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/Camera/SCameraModifier.SCameraModifier", ref _ScriptStructPtr));
	}

	public SCameraModifier()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SCameraModifier(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SCameraModifier(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SCameraModifier(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SCameraModifier(Pointer, MemoryOwner);
	}
}
