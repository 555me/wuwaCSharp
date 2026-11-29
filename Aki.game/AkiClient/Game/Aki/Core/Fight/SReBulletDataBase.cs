using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Core.Fight;

[UnrealObjectPath("/Game/Aki/Core/Fight/SReBulletDataBase.SReBulletDataBase")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SReBulletDataBase : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Core/Fight/SReBulletDataBase.SReBulletDataBase";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_子弹形状;

	internal static int __PropertyOffset_初始大小;

	internal static int __PropertyOffset_特殊参数;

	private TMap<TEnumAsByte<EBulletBaseSpecificParam>, string>? _特殊参数;

	internal static int __PropertyOffset_出生位置基准;

	internal static int __PropertyOffset_攻击者黑板Key值;

	internal static int __PropertyOffset_出生位置偏移;

	internal static int __PropertyOffset_中心位置偏移;

	internal static int __PropertyOffset_出生位置随机;

	internal static int __PropertyOffset_初始旋转;

	internal static int __PropertyOffset_限制生成距离;

	internal static int __PropertyOffset_持续时间;

	internal static int __PropertyOffset_碰撞判定时长;

	internal static int __PropertyOffset_碰撞判定延迟;

	internal static int __PropertyOffset_命中判定类型;

	internal static int __PropertyOffset_命中判定类型预设;

	internal static int __PropertyOffset_命中判定Tag;

	internal static int __PropertyOffset_禁止命中Tag;

	internal static int __PropertyOffset_IsRandomVictim;

	internal static int __PropertyOffset_命中个数;

	internal static int __PropertyOffset_每个单位总作用次数;

	internal static int __PropertyOffset_总作用次数限制;

	internal static int __PropertyOffset_作用间隔;

	internal static int __PropertyOffset_作用间隔基于个体;

	internal static int __PropertyOffset_共享父子弹次数;

	internal static int __PropertyOffset_被击效果;

	internal static int __PropertyOffset_多被击效果;

	private TArray<FName>? _多被击效果;

	internal static int __PropertyOffset_弱点被击效果;

	internal static int __PropertyOffset_多弱点被击效果;

	private TArray<FName>? _多弱点被击效果;

	internal static int __PropertyOffset_子弹受击方向;

	internal static int __PropertyOffset_伤害ID;

	internal static int __PropertyOffset_多伤害ID;

	private TArray<long>? _多伤害ID;

	internal static int __PropertyOffset_子弹攻击方向;

	internal static int __PropertyOffset_技能结束是否销毁子弹;

	internal static int __PropertyOffset_子弹允许生成Tag;

	private FGameplayTagContainer? _子弹允许生成Tag;

	internal static int __PropertyOffset_子弹禁止生成Tag;

	private FGameplayTagContainer? _子弹禁止生成Tag;

	internal static int __PropertyOffset_是否持续碰撞;

	internal static int __PropertyOffset_是否贴地子弹;

	internal static int __PropertyOffset_是否贴水面;

	internal static int __PropertyOffset_不跟随移动平台;

	internal static int __PropertyOffset_不适配坡度;

	internal static int __PropertyOffset_贴地角度限制;

	internal static int __PropertyOffset_贴地探测距离;

	internal static int __PropertyOffset_网络同步类型;

	internal static int __PropertyOffset_子弹标签;

	internal static int __PropertyOffset_是否响应材质受击音效;

	internal static int __PropertyOffset_Debug显示子弹进度;

	internal static int __PropertyOffset_大范围子弹对场景物件生效;

	internal static int __PropertyOffset_命中实体类型;

	internal static int __PropertyOffset_大范围子弹检测方式;

	public unsafe TEnumAsByte<AkiClient.Game.Aki.Character.BaseCharacter.EBulletShape> 子弹形状
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<AkiClient.Game.Aki.Character.BaseCharacter.EBulletShape>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹形状));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹形状), value);
		}
	}

	public unsafe FVector 初始大小
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_初始大小));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_初始大小), value);
		}
	}

	public TMap<TEnumAsByte<EBulletBaseSpecificParam>, string> 特殊参数
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _特殊参数 ?? (_特殊参数 = new TMap<TEnumAsByte<EBulletBaseSpecificParam>, string>(((UnrealObject)this).NativePtr + __PropertyOffset_特殊参数, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EBulletBaseSpecificParam>, string>(特殊参数, value);
		}
	}

	public unsafe TEnumAsByte<EPositionStandard> 出生位置基准
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EPositionStandard>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_出生位置基准));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_出生位置基准), value);
		}
	}

	public unsafe string 攻击者黑板Key值
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_攻击者黑板Key值));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_攻击者黑板Key值), value);
		}
	}

	public unsafe FVector 出生位置偏移
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_出生位置偏移));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_出生位置偏移), value);
		}
	}

	public unsafe FVector 中心位置偏移
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_中心位置偏移));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_中心位置偏移), value);
		}
	}

	public unsafe FVector 出生位置随机
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_出生位置随机));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_出生位置随机), value);
		}
	}

	public unsafe FRotator 初始旋转
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_初始旋转));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_初始旋转), value);
		}
	}

	public unsafe FVector 限制生成距离
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_限制生成距离));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_限制生成距离), value);
		}
	}

	public unsafe float 持续时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_持续时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_持续时间) = value;
		}
	}

	public unsafe float 碰撞判定时长
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_碰撞判定时长);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_碰撞判定时长) = value;
		}
	}

	public unsafe float 碰撞判定延迟
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_碰撞判定延迟);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_碰撞判定延迟) = value;
		}
	}

	public unsafe TEnumAsByte<EHitType> 命中判定类型
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EHitType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_命中判定类型));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_命中判定类型), value);
		}
	}

	public TSoftObjectPtr<BulletCampType_C> 命中判定类型预设
	{
		get
		{
			return new TSoftObjectPtr<BulletCampType_C>(((UnrealObject)this).NativePtr + __PropertyOffset_命中判定类型预设, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_命中判定类型预设, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe FGameplayTag 命中判定Tag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_命中判定Tag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_命中判定Tag), value);
		}
	}

	public unsafe FGameplayTag 禁止命中Tag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_禁止命中Tag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_禁止命中Tag), value);
		}
	}

	public unsafe bool IsRandomVictim
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsRandomVictim);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsRandomVictim) = value;
		}
	}

	public unsafe int 命中个数
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_命中个数);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_命中个数) = value;
		}
	}

	public unsafe int 每个单位总作用次数
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_每个单位总作用次数);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_每个单位总作用次数) = value;
		}
	}

	public unsafe int 总作用次数限制
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_总作用次数限制);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_总作用次数限制) = value;
		}
	}

	public unsafe float 作用间隔
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_作用间隔);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_作用间隔) = value;
		}
	}

	public unsafe bool 作用间隔基于个体
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_作用间隔基于个体);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_作用间隔基于个体) = value;
		}
	}

	public unsafe bool 共享父子弹次数
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_共享父子弹次数);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_共享父子弹次数) = value;
		}
	}

	public unsafe FName 被击效果
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_被击效果));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_被击效果), value);
		}
	}

	public TArray<FName> 多被击效果
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _多被击效果 ?? (_多被击效果 = new TArray<FName>(((UnrealObject)this).NativePtr + __PropertyOffset_多被击效果, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<FName>(多被击效果, value);
		}
	}

	public unsafe FName 弱点被击效果
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_弱点被击效果));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_弱点被击效果), value);
		}
	}

	public TArray<FName> 多弱点被击效果
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _多弱点被击效果 ?? (_多弱点被击效果 = new TArray<FName>(((UnrealObject)this).NativePtr + __PropertyOffset_多弱点被击效果, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<FName>(多弱点被击效果, value);
		}
	}

	public unsafe TEnumAsByte<AkiClient.Game.Aki.Character.BaseCharacter.EBulletRelativeDir> 子弹受击方向
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<AkiClient.Game.Aki.Character.BaseCharacter.EBulletRelativeDir>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹受击方向));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹受击方向), value);
		}
	}

	public unsafe long 伤害ID
	{
		get
		{
			return *(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_伤害ID);
		}
		set
		{
			*(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_伤害ID) = value;
		}
	}

	public TArray<long> 多伤害ID
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _多伤害ID ?? (_多伤害ID = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_多伤害ID, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(多伤害ID, value);
		}
	}

	public unsafe FRotator 子弹攻击方向
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹攻击方向));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹攻击方向), value);
		}
	}

	public unsafe bool 技能结束是否销毁子弹
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_技能结束是否销毁子弹);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_技能结束是否销毁子弹) = value;
		}
	}

	public FGameplayTagContainer 子弹允许生成Tag
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _子弹允许生成Tag;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_子弹允许生成Tag, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FGameplayTagContainer val2 = val;
				_子弹允许生成Tag = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_子弹允许生成Tag, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public FGameplayTagContainer 子弹禁止生成Tag
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _子弹禁止生成Tag;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_子弹禁止生成Tag, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FGameplayTagContainer val2 = val;
				_子弹禁止生成Tag = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_子弹禁止生成Tag, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool 是否持续碰撞
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否持续碰撞);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否持续碰撞) = value;
		}
	}

	public unsafe bool 是否贴地子弹
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否贴地子弹);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否贴地子弹) = value;
		}
	}

	public unsafe bool 是否贴水面
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否贴水面);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否贴水面) = value;
		}
	}

	public unsafe bool 不跟随移动平台
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_不跟随移动平台);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_不跟随移动平台) = value;
		}
	}

	public unsafe bool 不适配坡度
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_不适配坡度);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_不适配坡度) = value;
		}
	}

	public unsafe float 贴地角度限制
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_贴地角度限制);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_贴地角度限制) = value;
		}
	}

	public unsafe float 贴地探测距离
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_贴地探测距离);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_贴地探测距离) = value;
		}
	}

	public unsafe TEnumAsByte<EBulletSyncType> 网络同步类型
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EBulletSyncType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_网络同步类型));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_网络同步类型), value);
		}
	}

	public unsafe FGameplayTag 子弹标签
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹标签));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹标签), value);
		}
	}

	public unsafe bool 是否响应材质受击音效
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否响应材质受击音效);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否响应材质受击音效) = value;
		}
	}

	public unsafe bool Debug显示子弹进度
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Debug显示子弹进度);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Debug显示子弹进度) = value;
		}
	}

	public unsafe bool 大范围子弹对场景物件生效
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_大范围子弹对场景物件生效);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_大范围子弹对场景物件生效) = value;
		}
	}

	public unsafe TEnumAsByte<EHitActorType> 命中实体类型
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EHitActorType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_命中实体类型));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_命中实体类型), value);
		}
	}

	public unsafe int 大范围子弹检测方式
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_大范围子弹检测方式);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_大范围子弹检测方式) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Core/Fight/SReBulletDataBase.SReBulletDataBase", ref _ScriptStructPtr));
	}

	public SReBulletDataBase()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SReBulletDataBase(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SReBulletDataBase(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SReBulletDataBase(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SReBulletDataBase(Pointer, MemoryOwner);
	}
}
