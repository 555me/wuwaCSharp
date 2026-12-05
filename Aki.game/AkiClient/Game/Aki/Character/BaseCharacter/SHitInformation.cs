using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Core.Fight;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SHitInformation.SHitInformation")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SHitInformation : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SHitInformation.SHitInformation";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_攻击者;

	internal static int __PropertyOffset_受击者;

	internal static int __PropertyOffset_被击效果;

	private SHitEffect? _被击效果;

	internal static int __PropertyOffset_子弹ID;

	internal static int __PropertyOffset_受击特效位置;

	internal static int __PropertyOffset_受击特效旋转;

	internal static int __PropertyOffset_是否震动;

	internal static int __PropertyOffset_受击部位;

	internal static int __PropertyOffset_受击位置;

	internal static int __PropertyOffset_技能等级;

	internal static int __PropertyOffset_重构子弹数据;

	private SReBulletDataMain? _重构子弹数据;

	internal static int __PropertyOffset_子弹逻辑预设;

	internal static int __PropertyOffset_子弹表ID;

	internal static int __PropertyOffset_伤害类型;

	internal static int __PropertyOffset_伤害ID;

	public unsafe TsBaseCharacter? 攻击者
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<TsBaseCharacter>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_攻击者));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_攻击者), (IUnrealUObject)(object)value);
		}
	}

	public unsafe TsBaseCharacter? 受击者
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<TsBaseCharacter>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_受击者));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_受击者), (IUnrealUObject)(object)value);
		}
	}

	public SHitEffect 被击效果
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _被击效果 ?? (_被击效果 = new SHitEffect(((UnrealObject)this).NativePtr + __PropertyOffset_被击效果, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SHitEffect.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_被击效果, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe int 子弹ID
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹ID);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹ID) = value;
		}
	}

	public unsafe FVector 受击特效位置
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_受击特效位置));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_受击特效位置), value);
		}
	}

	public unsafe FRotator 受击特效旋转
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_受击特效旋转));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_受击特效旋转), value);
		}
	}

	public unsafe bool 是否震动
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否震动);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否震动) = value;
		}
	}

	public unsafe FName 受击部位
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_受击部位));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_受击部位), value);
		}
	}

	public unsafe FVector 受击位置
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_受击位置));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_受击位置), value);
		}
	}

	public unsafe int 技能等级
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_技能等级);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_技能等级) = value;
		}
	}

	public SReBulletDataMain 重构子弹数据
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _重构子弹数据 ?? (_重构子弹数据 = new SReBulletDataMain(((UnrealObject)this).NativePtr + __PropertyOffset_重构子弹数据, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SReBulletDataMain.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_重构子弹数据, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe BulletLogicType_C? 子弹逻辑预设
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<BulletLogicType_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹逻辑预设));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹逻辑预设), (IUnrealUObject)(object)value);
		}
	}

	public unsafe string 子弹表ID
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹表ID));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹表ID), value);
		}
	}

	public unsafe int 伤害类型
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_伤害类型);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_伤害类型) = value;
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

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SHitInformation.SHitInformation", ref _ScriptStructPtr));
	}

	public SHitInformation()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SHitInformation(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SHitInformation(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SHitInformation(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SHitInformation(Pointer, MemoryOwner);
	}
}
