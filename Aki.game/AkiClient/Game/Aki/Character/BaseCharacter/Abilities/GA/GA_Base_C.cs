using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.CreatureTools;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using AkiClient.Game.Aki.UI.Manager;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Abilities.GA;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Abilities/GA/GA_Base.GA_Base_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class GA_Base_C : UBaseGameplayAbility, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __异步使用技能_FunctionParams
	{
		[FieldOffset(0)]
		public nint 释放者;

		[FieldOffset(8)]
		public FName 技能ID;

		[FieldOffset(24)]
		public nint 技能目标;

		[FieldOffset(32)]
		public FName Socket;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __获取随机召唤物_FunctionParams
	{
		[FieldOffset(0)]
		public int 召唤者;

		[FieldOffset(4)]
		public int Index;

		[FieldOffset(8)]
		public int 实体Id;
	}

	[StructLayout(LayoutKind.Explicit, Size = 96)]
	protected ref struct __随机召唤_FunctionParams
	{
		[FieldOffset(0)]
		public int 召唤者Id;

		[FieldOffset(4)]
		public int Index;

		[FieldOffset(16)]
		public FTransformDouble Transform;

		[FieldOffset(80)]
		public int SkillId;

		[FieldOffset(84)]
		public bool IsVisivle;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __Apply_Buff_with_Level_FunctionParams
	{
		[FieldOffset(0)]
		public long buffId;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __AddTag_FunctionParams
	{
		[FieldOffset(0)]
		public FGameplayTag tag;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __RemoveTag_FunctionParams
	{
		[FieldOffset(0)]
		public FGameplayTag tag;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __RemoveBuff_FunctionParams
	{
		[FieldOffset(0)]
		public long buffId;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __伴生物获取召唤者对象_FunctionParams
	{
		[FieldOffset(0)]
		public nint 对象;

		[FieldOffset(8)]
		public bool 是否找到对象;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __设置角色地面移动_FunctionParams
	{
		[FieldOffset(0)]
		public nint 角色;

		[FieldOffset(8)]
		public FVector Velocity;

		[FieldOffset(20)]
		public float DeltaSeconds;

		[FieldOffset(24)]
		public FString context;
	}

	[StructLayout(LayoutKind.Explicit, Size = 72)]
	protected ref struct __设置角色传送_FunctionParams
	{
		[FieldOffset(0)]
		public nint 角色;

		[FieldOffset(8)]
		public FVectorDouble location;

		[FieldOffset(32)]
		public FRotator Rotator;

		[FieldOffset(48)]
		public FString context;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __叠加角色世界位置_FunctionParams
	{
		[FieldOffset(0)]
		public nint 角色;

		[FieldOffset(8)]
		public FVectorDouble location;

		[FieldOffset(32)]
		public bool sweep;

		[FieldOffset(33)]
		public bool teleport;

		[FieldOffset(40)]
		public FString context;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __叠加角色世界旋转_FunctionParams
	{
		[FieldOffset(0)]
		public nint 角色;

		[FieldOffset(8)]
		public FRotator rotation;

		[FieldOffset(20)]
		public bool sweep;

		[FieldOffset(21)]
		public bool teleport;

		[FieldOffset(24)]
		public FString context;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __设置角色位置和旋转_FunctionParams
	{
		[FieldOffset(0)]
		public nint 角色;

		[FieldOffset(8)]
		public FVectorDouble location;

		[FieldOffset(32)]
		public FRotator rotation;

		[FieldOffset(44)]
		public bool sweep;

		[FieldOffset(48)]
		public FString context;
	}

	[StructLayout(LayoutKind.Explicit, Size = 544)]
	protected ref struct __设置角色变换_FunctionParams
	{
		[FieldOffset(0)]
		public nint 角色;

		[FieldOffset(16)]
		public FTransformDouble Transform;

		[FieldOffset(80)]
		public bool sweep;

		[FieldOffset(88)]
		public FString context;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __设置角色旋转_FunctionParams
	{
		[FieldOffset(0)]
		public nint 角色;

		[FieldOffset(8)]
		public FRotator rotation;

		[FieldOffset(20)]
		public bool sweep;

		[FieldOffset(24)]
		public FString context;

		[FieldOffset(40)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 120)]
	protected ref struct __设置角色位置_FunctionParams
	{
		[FieldOffset(0)]
		public nint 角色;

		[FieldOffset(8)]
		public FVectorDouble location;

		[FieldOffset(32)]
		public bool sweep;

		[FieldOffset(33)]
		public bool teleport;

		[FieldOffset(40)]
		public FString context;

		[FieldOffset(56)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __设置角色Pawn通道碰撞响应_FunctionParams
	{
		[FieldOffset(0)]
		public nint 角色;

		[FieldOffset(8)]
		public TEnumAsByte<EPawnChannel> pawnChannel;

		[FieldOffset(9)]
		public TEnumAsByte<ECollisionResponse> newResponse;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __给对象移除标签_FunctionParams
	{
		[FieldOffset(0)]
		public nint Target;

		[FieldOffset(8)]
		public FGameplayTag tag;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __给对象添加标签_FunctionParams
	{
		[FieldOffset(0)]
		public nint Target;

		[FieldOffset(8)]
		public FGameplayTag tag;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __设置子弹目标_FunctionParams
	{
		[FieldOffset(0)]
		public nint Attacker;

		[FieldOffset(8)]
		public FString Key;

		[FieldOffset(24)]
		public int TargetId;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __修改材质效果_FunctionParams
	{
		[FieldOffset(0)]
		public FScriptInterface Entity;

		[FieldOffset(16)]
		public bool IsGroup;

		[FieldOffset(24)]
		public nint 材质效果;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __设置黑板Rotator_FunctionParams
	{
		[FieldOffset(0)]
		public nint 角色;

		[FieldOffset(8)]
		public FString key;

		[FieldOffset(24)]
		public FRotator 值;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __进入瞄准模式_FunctionParams
	{
		[FieldOffset(0)]
		public bool 瞄准键进入;

		[FieldOffset(1)]
		public TEnumAsByte<EAimViewState> 瞄准镜头类型;

		[FieldOffset(2)]
		public bool isWalk;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1800)]
	protected ref struct __对圆柱体类型的合法点检测_FunctionParams
	{
		[FieldOffset(0)]
		public float 施法者半高;

		[FieldOffset(4)]
		public float 施法者半径;

		[FieldOffset(8)]
		public float 目标半高;

		[FieldOffset(12)]
		public float 目标半径;

		[FieldOffset(16)]
		public FVectorDouble 起点;

		[FieldOffset(40)]
		public FVectorDouble 终点;

		[FieldOffset(64)]
		public FVectorDouble 合法点;
	}

	[StructLayout(LayoutKind.Explicit, Size = 376)]
	protected ref struct __获取目标正后方的合法点_FunctionParams
	{
		[FieldOffset(0)]
		public nint 目标Actor;

		[FieldOffset(8)]
		public float 向后距离;

		[FieldOffset(16)]
		public FVectorDouble 合法点;

		[FieldOffset(40)]
		public bool 碰撞挤压;
	}

	[StructLayout(LayoutKind.Explicit, Size = 224)]
	protected ref struct __获取目标到终点的合法点_FunctionParams
	{
		[FieldOffset(0)]
		public nint 目标Actor;

		[FieldOffset(8)]
		public FVectorDouble 终点;

		[FieldOffset(32)]
		public FVectorDouble 合法点;

		[FieldOffset(56)]
		public bool 碰撞挤压;
	}

	[StructLayout(LayoutKind.Explicit, Size = 296)]
	protected ref struct __通过角度获取目标附近的合法点_FunctionParams
	{
		[FieldOffset(0)]
		public nint 目标Actor;

		[FieldOffset(8)]
		public float 旋转;

		[FieldOffset(12)]
		public float 仰角;

		[FieldOffset(16)]
		public float 长度;

		[FieldOffset(24)]
		public FVectorDouble 合法点;

		[FieldOffset(48)]
		public bool 碰撞挤压;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __设置接收同打断等级打断_FunctionParams
	{
		[FieldOffset(0)]
		public bool skillAcceptInput;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __修改当前技能打断等级_FunctionParams
	{
		[FieldOffset(0)]
		public float priority;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __移除召唤物_FunctionParams
	{
		[FieldOffset(0)]
		public int 召唤者ID;

		[FieldOffset(4)]
		public int 移除召唤物ID;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __根据子弹实体ID销毁子弹_FunctionParams
	{
		[FieldOffset(0)]
		public int 子弹ID;

		[FieldOffset(4)]
		public bool isSummonChildBullet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __获取角色ID_FunctionParams
	{
		[FieldOffset(0)]
		public nint 目标;

		[FieldOffset(8)]
		public float RoleID;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __获取游戏事件管理器_FunctionParams
	{
		[FieldOffset(0)]
		public nint 事件管理器;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __获取黑板String_FunctionParams
	{
		[FieldOffset(0)]
		public nint 角色;

		[FieldOffset(8)]
		public FString Key;

		[FieldOffset(24)]
		public FString String;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __设置黑板String_FunctionParams
	{
		[FieldOffset(0)]
		public nint 角色;

		[FieldOffset(8)]
		public FString Key;

		[FieldOffset(24)]
		public FString 值;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __子弹冻结_FunctionParams
	{
		[FieldOffset(0)]
		public FString 子弹Id;

		[FieldOffset(16)]
		public float 冻结时间;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __获取当前GA的技能数据名_FunctionParams
	{
		[FieldOffset(0)]
		public FString 当前技能数据名;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __获取当前操作角色Actor_FunctionParams
	{
		[FieldOffset(0)]
		public nint 当前角色;
	}

	[StructLayout(LayoutKind.Explicit, Size = 72)]
	protected ref struct __设置黑板Vector_FunctionParams
	{
		[FieldOffset(0)]
		public nint 角色;

		[FieldOffset(8)]
		public FString key;

		[FieldOffset(24)]
		public FVectorDouble 值;
	}

	[StructLayout(LayoutKind.Explicit, Size = 96)]
	protected ref struct __获取黑板Vector_FunctionParams
	{
		[FieldOffset(0)]
		public nint 角色;

		[FieldOffset(8)]
		public FString key;

		[FieldOffset(24)]
		public FVectorDouble 值;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __设置黑板EntityId_FunctionParams
	{
		[FieldOffset(0)]
		public nint 角色;

		[FieldOffset(8)]
		public FString key;

		[FieldOffset(24)]
		public int 值;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __获取黑板EntityId_FunctionParams
	{
		[FieldOffset(0)]
		public nint 角色;

		[FieldOffset(8)]
		public FString key;

		[FieldOffset(24)]
		public int 值;
	}

	[StructLayout(LayoutKind.Explicit, Size = 136)]
	protected ref struct __查询特定子弹数量_FunctionParams
	{
		[FieldOffset(0)]
		public FName 子弹名字;

		[FieldOffset(12)]
		public int 子弹数量;
	}

	[StructLayout(LayoutKind.Explicit, Size = 544)]
	protected ref struct __获取当前技能攻速_FunctionParams
	{
		[FieldOffset(0)]
		public float SpeedRatio;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __通过ID获取对象Buff层数_FunctionParams
	{
		[FieldOffset(0)]
		public long buffId;

		[FieldOffset(8)]
		public bool enforceOnGoingCheck;

		[FieldOffset(12)]
		public int 层数;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __施法者移除标签_FunctionParams
	{
		[FieldOffset(0)]
		public FGameplayTag tag;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __施法者添加标签_FunctionParams
	{
		[FieldOffset(0)]
		public FGameplayTag Tag;
	}

	[StructLayout(LayoutKind.Explicit, Size = 128)]
	protected ref struct __创建并播放特效_FunctionParams
	{
		[FieldOffset(0)]
		public nint DA文件名;

		[FieldOffset(16)]
		public FTransformDouble transform;

		[FieldOffset(80)]
		public bool AttachToCharacter;

		[FieldOffset(84)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 104)]
	protected ref struct __获取两者距离_FunctionParams
	{
		[FieldOffset(0)]
		public nint 目标A;

		[FieldOffset(8)]
		public nint 目标B;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __发送事件_FunctionParams
	{
		[FieldOffset(0)]
		public nint 发送目标;

		[FieldOffset(8)]
		public FGameplayTag 事件Tag;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __结束异步任务_FunctionParams
	{
		[FieldOffset(0)]
		public nint 任务;

		[FieldOffset(8)]
		public bool 有效;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __设置当前技能打断等级_FunctionParams
	{
		[FieldOffset(0)]
		public int 打断等级;
	}

	[StructLayout(LayoutKind.Explicit, Size = 448)]
	protected ref struct __获取地面坐标点_FunctionParams
	{
		[FieldOffset(0)]
		public FVectorDouble 指定点;

		[FieldOffset(24)]
		public float 深度;

		[FieldOffset(32)]
		public FVectorDouble 地面坐标;

		[FieldOffset(56)]
		public bool 是否存在;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __获取目标Tag层数_FunctionParams
	{
		[FieldOffset(0)]
		public nint 目标;

		[FieldOffset(8)]
		public FGameplayTag Tag;

		[FieldOffset(20)]
		public int 层数;
	}

	[StructLayout(LayoutKind.Explicit, Size = 200)]
	protected ref struct __销毁特定子弹_FunctionParams
	{
		[FieldOffset(0)]
		public FName 子弹名字;

		[FieldOffset(12)]
		public bool 是否召唤子子弹;
	}

	[StructLayout(LayoutKind.Explicit, Size = 144)]
	protected ref struct __面向目标_FunctionParams
	{
		[FieldOffset(0)]
		public nint 目标;

		[FieldOffset(8)]
		public nint 面向目标;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __设置技能目标_FunctionParams
	{
		[FieldOffset(0)]
		public nint SkillTarget;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __获取黑板指定Key值关联对象_FunctionParams
	{
		[FieldOffset(0)]
		public nint 角色;

		[FieldOffset(8)]
		public FString key;

		[FieldOffset(24)]
		public nint 对象;

		[FieldOffset(32)]
		public bool 是否找到对象;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __根据实体ID获取对象_FunctionParams
	{
		[FieldOffset(0)]
		public int 实体ID;

		[FieldOffset(8)]
		public nint 对象;

		[FieldOffset(16)]
		public bool 是否找到对象;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __获取实体ID_FunctionParams
	{
		[FieldOffset(0)]
		public nint 对象;

		[FieldOffset(8)]
		public int 实体ID;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __设置黑板Long_FunctionParams
	{
		[FieldOffset(0)]
		public nint 角色;

		[FieldOffset(8)]
		public FString key;

		[FieldOffset(24)]
		public long 值;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __获取黑板Long_FunctionParams
	{
		[FieldOffset(0)]
		public nint 角色;

		[FieldOffset(8)]
		public FString key;

		[FieldOffset(24)]
		public long 值;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __设置黑板Int_FunctionParams
	{
		[FieldOffset(0)]
		public nint 角色;

		[FieldOffset(8)]
		public FString key;

		[FieldOffset(24)]
		public int 值;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __获取黑板_Int_FunctionParams
	{
		[FieldOffset(0)]
		public nint 角色;

		[FieldOffset(8)]
		public FString key;

		[FieldOffset(24)]
		public int 值;
	}

	[StructLayout(LayoutKind.Explicit, Size = 3)]
	protected ref struct __是否联网_FunctionParams
	{
		[FieldOffset(0)]
		public bool 联网;
	}

	[StructLayout(LayoutKind.Explicit, Size = 128)]
	protected ref struct __召唤_FunctionParams
	{
		[FieldOffset(0)]
		public int 配置表ID;

		[FieldOffset(16)]
		public FTransformDouble 出生位置;

		[FieldOffset(80)]
		public bool 是否成功;

		[FieldOffset(88)]
		public nint 召唤物;

		[FieldOffset(96)]
		public int 实体ID;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __使用技能_FunctionParams
	{
		[FieldOffset(0)]
		public nint 释放者;

		[FieldOffset(8)]
		public FName 技能ID;

		[FieldOffset(24)]
		public nint 技能目标;

		[FieldOffset(32)]
		public FName Socket;

		[FieldOffset(44)]
		public bool 是否成功释放;
	}

	[StructLayout(LayoutKind.Explicit, Size = 144)]
	protected ref struct __创建子弹_FunctionParams
	{
		[FieldOffset(0)]
		public nint 施法者;

		[FieldOffset(8)]
		public FString 子弹ID;

		[FieldOffset(32)]
		public FTransformDouble 初始变换;

		[FieldOffset(96)]
		public FVectorDouble 目标点;

		[FieldOffset(120)]
		public FString 追踪目标骨骼;

		[FieldOffset(136)]
		public int 子弹;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __设置材质效果_FunctionParams
	{
		[FieldOffset(0)]
		public nint 设置对象;

		[FieldOffset(8)]
		public nint 材质配置;

		[FieldOffset(16)]
		public int Handle;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __通过_ID移除目标Buff_FunctionParams
	{
		[FieldOffset(0)]
		public long BuffId;

		[FieldOffset(8)]
		public int 移除层数;

		[FieldOffset(16)]
		public nint 目标;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __获取Current属性值_FunctionParams
	{
		[FieldOffset(0)]
		public nint 目标;

		[FieldOffset(8)]
		public int 属性id;

		[FieldOffset(12)]
		public float 属性值;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __获取Base属性值_FunctionParams
	{
		[FieldOffset(0)]
		public nint 目标;

		[FieldOffset(8)]
		public int 属性id;

		[FieldOffset(12)]
		public float 属性值;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __通过_ID给对象添加Buff_FunctionParams
	{
		[FieldOffset(0)]
		public nint Buff对象;

		[FieldOffset(8)]
		public long BuffId;

		[FieldOffset(16)]
		public int Buff层数;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __通过Tag移除自身Buff_FunctionParams
	{
		[FieldOffset(0)]
		public FGameplayTag tag;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __设置通道的碰撞响应_FunctionParams
	{
		[FieldOffset(0)]
		public nint 目标;

		[FieldOffset(8)]
		public TEnumAsByte<ECollisionChannel> Channel;

		[FieldOffset(9)]
		public TEnumAsByte<ECollisionResponse> NewResponse;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __设置强制速度_FunctionParams
	{
		[FieldOffset(0)]
		public FVectorDouble 速度;
	}

	[StructLayout(LayoutKind.Explicit, Size = 104)]
	protected ref struct __是否拥有任意标签_FunctionParams
	{
		[FieldOffset(0)]
		public nint 目标;

		[FieldOffset(8)]
		public byte 标签;

		[FieldOffset(40)]
		public bool 是否存在;
	}

	[StructLayout(LayoutKind.Explicit, Size = 96)]
	protected ref struct __获取技能目标距离_FunctionParams
	{
		[FieldOffset(0)]
		public bool 平面2D;

		[FieldOffset(4)]
		public float 距离;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __获取技能目标_FunctionParams
	{
		[FieldOffset(0)]
		public nint 目标;

		[FieldOffset(8)]
		public nint 技能目标;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __获取AbilitySystemComponent_FunctionParams
	{
		[FieldOffset(0)]
		public nint AbilitySystemComponent;
	}

	[StructLayout(LayoutKind.Explicit, Size = 520)]
	protected ref struct __获取技能标签_FunctionParams
	{
		[FieldOffset(0)]
		public byte 技能标签;
	}

	[StructLayout(LayoutKind.Explicit, Size = 72)]
	protected ref struct __获取技能所有动画_FunctionParams
	{
		[FieldOffset(0)]
		public byte 技能动画数组;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1048)]
	protected ref struct __获取技能动画_FunctionParams
	{
		[FieldOffset(0)]
		public int 编号;

		[FieldOffset(8)]
		public nint 动画;
	}

	[StructLayout(LayoutKind.Explicit, Size = 504)]
	protected ref struct __获取当前技能配置_FunctionParams
	{
		[FieldOffset(0)]
		public byte 当前技能数据;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __获取当前技能配置Id_FunctionParams
	{
		[FieldOffset(0)]
		public FString 当前技能数据名;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __获取施法单位EntityId_FunctionParams
	{
		[FieldOffset(0)]
		public int EntityId;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __获取施法载具_FunctionParams
	{
		[FieldOffset(0)]
		public nint 施法载具;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __获取施法者_FunctionParams
	{
		[FieldOffset(0)]
		public nint 施法者;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __K2_OnEndAbility_FunctionParams
	{
		[FieldOffset(0)]
		public bool bWasCancelled;
	}

	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/Abilities/GA/GA_Base.GA_Base_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_当前技能数据;

	private SSkillInfo? _当前技能数据;

	internal static int __PropertyOffset_当前技能数据名;

	internal static int __PropertyOffset_SkillId;

	private static nint __异步使用技能_NativeFunctionPtr;

	private static nint __获取随机召唤物_NativeFunctionPtr;

	private static nint __随机召唤_NativeFunctionPtr;

	private static nint __Apply_Buff_with_Level_NativeFunctionPtr;

	private static nint __AddTag_NativeFunctionPtr;

	private static nint __RemoveTag_NativeFunctionPtr;

	private static nint __RemoveBuff_NativeFunctionPtr;

	private static nint __伴生物获取召唤者对象_NativeFunctionPtr;

	private static nint __设置角色地面移动_NativeFunctionPtr;

	private static nint __设置角色传送_NativeFunctionPtr;

	private static nint __叠加角色世界位置_NativeFunctionPtr;

	private static nint __叠加角色世界旋转_NativeFunctionPtr;

	private static nint __设置角色位置和旋转_NativeFunctionPtr;

	private static nint __设置角色变换_NativeFunctionPtr;

	private static nint __设置角色旋转_NativeFunctionPtr;

	private static nint __设置角色位置_NativeFunctionPtr;

	private static nint __设置角色Pawn通道碰撞响应_NativeFunctionPtr;

	private static nint __给对象移除标签_NativeFunctionPtr;

	private static nint __给对象添加标签_NativeFunctionPtr;

	private static nint __设置子弹目标_NativeFunctionPtr;

	private static nint __生成特效_NativeFunctionPtr;

	private static nint __修改材质效果_NativeFunctionPtr;

	private static nint __设置黑板Rotator_NativeFunctionPtr;

	private static nint __退出瞄准模式_NativeFunctionPtr;

	private static nint __进入瞄准模式_NativeFunctionPtr;

	private static nint __对圆柱体类型的合法点检测_NativeFunctionPtr;

	private static nint __获取目标正后方的合法点_NativeFunctionPtr;

	private static nint __获取目标到终点的合法点_NativeFunctionPtr;

	private static nint __通过角度获取目标附近的合法点_NativeFunctionPtr;

	private static nint __设置接收同打断等级打断_NativeFunctionPtr;

	private static nint __修改当前技能打断等级_NativeFunctionPtr;

	private static nint __移除召唤物_NativeFunctionPtr;

	private static nint __根据子弹实体ID销毁子弹_NativeFunctionPtr;

	private static nint __获取角色ID_NativeFunctionPtr;

	private static nint __获取游戏事件管理器_NativeFunctionPtr;

	private static nint __获取黑板String_NativeFunctionPtr;

	private static nint __设置黑板String_NativeFunctionPtr;

	private static nint __子弹冻结_NativeFunctionPtr;

	private static nint __获取当前GA的技能数据名_NativeFunctionPtr;

	private static nint __获取当前操作角色Actor_NativeFunctionPtr;

	private static nint __设置黑板Vector_NativeFunctionPtr;

	private static nint __获取黑板Vector_NativeFunctionPtr;

	private static nint __设置黑板EntityId_NativeFunctionPtr;

	private static nint __获取黑板EntityId_NativeFunctionPtr;

	private static nint __查询特定子弹数量_NativeFunctionPtr;

	private static nint __获取当前技能攻速_NativeFunctionPtr;

	private static nint __通过ID获取对象Buff层数_NativeFunctionPtr;

	private static nint __施法者移除标签_NativeFunctionPtr;

	private static nint __施法者添加标签_NativeFunctionPtr;

	private static nint __创建并播放特效_NativeFunctionPtr;

	private static nint __获取两者距离_NativeFunctionPtr;

	private static nint __发送事件_NativeFunctionPtr;

	private static nint __结束异步任务_NativeFunctionPtr;

	private static nint __设置当前技能打断等级_NativeFunctionPtr;

	private static nint __获取地面坐标点_NativeFunctionPtr;

	private static nint __获取目标Tag层数_NativeFunctionPtr;

	private static nint __销毁特定子弹_NativeFunctionPtr;

	private static nint __面向目标_NativeFunctionPtr;

	private static nint __设置技能目标_NativeFunctionPtr;

	private static nint __获取黑板指定Key值关联对象_NativeFunctionPtr;

	private static nint __根据实体ID获取对象_NativeFunctionPtr;

	private static nint __获取实体ID_NativeFunctionPtr;

	private static nint __设置黑板Long_NativeFunctionPtr;

	private static nint __获取黑板Long_NativeFunctionPtr;

	private static nint __设置黑板Int_NativeFunctionPtr;

	private static nint __获取黑板_Int_NativeFunctionPtr;

	private static nint __是否联网_NativeFunctionPtr;

	private static nint __召唤_NativeFunctionPtr;

	private static nint __使用技能_NativeFunctionPtr;

	private static nint __创建子弹_NativeFunctionPtr;

	private static nint __设置材质效果_NativeFunctionPtr;

	private static nint __通过_ID移除目标Buff_NativeFunctionPtr;

	private static nint __获取Current属性值_NativeFunctionPtr;

	private static nint __获取Base属性值_NativeFunctionPtr;

	private static nint __通过_ID给对象添加Buff_NativeFunctionPtr;

	private static nint __通过Tag移除自身Buff_NativeFunctionPtr;

	private static nint __设置通道的碰撞响应_NativeFunctionPtr;

	private static nint __设置强制速度_NativeFunctionPtr;

	private static nint __是否拥有任意标签_NativeFunctionPtr;

	private static nint __获取技能目标距离_NativeFunctionPtr;

	private static nint __获取技能目标_NativeFunctionPtr;

	private static nint __获取AbilitySystemComponent_NativeFunctionPtr;

	private static nint __获取技能标签_NativeFunctionPtr;

	private static nint __获取技能所有动画_NativeFunctionPtr;

	private static nint __获取技能动画_NativeFunctionPtr;

	private static nint __获取当前技能配置_NativeFunctionPtr;

	private static nint __获取当前技能配置Id_NativeFunctionPtr;

	private static nint __获取施法单位EntityId_NativeFunctionPtr;

	private static nint __获取施法载具_NativeFunctionPtr;

	private static nint __获取施法者_NativeFunctionPtr;

	private static nint __K2_ActivateAbility_NativeFunctionPtr;

	private static nint __K2_OnEndAbility_NativeFunctionPtr;

	public SSkillInfo 当前技能数据
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _当前技能数据 ?? (_当前技能数据 = new SSkillInfo(((UnrealObject)this).NativePtr + __PropertyOffset_当前技能数据, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SSkillInfo.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_当前技能数据, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe string 当前技能数据名
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_当前技能数据名));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_当前技能数据名), value);
		}
	}

	public unsafe int SkillId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillId) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/BaseCharacter/Abilities/GA/GA_Base.GA_Base_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public GA_Base_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public GA_Base_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void 异步使用技能(TsBaseCharacter? 释放者, FName 技能ID, AActor? 技能目标, FName Socket)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		__异步使用技能_FunctionParams* ptr = (__异步使用技能_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__异步使用技能_NativeFunctionPtr), (void*)ptr, 1);
		ptr->释放者 = ((释放者 != null) ? ((UnrealObject)释放者).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->技能ID, 技能ID);
		ptr->技能目标 = ((技能目标 != null) ? ((UnrealObject)技能目标).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->Socket, Socket);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __异步使用技能_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 获取随机召唤物(int 召唤者, int Index, ref int 实体Id)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__获取随机召唤物_FunctionParams* ptr = (__获取随机召唤物_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取随机召唤物_NativeFunctionPtr), (void*)ptr, 1);
		ptr->召唤者 = 召唤者;
		ptr->Index = Index;
		ptr->实体Id = 实体Id;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __获取随机召唤物_NativeFunctionPtr, (void*)ptr);
		实体Id = ptr->实体Id;
	}

	[SkipLocalsInit]
	public unsafe virtual void 随机召唤(int 召唤者Id, int Index, FTransformDouble Transform, int SkillId, bool IsVisivle)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		__随机召唤_FunctionParams* ptr = (__随机召唤_FunctionParams*)(((long)stackalloc byte[111] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__随机召唤_NativeFunctionPtr), (void*)ptr, 1);
		ptr->召唤者Id = 召唤者Id;
		ptr->Index = Index;
		Unsafe.Write(&ptr->Transform, Transform);
		ptr->SkillId = SkillId;
		ptr->IsVisivle = IsVisivle;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __随机召唤_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void Apply_Buff_with_Level(long buffId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__Apply_Buff_with_Level_FunctionParams* ptr = (__Apply_Buff_with_Level_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Apply_Buff_with_Level_NativeFunctionPtr), (void*)ptr, 1);
		ptr->buffId = buffId;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Apply_Buff_with_Level_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void AddTag(FGameplayTag tag)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__AddTag_FunctionParams* ptr = (__AddTag_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__AddTag_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->tag, tag);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __AddTag_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void RemoveTag(FGameplayTag tag)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__RemoveTag_FunctionParams* ptr = (__RemoveTag_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__RemoveTag_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->tag, tag);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __RemoveTag_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void RemoveBuff(long buffId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__RemoveBuff_FunctionParams* ptr = (__RemoveBuff_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__RemoveBuff_NativeFunctionPtr), (void*)ptr, 1);
		ptr->buffId = buffId;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __RemoveBuff_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 伴生物获取召唤者对象(ref TsBaseCharacter? 对象, ref bool 是否找到对象)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__伴生物获取召唤者对象_FunctionParams* ptr = (__伴生物获取召唤者对象_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__伴生物获取召唤者对象_NativeFunctionPtr), (void*)ptr, 1);
		TsBaseCharacter? obj = 对象;
		ptr->对象 = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		ptr->是否找到对象 = 是否找到对象;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __伴生物获取召唤者对象_NativeFunctionPtr, (void*)ptr);
		对象 = BuiltinUtils.GetOrCreateUObjectByNativePointer<TsBaseCharacter>(ptr->对象);
		是否找到对象 = ptr->是否找到对象;
	}

	[SkipLocalsInit]
	public unsafe virtual void 设置角色地面移动(TsBaseCharacter? 角色, FVector Velocity, float DeltaSeconds, string context)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		__设置角色地面移动_FunctionParams* ptr = (__设置角色地面移动_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__设置角色地面移动_NativeFunctionPtr), (void*)ptr, 1);
		ptr->角色 = ((角色 != null) ? ((UnrealObject)角色).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->Velocity, Velocity);
		ptr->DeltaSeconds = DeltaSeconds;
		FString.CopyFrom((void*)(&ptr->context), context);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __设置角色地面移动_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__设置角色地面移动_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 设置角色传送(TsBaseCharacter? 角色, FVectorDouble location, FRotator Rotator, string context)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		__设置角色传送_FunctionParams* ptr = (__设置角色传送_FunctionParams*)(((long)stackalloc byte[87] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__设置角色传送_NativeFunctionPtr), (void*)ptr, 1);
		ptr->角色 = ((角色 != null) ? ((UnrealObject)角色).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->location, location);
		Unsafe.Write(&ptr->Rotator, Rotator);
		FString.CopyFrom((void*)(&ptr->context), context);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __设置角色传送_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__设置角色传送_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 叠加角色世界位置(TsBaseCharacter? 角色, FVectorDouble location, bool sweep, bool teleport, string context)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		__叠加角色世界位置_FunctionParams* ptr = (__叠加角色世界位置_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__叠加角色世界位置_NativeFunctionPtr), (void*)ptr, 1);
		ptr->角色 = ((角色 != null) ? ((UnrealObject)角色).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->location, location);
		ptr->sweep = sweep;
		ptr->teleport = teleport;
		FString.CopyFrom((void*)(&ptr->context), context);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __叠加角色世界位置_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__叠加角色世界位置_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 叠加角色世界旋转(TsBaseCharacter? 角色, FRotator rotation, bool sweep, bool teleport, string context)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		__叠加角色世界旋转_FunctionParams* ptr = (__叠加角色世界旋转_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__叠加角色世界旋转_NativeFunctionPtr), (void*)ptr, 1);
		ptr->角色 = ((角色 != null) ? ((UnrealObject)角色).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->rotation, rotation);
		ptr->sweep = sweep;
		ptr->teleport = teleport;
		FString.CopyFrom((void*)(&ptr->context), context);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __叠加角色世界旋转_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__叠加角色世界旋转_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 设置角色位置和旋转(TsBaseCharacter? 角色, FVectorDouble location, FRotator rotation, bool sweep, string context)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		__设置角色位置和旋转_FunctionParams* ptr = (__设置角色位置和旋转_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__设置角色位置和旋转_NativeFunctionPtr), (void*)ptr, 1);
		ptr->角色 = ((角色 != null) ? ((UnrealObject)角色).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->location, location);
		Unsafe.Write(&ptr->rotation, rotation);
		ptr->sweep = sweep;
		FString.CopyFrom((void*)(&ptr->context), context);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __设置角色位置和旋转_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__设置角色位置和旋转_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 设置角色变换(TsBaseCharacter? 角色, FTransformDouble Transform, bool sweep, string context)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		__设置角色变换_FunctionParams* ptr = (__设置角色变换_FunctionParams*)(((long)stackalloc byte[559] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__设置角色变换_NativeFunctionPtr), (void*)ptr, 1);
		ptr->角色 = ((角色 != null) ? ((UnrealObject)角色).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->Transform, Transform);
		ptr->sweep = sweep;
		FString.CopyFrom((void*)(&ptr->context), context);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __设置角色变换_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__设置角色变换_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual bool 设置角色旋转(TsBaseCharacter? 角色, FRotator rotation, bool sweep, string context)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		__设置角色旋转_FunctionParams* ptr = (__设置角色旋转_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__设置角色旋转_NativeFunctionPtr), (void*)ptr, 1);
		ptr->角色 = ((角色 != null) ? ((UnrealObject)角色).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->rotation, rotation);
		ptr->sweep = sweep;
		FString.CopyFrom((void*)(&ptr->context), context);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __设置角色旋转_NativeFunctionPtr, (void*)ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__设置角色旋转_NativeFunctionPtr), (void*)ptr, 1);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe virtual bool 设置角色位置(TsBaseCharacter? 角色, FVectorDouble location, bool sweep, bool teleport, string context)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		__设置角色位置_FunctionParams* ptr = (__设置角色位置_FunctionParams*)(((long)stackalloc byte[135] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__设置角色位置_NativeFunctionPtr), (void*)ptr, 1);
		ptr->角色 = ((角色 != null) ? ((UnrealObject)角色).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->location, location);
		ptr->sweep = sweep;
		ptr->teleport = teleport;
		FString.CopyFrom((void*)(&ptr->context), context);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __设置角色位置_NativeFunctionPtr, (void*)ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__设置角色位置_NativeFunctionPtr), (void*)ptr, 1);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe virtual void 设置角色Pawn通道碰撞响应(TsBaseCharacter? 角色, EPawnChannel pawnChannel, ECollisionResponse newResponse)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		__设置角色Pawn通道碰撞响应_FunctionParams* ptr = (__设置角色Pawn通道碰撞响应_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__设置角色Pawn通道碰撞响应_NativeFunctionPtr), (void*)ptr, 1);
		ptr->角色 = ((角色 != null) ? ((UnrealObject)角色).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->pawnChannel, TEnumAsByte<EPawnChannel>.op_Implicit(pawnChannel));
		Unsafe.Write(&ptr->newResponse, TEnumAsByte<ECollisionResponse>.op_Implicit(newResponse));
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __设置角色Pawn通道碰撞响应_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 给对象移除标签(TsBaseCharacter? Target, FGameplayTag tag)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		__给对象移除标签_FunctionParams* ptr = (__给对象移除标签_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__给对象移除标签_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Target = ((Target != null) ? ((UnrealObject)Target).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->tag, tag);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __给对象移除标签_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 给对象添加标签(TsBaseCharacter? Target, FGameplayTag tag)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		__给对象添加标签_FunctionParams* ptr = (__给对象添加标签_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__给对象添加标签_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Target = ((Target != null) ? ((UnrealObject)Target).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->tag, tag);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __给对象添加标签_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 设置子弹目标(TsBaseCharacter? Attacker, string Key, int TargetId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		__设置子弹目标_FunctionParams* ptr = (__设置子弹目标_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__设置子弹目标_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Attacker = ((Attacker != null) ? ((UnrealObject)Attacker).NativePtr : IntPtr.Zero);
		FString.CopyFrom((void*)(&ptr->Key), Key);
		ptr->TargetId = TargetId;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __设置子弹目标_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__设置子弹目标_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 生成特效()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __生成特效_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 修改材质效果(IBPI_CreatureInterface_C? Entity, bool IsGroup, UObject? 材质效果)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		__修改材质效果_FunctionParams* ptr = (__修改材质效果_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__修改材质效果_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->Entity, new FScriptInterface((IUnrealBlueprintInterface)Entity, (Entity != null) ? ((IUnrealBlueprintInterface)Entity).InterfaceOffset() : 0));
		ptr->IsGroup = IsGroup;
		ptr->材质效果 = ((材质效果 != null) ? ((UnrealObject)材质效果).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __修改材质效果_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 设置黑板Rotator(TsBaseCharacter? 角色, string key, FRotator 值)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		__设置黑板Rotator_FunctionParams* ptr = (__设置黑板Rotator_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__设置黑板Rotator_NativeFunctionPtr), (void*)ptr, 1);
		ptr->角色 = ((角色 != null) ? ((UnrealObject)角色).NativePtr : IntPtr.Zero);
		FString.CopyFrom((void*)(&ptr->key), key);
		Unsafe.Write(&ptr->值, 值);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __设置黑板Rotator_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__设置黑板Rotator_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 退出瞄准模式()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __退出瞄准模式_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 进入瞄准模式(bool 瞄准键进入, EAimViewState 瞄准镜头类型, bool isWalk)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		__进入瞄准模式_FunctionParams* ptr = (__进入瞄准模式_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__进入瞄准模式_NativeFunctionPtr), (void*)ptr, 1);
		ptr->瞄准键进入 = 瞄准键进入;
		Unsafe.Write(&ptr->瞄准镜头类型, TEnumAsByte<EAimViewState>.op_Implicit(瞄准镜头类型));
		ptr->isWalk = isWalk;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __进入瞄准模式_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 对圆柱体类型的合法点检测(float 施法者半高, float 施法者半径, float 目标半高, float 目标半径, FVectorDouble 起点, FVectorDouble 终点, ref FVectorDouble 合法点)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		__对圆柱体类型的合法点检测_FunctionParams* ptr = (__对圆柱体类型的合法点检测_FunctionParams*)(((long)stackalloc byte[1815] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__对圆柱体类型的合法点检测_NativeFunctionPtr), (void*)ptr, 1);
		ptr->施法者半高 = 施法者半高;
		ptr->施法者半径 = 施法者半径;
		ptr->目标半高 = 目标半高;
		ptr->目标半径 = 目标半径;
		Unsafe.Write(&ptr->起点, 起点);
		Unsafe.Write(&ptr->终点, 终点);
		Unsafe.Write(&ptr->合法点, 合法点);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __对圆柱体类型的合法点检测_NativeFunctionPtr, (void*)ptr);
		合法点 = ptr->合法点;
	}

	[SkipLocalsInit]
	public unsafe virtual void 获取目标正后方的合法点(AActor? 目标Actor, float 向后距离, ref FVectorDouble 合法点, ref bool 碰撞挤压)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		__获取目标正后方的合法点_FunctionParams* ptr = (__获取目标正后方的合法点_FunctionParams*)(((long)stackalloc byte[391] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取目标正后方的合法点_NativeFunctionPtr), (void*)ptr, 1);
		ptr->目标Actor = ((目标Actor != null) ? ((UnrealObject)目标Actor).NativePtr : IntPtr.Zero);
		ptr->向后距离 = 向后距离;
		Unsafe.Write(&ptr->合法点, 合法点);
		ptr->碰撞挤压 = 碰撞挤压;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __获取目标正后方的合法点_NativeFunctionPtr, (void*)ptr);
		合法点 = ptr->合法点;
		碰撞挤压 = ptr->碰撞挤压;
	}

	[SkipLocalsInit]
	public unsafe virtual void 获取目标到终点的合法点(TsBaseCharacter? 目标Actor, FVectorDouble 终点, ref FVectorDouble 合法点, ref bool 碰撞挤压)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		__获取目标到终点的合法点_FunctionParams* ptr = (__获取目标到终点的合法点_FunctionParams*)(((long)stackalloc byte[239] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取目标到终点的合法点_NativeFunctionPtr), (void*)ptr, 1);
		ptr->目标Actor = ((目标Actor != null) ? ((UnrealObject)目标Actor).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->终点, 终点);
		Unsafe.Write(&ptr->合法点, 合法点);
		ptr->碰撞挤压 = 碰撞挤压;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __获取目标到终点的合法点_NativeFunctionPtr, (void*)ptr);
		合法点 = ptr->合法点;
		碰撞挤压 = ptr->碰撞挤压;
	}

	[SkipLocalsInit]
	public unsafe virtual void 通过角度获取目标附近的合法点(AActor? 目标Actor, float 旋转, float 仰角, float 长度, ref FVectorDouble 合法点, ref bool 碰撞挤压)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		__通过角度获取目标附近的合法点_FunctionParams* ptr = (__通过角度获取目标附近的合法点_FunctionParams*)(((long)stackalloc byte[311] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__通过角度获取目标附近的合法点_NativeFunctionPtr), (void*)ptr, 1);
		ptr->目标Actor = ((目标Actor != null) ? ((UnrealObject)目标Actor).NativePtr : IntPtr.Zero);
		ptr->旋转 = 旋转;
		ptr->仰角 = 仰角;
		ptr->长度 = 长度;
		Unsafe.Write(&ptr->合法点, 合法点);
		ptr->碰撞挤压 = 碰撞挤压;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __通过角度获取目标附近的合法点_NativeFunctionPtr, (void*)ptr);
		合法点 = ptr->合法点;
		碰撞挤压 = ptr->碰撞挤压;
	}

	[SkipLocalsInit]
	public unsafe virtual void 设置接收同打断等级打断(bool skillAcceptInput)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__设置接收同打断等级打断_FunctionParams* ptr = (__设置接收同打断等级打断_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__设置接收同打断等级打断_NativeFunctionPtr), (void*)ptr, 1);
		ptr->skillAcceptInput = skillAcceptInput;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __设置接收同打断等级打断_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 修改当前技能打断等级(float priority)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__修改当前技能打断等级_FunctionParams* ptr = (__修改当前技能打断等级_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__修改当前技能打断等级_NativeFunctionPtr), (void*)ptr, 1);
		ptr->priority = priority;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __修改当前技能打断等级_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 移除召唤物(int 召唤者ID, int 移除召唤物ID)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__移除召唤物_FunctionParams* ptr = (__移除召唤物_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__移除召唤物_NativeFunctionPtr), (void*)ptr, 1);
		ptr->召唤者ID = 召唤者ID;
		ptr->移除召唤物ID = 移除召唤物ID;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __移除召唤物_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 根据子弹实体ID销毁子弹(int 子弹ID, bool isSummonChildBullet)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__根据子弹实体ID销毁子弹_FunctionParams* ptr = (__根据子弹实体ID销毁子弹_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__根据子弹实体ID销毁子弹_NativeFunctionPtr), (void*)ptr, 1);
		ptr->子弹ID = 子弹ID;
		ptr->isSummonChildBullet = isSummonChildBullet;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __根据子弹实体ID销毁子弹_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 获取角色ID(TsBaseCharacter? 目标, ref float RoleID)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__获取角色ID_FunctionParams* ptr = (__获取角色ID_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取角色ID_NativeFunctionPtr), (void*)ptr, 1);
		ptr->目标 = ((目标 != null) ? ((UnrealObject)目标).NativePtr : IntPtr.Zero);
		ptr->RoleID = RoleID;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __获取角色ID_NativeFunctionPtr, (void*)ptr);
		RoleID = ptr->RoleID;
	}

	[SkipLocalsInit]
	public unsafe virtual void 获取游戏事件管理器(ref BP_EventManager_C? 事件管理器)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__获取游戏事件管理器_FunctionParams* ptr = (__获取游戏事件管理器_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取游戏事件管理器_NativeFunctionPtr), (void*)ptr, 1);
		BP_EventManager_C? obj = 事件管理器;
		ptr->事件管理器 = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __获取游戏事件管理器_NativeFunctionPtr, (void*)ptr);
		事件管理器 = BuiltinUtils.GetOrCreateUObjectByNativePointer<BP_EventManager_C>(ptr->事件管理器);
	}

	[SkipLocalsInit]
	public unsafe virtual void 获取黑板String(TsBaseCharacter? 角色, string Key, ref string String)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		__获取黑板String_FunctionParams* ptr = (__获取黑板String_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取黑板String_NativeFunctionPtr), (void*)ptr, 1);
		ptr->角色 = ((角色 != null) ? ((UnrealObject)角色).NativePtr : IntPtr.Zero);
		FString.CopyFrom((void*)(&ptr->Key), Key);
		FString.CopyFrom((void*)(&ptr->String), String);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __获取黑板String_NativeFunctionPtr, (void*)ptr);
		String = FString.ToString((void*)(&ptr->String));
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取黑板String_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 设置黑板String(TsBaseCharacter? 角色, string Key, string 值)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		__设置黑板String_FunctionParams* ptr = (__设置黑板String_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__设置黑板String_NativeFunctionPtr), (void*)ptr, 1);
		ptr->角色 = ((角色 != null) ? ((UnrealObject)角色).NativePtr : IntPtr.Zero);
		FString.CopyFrom((void*)(&ptr->Key), Key);
		FString.CopyFrom((void*)(&ptr->值), 值);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __设置黑板String_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__设置黑板String_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 子弹冻结(string 子弹Id, float 冻结时间)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		__子弹冻结_FunctionParams* ptr = (__子弹冻结_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__子弹冻结_NativeFunctionPtr), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->子弹Id), 子弹Id);
		ptr->冻结时间 = 冻结时间;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __子弹冻结_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__子弹冻结_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 获取当前GA的技能数据名(ref string 当前技能数据名)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		__获取当前GA的技能数据名_FunctionParams* ptr = (__获取当前GA的技能数据名_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取当前GA的技能数据名_NativeFunctionPtr), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->当前技能数据名), 当前技能数据名);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __获取当前GA的技能数据名_NativeFunctionPtr, (void*)ptr);
		当前技能数据名 = FString.ToString((void*)(&ptr->当前技能数据名));
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取当前GA的技能数据名_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 获取当前操作角色Actor(ref TsBaseCharacter? 当前角色)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__获取当前操作角色Actor_FunctionParams* ptr = (__获取当前操作角色Actor_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取当前操作角色Actor_NativeFunctionPtr), (void*)ptr, 1);
		TsBaseCharacter? obj = 当前角色;
		ptr->当前角色 = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __获取当前操作角色Actor_NativeFunctionPtr, (void*)ptr);
		当前角色 = BuiltinUtils.GetOrCreateUObjectByNativePointer<TsBaseCharacter>(ptr->当前角色);
	}

	[SkipLocalsInit]
	public unsafe virtual void 设置黑板Vector(TsBaseCharacter? 角色, string key, FVectorDouble 值)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		__设置黑板Vector_FunctionParams* ptr = (__设置黑板Vector_FunctionParams*)(((long)stackalloc byte[87] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__设置黑板Vector_NativeFunctionPtr), (void*)ptr, 1);
		ptr->角色 = ((角色 != null) ? ((UnrealObject)角色).NativePtr : IntPtr.Zero);
		FString.CopyFrom((void*)(&ptr->key), key);
		Unsafe.Write(&ptr->值, 值);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __设置黑板Vector_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__设置黑板Vector_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 获取黑板Vector(TsBaseCharacter? 角色, string key, ref FVectorDouble 值)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		__获取黑板Vector_FunctionParams* ptr = (__获取黑板Vector_FunctionParams*)(((long)stackalloc byte[111] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取黑板Vector_NativeFunctionPtr), (void*)ptr, 1);
		ptr->角色 = ((角色 != null) ? ((UnrealObject)角色).NativePtr : IntPtr.Zero);
		FString.CopyFrom((void*)(&ptr->key), key);
		Unsafe.Write(&ptr->值, 值);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __获取黑板Vector_NativeFunctionPtr, (void*)ptr);
		值 = ptr->值;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取黑板Vector_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 设置黑板EntityId(TsBaseCharacter? 角色, string key, int 值)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		__设置黑板EntityId_FunctionParams* ptr = (__设置黑板EntityId_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__设置黑板EntityId_NativeFunctionPtr), (void*)ptr, 1);
		ptr->角色 = ((角色 != null) ? ((UnrealObject)角色).NativePtr : IntPtr.Zero);
		FString.CopyFrom((void*)(&ptr->key), key);
		ptr->值 = 值;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __设置黑板EntityId_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__设置黑板EntityId_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 获取黑板EntityId(TsBaseCharacter? 角色, string key, ref int 值)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		__获取黑板EntityId_FunctionParams* ptr = (__获取黑板EntityId_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取黑板EntityId_NativeFunctionPtr), (void*)ptr, 1);
		ptr->角色 = ((角色 != null) ? ((UnrealObject)角色).NativePtr : IntPtr.Zero);
		FString.CopyFrom((void*)(&ptr->key), key);
		ptr->值 = 值;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __获取黑板EntityId_NativeFunctionPtr, (void*)ptr);
		值 = ptr->值;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取黑板EntityId_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 查询特定子弹数量(FName 子弹名字, ref int 子弹数量)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		__查询特定子弹数量_FunctionParams* ptr = (__查询特定子弹数量_FunctionParams*)(((long)stackalloc byte[151] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__查询特定子弹数量_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->子弹名字, 子弹名字);
		ptr->子弹数量 = 子弹数量;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __查询特定子弹数量_NativeFunctionPtr, (void*)ptr);
		子弹数量 = ptr->子弹数量;
	}

	[SkipLocalsInit]
	public unsafe virtual void 获取当前技能攻速(ref float SpeedRatio)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		__获取当前技能攻速_FunctionParams* ptr = (__获取当前技能攻速_FunctionParams*)(((long)stackalloc byte[559] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取当前技能攻速_NativeFunctionPtr), (void*)ptr, 1);
		ptr->SpeedRatio = SpeedRatio;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __获取当前技能攻速_NativeFunctionPtr, (void*)ptr);
		SpeedRatio = ptr->SpeedRatio;
	}

	[SkipLocalsInit]
	public unsafe virtual void 通过ID获取对象Buff层数(long buffId, bool enforceOnGoingCheck, ref int 层数)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__通过ID获取对象Buff层数_FunctionParams* ptr = (__通过ID获取对象Buff层数_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__通过ID获取对象Buff层数_NativeFunctionPtr), (void*)ptr, 1);
		ptr->buffId = buffId;
		ptr->enforceOnGoingCheck = enforceOnGoingCheck;
		ptr->层数 = 层数;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __通过ID获取对象Buff层数_NativeFunctionPtr, (void*)ptr);
		层数 = ptr->层数;
	}

	[SkipLocalsInit]
	public unsafe virtual void 施法者移除标签(FGameplayTag tag)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__施法者移除标签_FunctionParams* ptr = (__施法者移除标签_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__施法者移除标签_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->tag, tag);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __施法者移除标签_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 施法者添加标签(FGameplayTag Tag)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__施法者添加标签_FunctionParams* ptr = (__施法者添加标签_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__施法者添加标签_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->Tag, Tag);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __施法者添加标签_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual int 创建并播放特效(UObject? DA文件名, FTransformDouble transform, bool AttachToCharacter)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		__创建并播放特效_FunctionParams* ptr = (__创建并播放特效_FunctionParams*)(((long)stackalloc byte[143] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__创建并播放特效_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DA文件名 = ((DA文件名 != null) ? ((UnrealObject)DA文件名).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->transform, transform);
		ptr->AttachToCharacter = AttachToCharacter;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __创建并播放特效_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe virtual float 获取两者距离(AActor? 目标A, AActor? 目标B)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__获取两者距离_FunctionParams* ptr = (__获取两者距离_FunctionParams*)(((long)stackalloc byte[119] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取两者距离_NativeFunctionPtr), (void*)ptr, 1);
		ptr->目标A = ((目标A != null) ? ((UnrealObject)目标A).NativePtr : IntPtr.Zero);
		ptr->目标B = ((目标B != null) ? ((UnrealObject)目标B).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __获取两者距离_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe virtual void 发送事件(AActor? 发送目标, FGameplayTag 事件Tag)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		__发送事件_FunctionParams* ptr = (__发送事件_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__发送事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->发送目标 = ((发送目标 != null) ? ((UnrealObject)发送目标).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->事件Tag, 事件Tag);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __发送事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 结束异步任务(UGameplayTask? 任务, ref bool 有效)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__结束异步任务_FunctionParams* ptr = (__结束异步任务_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__结束异步任务_NativeFunctionPtr), (void*)ptr, 1);
		ptr->任务 = ((任务 != null) ? ((UnrealObject)任务).NativePtr : IntPtr.Zero);
		ptr->有效 = 有效;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __结束异步任务_NativeFunctionPtr, (void*)ptr);
		有效 = ptr->有效;
	}

	[SkipLocalsInit]
	public unsafe virtual void 设置当前技能打断等级(int 打断等级)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__设置当前技能打断等级_FunctionParams* ptr = (__设置当前技能打断等级_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__设置当前技能打断等级_NativeFunctionPtr), (void*)ptr, 1);
		ptr->打断等级 = 打断等级;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __设置当前技能打断等级_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 获取地面坐标点(FVectorDouble 指定点, float 深度, ref FVectorDouble 地面坐标, ref bool 是否存在)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		__获取地面坐标点_FunctionParams* ptr = (__获取地面坐标点_FunctionParams*)(((long)stackalloc byte[463] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取地面坐标点_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->指定点, 指定点);
		ptr->深度 = 深度;
		Unsafe.Write(&ptr->地面坐标, 地面坐标);
		ptr->是否存在 = 是否存在;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __获取地面坐标点_NativeFunctionPtr, (void*)ptr);
		地面坐标 = ptr->地面坐标;
		是否存在 = ptr->是否存在;
	}

	[SkipLocalsInit]
	public unsafe virtual void 获取目标Tag层数(TsBaseCharacter? 目标, FGameplayTag Tag, ref int 层数)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		__获取目标Tag层数_FunctionParams* ptr = (__获取目标Tag层数_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取目标Tag层数_NativeFunctionPtr), (void*)ptr, 1);
		ptr->目标 = ((目标 != null) ? ((UnrealObject)目标).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->Tag, Tag);
		ptr->层数 = 层数;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __获取目标Tag层数_NativeFunctionPtr, (void*)ptr);
		层数 = ptr->层数;
	}

	[SkipLocalsInit]
	public unsafe virtual void 销毁特定子弹(FName 子弹名字, bool 是否召唤子子弹)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		__销毁特定子弹_FunctionParams* ptr = (__销毁特定子弹_FunctionParams*)(((long)stackalloc byte[215] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__销毁特定子弹_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->子弹名字, 子弹名字);
		ptr->是否召唤子子弹 = 是否召唤子子弹;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __销毁特定子弹_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 面向目标(TsBaseCharacter? 目标, AActor? 面向目标)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		__面向目标_FunctionParams* ptr = (__面向目标_FunctionParams*)(((long)stackalloc byte[159] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__面向目标_NativeFunctionPtr), (void*)ptr, 1);
		ptr->目标 = ((目标 != null) ? ((UnrealObject)目标).NativePtr : IntPtr.Zero);
		ptr->面向目标 = ((面向目标 != null) ? ((UnrealObject)面向目标).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __面向目标_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 设置技能目标(AActor? SkillTarget)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__设置技能目标_FunctionParams* ptr = (__设置技能目标_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__设置技能目标_NativeFunctionPtr), (void*)ptr, 1);
		ptr->SkillTarget = ((SkillTarget != null) ? ((UnrealObject)SkillTarget).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __设置技能目标_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 获取黑板指定Key值关联对象(TsBaseCharacter? 角色, string key, ref TsBaseCharacter? 对象, ref bool 是否找到对象)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		__获取黑板指定Key值关联对象_FunctionParams* ptr = (__获取黑板指定Key值关联对象_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取黑板指定Key值关联对象_NativeFunctionPtr), (void*)ptr, 1);
		ptr->角色 = ((角色 != null) ? ((UnrealObject)角色).NativePtr : IntPtr.Zero);
		FString.CopyFrom((void*)(&ptr->key), key);
		TsBaseCharacter? obj = 对象;
		ptr->对象 = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		ptr->是否找到对象 = 是否找到对象;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __获取黑板指定Key值关联对象_NativeFunctionPtr, (void*)ptr);
		对象 = BuiltinUtils.GetOrCreateUObjectByNativePointer<TsBaseCharacter>(ptr->对象);
		是否找到对象 = ptr->是否找到对象;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取黑板指定Key值关联对象_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 根据实体ID获取对象(int 实体ID, ref TsBaseCharacter? 对象, ref bool 是否找到对象)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__根据实体ID获取对象_FunctionParams* ptr = (__根据实体ID获取对象_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__根据实体ID获取对象_NativeFunctionPtr), (void*)ptr, 1);
		ptr->实体ID = 实体ID;
		TsBaseCharacter? obj = 对象;
		ptr->对象 = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		ptr->是否找到对象 = 是否找到对象;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __根据实体ID获取对象_NativeFunctionPtr, (void*)ptr);
		对象 = BuiltinUtils.GetOrCreateUObjectByNativePointer<TsBaseCharacter>(ptr->对象);
		是否找到对象 = ptr->是否找到对象;
	}

	[SkipLocalsInit]
	public unsafe virtual void 获取实体ID(TsBaseCharacter? 对象, ref int 实体ID)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__获取实体ID_FunctionParams* ptr = (__获取实体ID_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取实体ID_NativeFunctionPtr), (void*)ptr, 1);
		ptr->对象 = ((对象 != null) ? ((UnrealObject)对象).NativePtr : IntPtr.Zero);
		ptr->实体ID = 实体ID;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __获取实体ID_NativeFunctionPtr, (void*)ptr);
		实体ID = ptr->实体ID;
	}

	[SkipLocalsInit]
	public unsafe virtual void 设置黑板Long(TsBaseCharacter? 角色, string key, long 值)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		__设置黑板Long_FunctionParams* ptr = (__设置黑板Long_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__设置黑板Long_NativeFunctionPtr), (void*)ptr, 1);
		ptr->角色 = ((角色 != null) ? ((UnrealObject)角色).NativePtr : IntPtr.Zero);
		FString.CopyFrom((void*)(&ptr->key), key);
		ptr->值 = 值;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __设置黑板Long_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__设置黑板Long_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 获取黑板Long(TsBaseCharacter? 角色, string key, ref long 值)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		__获取黑板Long_FunctionParams* ptr = (__获取黑板Long_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取黑板Long_NativeFunctionPtr), (void*)ptr, 1);
		ptr->角色 = ((角色 != null) ? ((UnrealObject)角色).NativePtr : IntPtr.Zero);
		FString.CopyFrom((void*)(&ptr->key), key);
		ptr->值 = 值;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __获取黑板Long_NativeFunctionPtr, (void*)ptr);
		值 = ptr->值;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取黑板Long_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 设置黑板Int(TsBaseCharacter? 角色, string key, int 值)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		__设置黑板Int_FunctionParams* ptr = (__设置黑板Int_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__设置黑板Int_NativeFunctionPtr), (void*)ptr, 1);
		ptr->角色 = ((角色 != null) ? ((UnrealObject)角色).NativePtr : IntPtr.Zero);
		FString.CopyFrom((void*)(&ptr->key), key);
		ptr->值 = 值;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __设置黑板Int_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__设置黑板Int_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 获取黑板_Int(TsBaseCharacter? 角色, string key, ref int 值)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		__获取黑板_Int_FunctionParams* ptr = (__获取黑板_Int_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取黑板_Int_NativeFunctionPtr), (void*)ptr, 1);
		ptr->角色 = ((角色 != null) ? ((UnrealObject)角色).NativePtr : IntPtr.Zero);
		FString.CopyFrom((void*)(&ptr->key), key);
		ptr->值 = 值;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __获取黑板_Int_NativeFunctionPtr, (void*)ptr);
		值 = ptr->值;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取黑板_Int_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 是否联网(ref bool 联网)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__是否联网_FunctionParams* ptr = (__是否联网_FunctionParams*)(((long)stackalloc byte[18] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__是否联网_NativeFunctionPtr), (void*)ptr, 1);
		ptr->联网 = 联网;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __是否联网_NativeFunctionPtr, (void*)ptr);
		联网 = ptr->联网;
	}

	[SkipLocalsInit]
	public unsafe virtual void 召唤(int 配置表ID, FTransformDouble 出生位置, ref bool 是否成功, ref TsBaseCharacter? 召唤物, ref int 实体ID)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		__召唤_FunctionParams* ptr = (__召唤_FunctionParams*)(((long)stackalloc byte[143] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__召唤_NativeFunctionPtr), (void*)ptr, 1);
		ptr->配置表ID = 配置表ID;
		Unsafe.Write(&ptr->出生位置, 出生位置);
		ptr->是否成功 = 是否成功;
		TsBaseCharacter? obj = 召唤物;
		ptr->召唤物 = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		ptr->实体ID = 实体ID;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __召唤_NativeFunctionPtr, (void*)ptr);
		是否成功 = ptr->是否成功;
		召唤物 = BuiltinUtils.GetOrCreateUObjectByNativePointer<TsBaseCharacter>(ptr->召唤物);
		实体ID = ptr->实体ID;
	}

	[SkipLocalsInit]
	public unsafe virtual void 使用技能(TsBaseCharacter? 释放者, FName 技能ID, AActor? 技能目标, FName Socket, ref bool 是否成功释放)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		__使用技能_FunctionParams* ptr = (__使用技能_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__使用技能_NativeFunctionPtr), (void*)ptr, 1);
		ptr->释放者 = ((释放者 != null) ? ((UnrealObject)释放者).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->技能ID, 技能ID);
		ptr->技能目标 = ((技能目标 != null) ? ((UnrealObject)技能目标).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->Socket, Socket);
		ptr->是否成功释放 = 是否成功释放;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __使用技能_NativeFunctionPtr, (void*)ptr);
		是否成功释放 = ptr->是否成功释放;
	}

	[SkipLocalsInit]
	public unsafe virtual void 创建子弹(TsBaseCharacter? 施法者, string 子弹ID, FTransformDouble 初始变换, FVectorDouble 目标点, string 追踪目标骨骼, ref int 子弹)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		__创建子弹_FunctionParams* ptr = (__创建子弹_FunctionParams*)(((long)stackalloc byte[159] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__创建子弹_NativeFunctionPtr), (void*)ptr, 1);
		ptr->施法者 = ((施法者 != null) ? ((UnrealObject)施法者).NativePtr : IntPtr.Zero);
		FString.CopyFrom((void*)(&ptr->子弹ID), 子弹ID);
		Unsafe.Write(&ptr->初始变换, 初始变换);
		Unsafe.Write(&ptr->目标点, 目标点);
		FString.CopyFrom((void*)(&ptr->追踪目标骨骼), 追踪目标骨骼);
		ptr->子弹 = 子弹;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __创建子弹_NativeFunctionPtr, (void*)ptr);
		子弹 = ptr->子弹;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__创建子弹_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 设置材质效果(TsBaseCharacter? 设置对象, PD_CharacterControllerData_C? 材质配置, ref int Handle)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__设置材质效果_FunctionParams* ptr = (__设置材质效果_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__设置材质效果_NativeFunctionPtr), (void*)ptr, 1);
		ptr->设置对象 = ((设置对象 != null) ? ((UnrealObject)设置对象).NativePtr : IntPtr.Zero);
		ptr->材质配置 = ((材质配置 != null) ? ((UnrealObject)材质配置).NativePtr : IntPtr.Zero);
		ptr->Handle = Handle;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __设置材质效果_NativeFunctionPtr, (void*)ptr);
		Handle = ptr->Handle;
	}

	[SkipLocalsInit]
	public unsafe virtual void 通过_ID移除目标Buff(long BuffId, int 移除层数, TsBaseCharacter? 目标)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__通过_ID移除目标Buff_FunctionParams* ptr = (__通过_ID移除目标Buff_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__通过_ID移除目标Buff_NativeFunctionPtr), (void*)ptr, 1);
		ptr->BuffId = BuffId;
		ptr->移除层数 = 移除层数;
		ptr->目标 = ((目标 != null) ? ((UnrealObject)目标).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __通过_ID移除目标Buff_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 获取Current属性值(TsBaseCharacter? 目标, int 属性id, ref float 属性值)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__获取Current属性值_FunctionParams* ptr = (__获取Current属性值_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取Current属性值_NativeFunctionPtr), (void*)ptr, 1);
		ptr->目标 = ((目标 != null) ? ((UnrealObject)目标).NativePtr : IntPtr.Zero);
		ptr->属性id = 属性id;
		ptr->属性值 = 属性值;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __获取Current属性值_NativeFunctionPtr, (void*)ptr);
		属性值 = ptr->属性值;
	}

	[SkipLocalsInit]
	public unsafe virtual void 获取Base属性值(TsBaseCharacter? 目标, int 属性id, ref float 属性值)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__获取Base属性值_FunctionParams* ptr = (__获取Base属性值_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取Base属性值_NativeFunctionPtr), (void*)ptr, 1);
		ptr->目标 = ((目标 != null) ? ((UnrealObject)目标).NativePtr : IntPtr.Zero);
		ptr->属性id = 属性id;
		ptr->属性值 = 属性值;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __获取Base属性值_NativeFunctionPtr, (void*)ptr);
		属性值 = ptr->属性值;
	}

	[SkipLocalsInit]
	public unsafe virtual void 通过_ID给对象添加Buff(TsBaseCharacter? Buff对象, long BuffId, int Buff层数)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__通过_ID给对象添加Buff_FunctionParams* ptr = (__通过_ID给对象添加Buff_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__通过_ID给对象添加Buff_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Buff对象 = ((Buff对象 != null) ? ((UnrealObject)Buff对象).NativePtr : IntPtr.Zero);
		ptr->BuffId = BuffId;
		ptr->Buff层数 = Buff层数;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __通过_ID给对象添加Buff_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 通过Tag移除自身Buff(FGameplayTag tag)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__通过Tag移除自身Buff_FunctionParams* ptr = (__通过Tag移除自身Buff_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__通过Tag移除自身Buff_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->tag, tag);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __通过Tag移除自身Buff_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 设置通道的碰撞响应(UPrimitiveComponent? 目标, ECollisionChannel Channel, ECollisionResponse NewResponse)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		__设置通道的碰撞响应_FunctionParams* ptr = (__设置通道的碰撞响应_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__设置通道的碰撞响应_NativeFunctionPtr), (void*)ptr, 1);
		ptr->目标 = ((目标 != null) ? ((UnrealObject)目标).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->Channel, TEnumAsByte<ECollisionChannel>.op_Implicit(Channel));
		Unsafe.Write(&ptr->NewResponse, TEnumAsByte<ECollisionResponse>.op_Implicit(NewResponse));
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __设置通道的碰撞响应_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 设置强制速度(FVectorDouble 速度)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__设置强制速度_FunctionParams* ptr = (__设置强制速度_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__设置强制速度_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->速度, 速度);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __设置强制速度_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 是否拥有任意标签(TsBaseCharacter? 目标, FGameplayTagContainer? 标签, ref bool 是否存在)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		__是否拥有任意标签_FunctionParams* ptr = (__是否拥有任意标签_FunctionParams*)(((long)stackalloc byte[119] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__是否拥有任意标签_NativeFunctionPtr), (void*)ptr, 1);
		ptr->目标 = ((目标 != null) ? ((UnrealObject)目标).NativePtr : IntPtr.Zero);
		if ((UnrealScriptStructProxy)(object)标签 != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), (nint)(&ptr->标签), ((UnrealObject)标签).NativePtr, 1, false);
		}
		ptr->是否存在 = 是否存在;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __是否拥有任意标签_NativeFunctionPtr, (void*)ptr);
		是否存在 = ptr->是否存在;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__是否拥有任意标签_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 获取技能目标距离(bool 平面2D, ref float 距离)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__获取技能目标距离_FunctionParams* ptr = (__获取技能目标距离_FunctionParams*)(((long)stackalloc byte[111] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取技能目标距离_NativeFunctionPtr), (void*)ptr, 1);
		ptr->平面2D = 平面2D;
		ptr->距离 = 距离;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __获取技能目标距离_NativeFunctionPtr, (void*)ptr);
		距离 = ptr->距离;
	}

	[SkipLocalsInit]
	public unsafe virtual void 获取技能目标(TsBaseCharacter? 目标, ref AActor? 技能目标)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__获取技能目标_FunctionParams* ptr = (__获取技能目标_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取技能目标_NativeFunctionPtr), (void*)ptr, 1);
		ptr->目标 = ((目标 != null) ? ((UnrealObject)目标).NativePtr : IntPtr.Zero);
		AActor? obj = 技能目标;
		ptr->技能目标 = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __获取技能目标_NativeFunctionPtr, (void*)ptr);
		技能目标 = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(ptr->技能目标);
	}

	[SkipLocalsInit]
	public unsafe virtual void 获取AbilitySystemComponent(ref UBaseAbilitySystemComponent? AbilitySystemComponent)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__获取AbilitySystemComponent_FunctionParams* ptr = (__获取AbilitySystemComponent_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取AbilitySystemComponent_NativeFunctionPtr), (void*)ptr, 1);
		UBaseAbilitySystemComponent? obj = AbilitySystemComponent;
		ptr->AbilitySystemComponent = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __获取AbilitySystemComponent_NativeFunctionPtr, (void*)ptr);
		AbilitySystemComponent = BuiltinUtils.GetOrCreateUObjectByNativePointer<UBaseAbilitySystemComponent>(ptr->AbilitySystemComponent);
	}

	[SkipLocalsInit]
	public unsafe virtual void 获取技能标签(ref TArray<FGameplayTag>? 技能标签)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		__获取技能标签_FunctionParams* ptr = (__获取技能标签_FunctionParams*)(((long)stackalloc byte[535] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取技能标签_NativeFunctionPtr), (void*)ptr, 1);
		TArray<FGameplayTag>? obj = 技能标签;
		if (obj != null)
		{
			TArrayExtensions.MoveTo<FGameplayTag>(obj, (nint)(&ptr->技能标签));
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __获取技能标签_NativeFunctionPtr, (void*)ptr);
		TArray<FGameplayTag>? obj2 = 技能标签;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->技能标签));
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取技能标签_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 获取技能所有动画(ref TArray<UAnimMontage>? 技能动画数组)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		__获取技能所有动画_FunctionParams* ptr = (__获取技能所有动画_FunctionParams*)(((long)stackalloc byte[87] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取技能所有动画_NativeFunctionPtr), (void*)ptr, 1);
		TArray<UAnimMontage>? obj = 技能动画数组;
		if (obj != null)
		{
			TArrayExtensions.MoveTo<UAnimMontage>(obj, (nint)(&ptr->技能动画数组));
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __获取技能所有动画_NativeFunctionPtr, (void*)ptr);
		TArray<UAnimMontage>? obj2 = 技能动画数组;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->技能动画数组));
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取技能所有动画_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 获取技能动画(int 编号, ref UAnimMontage? 动画)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		__获取技能动画_FunctionParams* ptr = (__获取技能动画_FunctionParams*)(((long)stackalloc byte[1063] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取技能动画_NativeFunctionPtr), (void*)ptr, 1);
		ptr->编号 = 编号;
		UAnimMontage? obj = 动画;
		ptr->动画 = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __获取技能动画_NativeFunctionPtr, (void*)ptr);
		动画 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimMontage>(ptr->动画);
	}

	[SkipLocalsInit]
	public unsafe virtual void 获取当前技能配置(ref SSkillInfo? 当前技能数据)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		__获取当前技能配置_FunctionParams* ptr = (__获取当前技能配置_FunctionParams*)(((long)stackalloc byte[519] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取当前技能配置_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)当前技能数据 != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SSkillInfo.StaticStruct(), (nint)(&ptr->当前技能数据), ((UnrealObject)当前技能数据).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __获取当前技能配置_NativeFunctionPtr, (void*)ptr);
		if ((UnrealScriptStructProxy)(object)当前技能数据 != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SSkillInfo.StaticStruct(), ((UnrealObject)当前技能数据).NativePtr, (nint)(&ptr->当前技能数据), 1, false);
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取当前技能配置_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 获取当前技能配置Id(ref string 当前技能数据名)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		__获取当前技能配置Id_FunctionParams* ptr = (__获取当前技能配置Id_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取当前技能配置Id_NativeFunctionPtr), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->当前技能数据名), 当前技能数据名);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __获取当前技能配置Id_NativeFunctionPtr, (void*)ptr);
		当前技能数据名 = FString.ToString((void*)(&ptr->当前技能数据名));
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取当前技能配置Id_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 获取施法单位EntityId(ref int EntityId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__获取施法单位EntityId_FunctionParams* ptr = (__获取施法单位EntityId_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取施法单位EntityId_NativeFunctionPtr), (void*)ptr, 1);
		ptr->EntityId = EntityId;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __获取施法单位EntityId_NativeFunctionPtr, (void*)ptr);
		EntityId = ptr->EntityId;
	}

	[SkipLocalsInit]
	public unsafe virtual void 获取施法载具(ref TsBaseVehicle? 施法载具)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__获取施法载具_FunctionParams* ptr = (__获取施法载具_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取施法载具_NativeFunctionPtr), (void*)ptr, 1);
		TsBaseVehicle? obj = 施法载具;
		ptr->施法载具 = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __获取施法载具_NativeFunctionPtr, (void*)ptr);
		施法载具 = BuiltinUtils.GetOrCreateUObjectByNativePointer<TsBaseVehicle>(ptr->施法载具);
	}

	[SkipLocalsInit]
	public unsafe virtual void 获取施法者(ref TsBaseCharacter? 施法者)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__获取施法者_FunctionParams* ptr = (__获取施法者_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取施法者_NativeFunctionPtr), (void*)ptr, 1);
		TsBaseCharacter? obj = 施法者;
		ptr->施法者 = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __获取施法者_NativeFunctionPtr, (void*)ptr);
		施法者 = BuiltinUtils.GetOrCreateUObjectByNativePointer<TsBaseCharacter>(ptr->施法者);
	}

	[SkipLocalsInit]
	public unsafe override void K2_ActivateAbility()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __K2_ActivateAbility_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void K2_ActivateAbility_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __K2_ActivateAbility_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void K2_OnEndAbility(bool bWasCancelled)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__K2_OnEndAbility_FunctionParams* ptr = (__K2_OnEndAbility_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__K2_OnEndAbility_NativeFunctionPtr), (void*)ptr, 1);
		ptr->bWasCancelled = bWasCancelled;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __K2_OnEndAbility_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void K2_OnEndAbility_Implementation(bool bWasCancelled)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__K2_OnEndAbility_FunctionParams* ptr = (__K2_OnEndAbility_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__K2_OnEndAbility_NativeFunctionPtr), (void*)ptr, 1);
		ptr->bWasCancelled = bWasCancelled;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __K2_OnEndAbility_NativeFunctionPtr, (void*)ptr);
	}

	protected GA_Base_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
