using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Effect.WaterInteraction;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Effect/WaterInteraction/SWaterEffectSubConfig.SWaterEffectSubConfig")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SWaterEffectSubConfig : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Effect/WaterInteraction/SWaterEffectSubConfig.SWaterEffectSubConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_MoveEffects;

	private TArray<SWaterEffectGroup>? _MoveEffects;

	internal static int __PropertyOffset_ShallowMoveEffects;

	private TArray<SWaterEffectGroup>? _ShallowMoveEffects;

	internal static int __PropertyOffset_FallEffects;

	private TArray<SWaterEffectItem>? _FallEffects;

	internal static int __PropertyOffset_JumpEffects;

	private TArray<SWaterEffectItem>? _JumpEffects;

	internal static int __PropertyOffset_FlyEffects;

	private TArray<SWaterEffectItem>? _FlyEffects;

	internal static int __PropertyOffset_FallJumpDepthThreshold;

	internal static int __PropertyOffset_TriggerInGrass;

	internal static int __PropertyOffset_FlyEffectTriggerHeight;

	internal static int __PropertyOffset_ShallowMoveDepthThreshold;

	internal static int __PropertyOffset_ShallowFallbackTag;

	private FGameplayTagContainer? _ShallowFallbackTag;

	public TArray<SWaterEffectGroup> MoveEffects
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _MoveEffects ?? (_MoveEffects = new TArray<SWaterEffectGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_MoveEffects, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SWaterEffectGroup>(MoveEffects, value);
		}
	}

	public TArray<SWaterEffectGroup> ShallowMoveEffects
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ShallowMoveEffects ?? (_ShallowMoveEffects = new TArray<SWaterEffectGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_ShallowMoveEffects, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SWaterEffectGroup>(ShallowMoveEffects, value);
		}
	}

	public TArray<SWaterEffectItem> FallEffects
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _FallEffects ?? (_FallEffects = new TArray<SWaterEffectItem>(((UnrealObject)this).NativePtr + __PropertyOffset_FallEffects, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SWaterEffectItem>(FallEffects, value);
		}
	}

	public TArray<SWaterEffectItem> JumpEffects
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _JumpEffects ?? (_JumpEffects = new TArray<SWaterEffectItem>(((UnrealObject)this).NativePtr + __PropertyOffset_JumpEffects, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SWaterEffectItem>(JumpEffects, value);
		}
	}

	public TArray<SWaterEffectItem> FlyEffects
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _FlyEffects ?? (_FlyEffects = new TArray<SWaterEffectItem>(((UnrealObject)this).NativePtr + __PropertyOffset_FlyEffects, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SWaterEffectItem>(FlyEffects, value);
		}
	}

	public unsafe float FallJumpDepthThreshold
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FallJumpDepthThreshold);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FallJumpDepthThreshold) = value;
		}
	}

	public unsafe bool TriggerInGrass
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_TriggerInGrass);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_TriggerInGrass) = value;
		}
	}

	public unsafe float FlyEffectTriggerHeight
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyEffectTriggerHeight);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyEffectTriggerHeight) = value;
		}
	}

	public unsafe float ShallowMoveDepthThreshold
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShallowMoveDepthThreshold);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShallowMoveDepthThreshold) = value;
		}
	}

	public FGameplayTagContainer ShallowFallbackTag
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _ShallowFallbackTag;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_ShallowFallbackTag, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FGameplayTagContainer val2 = val;
				_ShallowFallbackTag = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_ShallowFallbackTag, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Render/RuntimeBP/Effect/WaterInteraction/SWaterEffectSubConfig.SWaterEffectSubConfig", ref _ScriptStructPtr));
	}

	public SWaterEffectSubConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SWaterEffectSubConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SWaterEffectSubConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SWaterEffectSubConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SWaterEffectSubConfig(Pointer, MemoryOwner);
	}
}
