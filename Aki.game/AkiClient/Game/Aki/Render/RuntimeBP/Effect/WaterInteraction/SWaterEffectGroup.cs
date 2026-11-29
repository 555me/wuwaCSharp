using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Effect.WaterInteraction;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Effect/WaterInteraction/SWaterEffectGroup.SWaterEffectGroup")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SWaterEffectGroup : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Effect/WaterInteraction/SWaterEffectGroup.SWaterEffectGroup";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_WaterDepth;

	internal static int __PropertyOffset_EffectConfig;

	private TArray<SWaterEffectItem>? _EffectConfig;

	public unsafe float WaterDepth
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaterDepth);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaterDepth) = value;
		}
	}

	public TArray<SWaterEffectItem> EffectConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _EffectConfig ?? (_EffectConfig = new TArray<SWaterEffectItem>(((UnrealObject)this).NativePtr + __PropertyOffset_EffectConfig, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SWaterEffectItem>(EffectConfig, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Render/RuntimeBP/Effect/WaterInteraction/SWaterEffectGroup.SWaterEffectGroup", ref _ScriptStructPtr));
	}

	public SWaterEffectGroup()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SWaterEffectGroup(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SWaterEffectGroup(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SWaterEffectGroup(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SWaterEffectGroup(Pointer, MemoryOwner);
	}
}
