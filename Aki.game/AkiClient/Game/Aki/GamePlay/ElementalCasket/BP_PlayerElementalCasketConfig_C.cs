using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.GamePlay.ElementalCasket;

[UnrealObjectPath("/Game/Aki/GamePlay/ElementalCasket/BP_PlayerElementalCasketConfig.BP_PlayerElementalCasketConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_PlayerElementalCasketConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/GamePlay/ElementalCasket/BP_PlayerElementalCasketConfig.BP_PlayerElementalCasketConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_匣子核心路径;

	private FSoftObjectPath? _匣子核心路径;

	internal static int __PropertyOffset_领域半径;

	internal static int __PropertyOffset_领域元素配置;

	private TMap<TEnumAsByte<ECasketElementType>, SPlayerElementalFieldConfig>? _领域元素配置;

	internal static int __PropertyOffset_重置核心特效;

	private TMap<TEnumAsByte<ECasketElementType>, TSoftObjectPtr<EffectModelGroup>>? _重置核心特效;

	internal static int __PropertyOffset_核心位置偏移;

	internal static int __PropertyOffset_核心基础旋转;

	internal static int __PropertyOffset_拉取时间;

	internal static int __PropertyOffset_拉取延迟时间;

	internal static int __PropertyOffset_牵引时间;

	internal static int __PropertyOffset_牵引高度;

	internal static int __PropertyOffset_归还时间;

	internal static int __PropertyOffset_归还延迟时间;

	internal static int __PropertyOffset_下落时间;

	internal static int __PropertyOffset_下落高度;

	internal static int __PropertyOffset_位置插值速度;

	internal static int __PropertyOffset_旋转插值速度;

	internal static int __PropertyOffset_插值距离上限;

	internal static int __PropertyOffset_匹配延迟时间;

	internal static int __PropertyOffset_匹配移动时间;

	internal static int __PropertyOffset_取消匹配延迟时间;

	internal static int __PropertyOffset_取消匹配移动时间;

	internal static int __PropertyOffset_匣子核心音频;

	private TMap<TEnumAsByte<ECasketElementType>, SPlayerElementalCoreAudioConfig>? _匣子核心音频;

	public FSoftObjectPath 匣子核心路径
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FSoftObjectPath obj = _匣子核心路径;
			if (obj == null)
			{
				FSoftObjectPath val = new FSoftObjectPath(((UnrealObject)this).NativePtr + __PropertyOffset_匣子核心路径, (UnrealObject)(object)this);
				FSoftObjectPath val2 = val;
				_匣子核心路径 = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_匣子核心路径, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe float 领域半径
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_领域半径);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_领域半径) = value;
		}
	}

	public TMap<TEnumAsByte<ECasketElementType>, SPlayerElementalFieldConfig> 领域元素配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _领域元素配置 ?? (_领域元素配置 = new TMap<TEnumAsByte<ECasketElementType>, SPlayerElementalFieldConfig>(((UnrealObject)this).NativePtr + __PropertyOffset_领域元素配置, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<ECasketElementType>, SPlayerElementalFieldConfig>(领域元素配置, value);
		}
	}

	public TMap<TEnumAsByte<ECasketElementType>, TSoftObjectPtr<EffectModelGroup>> 重置核心特效
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _重置核心特效 ?? (_重置核心特效 = new TMap<TEnumAsByte<ECasketElementType>, TSoftObjectPtr<EffectModelGroup>>(((UnrealObject)this).NativePtr + __PropertyOffset_重置核心特效, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<ECasketElementType>, TSoftObjectPtr<EffectModelGroup>>(重置核心特效, value);
		}
	}

	public unsafe FVector 核心位置偏移
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_核心位置偏移));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_核心位置偏移), value);
		}
	}

	public unsafe FRotator 核心基础旋转
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_核心基础旋转));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_核心基础旋转), value);
		}
	}

	public unsafe float 拉取时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_拉取时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_拉取时间) = value;
		}
	}

	public unsafe float 拉取延迟时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_拉取延迟时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_拉取延迟时间) = value;
		}
	}

	public unsafe float 牵引时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_牵引时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_牵引时间) = value;
		}
	}

	public unsafe int 牵引高度
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_牵引高度);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_牵引高度) = value;
		}
	}

	public unsafe float 归还时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_归还时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_归还时间) = value;
		}
	}

	public unsafe float 归还延迟时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_归还延迟时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_归还延迟时间) = value;
		}
	}

	public unsafe float 下落时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_下落时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_下落时间) = value;
		}
	}

	public unsafe int 下落高度
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_下落高度);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_下落高度) = value;
		}
	}

	public unsafe int 位置插值速度
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_位置插值速度);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_位置插值速度) = value;
		}
	}

	public unsafe int 旋转插值速度
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_旋转插值速度);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_旋转插值速度) = value;
		}
	}

	public unsafe int 插值距离上限
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_插值距离上限);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_插值距离上限) = value;
		}
	}

	public unsafe float 匹配延迟时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_匹配延迟时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_匹配延迟时间) = value;
		}
	}

	public unsafe float 匹配移动时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_匹配移动时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_匹配移动时间) = value;
		}
	}

	public unsafe float 取消匹配延迟时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_取消匹配延迟时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_取消匹配延迟时间) = value;
		}
	}

	public unsafe float 取消匹配移动时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_取消匹配移动时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_取消匹配移动时间) = value;
		}
	}

	public TMap<TEnumAsByte<ECasketElementType>, SPlayerElementalCoreAudioConfig> 匣子核心音频
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _匣子核心音频 ?? (_匣子核心音频 = new TMap<TEnumAsByte<ECasketElementType>, SPlayerElementalCoreAudioConfig>(((UnrealObject)this).NativePtr + __PropertyOffset_匣子核心音频, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<ECasketElementType>, SPlayerElementalCoreAudioConfig>(匣子核心音频, value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/GamePlay/ElementalCasket/BP_PlayerElementalCasketConfig.BP_PlayerElementalCasketConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_PlayerElementalCasketConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_PlayerElementalCasketConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_PlayerElementalCasketConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
