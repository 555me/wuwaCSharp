using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect.WaterInteraction;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Interaction;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Interaction/PDA_InteractionPlayerConfig.PDA_InteractionPlayerConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class PDA_InteractionPlayerConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Interaction/PDA_InteractionPlayerConfig.PDA_InteractionPlayerConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_启用植被交互;

	internal static int __PropertyOffset_植被交互半径;

	internal static int __PropertyOffset_启用水面交互;

	internal static int __PropertyOffset_水特效;

	internal static int __PropertyOffset_射线向下延长;

	internal static int __PropertyOffset_自动草集群;

	internal static int __PropertyOffset_启用简易水面交互;

	internal static int __PropertyOffset_植被交互相对位置;

	public unsafe bool 启用植被交互
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用植被交互);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用植被交互) = value;
		}
	}

	public unsafe float 植被交互半径
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_植被交互半径);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_植被交互半径) = value;
		}
	}

	public unsafe bool 启用水面交互
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用水面交互);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用水面交互) = value;
		}
	}

	public unsafe PDA_WaterEffectConfigs_C? 水特效
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<PDA_WaterEffectConfigs_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_水特效));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_水特效), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float 射线向下延长
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_射线向下延长);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_射线向下延长) = value;
		}
	}

	public unsafe bool 自动草集群
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_自动草集群);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_自动草集群) = value;
		}
	}

	public unsafe bool 启用简易水面交互
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用简易水面交互);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用简易水面交互) = value;
		}
	}

	public unsafe FVector 植被交互相对位置
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_植被交互相对位置));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_植被交互相对位置), value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/Interaction/PDA_InteractionPlayerConfig.PDA_InteractionPlayerConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public PDA_InteractionPlayerConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public PDA_InteractionPlayerConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected PDA_InteractionPlayerConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
