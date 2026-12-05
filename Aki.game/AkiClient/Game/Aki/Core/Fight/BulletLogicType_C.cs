using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Core.Fight;

[UnrealObjectPath("/Game/Aki/Core/Fight/BulletLogicType.BulletLogicType_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BulletLogicType_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Core/Fight/BulletLogicType.BulletLogicType_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_次数为0时销毁;

	internal static int __PropertyOffset_是否可以触发拼刀;

	internal static int __PropertyOffset_是否可以触发极限闪避;

	internal static int __PropertyOffset_拼刀忽略距离;

	internal static int __PropertyOffset_拼刀忽略角度;

	internal static int __PropertyOffset_触发前摇拼刀;

	internal static int __PropertyOffset_是否可以触发对策;

	internal static int __PropertyOffset_子弹碰撞预设;

	internal static int __PropertyOffset_子弹碰撞障碍销毁;

	internal static int __PropertyOffset_子弹碰撞单位销毁;

	internal static int __PropertyOffset_子弹类型;

	internal static int __PropertyOffset_子弹受击类型角度判断;

	internal static int __PropertyOffset_弹反通道;

	internal static int __PropertyOffset_开启水面交互;

	internal static int __PropertyOffset_预设标签;

	private FGameplayTagContainer? _预设标签;

	internal static int __PropertyOffset_只碰撞胶囊体;

	internal static int __PropertyOffset_忽略水体;

	internal static int __PropertyOffset_冰冻时销毁;

	internal static int __PropertyOffset_开启空气墙交互;

	public unsafe bool 次数为0时销毁
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_次数为0时销毁);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_次数为0时销毁) = value;
		}
	}

	public unsafe bool 是否可以触发拼刀
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否可以触发拼刀);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否可以触发拼刀) = value;
		}
	}

	public unsafe bool 是否可以触发极限闪避
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否可以触发极限闪避);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否可以触发极限闪避) = value;
		}
	}

	public unsafe bool 拼刀忽略距离
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_拼刀忽略距离);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_拼刀忽略距离) = value;
		}
	}

	public unsafe bool 拼刀忽略角度
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_拼刀忽略角度);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_拼刀忽略角度) = value;
		}
	}

	public unsafe bool 触发前摇拼刀
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_触发前摇拼刀);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_触发前摇拼刀) = value;
		}
	}

	public unsafe bool 是否可以触发对策
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否可以触发对策);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否可以触发对策) = value;
		}
	}

	public unsafe FName 子弹碰撞预设
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹碰撞预设));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹碰撞预设), value);
		}
	}

	public unsafe bool 子弹碰撞障碍销毁
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹碰撞障碍销毁);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹碰撞障碍销毁) = value;
		}
	}

	public unsafe bool 子弹碰撞单位销毁
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹碰撞单位销毁);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹碰撞单位销毁) = value;
		}
	}

	public unsafe TEnumAsByte<AkiClient.Game.Aki.Character.BaseCharacter.EBulletType> 子弹类型
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<AkiClient.Game.Aki.Character.BaseCharacter.EBulletType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹类型));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹类型), value);
		}
	}

	public unsafe TEnumAsByte<AkiClient.Game.Aki.Character.BaseCharacter.EBulletHitDirectionType> 子弹受击类型角度判断
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<AkiClient.Game.Aki.Character.BaseCharacter.EBulletHitDirectionType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹受击类型角度判断));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹受击类型角度判断), value);
		}
	}

	public unsafe int 弹反通道
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_弹反通道);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_弹反通道) = value;
		}
	}

	public unsafe bool 开启水面交互
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_开启水面交互);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_开启水面交互) = value;
		}
	}

	public FGameplayTagContainer 预设标签
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _预设标签;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_预设标签, (UnrealObject)(object)this);
				FGameplayTagContainer val2 = val;
				_预设标签 = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_预设标签, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe string 只碰撞胶囊体
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_只碰撞胶囊体));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_只碰撞胶囊体), value);
		}
	}

	public unsafe bool 忽略水体
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_忽略水体);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_忽略水体) = value;
		}
	}

	public unsafe bool 冰冻时销毁
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_冰冻时销毁);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_冰冻时销毁) = value;
		}
	}

	public unsafe bool 开启空气墙交互
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_开启空气墙交互);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_开启空气墙交互) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Core/Fight/BulletLogicType.BulletLogicType_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BulletLogicType_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BulletLogicType_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BulletLogicType_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
