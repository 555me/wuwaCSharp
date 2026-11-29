using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SMovementSetting_Posture.SMovementSetting_Posture")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SMovementSetting_Posture : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SMovementSetting_Posture.SMovementSetting_Posture";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Standing;

	private SMovementSetting? _Standing;

	internal static int __PropertyOffset_Crouching;

	private SMovementSetting? _Crouching;

	public SMovementSetting Standing
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Standing ?? (_Standing = new SMovementSetting(((UnrealObject)this).NativePtr + __PropertyOffset_Standing, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMovementSetting.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_Standing, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SMovementSetting Crouching
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Crouching ?? (_Crouching = new SMovementSetting(((UnrealObject)this).NativePtr + __PropertyOffset_Crouching, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMovementSetting.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_Crouching, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SMovementSetting_Posture.SMovementSetting_Posture", ref _ScriptStructPtr));
	}

	public SMovementSetting_Posture()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SMovementSetting_Posture(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SMovementSetting_Posture(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SMovementSetting_Posture(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SMovementSetting_Posture(Pointer, MemoryOwner);
	}
}
