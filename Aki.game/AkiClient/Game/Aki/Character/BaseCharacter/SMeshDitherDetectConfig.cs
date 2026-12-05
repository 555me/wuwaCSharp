using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SMeshDitherDetectConfig.SMeshDitherDetectConfig")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SMeshDitherDetectConfig : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SMeshDitherDetectConfig.SMeshDitherDetectConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Priority;

	internal static int __PropertyOffset_TraceConfig;

	private SMeshDitherDetectTraceConfig? _TraceConfig;

	internal static int __PropertyOffset_DitherConfig;

	private SDitherDistanceConfig? _DitherConfig;

	public unsafe int Priority
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Priority);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Priority) = value;
		}
	}

	public SMeshDitherDetectTraceConfig TraceConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _TraceConfig ?? (_TraceConfig = new SMeshDitherDetectTraceConfig(((UnrealObject)this).NativePtr + __PropertyOffset_TraceConfig, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMeshDitherDetectTraceConfig.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_TraceConfig, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SDitherDistanceConfig DitherConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DitherConfig ?? (_DitherConfig = new SDitherDistanceConfig(((UnrealObject)this).NativePtr + __PropertyOffset_DitherConfig, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SDitherDistanceConfig.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_DitherConfig, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SMeshDitherDetectConfig.SMeshDitherDetectConfig", ref _ScriptStructPtr));
	}

	public SMeshDitherDetectConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SMeshDitherDetectConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SMeshDitherDetectConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SMeshDitherDetectConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SMeshDitherDetectConfig(Pointer, MemoryOwner);
	}
}
