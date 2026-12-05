using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SHitEffect.SHitEffect")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SHitEffect : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SHitEffect.SHitEffect";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_被击动作;

	internal static int __PropertyOffset_受击朝向Z轴偏转;

	internal static int __PropertyOffset_空中受击速度;

	internal static int __PropertyOffset_空中受击移动时间;

	internal static int __PropertyOffset_命中硬直时间;

	internal static int __PropertyOffset_地面受击速度;

	internal static int __PropertyOffset_地面受击移动时间;

	internal static int __PropertyOffset_地面受击移动曲线;

	internal static int __PropertyOffset_地面受击最大速度;

	internal static int __PropertyOffset_地面受击最小速度;

	internal static int __PropertyOffset_速度阈值;

	internal static int __PropertyOffset_上升标量;

	internal static int __PropertyOffset_弧顶标量;

	internal static int __PropertyOffset_下落标量;

	internal static int __PropertyOffset_到达弧顶清除速度;

	internal static int __PropertyOffset_落地反弹;

	internal static int __PropertyOffset_落地反弹上升重力标量;

	internal static int __PropertyOffset_落地反弹弧顶重力标量;

	internal static int __PropertyOffset_落地反弹下落重力标量;

	internal static int __PropertyOffset_落地反弹速度阈值;

	internal static int __PropertyOffset_落地反弹时长;

	internal static int __PropertyOffset_地面受击滞空;

	private SHitWhirlpool? _地面受击滞空;

	internal static int __PropertyOffset_空中受击滞空;

	private SHitWhirlpool? _空中受击滞空;

	public unsafe TEnumAsByte<EHitAnim> 被击动作
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EHitAnim>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_被击动作));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_被击动作), value);
		}
	}

	public unsafe float 受击朝向Z轴偏转
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_受击朝向Z轴偏转);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_受击朝向Z轴偏转) = value;
		}
	}

	public unsafe FVector 空中受击速度
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_空中受击速度));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_空中受击速度), value);
		}
	}

	public unsafe float 空中受击移动时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_空中受击移动时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_空中受击移动时间) = value;
		}
	}

	public unsafe float 命中硬直时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_命中硬直时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_命中硬直时间) = value;
		}
	}

	public unsafe FVector 地面受击速度
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_地面受击速度));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_地面受击速度), value);
		}
	}

	public unsafe float 地面受击移动时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_地面受击移动时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_地面受击移动时间) = value;
		}
	}

	public unsafe TEnumAsByte<EVelocityCurveType> 地面受击移动曲线
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EVelocityCurveType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_地面受击移动曲线));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_地面受击移动曲线), value);
		}
	}

	public unsafe float 地面受击最大速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_地面受击最大速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_地面受击最大速度) = value;
		}
	}

	public unsafe float 地面受击最小速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_地面受击最小速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_地面受击最小速度) = value;
		}
	}

	public unsafe float 速度阈值
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_速度阈值);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_速度阈值) = value;
		}
	}

	public unsafe float 上升标量
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_上升标量);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_上升标量) = value;
		}
	}

	public unsafe float 弧顶标量
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_弧顶标量);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_弧顶标量) = value;
		}
	}

	public unsafe float 下落标量
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_下落标量);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_下落标量) = value;
		}
	}

	public unsafe bool 到达弧顶清除速度
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_到达弧顶清除速度);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_到达弧顶清除速度) = value;
		}
	}

	public unsafe FVector 落地反弹
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_落地反弹));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_落地反弹), value);
		}
	}

	public unsafe float 落地反弹上升重力标量
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_落地反弹上升重力标量);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_落地反弹上升重力标量) = value;
		}
	}

	public unsafe float 落地反弹弧顶重力标量
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_落地反弹弧顶重力标量);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_落地反弹弧顶重力标量) = value;
		}
	}

	public unsafe float 落地反弹下落重力标量
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_落地反弹下落重力标量);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_落地反弹下落重力标量) = value;
		}
	}

	public unsafe float 落地反弹速度阈值
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_落地反弹速度阈值);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_落地反弹速度阈值) = value;
		}
	}

	public unsafe float 落地反弹时长
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_落地反弹时长);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_落地反弹时长) = value;
		}
	}

	public SHitWhirlpool 地面受击滞空
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _地面受击滞空 ?? (_地面受击滞空 = new SHitWhirlpool(((UnrealObject)this).NativePtr + __PropertyOffset_地面受击滞空, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SHitWhirlpool.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_地面受击滞空, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SHitWhirlpool 空中受击滞空
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _空中受击滞空 ?? (_空中受击滞空 = new SHitWhirlpool(((UnrealObject)this).NativePtr + __PropertyOffset_空中受击滞空, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SHitWhirlpool.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_空中受击滞空, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SHitEffect.SHitEffect", ref _ScriptStructPtr));
	}

	public SHitEffect()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SHitEffect(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SHitEffect(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SHitEffect(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SHitEffect(Pointer, MemoryOwner);
	}
}
