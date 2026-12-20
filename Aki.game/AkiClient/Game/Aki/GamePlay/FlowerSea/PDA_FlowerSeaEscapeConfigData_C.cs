using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.GamePlay.FlowerSea;

[UnrealObjectPath("/Game/Aki/GamePlay/FlowerSea/PDA_FlowerSeaEscapeConfigData.PDA_FlowerSeaEscapeConfigData_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class PDA_FlowerSeaEscapeConfigData_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/GamePlay/FlowerSea/PDA_FlowerSeaEscapeConfigData.PDA_FlowerSeaEscapeConfigData_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_花海起点;

	internal static int __PropertyOffset_推进方向;

	internal static int __PropertyOffset_花海长度;

	internal static int __PropertyOffset_推进速度;

	internal static int __PropertyOffset_花路半宽;

	internal static int __PropertyOffset_前探距离;

	internal static int __PropertyOffset_移动音效;

	public unsafe FVectorDouble 花海起点
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVectorDouble>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_花海起点));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_花海起点), value);
		}
	}

	public unsafe FRotator 推进方向
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_推进方向));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_推进方向), value);
		}
	}

	public unsafe float 花海长度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_花海长度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_花海长度) = value;
		}
	}

	public unsafe float 推进速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_推进速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_推进速度) = value;
		}
	}

	public unsafe float 花路半宽
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_花路半宽);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_花路半宽) = value;
		}
	}

	public unsafe float 前探距离
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_前探距离);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_前探距离) = value;
		}
	}

	public unsafe string 移动音效
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_移动音效));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_移动音效), value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/GamePlay/FlowerSea/PDA_FlowerSeaEscapeConfigData.PDA_FlowerSeaEscapeConfigData_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public PDA_FlowerSeaEscapeConfigData_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public PDA_FlowerSeaEscapeConfigData_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected PDA_FlowerSeaEscapeConfigData_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
