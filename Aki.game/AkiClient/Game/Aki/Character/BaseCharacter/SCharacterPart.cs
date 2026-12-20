using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SCharacterPart.SCharacterPart")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SCharacterPart : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SCharacterPart.SCharacterPart";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_部位名;

	internal static int __PropertyOffset_骨骼名;

	private TArray<string>? _骨骼名;

	internal static int __PropertyOffset_是否独立承伤;

	internal static int __PropertyOffset_是否出生激活;

	internal static int __PropertyOffset_部位标签;

	internal static int __PropertyOffset_部位激活标签;

	internal static int __PropertyOffset_继承生命值比例;

	internal static int __PropertyOffset_是否弱点;

	internal static int __PropertyOffset_弱点攻击类型;

	private TSet<TEnumAsByte<EBulletType>>? _弱点攻击类型;

	internal static int __PropertyOffset_弱点受击角度;

	internal static int __PropertyOffset_精准弱点受击角度判定;

	internal static int __PropertyOffset_碰撞框朝向;

	private TMap<string, string>? _碰撞框朝向;

	internal static int __PropertyOffset_是否盾牌;

	internal static int __PropertyOffset_格挡判定角度;

	internal static int __PropertyOffset_是否传递伤害;

	internal static int __PropertyOffset_是否在目标创建时显示部位状态条;

	internal static int __PropertyOffset_部位状态条骨骼插槽;

	internal static int __PropertyOffset_受击后血条显示时长;

	internal static int __PropertyOffset_属性快照Buff列表;

	private TArray<long>? _属性快照Buff列表;

	internal static int __PropertyOffset_扫描特效;

	internal static int __PropertyOffset_被扫描播放特效;

	private FSoftObjectPath? _被扫描播放特效;

	internal static int __PropertyOffset_扫描特效绑定骨骼名;

	internal static int __PropertyOffset_扫描材质特效;

	internal static int __PropertyOffset_合体骨骼名;

	internal static int __PropertyOffset_本体伤害不超过部位总血量;

	public unsafe string 部位名
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_部位名));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_部位名), value);
		}
	}

	public TArray<string> 骨骼名
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _骨骼名 ?? (_骨骼名 = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_骨骼名, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<string>(骨骼名, value);
		}
	}

	public unsafe bool 是否独立承伤
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否独立承伤);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否独立承伤) = value;
		}
	}

	public unsafe bool 是否出生激活
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否出生激活);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否出生激活) = value;
		}
	}

	public unsafe FGameplayTag 部位标签
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_部位标签));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_部位标签), value);
		}
	}

	public unsafe FGameplayTag 部位激活标签
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_部位激活标签));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_部位激活标签), value);
		}
	}

	public unsafe float 继承生命值比例
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_继承生命值比例);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_继承生命值比例) = value;
		}
	}

	public unsafe bool 是否弱点
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否弱点);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否弱点) = value;
		}
	}

	public TSet<TEnumAsByte<EBulletType>> 弱点攻击类型
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _弱点攻击类型 ?? (_弱点攻击类型 = new TSet<TEnumAsByte<EBulletType>>(((UnrealObject)this).NativePtr + __PropertyOffset_弱点攻击类型, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TSetExtensions.CopyAssign<TEnumAsByte<EBulletType>>(弱点攻击类型, value);
		}
	}

	public unsafe float 弱点受击角度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_弱点受击角度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_弱点受击角度) = value;
		}
	}

	public unsafe bool 精准弱点受击角度判定
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_精准弱点受击角度判定);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_精准弱点受击角度判定) = value;
		}
	}

	public TMap<string, string> 碰撞框朝向
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _碰撞框朝向 ?? (_碰撞框朝向 = new TMap<string, string>(((UnrealObject)this).NativePtr + __PropertyOffset_碰撞框朝向, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<string, string>(碰撞框朝向, value);
		}
	}

	public unsafe bool 是否盾牌
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否盾牌);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否盾牌) = value;
		}
	}

	public unsafe float 格挡判定角度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_格挡判定角度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_格挡判定角度) = value;
		}
	}

	public unsafe bool 是否传递伤害
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否传递伤害);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否传递伤害) = value;
		}
	}

	public unsafe bool 是否在目标创建时显示部位状态条
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否在目标创建时显示部位状态条);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否在目标创建时显示部位状态条) = value;
		}
	}

	public unsafe FName 部位状态条骨骼插槽
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_部位状态条骨骼插槽));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_部位状态条骨骼插槽), value);
		}
	}

	public unsafe float 受击后血条显示时长
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_受击后血条显示时长);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_受击后血条显示时长) = value;
		}
	}

	public TArray<long> 属性快照Buff列表
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _属性快照Buff列表 ?? (_属性快照Buff列表 = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_属性快照Buff列表, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(属性快照Buff列表, value);
		}
	}

	public unsafe UEffectModelBase? 扫描特效
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UEffectModelBase>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_扫描特效));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_扫描特效), (IUnrealUObject)(object)value);
		}
	}

	public FSoftObjectPath 被扫描播放特效
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FSoftObjectPath obj = _被扫描播放特效;
			if (obj == null)
			{
				FSoftObjectPath val = new FSoftObjectPath(((UnrealObject)this).NativePtr + __PropertyOffset_被扫描播放特效, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FSoftObjectPath val2 = val;
				_被扫描播放特效 = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_被扫描播放特效, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe string 扫描特效绑定骨骼名
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_扫描特效绑定骨骼名));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_扫描特效绑定骨骼名), value);
		}
	}

	public unsafe PD_CharacterControllerData_C? 扫描材质特效
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<PD_CharacterControllerData_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_扫描材质特效));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_扫描材质特效), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FName 合体骨骼名
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_合体骨骼名));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_合体骨骼名), value);
		}
	}

	public unsafe bool 本体伤害不超过部位总血量
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_本体伤害不超过部位总血量);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_本体伤害不超过部位总血量) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SCharacterPart.SCharacterPart", ref _ScriptStructPtr));
	}

	public SCharacterPart()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SCharacterPart(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SCharacterPart(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SCharacterPart(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SCharacterPart(Pointer, MemoryOwner);
	}
}
