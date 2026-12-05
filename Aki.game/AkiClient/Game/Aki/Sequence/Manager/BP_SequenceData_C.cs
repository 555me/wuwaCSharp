using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Sequence.Manager;

[UnrealObjectPath("/Game/Aki/Sequence/Manager/BP_SequenceData.BP_SequenceData_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_SequenceData_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Sequence/Manager/BP_SequenceData.BP_SequenceData_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_类型;

	internal static int __PropertyOffset_剧情资源;

	private TArray<ULevelSequence>? _剧情资源;

	internal static int __PropertyOffset_文本资源ID;

	internal static int __PropertyOffset_绑定角色标签;

	private TArray<FName>? _绑定角色标签;

	internal static int __PropertyOffset_绑定起始点标签;

	internal static int __PropertyOffset_是否固定起始点;

	internal static int __PropertyOffset_NeedSwitchMainCharacter;

	internal static int __PropertyOffset_IsTransformOverride;

	internal static int __PropertyOffset_OverrideTransform;

	internal static int __PropertyOffset_AnimationBlendInTime;

	internal static int __PropertyOffset_AnimationBlendOutTime;

	internal static int __PropertyOffset_CameraBlendInTime;

	internal static int __PropertyOffset_CameraBlendOutTime;

	internal static int __PropertyOffset_MovementSync;

	internal static int __PropertyOffset_SaveFinalTransform;

	internal static int __PropertyOffset_标识为演出制作中;

	internal static int __PropertyOffset_HidePlayer;

	internal static int __PropertyOffset_GeneratedData;

	internal static int __PropertyOffset_葫芦状态;

	internal static int __PropertyOffset_GraphName;

	internal static int __PropertyOffset_bIsForceFinalTrans;

	internal static int __PropertyOffset_CollectExtraTexture;

	internal static int __PropertyOffset_相机过渡时间;

	internal static int __PropertyOffset_约束宽高比;

	internal static int __PropertyOffset_IsEnableDynamicStreamingSource;

	internal static int __PropertyOffset_使用UI黑边;

	internal static int __PropertyOffset_EnableStartTransformBlend;

	internal static int __PropertyOffset_StartTransformBlendTime;

	internal static int __PropertyOffset_混入到相机首帧;

	internal static int __PropertyOffset_IsForceStreamSceneActor;

	internal static int __PropertyOffset_实体说话人ID;

	private TMap<int, FName>? _实体说话人ID;

	internal static int __PropertyOffset_AutoCalcStartTransformBlendTime;

	public unsafe TEnumAsByte<EPlotSequenceType> 类型
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EPlotSequenceType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_类型));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_类型), value);
		}
	}

	public TArray<ULevelSequence> 剧情资源
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _剧情资源 ?? (_剧情资源 = new TArray<ULevelSequence>(((UnrealObject)this).NativePtr + __PropertyOffset_剧情资源, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<ULevelSequence>(剧情资源, value);
		}
	}

	public unsafe string 文本资源ID
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_文本资源ID));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_文本资源ID), value);
		}
	}

	public TArray<FName> 绑定角色标签
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _绑定角色标签 ?? (_绑定角色标签 = new TArray<FName>(((UnrealObject)this).NativePtr + __PropertyOffset_绑定角色标签, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FName>(绑定角色标签, value);
		}
	}

	public unsafe string 绑定起始点标签
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_绑定起始点标签));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_绑定起始点标签), value);
		}
	}

	public unsafe bool 是否固定起始点
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否固定起始点);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否固定起始点) = value;
		}
	}

	public unsafe bool NeedSwitchMainCharacter
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NeedSwitchMainCharacter);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NeedSwitchMainCharacter) = value;
		}
	}

	public unsafe bool IsTransformOverride
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsTransformOverride);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsTransformOverride) = value;
		}
	}

	public unsafe FTransform OverrideTransform
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FTransform>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_OverrideTransform));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_OverrideTransform), value);
		}
	}

	public unsafe float AnimationBlendInTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnimationBlendInTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnimationBlendInTime) = value;
		}
	}

	public unsafe float AnimationBlendOutTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnimationBlendOutTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnimationBlendOutTime) = value;
		}
	}

	public unsafe float CameraBlendInTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraBlendInTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraBlendInTime) = value;
		}
	}

	public unsafe float CameraBlendOutTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraBlendOutTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraBlendOutTime) = value;
		}
	}

	public unsafe bool MovementSync
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_MovementSync);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_MovementSync) = value;
		}
	}

	public unsafe bool SaveFinalTransform
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SaveFinalTransform);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SaveFinalTransform) = value;
		}
	}

	public unsafe bool 标识为演出制作中
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_标识为演出制作中);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_标识为演出制作中) = value;
		}
	}

	public unsafe bool HidePlayer
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HidePlayer);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HidePlayer) = value;
		}
	}

	public unsafe BP_SequenceData_Generated_C? GeneratedData
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<BP_SequenceData_Generated_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_GeneratedData));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_GeneratedData), (IUnrealUObject)(object)value);
		}
	}

	public unsafe int 葫芦状态
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_葫芦状态);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_葫芦状态) = value;
		}
	}

	public unsafe string GraphName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_GraphName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_GraphName), value);
		}
	}

	public unsafe bool bIsForceFinalTrans
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bIsForceFinalTrans);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bIsForceFinalTrans) = value;
		}
	}

	public unsafe bool CollectExtraTexture
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CollectExtraTexture);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CollectExtraTexture) = value;
		}
	}

	public unsafe float 相机过渡时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_相机过渡时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_相机过渡时间) = value;
		}
	}

	public unsafe bool 约束宽高比
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_约束宽高比);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_约束宽高比) = value;
		}
	}

	public unsafe bool IsEnableDynamicStreamingSource
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsEnableDynamicStreamingSource);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsEnableDynamicStreamingSource) = value;
		}
	}

	public unsafe bool 使用UI黑边
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_使用UI黑边);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_使用UI黑边) = value;
		}
	}

	public unsafe bool EnableStartTransformBlend
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableStartTransformBlend);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableStartTransformBlend) = value;
		}
	}

	public unsafe float StartTransformBlendTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StartTransformBlendTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StartTransformBlendTime) = value;
		}
	}

	public unsafe bool 混入到相机首帧
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_混入到相机首帧);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_混入到相机首帧) = value;
		}
	}

	public unsafe bool IsForceStreamSceneActor
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsForceStreamSceneActor);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsForceStreamSceneActor) = value;
		}
	}

	public TMap<int, FName> 实体说话人ID
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _实体说话人ID ?? (_实体说话人ID = new TMap<int, FName>(((UnrealObject)this).NativePtr + __PropertyOffset_实体说话人ID, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<int, FName>(实体说话人ID, value);
		}
	}

	public unsafe bool AutoCalcStartTransformBlendTime
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutoCalcStartTransformBlendTime);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutoCalcStartTransformBlendTime) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Sequence/Manager/BP_SequenceData.BP_SequenceData_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_SequenceData_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_SequenceData_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_SequenceData_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
