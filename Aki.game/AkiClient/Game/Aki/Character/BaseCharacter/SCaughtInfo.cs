using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SCaughtInfo.SCaughtInfo")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SCaughtInfo : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SCaughtInfo.SCaughtInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_TriggerInfo;

	private SCaughtTriggerInfo? _TriggerInfo;

	internal static int __PropertyOffset_BindingInfo;

	private SCaughtBindingInfo? _BindingInfo;

	public SCaughtTriggerInfo TriggerInfo
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _TriggerInfo ?? (_TriggerInfo = new SCaughtTriggerInfo(((UnrealObject)this).NativePtr + __PropertyOffset_TriggerInfo, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SCaughtTriggerInfo.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_TriggerInfo, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SCaughtBindingInfo BindingInfo
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BindingInfo ?? (_BindingInfo = new SCaughtBindingInfo(((UnrealObject)this).NativePtr + __PropertyOffset_BindingInfo, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SCaughtBindingInfo.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_BindingInfo, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SCaughtInfo.SCaughtInfo", ref _ScriptStructPtr));
	}

	public SCaughtInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SCaughtInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SCaughtInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SCaughtInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SCaughtInfo(Pointer, MemoryOwner);
	}
}
