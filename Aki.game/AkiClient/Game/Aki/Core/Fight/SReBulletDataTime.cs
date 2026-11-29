using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Core.Fight;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Core/Fight/SReBulletDataTime.SReBulletDataTime")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SReBulletDataTime : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Core/Fight/SReBulletDataTime.SReBulletDataTime";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_是否跟随攻击者顿帧;

	internal static int __PropertyOffset_攻击顿帧忽略攻击者;

	internal static int __PropertyOffset_攻击顿帧;

	private STimeScale? _攻击顿帧;

	internal static int __PropertyOffset_受击顿帧;

	private STimeScale? _受击顿帧;

	internal static int __PropertyOffset_命中弱点攻击者顿帧;

	private STimeScale? _命中弱点攻击者顿帧;

	internal static int __PropertyOffset_命中弱点受击者顿帧;

	private STimeScale? _命中弱点受击者顿帧;

	internal static int __PropertyOffset_强制影响区域内子弹;

	internal static int __PropertyOffset_区域受击者时间膨胀;

	internal static int __PropertyOffset_自定义连携顿帧单位key;

	internal static int __PropertyOffset_时间膨胀失效;

	internal static int __PropertyOffset_子弹销毁时移除受击顿帧;

	public unsafe bool 是否跟随攻击者顿帧
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否跟随攻击者顿帧);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否跟随攻击者顿帧) = value;
		}
	}

	public unsafe bool 攻击顿帧忽略攻击者
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_攻击顿帧忽略攻击者);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_攻击顿帧忽略攻击者) = value;
		}
	}

	public STimeScale 攻击顿帧
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _攻击顿帧 ?? (_攻击顿帧 = new STimeScale(((UnrealObject)this).NativePtr + __PropertyOffset_攻击顿帧, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(STimeScale.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_攻击顿帧, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public STimeScale 受击顿帧
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _受击顿帧 ?? (_受击顿帧 = new STimeScale(((UnrealObject)this).NativePtr + __PropertyOffset_受击顿帧, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(STimeScale.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_受击顿帧, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public STimeScale 命中弱点攻击者顿帧
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _命中弱点攻击者顿帧 ?? (_命中弱点攻击者顿帧 = new STimeScale(((UnrealObject)this).NativePtr + __PropertyOffset_命中弱点攻击者顿帧, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(STimeScale.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_命中弱点攻击者顿帧, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public STimeScale 命中弱点受击者顿帧
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _命中弱点受击者顿帧 ?? (_命中弱点受击者顿帧 = new STimeScale(((UnrealObject)this).NativePtr + __PropertyOffset_命中弱点受击者顿帧, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(STimeScale.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_命中弱点受击者顿帧, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool 强制影响区域内子弹
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_强制影响区域内子弹);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_强制影响区域内子弹) = value;
		}
	}

	public unsafe bool 区域受击者时间膨胀
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_区域受击者时间膨胀);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_区域受击者时间膨胀) = value;
		}
	}

	public unsafe string 自定义连携顿帧单位key
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_自定义连携顿帧单位key));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_自定义连携顿帧单位key), value);
		}
	}

	public unsafe float 时间膨胀失效
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_时间膨胀失效);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_时间膨胀失效) = value;
		}
	}

	public unsafe bool 子弹销毁时移除受击顿帧
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹销毁时移除受击顿帧);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹销毁时移除受击顿帧) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Core/Fight/SReBulletDataTime.SReBulletDataTime", ref _ScriptStructPtr));
	}

	public SReBulletDataTime()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SReBulletDataTime(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SReBulletDataTime(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SReBulletDataTime(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SReBulletDataTime(Pointer, MemoryOwner);
	}
}
