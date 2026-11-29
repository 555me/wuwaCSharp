using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Core.Fight;

[UnrealObjectPath("/Game/Aki/Core/Fight/SReBulletDataMain.SReBulletDataMain")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SReBulletDataMain : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Core/Fight/SReBulletDataMain.SReBulletDataMain";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_子弹名称;

	internal static int __PropertyOffset_基础设置;

	private SReBulletDataBase? _基础设置;

	internal static int __PropertyOffset_逻辑设置;

	private SReBulletDataLogic? _逻辑设置;

	internal static int __PropertyOffset_瞄准设置;

	internal static int __PropertyOffset_移动设置;

	private SReBulletDataMove? _移动设置;

	internal static int __PropertyOffset_表现效果设置;

	private SReBulletDataPerformance? _表现效果设置;

	internal static int __PropertyOffset_时间膨胀;

	private SReBulletDataTime? _时间膨胀;

	internal static int __PropertyOffset_执行逻辑;

	private SReBulletDataExe? _执行逻辑;

	internal static int __PropertyOffset_缩放设置;

	private SReBulletDataScale? _缩放设置;

	internal static int __PropertyOffset_召唤实体;

	internal static int __PropertyOffset_子子弹设置;

	private TArray<SReBulletDataChildren>? _子子弹设置;

	internal static int __PropertyOffset_障碍检测;

	internal static int __PropertyOffset_环境交互;

	private SReBulletDataInteraction? _环境交互;

	public unsafe FName 子弹名称
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹名称));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹名称), value);
		}
	}

	public SReBulletDataBase 基础设置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _基础设置 ?? (_基础设置 = new SReBulletDataBase(((UnrealObject)this).NativePtr + __PropertyOffset_基础设置, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SReBulletDataBase.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_基础设置, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SReBulletDataLogic 逻辑设置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _逻辑设置 ?? (_逻辑设置 = new SReBulletDataLogic(((UnrealObject)this).NativePtr + __PropertyOffset_逻辑设置, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SReBulletDataLogic.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_逻辑设置, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe SReBulletDataAimed 瞄准设置
	{
		get
		{
			return *(SReBulletDataAimed*)(((UnrealObject)this).NativePtr + __PropertyOffset_瞄准设置);
		}
		set
		{
			*(SReBulletDataAimed*)(((UnrealObject)this).NativePtr + __PropertyOffset_瞄准设置) = value;
		}
	}

	public SReBulletDataMove 移动设置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _移动设置 ?? (_移动设置 = new SReBulletDataMove(((UnrealObject)this).NativePtr + __PropertyOffset_移动设置, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SReBulletDataMove.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_移动设置, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SReBulletDataPerformance 表现效果设置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _表现效果设置 ?? (_表现效果设置 = new SReBulletDataPerformance(((UnrealObject)this).NativePtr + __PropertyOffset_表现效果设置, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SReBulletDataPerformance.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_表现效果设置, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SReBulletDataTime 时间膨胀
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _时间膨胀 ?? (_时间膨胀 = new SReBulletDataTime(((UnrealObject)this).NativePtr + __PropertyOffset_时间膨胀, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SReBulletDataTime.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_时间膨胀, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SReBulletDataExe 执行逻辑
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _执行逻辑 ?? (_执行逻辑 = new SReBulletDataExe(((UnrealObject)this).NativePtr + __PropertyOffset_执行逻辑, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SReBulletDataExe.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_执行逻辑, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SReBulletDataScale 缩放设置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _缩放设置 ?? (_缩放设置 = new SReBulletDataScale(((UnrealObject)this).NativePtr + __PropertyOffset_缩放设置, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SReBulletDataScale.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_缩放设置, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe SReBulletDataEntity 召唤实体
	{
		get
		{
			return *(SReBulletDataEntity*)(((UnrealObject)this).NativePtr + __PropertyOffset_召唤实体);
		}
		set
		{
			*(SReBulletDataEntity*)(((UnrealObject)this).NativePtr + __PropertyOffset_召唤实体) = value;
		}
	}

	public TArray<SReBulletDataChildren> 子子弹设置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _子子弹设置 ?? (_子子弹设置 = new TArray<SReBulletDataChildren>(((UnrealObject)this).NativePtr + __PropertyOffset_子子弹设置, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SReBulletDataChildren>(子子弹设置, value);
		}
	}

	public unsafe SReBulletDataObstacles 障碍检测
	{
		get
		{
			return Unsafe.Read<SReBulletDataObstacles>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_障碍检测));
		}
		set
		{
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_障碍检测), value);
		}
	}

	public SReBulletDataInteraction 环境交互
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _环境交互 ?? (_环境交互 = new SReBulletDataInteraction(((UnrealObject)this).NativePtr + __PropertyOffset_环境交互, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SReBulletDataInteraction.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_环境交互, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Core/Fight/SReBulletDataMain.SReBulletDataMain", ref _ScriptStructPtr));
	}

	public SReBulletDataMain()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SReBulletDataMain(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SReBulletDataMain(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SReBulletDataMain(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SReBulletDataMain(Pointer, MemoryOwner);
	}
}
