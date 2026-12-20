using System;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Core.Fight;

[UnrealObjectPath("/Game/Aki/Core/Fight/SReBulletDataPerformance.SReBulletDataPerformance")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SReBulletDataPerformance : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Core/Fight/SReBulletDataPerformance.SReBulletDataPerformance";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_接手父子弹的特效;

	internal static int __PropertyOffset_子弹特效DA;

	internal static int __PropertyOffset_子弹特效DA参数;

	private TMap<TEnumAsByte<EBulletEffectParam>, string>? _子弹特效DA参数;

	internal static int __PropertyOffset_特殊特效DA;

	private TMap<TEnumAsByte<EBulletSpecificEffect>, TSoftObjectPtr<UObject>>? _特殊特效DA;

	internal static int __PropertyOffset_子弹销毁调用子弹停止特效;

	internal static int __PropertyOffset_命中特效DA;

	private TMap<TEnumAsByte<EBulletHitEffect>, TSoftObjectPtr<UObject>>? _命中特效DA;

	internal static int __PropertyOffset_命中音效;

	internal static int __PropertyOffset_生成时攻击者震屏;

	internal static int __PropertyOffset_命中时攻击者震屏;

	internal static int __PropertyOffset_命中时受击者震屏;

	internal static int __PropertyOffset_命中弱点时攻击者震屏;

	internal static int __PropertyOffset_最大震动次数;

	internal static int __PropertyOffset_震屏关联到召唤兽主人;

	internal static int __PropertyOffset_AI控制时生效;

	internal static int __PropertyOffset_命中特效配置;

	private TArray<SBulletEffectOnHitConf>? _命中特效配置;

	internal static int __PropertyOffset_受击闪白;

	public unsafe bool 接手父子弹的特效
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_接手父子弹的特效);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_接手父子弹的特效) = value;
		}
	}

	public TSoftObjectPtr<UEffectModelBase> 子弹特效DA
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelBase>(((UnrealObject)this).NativePtr + __PropertyOffset_子弹特效DA, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_子弹特效DA, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TMap<TEnumAsByte<EBulletEffectParam>, string> 子弹特效DA参数
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _子弹特效DA参数 ?? (_子弹特效DA参数 = new TMap<TEnumAsByte<EBulletEffectParam>, string>(((UnrealObject)this).NativePtr + __PropertyOffset_子弹特效DA参数, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EBulletEffectParam>, string>(子弹特效DA参数, value);
		}
	}

	public TMap<TEnumAsByte<EBulletSpecificEffect>, TSoftObjectPtr<UObject>> 特殊特效DA
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _特殊特效DA ?? (_特殊特效DA = new TMap<TEnumAsByte<EBulletSpecificEffect>, TSoftObjectPtr<UObject>>(((UnrealObject)this).NativePtr + __PropertyOffset_特殊特效DA, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EBulletSpecificEffect>, TSoftObjectPtr<UObject>>(特殊特效DA, value);
		}
	}

	public unsafe bool 子弹销毁调用子弹停止特效
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹销毁调用子弹停止特效);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹销毁调用子弹停止特效) = value;
		}
	}

	public TMap<TEnumAsByte<EBulletHitEffect>, TSoftObjectPtr<UObject>> 命中特效DA
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _命中特效DA ?? (_命中特效DA = new TMap<TEnumAsByte<EBulletHitEffect>, TSoftObjectPtr<UObject>>(((UnrealObject)this).NativePtr + __PropertyOffset_命中特效DA, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EBulletHitEffect>, TSoftObjectPtr<UObject>>(命中特效DA, value);
		}
	}

	public unsafe string 命中音效
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_命中音效));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_命中音效), value);
		}
	}

	public TSoftClassPtr<UMatineeCameraShake> 生成时攻击者震屏
	{
		get
		{
			return new TSoftClassPtr<UMatineeCameraShake>(((UnrealObject)this).NativePtr + __PropertyOffset_生成时攻击者震屏, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_生成时攻击者震屏, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftClassPtr<UMatineeCameraShake> 命中时攻击者震屏
	{
		get
		{
			return new TSoftClassPtr<UMatineeCameraShake>(((UnrealObject)this).NativePtr + __PropertyOffset_命中时攻击者震屏, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_命中时攻击者震屏, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftClassPtr<UMatineeCameraShake> 命中时受击者震屏
	{
		get
		{
			return new TSoftClassPtr<UMatineeCameraShake>(((UnrealObject)this).NativePtr + __PropertyOffset_命中时受击者震屏, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_命中时受击者震屏, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftClassPtr<UMatineeCameraShake> 命中弱点时攻击者震屏
	{
		get
		{
			return new TSoftClassPtr<UMatineeCameraShake>(((UnrealObject)this).NativePtr + __PropertyOffset_命中弱点时攻击者震屏, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_命中弱点时攻击者震屏, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe int 最大震动次数
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大震动次数);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大震动次数) = value;
		}
	}

	public unsafe bool 震屏关联到召唤兽主人
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_震屏关联到召唤兽主人);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_震屏关联到召唤兽主人) = value;
		}
	}

	public unsafe bool AI控制时生效
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AI控制时生效);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AI控制时生效) = value;
		}
	}

	public TArray<SBulletEffectOnHitConf> 命中特效配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _命中特效配置 ?? (_命中特效配置 = new TArray<SBulletEffectOnHitConf>(((UnrealObject)this).NativePtr + __PropertyOffset_命中特效配置, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SBulletEffectOnHitConf>(命中特效配置, value);
		}
	}

	public TSoftObjectPtr<PD_CharacterControllerData_C> 受击闪白
	{
		get
		{
			return new TSoftObjectPtr<PD_CharacterControllerData_C>(((UnrealObject)this).NativePtr + __PropertyOffset_受击闪白, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_受击闪白, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Core/Fight/SReBulletDataPerformance.SReBulletDataPerformance", ref _ScriptStructPtr));
	}

	public SReBulletDataPerformance()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SReBulletDataPerformance(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SReBulletDataPerformance(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SReBulletDataPerformance(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SReBulletDataPerformance(Pointer, MemoryOwner);
	}
}
