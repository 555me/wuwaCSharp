using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.Input.ControlMonster;

[UnrealObjectPath("/Game/Aki/Character/Input/ControlMonster/ICM_AutomaticFlight_DataBase.ICM_AutomaticFlight_DataBase_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class ICM_AutomaticFlight_DataBase_C : UKuroBpDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/Input/ControlMonster/ICM_AutomaticFlight_DataBase.ICM_AutomaticFlight_DataBase_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_低飞行速度;

	internal static int __PropertyOffset_标准飞行速度;

	internal static int __PropertyOffset_高飞行速度;

	internal static int __PropertyOffset_速度过渡曲线;

	internal static int __PropertyOffset_前向轴输入响应比例;

	internal static int __PropertyOffset_前向轴输入响应技能;

	internal static int __PropertyOffset_后向轴输入响应比例;

	internal static int __PropertyOffset_后向轴输入响应技能;

	public unsafe float 低飞行速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_低飞行速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_低飞行速度) = value;
		}
	}

	public unsafe float 标准飞行速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_标准飞行速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_标准飞行速度) = value;
		}
	}

	public unsafe float 高飞行速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_高飞行速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_高飞行速度) = value;
		}
	}

	public unsafe UCurveVector? 速度过渡曲线
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveVector>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_速度过渡曲线));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_速度过渡曲线), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float 前向轴输入响应比例
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_前向轴输入响应比例);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_前向轴输入响应比例) = value;
		}
	}

	public unsafe int 前向轴输入响应技能
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_前向轴输入响应技能);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_前向轴输入响应技能) = value;
		}
	}

	public unsafe float 后向轴输入响应比例
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_后向轴输入响应比例);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_后向轴输入响应比例) = value;
		}
	}

	public unsafe int 后向轴输入响应技能
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_后向轴输入响应技能);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_后向轴输入响应技能) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/Input/ControlMonster/ICM_AutomaticFlight_DataBase.ICM_AutomaticFlight_DataBase_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public ICM_AutomaticFlight_DataBase_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public ICM_AutomaticFlight_DataBase_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected ICM_AutomaticFlight_DataBase_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
