using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Data.Fight.Enum;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Scene.Interaction;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Scene/Interaction/SSceneInteractionDestructibleInfo.SSceneInteractionDestructibleInfo")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SSceneInteractionDestructibleInfo : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Scene/Interaction/SSceneInteractionDestructibleInfo.SSceneInteractionDestructibleInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_HitType;

	internal static int __PropertyOffset_ImpulseStrengthFloatRange;

	private SFloatRangeWithCurve? _ImpulseStrengthFloatRange;

	public unsafe TEnumAsByte<BPELevelPrefabDestructibleHitInfo> HitType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<BPELevelPrefabDestructibleHitInfo>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_HitType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_HitType), value);
		}
	}

	public SFloatRangeWithCurve ImpulseStrengthFloatRange
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ImpulseStrengthFloatRange ?? (_ImpulseStrengthFloatRange = new SFloatRangeWithCurve(((UnrealObject)this).NativePtr + __PropertyOffset_ImpulseStrengthFloatRange, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SFloatRangeWithCurve.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_ImpulseStrengthFloatRange, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Render/RuntimeBP/Scene/Interaction/SSceneInteractionDestructibleInfo.SSceneInteractionDestructibleInfo", ref _ScriptStructPtr));
	}

	public SSceneInteractionDestructibleInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SSceneInteractionDestructibleInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SSceneInteractionDestructibleInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SSceneInteractionDestructibleInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SSceneInteractionDestructibleInfo(Pointer, MemoryOwner);
	}
}
