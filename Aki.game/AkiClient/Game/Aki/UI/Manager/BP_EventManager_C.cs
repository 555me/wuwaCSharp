using System;
using AkiClient.Game.Aki.Core;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.UI.Manager;

[UnrealObjectPath("/Game/Aki/UI/Manager/BP_EventManager.BP_EventManager_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_EventManager_C : BP_ManagerBase_C, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/UI/Manager/BP_EventManager.BP_EventManager_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public static nint __单位可被弹反时__DelegateSignature_NativeFunctionPtr;

	public static nint __触发NPC脚印事件__DelegateSignature_NativeFunctionPtr;

	public static nint __演出状态改变时__DelegateSignature_NativeFunctionPtr;

	public static nint __当触发相机注视时__DelegateSignature_NativeFunctionPtr;

	public static nint __当触发结算镜头时__DelegateSignature_NativeFunctionPtr;

	public static nint __音乐节拍事件触发时__DelegateSignature_NativeFunctionPtr;

	public static nint __当浮游炮瞄准可以自动开炮时__DelegateSignature_NativeFunctionPtr;

	public static nint __武器交互场景时__DelegateSignature_NativeFunctionPtr;

	public static nint __当有角色复活时__DelegateSignature_NativeFunctionPtr;

	public static nint __子弹撞到水面时__DelegateSignature_NativeFunctionPtr;

	public static nint __当捕鱼船创建时__DelegateSignature_NativeFunctionPtr;

	public static nint __停止吸取污染物__DelegateSignature_NativeFunctionPtr;

	public static nint __开始吸取污染物__DelegateSignature_NativeFunctionPtr;

	public static nint __被控物撞到水面时__DelegateSignature_NativeFunctionPtr;

	public static nint __OnExitPhotograph__DelegateSignature_NativeFunctionPtr;

	public static nint __OnEnterPhotograph__DelegateSignature_NativeFunctionPtr;

	public static nint __当编队更新时__DelegateSignature_NativeFunctionPtr;

	public static nint __材质播放结束时__DelegateSignature_NativeFunctionPtr;

	public static nint __抓取目标成功时__DelegateSignature_NativeFunctionPtr;

	public static nint __小队技能目标改变时__DelegateSignature_NativeFunctionPtr;

	public static nint __小队战斗状态改变时__DelegateSignature_NativeFunctionPtr;

	public static nint __当有角色死亡时__DelegateSignature_NativeFunctionPtr;

	public static nint __当触发对策事件时__DelegateSignature_NativeFunctionPtr;

	public static nint __角色状态切换时__DelegateSignature_NativeFunctionPtr;

	public static nint __CaughtEntity__DelegateSignature_NativeFunctionPtr;

	public static nint __被控物广播__DelegateSignature_NativeFunctionPtr;

	public static nint __AI巡逻达到样条点__DelegateSignature_NativeFunctionPtr;

	public static nint __角色部位弱点打击时__DelegateSignature_NativeFunctionPtr;

	public static nint __角色部位血量变化时__DelegateSignature_NativeFunctionPtr;

	public static nint __子弹命中前__DelegateSignature_NativeFunctionPtr;

	public static nint __当换人完成时__DelegateSignature_NativeFunctionPtr;

	public static nint __增加实体__DelegateSignature_NativeFunctionPtr;

	public static nint __WorldDoneNotify__DelegateSignature_NativeFunctionPtr;

	public static nint __删除实体__DelegateSignature_NativeFunctionPtr;

	public static nint __当解密界面打开时__DelegateSignature_NativeFunctionPtr;

	public static nint __当有角色受击时__DelegateSignature_NativeFunctionPtr;

	public static nint __界面生命周期改变__DelegateSignature_NativeFunctionPtr;

	internal static int __PropertyOffset_界面生命周期改变;

	private 界面生命周期改变? _界面生命周期改变;

	internal static int __PropertyOffset_当有角色受击时;

	private 当有角色受击时? _当有角色受击时;

	internal static int __PropertyOffset_当解密界面打开时;

	private 当解密界面打开时? _当解密界面打开时;

	internal static int __PropertyOffset_删除实体;

	private 删除实体? _删除实体;

	internal static int __PropertyOffset_WorldDoneNotify;

	private WorldDoneNotify? _WorldDoneNotify;

	internal static int __PropertyOffset_增加实体;

	private 增加实体? _增加实体;

	internal static int __PropertyOffset_当换人完成时;

	private 当换人完成时? _当换人完成时;

	internal static int __PropertyOffset_子弹命中前;

	private 子弹命中前? _子弹命中前;

	internal static int __PropertyOffset_角色部位血量变化时;

	private 角色部位血量变化时? _角色部位血量变化时;

	internal static int __PropertyOffset_角色部位弱点打击时;

	private 角色部位弱点打击时? _角色部位弱点打击时;

	internal static int __PropertyOffset_AI巡逻达到样条点;

	private AI巡逻达到样条点? _AI巡逻达到样条点;

	internal static int __PropertyOffset_被控物广播;

	private 被控物广播? _被控物广播;

	internal static int __PropertyOffset_CaughtEntity;

	private CaughtEntity? _CaughtEntity;

	internal static int __PropertyOffset_角色状态切换时;

	private 角色状态切换时? _角色状态切换时;

	internal static int __PropertyOffset_当触发对策事件时;

	private 当触发对策事件时? _当触发对策事件时;

	internal static int __PropertyOffset_当有角色死亡时;

	private 当有角色死亡时? _当有角色死亡时;

	internal static int __PropertyOffset_小队战斗状态改变时;

	private 小队战斗状态改变时? _小队战斗状态改变时;

	internal static int __PropertyOffset_小队技能目标改变时;

	private 小队技能目标改变时? _小队技能目标改变时;

	internal static int __PropertyOffset_抓取目标成功时;

	private 抓取目标成功时? _抓取目标成功时;

	internal static int __PropertyOffset_材质播放结束时;

	private 材质播放结束时? _材质播放结束时;

	internal static int __PropertyOffset_当编队更新时;

	private 当编队更新时? _当编队更新时;

	internal static int __PropertyOffset_OnEnterPhotograph;

	private OnEnterPhotograph? _OnEnterPhotograph;

	internal static int __PropertyOffset_OnExitPhotograph;

	private OnExitPhotograph? _OnExitPhotograph;

	internal static int __PropertyOffset_被控物撞到水面时;

	private 被控物撞到水面时? _被控物撞到水面时;

	internal static int __PropertyOffset_开始吸取污染物;

	private 开始吸取污染物? _开始吸取污染物;

	internal static int __PropertyOffset_停止吸取污染物;

	private 停止吸取污染物? _停止吸取污染物;

	internal static int __PropertyOffset_当捕鱼船创建时;

	private 当捕鱼船创建时? _当捕鱼船创建时;

	internal static int __PropertyOffset_子弹撞到水面时;

	private 子弹撞到水面时? _子弹撞到水面时;

	internal static int __PropertyOffset_当有角色复活时;

	private 当有角色复活时? _当有角色复活时;

	internal static int __PropertyOffset_武器交互场景时;

	private 武器交互场景时? _武器交互场景时;

	internal static int __PropertyOffset_当浮游炮瞄准可以自动开炮时;

	private 当浮游炮瞄准可以自动开炮时? _当浮游炮瞄准可以自动开炮时;

	internal static int __PropertyOffset_音乐节拍事件触发时;

	private 音乐节拍事件触发时? _音乐节拍事件触发时;

	internal static int __PropertyOffset_当触发结算镜头时;

	private 当触发结算镜头时? _当触发结算镜头时;

	internal static int __PropertyOffset_当触发相机注视时;

	private 当触发相机注视时? _当触发相机注视时;

	internal static int __PropertyOffset_演出状态改变时;

	private 演出状态改变时? _演出状态改变时;

	internal static int __PropertyOffset_触发NPC脚印事件;

	private 触发NPC脚印事件? _触发NPC脚印事件;

	internal static int __PropertyOffset_单位可被弹反时;

	private 单位可被弹反时? _单位可被弹反时;

	public 界面生命周期改变 界面生命周期改变
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _界面生命周期改变 ?? (_界面生命周期改变 = new 界面生命周期改变(((UnrealObject)this).NativePtr + __PropertyOffset_界面生命周期改变, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_界面生命周期改变, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public 当有角色受击时 当有角色受击时
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _当有角色受击时 ?? (_当有角色受击时 = new 当有角色受击时(((UnrealObject)this).NativePtr + __PropertyOffset_当有角色受击时, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_当有角色受击时, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public 当解密界面打开时 当解密界面打开时
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _当解密界面打开时 ?? (_当解密界面打开时 = new 当解密界面打开时(((UnrealObject)this).NativePtr + __PropertyOffset_当解密界面打开时, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_当解密界面打开时, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public 删除实体 删除实体
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _删除实体 ?? (_删除实体 = new 删除实体(((UnrealObject)this).NativePtr + __PropertyOffset_删除实体, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_删除实体, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public WorldDoneNotify WorldDoneNotify
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _WorldDoneNotify ?? (_WorldDoneNotify = new WorldDoneNotify(((UnrealObject)this).NativePtr + __PropertyOffset_WorldDoneNotify, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_WorldDoneNotify, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public 增加实体 增加实体
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _增加实体 ?? (_增加实体 = new 增加实体(((UnrealObject)this).NativePtr + __PropertyOffset_增加实体, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_增加实体, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public 当换人完成时 当换人完成时
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _当换人完成时 ?? (_当换人完成时 = new 当换人完成时(((UnrealObject)this).NativePtr + __PropertyOffset_当换人完成时, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_当换人完成时, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public 子弹命中前 子弹命中前
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _子弹命中前 ?? (_子弹命中前 = new 子弹命中前(((UnrealObject)this).NativePtr + __PropertyOffset_子弹命中前, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_子弹命中前, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public 角色部位血量变化时 角色部位血量变化时
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _角色部位血量变化时 ?? (_角色部位血量变化时 = new 角色部位血量变化时(((UnrealObject)this).NativePtr + __PropertyOffset_角色部位血量变化时, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_角色部位血量变化时, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public 角色部位弱点打击时 角色部位弱点打击时
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _角色部位弱点打击时 ?? (_角色部位弱点打击时 = new 角色部位弱点打击时(((UnrealObject)this).NativePtr + __PropertyOffset_角色部位弱点打击时, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_角色部位弱点打击时, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public AI巡逻达到样条点 AI巡逻达到样条点
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AI巡逻达到样条点 ?? (_AI巡逻达到样条点 = new AI巡逻达到样条点(((UnrealObject)this).NativePtr + __PropertyOffset_AI巡逻达到样条点, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_AI巡逻达到样条点, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public 被控物广播 被控物广播
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _被控物广播 ?? (_被控物广播 = new 被控物广播(((UnrealObject)this).NativePtr + __PropertyOffset_被控物广播, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_被控物广播, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public CaughtEntity CaughtEntity
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CaughtEntity ?? (_CaughtEntity = new CaughtEntity(((UnrealObject)this).NativePtr + __PropertyOffset_CaughtEntity, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_CaughtEntity, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public 角色状态切换时 角色状态切换时
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _角色状态切换时 ?? (_角色状态切换时 = new 角色状态切换时(((UnrealObject)this).NativePtr + __PropertyOffset_角色状态切换时, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_角色状态切换时, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public 当触发对策事件时 当触发对策事件时
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _当触发对策事件时 ?? (_当触发对策事件时 = new 当触发对策事件时(((UnrealObject)this).NativePtr + __PropertyOffset_当触发对策事件时, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_当触发对策事件时, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public 当有角色死亡时 当有角色死亡时
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _当有角色死亡时 ?? (_当有角色死亡时 = new 当有角色死亡时(((UnrealObject)this).NativePtr + __PropertyOffset_当有角色死亡时, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_当有角色死亡时, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public 小队战斗状态改变时 小队战斗状态改变时
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _小队战斗状态改变时 ?? (_小队战斗状态改变时 = new 小队战斗状态改变时(((UnrealObject)this).NativePtr + __PropertyOffset_小队战斗状态改变时, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_小队战斗状态改变时, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public 小队技能目标改变时 小队技能目标改变时
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _小队技能目标改变时 ?? (_小队技能目标改变时 = new 小队技能目标改变时(((UnrealObject)this).NativePtr + __PropertyOffset_小队技能目标改变时, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_小队技能目标改变时, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public 抓取目标成功时 抓取目标成功时
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _抓取目标成功时 ?? (_抓取目标成功时 = new 抓取目标成功时(((UnrealObject)this).NativePtr + __PropertyOffset_抓取目标成功时, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_抓取目标成功时, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public 材质播放结束时 材质播放结束时
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _材质播放结束时 ?? (_材质播放结束时 = new 材质播放结束时(((UnrealObject)this).NativePtr + __PropertyOffset_材质播放结束时, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_材质播放结束时, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public 当编队更新时 当编队更新时
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _当编队更新时 ?? (_当编队更新时 = new 当编队更新时(((UnrealObject)this).NativePtr + __PropertyOffset_当编队更新时, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_当编队更新时, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public OnEnterPhotograph OnEnterPhotograph
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OnEnterPhotograph ?? (_OnEnterPhotograph = new OnEnterPhotograph(((UnrealObject)this).NativePtr + __PropertyOffset_OnEnterPhotograph, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_OnEnterPhotograph, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public OnExitPhotograph OnExitPhotograph
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OnExitPhotograph ?? (_OnExitPhotograph = new OnExitPhotograph(((UnrealObject)this).NativePtr + __PropertyOffset_OnExitPhotograph, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_OnExitPhotograph, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public 被控物撞到水面时 被控物撞到水面时
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _被控物撞到水面时 ?? (_被控物撞到水面时 = new 被控物撞到水面时(((UnrealObject)this).NativePtr + __PropertyOffset_被控物撞到水面时, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_被控物撞到水面时, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public 开始吸取污染物 开始吸取污染物
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _开始吸取污染物 ?? (_开始吸取污染物 = new 开始吸取污染物(((UnrealObject)this).NativePtr + __PropertyOffset_开始吸取污染物, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_开始吸取污染物, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public 停止吸取污染物 停止吸取污染物
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _停止吸取污染物 ?? (_停止吸取污染物 = new 停止吸取污染物(((UnrealObject)this).NativePtr + __PropertyOffset_停止吸取污染物, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_停止吸取污染物, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public 当捕鱼船创建时 当捕鱼船创建时
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _当捕鱼船创建时 ?? (_当捕鱼船创建时 = new 当捕鱼船创建时(((UnrealObject)this).NativePtr + __PropertyOffset_当捕鱼船创建时, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_当捕鱼船创建时, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public 子弹撞到水面时 子弹撞到水面时
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _子弹撞到水面时 ?? (_子弹撞到水面时 = new 子弹撞到水面时(((UnrealObject)this).NativePtr + __PropertyOffset_子弹撞到水面时, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_子弹撞到水面时, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public 当有角色复活时 当有角色复活时
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _当有角色复活时 ?? (_当有角色复活时 = new 当有角色复活时(((UnrealObject)this).NativePtr + __PropertyOffset_当有角色复活时, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_当有角色复活时, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public 武器交互场景时 武器交互场景时
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _武器交互场景时 ?? (_武器交互场景时 = new 武器交互场景时(((UnrealObject)this).NativePtr + __PropertyOffset_武器交互场景时, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_武器交互场景时, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public 当浮游炮瞄准可以自动开炮时 当浮游炮瞄准可以自动开炮时
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _当浮游炮瞄准可以自动开炮时 ?? (_当浮游炮瞄准可以自动开炮时 = new 当浮游炮瞄准可以自动开炮时(((UnrealObject)this).NativePtr + __PropertyOffset_当浮游炮瞄准可以自动开炮时, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_当浮游炮瞄准可以自动开炮时, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public 音乐节拍事件触发时 音乐节拍事件触发时
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _音乐节拍事件触发时 ?? (_音乐节拍事件触发时 = new 音乐节拍事件触发时(((UnrealObject)this).NativePtr + __PropertyOffset_音乐节拍事件触发时, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_音乐节拍事件触发时, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public 当触发结算镜头时 当触发结算镜头时
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _当触发结算镜头时 ?? (_当触发结算镜头时 = new 当触发结算镜头时(((UnrealObject)this).NativePtr + __PropertyOffset_当触发结算镜头时, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_当触发结算镜头时, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public 当触发相机注视时 当触发相机注视时
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _当触发相机注视时 ?? (_当触发相机注视时 = new 当触发相机注视时(((UnrealObject)this).NativePtr + __PropertyOffset_当触发相机注视时, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_当触发相机注视时, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public 演出状态改变时 演出状态改变时
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _演出状态改变时 ?? (_演出状态改变时 = new 演出状态改变时(((UnrealObject)this).NativePtr + __PropertyOffset_演出状态改变时, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_演出状态改变时, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public 触发NPC脚印事件 触发NPC脚印事件
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _触发NPC脚印事件 ?? (_触发NPC脚印事件 = new 触发NPC脚印事件(((UnrealObject)this).NativePtr + __PropertyOffset_触发NPC脚印事件, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_触发NPC脚印事件, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public 单位可被弹反时 单位可被弹反时
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _单位可被弹反时 ?? (_单位可被弹反时 = new 单位可被弹反时(((UnrealObject)this).NativePtr + __PropertyOffset_单位可被弹反时, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_单位可被弹反时, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/UI/Manager/BP_EventManager.BP_EventManager_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_EventManager_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_EventManager_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_EventManager_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
