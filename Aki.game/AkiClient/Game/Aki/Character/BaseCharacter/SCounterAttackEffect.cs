using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SCounterAttackEffect.SCounterAttackEffect")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SCounterAttackEffect : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SCounterAttackEffect.SCounterAttackEffect";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_震屏;

	internal static int __PropertyOffset_特效DA;

	private FSoftObjectPath? _特效DA;

	internal static int __PropertyOffset_攻击者顿帧;

	private STimeScale? _攻击者顿帧;

	internal static int __PropertyOffset_被击者顿帧;

	private STimeScale? _被击者顿帧;

	internal static int __PropertyOffset_摄像机设置;

	private SCounterAttackCamera? _摄像机设置;

	internal static int __PropertyOffset_特效Offset;

	internal static int __PropertyOffset_特效Scale;

	internal static int __PropertyOffset_特效位置;

	public unsafe TSubclassOf<UCameraShakeBase> 震屏
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TSubclassOf<UCameraShakeBase>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_震屏));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_震屏), value);
		}
	}

	public FSoftObjectPath 特效DA
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FSoftObjectPath obj = _特效DA;
			if (obj == null)
			{
				FSoftObjectPath val = new FSoftObjectPath(((UnrealObject)this).NativePtr + __PropertyOffset_特效DA, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FSoftObjectPath val2 = val;
				_特效DA = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_特效DA, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public STimeScale 攻击者顿帧
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _攻击者顿帧 ?? (_攻击者顿帧 = new STimeScale(((UnrealObject)this).NativePtr + __PropertyOffset_攻击者顿帧, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(STimeScale.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_攻击者顿帧, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public STimeScale 被击者顿帧
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _被击者顿帧 ?? (_被击者顿帧 = new STimeScale(((UnrealObject)this).NativePtr + __PropertyOffset_被击者顿帧, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(STimeScale.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_被击者顿帧, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SCounterAttackCamera 摄像机设置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _摄像机设置 ?? (_摄像机设置 = new SCounterAttackCamera(((UnrealObject)this).NativePtr + __PropertyOffset_摄像机设置, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SCounterAttackCamera.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_摄像机设置, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe FVector 特效Offset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_特效Offset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_特效Offset), value);
		}
	}

	public unsafe FVector 特效Scale
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_特效Scale));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_特效Scale), value);
		}
	}

	public unsafe float 特效位置
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_特效位置);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_特效位置) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SCounterAttackEffect.SCounterAttackEffect", ref _ScriptStructPtr));
	}

	public SCounterAttackEffect()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SCounterAttackEffect(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SCounterAttackEffect(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SCounterAttackEffect(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SCounterAttackEffect(Pointer, MemoryOwner);
	}
}
