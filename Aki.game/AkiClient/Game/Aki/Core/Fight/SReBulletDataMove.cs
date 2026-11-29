using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Core.Fight;

[UnrealObjectPath("/Game/Aki/Core/Fight/SReBulletDataMove.SReBulletDataMove")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SReBulletDataMove : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Core/Fight/SReBulletDataMove.SReBulletDataMove";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_子弹跟随类型;

	internal static int __PropertyOffset_骨骼网格体名字;

	internal static int __PropertyOffset_骨骼名字;

	internal static int __PropertyOffset_是否锁定缩放;

	internal static int __PropertyOffset_技能结束解除跟随骨骼;

	internal static int __PropertyOffset_跟随骨骼限制旋转;

	internal static int __PropertyOffset_出生初速度方向基准;

	internal static int __PropertyOffset_出生初速度方向基准参数;

	internal static int __PropertyOffset_初速度仅Z轴朝向;

	internal static int __PropertyOffset_初速度偏移方向;

	internal static int __PropertyOffset_初速度方向随机;

	internal static int __PropertyOffset_初速度角度限制;

	private TMap<TEnumAsByte<EBulletBeginVelocityLimit>, float>? _初速度角度限制;

	internal static int __PropertyOffset_发射上下角度限制;

	internal static int __PropertyOffset_移动速度;

	internal static int __PropertyOffset_移动速度曲线;

	internal static int __PropertyOffset_运动轨迹类型;

	internal static int __PropertyOffset_运动轨迹参数数据;

	private TArray<FVector>? _运动轨迹参数数据;

	internal static int __PropertyOffset_运动轨迹参数曲线;

	private TArray<UCurveVector>? _运动轨迹参数曲线;

	internal static int __PropertyOffset_运动轨迹参数目标;

	internal static int __PropertyOffset_运动轨迹目标黑板Key值;

	internal static int __PropertyOffset_终点偏移基准朝向;

	internal static int __PropertyOffset_终点偏移;

	internal static int __PropertyOffset_运动轨迹目标骨骼;

	internal static int __PropertyOffset_DestroyOnReachDest;

	public unsafe TEnumAsByte<EBulletFollowType> 子弹跟随类型
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EBulletFollowType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹跟随类型));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹跟随类型), value);
		}
	}

	public unsafe string 骨骼网格体名字
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_骨骼网格体名字));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_骨骼网格体名字), value);
		}
	}

	public unsafe FName 骨骼名字
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_骨骼名字));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_骨骼名字), value);
		}
	}

	public unsafe bool 是否锁定缩放
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否锁定缩放);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否锁定缩放) = value;
		}
	}

	public unsafe bool 技能结束解除跟随骨骼
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_技能结束解除跟随骨骼);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_技能结束解除跟随骨骼) = value;
		}
	}

	public unsafe FVector 跟随骨骼限制旋转
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_跟随骨骼限制旋转));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_跟随骨骼限制旋转), value);
		}
	}

	public unsafe TEnumAsByte<EInitialVelocityDirection> 出生初速度方向基准
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EInitialVelocityDirection>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_出生初速度方向基准));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_出生初速度方向基准), value);
		}
	}

	public unsafe string 出生初速度方向基准参数
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_出生初速度方向基准参数));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_出生初速度方向基准参数), value);
		}
	}

	public unsafe bool 初速度仅Z轴朝向
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_初速度仅Z轴朝向);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_初速度仅Z轴朝向) = value;
		}
	}

	public unsafe FRotator 初速度偏移方向
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_初速度偏移方向));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_初速度偏移方向), value);
		}
	}

	public unsafe FVector 初速度方向随机
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_初速度方向随机));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_初速度方向随机), value);
		}
	}

	public TMap<TEnumAsByte<EBulletBeginVelocityLimit>, float> 初速度角度限制
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _初速度角度限制 ?? (_初速度角度限制 = new TMap<TEnumAsByte<EBulletBeginVelocityLimit>, float>(((UnrealObject)this).NativePtr + __PropertyOffset_初速度角度限制, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EBulletBeginVelocityLimit>, float>(初速度角度限制, value);
		}
	}

	public unsafe float 发射上下角度限制
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_发射上下角度限制);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_发射上下角度限制) = value;
		}
	}

	public unsafe float 移动速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_移动速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_移动速度) = value;
		}
	}

	public unsafe UCurveFloat? 移动速度曲线
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_移动速度曲线));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_移动速度曲线), (IUnrealUObject)(object)value);
		}
	}

	public unsafe TEnumAsByte<EMoveTrajectory> 运动轨迹类型
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EMoveTrajectory>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_运动轨迹类型));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_运动轨迹类型), value);
		}
	}

	public TArray<FVector> 运动轨迹参数数据
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _运动轨迹参数数据 ?? (_运动轨迹参数数据 = new TArray<FVector>(((UnrealObject)this).NativePtr + __PropertyOffset_运动轨迹参数数据, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<FVector>(运动轨迹参数数据, value);
		}
	}

	public TArray<UCurveVector> 运动轨迹参数曲线
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _运动轨迹参数曲线 ?? (_运动轨迹参数曲线 = new TArray<UCurveVector>(((UnrealObject)this).NativePtr + __PropertyOffset_运动轨迹参数曲线, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<UCurveVector>(运动轨迹参数曲线, value);
		}
	}

	public unsafe TEnumAsByte<EBulletTarget> 运动轨迹参数目标
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EBulletTarget>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_运动轨迹参数目标));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_运动轨迹参数目标), value);
		}
	}

	public unsafe string 运动轨迹目标黑板Key值
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_运动轨迹目标黑板Key值));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_运动轨迹目标黑板Key值), value);
		}
	}

	public unsafe TEnumAsByte<EBulletDestOffset> 终点偏移基准朝向
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EBulletDestOffset>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_终点偏移基准朝向));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_终点偏移基准朝向), value);
		}
	}

	public unsafe FVector 终点偏移
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_终点偏移));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_终点偏移), value);
		}
	}

	public unsafe string 运动轨迹目标骨骼
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_运动轨迹目标骨骼));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_运动轨迹目标骨骼), value);
		}
	}

	public unsafe bool DestroyOnReachDest
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DestroyOnReachDest);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DestroyOnReachDest) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Core/Fight/SReBulletDataMove.SReBulletDataMove", ref _ScriptStructPtr));
	}

	public SReBulletDataMove()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SReBulletDataMove(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SReBulletDataMove(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SReBulletDataMove(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SReBulletDataMove(Pointer, MemoryOwner);
	}
}
