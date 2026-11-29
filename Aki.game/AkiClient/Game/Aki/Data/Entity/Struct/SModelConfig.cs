using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Data.Common.Struct;
using AkiClient.Game.Aki.Data.Entity.Enum;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect.Enum;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Entity.Struct;

[UnrealObjectPath("/Game/Aki/Data/Entity/Struct/SModelConfig.SModelConfig")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SModelConfig : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Entity/Struct/SModelConfig.SModelConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ID;

	internal static int __PropertyOffset_蓝图;

	internal static int __PropertyOffset_网格体;

	internal static int __PropertyOffset_子网格体;

	private TArray<TSoftObjectPtr<USkeletalMesh>>? _子网格体;

	internal static int __PropertyOffset_UI用子网格体;

	private TArray<SModelChildMeshConfig>? _UI用子网格体;

	internal static int __PropertyOffset_DA;

	private FSoftObjectPath? _DA;

	internal static int __PropertyOffset_动画蓝图;

	internal static int __PropertyOffset_描述;

	internal static int __PropertyOffset_动画列表;

	private TMap<FGameplayTag, FSoftObjectPath>? _动画列表;

	internal static int __PropertyOffset_BattleSockets;

	private TArray<string>? _BattleSockets;

	internal static int __PropertyOffset_NormalSockets;

	private TArray<string>? _NormalSockets;

	internal static int __PropertyOffset_静态网格体列表;

	private TMap<FGameplayTag, FSoftObjectPath>? _静态网格体列表;

	internal static int __PropertyOffset_常驻特效列表;

	private TMap<FGameplayTag, FSoftObjectPath>? _常驻特效列表;

	internal static int __PropertyOffset_变化特效列表;

	private TMap<FGameplayTag, FSoftObjectPath>? _变化特效列表;

	internal static int __PropertyOffset_通用特效常驻参数;

	private TMap<FGameplayTag, SNiagaraParam>? _通用特效常驻参数;

	internal static int __PropertyOffset_通用特效变化参数;

	private TMap<FGameplayTag, SNiagaraParam>? _通用特效变化参数;

	internal static int __PropertyOffset_场景交互物;

	private FSoftObjectPath? _场景交互物;

	internal static int __PropertyOffset_场景交互物状态列表;

	private TMap<FGameplayTag, EKuroSceneInteractionState>? _场景交互物状态列表;

	internal static int __PropertyOffset_场景交互物特效列表;

	private TMap<FGameplayTag, TEnumAsByte<ESceneInteractionEffect>>? _场景交互物特效列表;

	internal static int __PropertyOffset_IsHiddenWithCamera;

	internal static int __PropertyOffset_ModelAlpha;

	internal static int __PropertyOffset_名字Z偏移;

	internal static int __PropertyOffset_注释时的抬升角度;

	internal static int __PropertyOffset_体型类型;

	internal static int __PropertyOffset_主角蓝透;

	internal static int __PropertyOffset_特效替换表;

	internal static int __PropertyOffset_蒙太奇替换表;

	internal static int __PropertyOffset_声骸掉落替换模型;

	internal static int __PropertyOffset_隐藏葫芦;

	internal static int __PropertyOffset_UiModelDecorationArray;

	private TArray<SModelDecorationConfig>? _UiModelDecorationArray;

	internal static int __PropertyOffset_骑摩托位置偏移;

	internal static int __PropertyOffset_ToonCustomStencilValue;

	public unsafe int ID
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ID);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ID) = value;
		}
	}

	public TSoftClassPtr<AActor> 蓝图
	{
		get
		{
			return new TSoftClassPtr<AActor>(((UnrealObject)this).NativePtr + __PropertyOffset_蓝图, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_蓝图, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<USkeletalMesh> 网格体
	{
		get
		{
			return new TSoftObjectPtr<USkeletalMesh>(((UnrealObject)this).NativePtr + __PropertyOffset_网格体, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_网格体, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TArray<TSoftObjectPtr<USkeletalMesh>> 子网格体
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _子网格体 ?? (_子网格体 = new TArray<TSoftObjectPtr<USkeletalMesh>>(((UnrealObject)this).NativePtr + __PropertyOffset_子网格体, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<TSoftObjectPtr<USkeletalMesh>>(子网格体, value);
		}
	}

	public TArray<SModelChildMeshConfig> UI用子网格体
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _UI用子网格体 ?? (_UI用子网格体 = new TArray<SModelChildMeshConfig>(((UnrealObject)this).NativePtr + __PropertyOffset_UI用子网格体, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SModelChildMeshConfig>(UI用子网格体, value);
		}
	}

	public FSoftObjectPath DA
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FSoftObjectPath obj = _DA;
			if (obj == null)
			{
				FSoftObjectPath val = new FSoftObjectPath(((UnrealObject)this).NativePtr + __PropertyOffset_DA, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FSoftObjectPath val2 = val;
				_DA = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_DA, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public TSoftClassPtr<UAnimInstance> 动画蓝图
	{
		get
		{
			return new TSoftClassPtr<UAnimInstance>(((UnrealObject)this).NativePtr + __PropertyOffset_动画蓝图, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_动画蓝图, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe string 描述
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_描述));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_描述), value);
		}
	}

	public TMap<FGameplayTag, FSoftObjectPath> 动画列表
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _动画列表 ?? (_动画列表 = new TMap<FGameplayTag, FSoftObjectPath>(((UnrealObject)this).NativePtr + __PropertyOffset_动画列表, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<FGameplayTag, FSoftObjectPath>(动画列表, value);
		}
	}

	public TArray<string> BattleSockets
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BattleSockets ?? (_BattleSockets = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_BattleSockets, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<string>(BattleSockets, value);
		}
	}

	public TArray<string> NormalSockets
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _NormalSockets ?? (_NormalSockets = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_NormalSockets, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<string>(NormalSockets, value);
		}
	}

	public TMap<FGameplayTag, FSoftObjectPath> 静态网格体列表
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _静态网格体列表 ?? (_静态网格体列表 = new TMap<FGameplayTag, FSoftObjectPath>(((UnrealObject)this).NativePtr + __PropertyOffset_静态网格体列表, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<FGameplayTag, FSoftObjectPath>(静态网格体列表, value);
		}
	}

	public TMap<FGameplayTag, FSoftObjectPath> 常驻特效列表
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _常驻特效列表 ?? (_常驻特效列表 = new TMap<FGameplayTag, FSoftObjectPath>(((UnrealObject)this).NativePtr + __PropertyOffset_常驻特效列表, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<FGameplayTag, FSoftObjectPath>(常驻特效列表, value);
		}
	}

	public TMap<FGameplayTag, FSoftObjectPath> 变化特效列表
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _变化特效列表 ?? (_变化特效列表 = new TMap<FGameplayTag, FSoftObjectPath>(((UnrealObject)this).NativePtr + __PropertyOffset_变化特效列表, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<FGameplayTag, FSoftObjectPath>(变化特效列表, value);
		}
	}

	public TMap<FGameplayTag, SNiagaraParam> 通用特效常驻参数
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _通用特效常驻参数 ?? (_通用特效常驻参数 = new TMap<FGameplayTag, SNiagaraParam>(((UnrealObject)this).NativePtr + __PropertyOffset_通用特效常驻参数, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<FGameplayTag, SNiagaraParam>(通用特效常驻参数, value);
		}
	}

	public TMap<FGameplayTag, SNiagaraParam> 通用特效变化参数
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _通用特效变化参数 ?? (_通用特效变化参数 = new TMap<FGameplayTag, SNiagaraParam>(((UnrealObject)this).NativePtr + __PropertyOffset_通用特效变化参数, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<FGameplayTag, SNiagaraParam>(通用特效变化参数, value);
		}
	}

	public FSoftObjectPath 场景交互物
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FSoftObjectPath obj = _场景交互物;
			if (obj == null)
			{
				FSoftObjectPath val = new FSoftObjectPath(((UnrealObject)this).NativePtr + __PropertyOffset_场景交互物, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FSoftObjectPath val2 = val;
				_场景交互物 = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_场景交互物, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public TMap<FGameplayTag, EKuroSceneInteractionState> 场景交互物状态列表
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _场景交互物状态列表 ?? (_场景交互物状态列表 = new TMap<FGameplayTag, EKuroSceneInteractionState>(((UnrealObject)this).NativePtr + __PropertyOffset_场景交互物状态列表, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<FGameplayTag, EKuroSceneInteractionState>(场景交互物状态列表, value);
		}
	}

	public TMap<FGameplayTag, TEnumAsByte<ESceneInteractionEffect>> 场景交互物特效列表
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _场景交互物特效列表 ?? (_场景交互物特效列表 = new TMap<FGameplayTag, TEnumAsByte<ESceneInteractionEffect>>(((UnrealObject)this).NativePtr + __PropertyOffset_场景交互物特效列表, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<FGameplayTag, TEnumAsByte<ESceneInteractionEffect>>(场景交互物特效列表, value);
		}
	}

	public unsafe bool IsHiddenWithCamera
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsHiddenWithCamera);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsHiddenWithCamera) = value;
		}
	}

	public unsafe float ModelAlpha
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ModelAlpha);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ModelAlpha) = value;
		}
	}

	public unsafe int 名字Z偏移
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_名字Z偏移);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_名字Z偏移) = value;
		}
	}

	public unsafe float 注释时的抬升角度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_注释时的抬升角度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_注释时的抬升角度) = value;
		}
	}

	public unsafe TEnumAsByte<EBodyType> 体型类型
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EBodyType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_体型类型));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_体型类型), value);
		}
	}

	public unsafe bool 主角蓝透
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_主角蓝透);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_主角蓝透) = value;
		}
	}

	public TSoftObjectPtr<UDataTable> 特效替换表
	{
		get
		{
			return new TSoftObjectPtr<UDataTable>(((UnrealObject)this).NativePtr + __PropertyOffset_特效替换表, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_特效替换表, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UDataTable> 蒙太奇替换表
	{
		get
		{
			return new TSoftObjectPtr<UDataTable>(((UnrealObject)this).NativePtr + __PropertyOffset_蒙太奇替换表, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_蒙太奇替换表, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<USkeletalMesh> 声骸掉落替换模型
	{
		get
		{
			return new TSoftObjectPtr<USkeletalMesh>(((UnrealObject)this).NativePtr + __PropertyOffset_声骸掉落替换模型, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_声骸掉落替换模型, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe bool 隐藏葫芦
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_隐藏葫芦);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_隐藏葫芦) = value;
		}
	}

	public TArray<SModelDecorationConfig> UiModelDecorationArray
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _UiModelDecorationArray ?? (_UiModelDecorationArray = new TArray<SModelDecorationConfig>(((UnrealObject)this).NativePtr + __PropertyOffset_UiModelDecorationArray, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SModelDecorationConfig>(UiModelDecorationArray, value);
		}
	}

	public unsafe FVectorDouble 骑摩托位置偏移
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVectorDouble>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_骑摩托位置偏移));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_骑摩托位置偏移), value);
		}
	}

	public unsafe int ToonCustomStencilValue
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ToonCustomStencilValue);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ToonCustomStencilValue) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Entity/Struct/SModelConfig.SModelConfig", ref _ScriptStructPtr));
	}

	public SModelConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SModelConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SModelConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SModelConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SModelConfig(Pointer, MemoryOwner);
	}
}
