using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.Sequence.Struct;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Sequence.Manager;

[UnrealObjectPath("/Game/Aki/Sequence/Manager/BP_KuroMasterSeqEvent.BP_KuroMasterSeqEvent_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_KuroMasterSeqEvent_C : AActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __相机振动_FunctionParams
	{
		[FieldOffset(0)]
		public bool 启用;

		[FieldOffset(8)]
		public byte 资产;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __实体冒泡_FunctionParams
	{
		[FieldOffset(0)]
		public FString textKey;

		[FieldOffset(16)]
		public int entityId;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __打开报幕界面_FunctionParams
	{
		[FieldOffset(0)]
		public FString uiPrefabId;

		[FieldOffset(16)]
		public float duration;

		[FieldOffset(24)]
		public FString uiStartAnimName;

		[FieldOffset(40)]
		public FString uiEndAnimName;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __启用剧情交互按钮_FunctionParams
	{
		[FieldOffset(0)]
		public bool bEnable;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __绑定物品检视Actor_FunctionParams
	{
		[FieldOffset(0)]
		public byte binding;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __额外Seq播放_FunctionParams
	{
		[FieldOffset(0)]
		public nint Seq;

		[FieldOffset(8)]
		public FName componentName;

		[FieldOffset(20)]
		public FName boneName;

		[FieldOffset(32)]
		public float frame;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __背景Icon_FunctionParams
	{
		[FieldOffset(0)]
		public bool 显示;

		[FieldOffset(8)]
		public nint Icon;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __关闭Spine动画_数组__FunctionParams
	{
		[FieldOffset(0)]
		public byte spineArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __关闭Spine动画_FunctionParams
	{
		[FieldOffset(0)]
		public FString spineName;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __播放Spine动画_数组__FunctionParams
	{
		[FieldOffset(0)]
		public byte maleSpineArray;

		[FieldOffset(16)]
		public byte femaleSpineArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __播放Spine动画_性别__FunctionParams
	{
		[FieldOffset(0)]
		public FString maleSpineName1;

		[FieldOffset(16)]
		public FString femaleSpineName1;

		[FieldOffset(32)]
		public bool needLoop;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __姓名出场UI_FunctionParams
	{
		[FieldOffset(0)]
		public FString 姓名文本ID;

		[FieldOffset(16)]
		public float 显示时长ms;

		[FieldOffset(20)]
		public float offsetX;

		[FieldOffset(24)]
		public float offsetY;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __播放Spine动画_FunctionParams
	{
		[FieldOffset(0)]
		public FString SpineName;

		[FieldOffset(16)]
		public bool needLoop;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __执行实体帧事件_FunctionParams
	{
		[FieldOffset(0)]
		public FString Key;

		[FieldOffset(16)]
		public int EntityId;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __播放预览图动画_FunctionParams
	{
		[FieldOffset(0)]
		public FString seqName;
	}

	[StructLayout(LayoutKind.Explicit, Size = 72)]
	protected ref struct __显示预览图_数组__FunctionParams
	{
		[FieldOffset(0)]
		public FString MaleAssetPath;

		[FieldOffset(16)]
		public FString FemaleAssetPath;

		[FieldOffset(32)]
		public byte maleSpineArray;

		[FieldOffset(48)]
		public byte femaleSpineArray;

		[FieldOffset(64)]
		public bool useFullscreenAdaptAnchor;
	}

	[StructLayout(LayoutKind.Explicit, Size = 72)]
	protected ref struct __显示预览图_FunctionParams
	{
		[FieldOffset(0)]
		public FString MaleAssetPath;

		[FieldOffset(16)]
		public FString FemaleAssetPath;

		[FieldOffset(32)]
		public FString maleSpineName;

		[FieldOffset(48)]
		public FString femaleSpineName;

		[FieldOffset(64)]
		public bool needLoop;

		[FieldOffset(65)]
		public bool useFullscreenAdaptAnchor;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __展示游戏Logo_FunctionParams
	{
		[FieldOffset(0)]
		public float time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __打开章节提示_FunctionParams
	{
		[FieldOffset(0)]
		public int ChapterState;

		[FieldOffset(4)]
		public int ChapterId;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __执行流程行为_FunctionParams
	{
		[FieldOffset(0)]
		public FString key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __开关人物飘带_FunctionParams
	{
		[FieldOffset(0)]
		public bool enable;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __调整镜头裁剪距离_FunctionParams
	{
		[FieldOffset(0)]
		public int NearClip;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __主触发切镜_FunctionParams
	{
		[FieldOffset(0)]
		public bool shouldBlend;

		[FieldOffset(4)]
		public float blendTime;

		[FieldOffset(8)]
		public TEnumAsByte<EViewTargetBlendFunction> blendFunction;

		[FieldOffset(12)]
		public float blendExp;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	public const string __ObjectPath = "/Game/Aki/Sequence/Manager/BP_KuroMasterSeqEvent.BP_KuroMasterSeqEvent_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public static nint __OnScreenShotFade__DelegateSignature_NativeFunctionPtr;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_ModifiedNearClipPlane;

	internal static int __PropertyOffset_OnScreenShotFade;

	private OnScreenShotFade? _OnScreenShotFade;

	internal static int __PropertyOffset_DelayMerge;

	internal static int __PropertyOffset_Icon透明度;

	internal static int __PropertyOffset_Icon遮罩透明度;

	internal static int __PropertyOffset_counter;

	private static nint __Seq结束_NativeFunctionPtr;

	private static nint __显示按键_NativeFunctionPtr;

	private static nint __相机振动_NativeFunctionPtr;

	private static nint __实体冒泡_NativeFunctionPtr;

	private static nint __打开报幕界面_NativeFunctionPtr;

	private static nint __启用剧情交互按钮_NativeFunctionPtr;

	private static nint __绑定物品检视Actor_NativeFunctionPtr;

	private static nint __额外Seq停止_NativeFunctionPtr;

	private static nint __额外Seq播放_NativeFunctionPtr;

	private static nint __背景Icon_NativeFunctionPtr;

	private static nint __关闭Spine动画_数组__NativeFunctionPtr;

	private static nint __关闭Spine动画_NativeFunctionPtr;

	private static nint __播放Spine动画_数组__NativeFunctionPtr;

	private static nint __播放Spine动画_性别__NativeFunctionPtr;

	private static nint __姓名出场UI_NativeFunctionPtr;

	private static nint __播放Spine动画_NativeFunctionPtr;

	private static nint __执行实体帧事件_NativeFunctionPtr;

	private static nint __播放预览图动画_NativeFunctionPtr;

	private static nint __关闭预览图_NativeFunctionPtr;

	private static nint __显示预览图_数组__NativeFunctionPtr;

	private static nint __显示预览图_NativeFunctionPtr;

	private static nint __展示游戏Logo_NativeFunctionPtr;

	private static nint __打开章节提示_NativeFunctionPtr;

	private static nint __触发切镜_NativeFunctionPtr;

	private static nint __开始叠化_NativeFunctionPtr;

	private static nint __执行流程行为_NativeFunctionPtr;

	private static nint __开关人物飘带_NativeFunctionPtr;

	private static nint __恢复镜头裁剪距离_NativeFunctionPtr;

	private static nint __调整镜头裁剪距离_NativeFunctionPtr;

	private static nint __副触发切镜_NativeFunctionPtr;

	private static nint __主触发切镜_NativeFunctionPtr;

	private static nint __启用动态模糊_NativeFunctionPtr;

	private static nint __禁用动态模糊_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	private static nint __ReceiveDestroyed_NativeFunctionPtr;

	public unsafe USceneComponent? DefaultSceneRoot
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool ModifiedNearClipPlane
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ModifiedNearClipPlane);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ModifiedNearClipPlane) = value;
		}
	}

	public OnScreenShotFade OnScreenShotFade
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OnScreenShotFade ?? (_OnScreenShotFade = new OnScreenShotFade(((UnrealObject)this).NativePtr + __PropertyOffset_OnScreenShotFade, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_OnScreenShotFade, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public unsafe int DelayMerge
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DelayMerge);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DelayMerge) = value;
		}
	}

	public unsafe float Icon透明度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Icon透明度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Icon透明度) = value;
		}
	}

	public unsafe float Icon遮罩透明度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Icon遮罩透明度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Icon遮罩透明度) = value;
		}
	}

	public unsafe int counter
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_counter);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_counter) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Sequence/Manager/BP_KuroMasterSeqEvent.BP_KuroMasterSeqEvent_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_KuroMasterSeqEvent_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_KuroMasterSeqEvent_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void Seq结束()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Seq结束_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 显示按键()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __显示按键_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 相机振动(bool 启用, TSoftClassPtr<UMatineeCameraShake> 资产)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		__相机振动_FunctionParams* ptr = (__相机振动_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__相机振动_NativeFunctionPtr), (void*)ptr, 1);
		ptr->启用 = 启用;
		if (资产 != (TSoftClassPtr<UMatineeCameraShake>)null)
		{
			FSoftObjectPtr.NativeCopy((nint)(&ptr->资产), ((UnrealObject)资产).NativePtr, 1);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __相机振动_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__相机振动_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 实体冒泡(string textKey, int entityId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		__实体冒泡_FunctionParams* ptr = (__实体冒泡_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__实体冒泡_NativeFunctionPtr), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->textKey), textKey);
		ptr->entityId = entityId;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __实体冒泡_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__实体冒泡_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 打开报幕界面(string uiPrefabId, float duration, string uiStartAnimName, string uiEndAnimName)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		__打开报幕界面_FunctionParams* ptr = (__打开报幕界面_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__打开报幕界面_NativeFunctionPtr), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->uiPrefabId), uiPrefabId);
		ptr->duration = duration;
		FString.CopyFrom((void*)(&ptr->uiStartAnimName), uiStartAnimName);
		FString.CopyFrom((void*)(&ptr->uiEndAnimName), uiEndAnimName);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __打开报幕界面_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__打开报幕界面_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 启用剧情交互按钮(bool bEnable)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__启用剧情交互按钮_FunctionParams* ptr = (__启用剧情交互按钮_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__启用剧情交互按钮_NativeFunctionPtr), (void*)ptr, 1);
		ptr->bEnable = bEnable;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __启用剧情交互按钮_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 绑定物品检视Actor(FMovieSceneObjectBindingID? binding)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__绑定物品检视Actor_FunctionParams* ptr = (__绑定物品检视Actor_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__绑定物品检视Actor_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)binding != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FMovieSceneObjectBindingID.StaticStruct(), (nint)(&ptr->binding), ((UnrealObject)binding).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __绑定物品检视Actor_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 额外Seq停止()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __额外Seq停止_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 额外Seq播放(ULevelSequence? Seq, FName componentName, FName boneName, float frame)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		__额外Seq播放_FunctionParams* ptr = (__额外Seq播放_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__额外Seq播放_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Seq = ((Seq != null) ? ((UnrealObject)Seq).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->componentName, componentName);
		Unsafe.Write(&ptr->boneName, boneName);
		ptr->frame = frame;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __额外Seq播放_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 背景Icon(bool 显示, UTexture2D? Icon)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__背景Icon_FunctionParams* ptr = (__背景Icon_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__背景Icon_NativeFunctionPtr), (void*)ptr, 1);
		ptr->显示 = 显示;
		ptr->Icon = ((Icon != null) ? ((UnrealObject)Icon).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __背景Icon_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 关闭Spine动画_数组_(ref TArray<string>? spineArray)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		__关闭Spine动画_数组__FunctionParams* ptr = (__关闭Spine动画_数组__FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__关闭Spine动画_数组__NativeFunctionPtr), (void*)ptr, 1);
		TArray<string>? obj = spineArray;
		if (obj != null)
		{
			TArrayExtensions.MoveTo<string>(obj, (nint)(&ptr->spineArray));
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __关闭Spine动画_数组__NativeFunctionPtr, (void*)ptr);
		TArray<string>? obj2 = spineArray;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->spineArray));
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__关闭Spine动画_数组__NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 关闭Spine动画(string spineName)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		__关闭Spine动画_FunctionParams* ptr = (__关闭Spine动画_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__关闭Spine动画_NativeFunctionPtr), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->spineName), spineName);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __关闭Spine动画_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__关闭Spine动画_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 播放Spine动画_数组_(ref TArray<SpineThingsInfo>? maleSpineArray, ref TArray<SpineThingsInfo>? femaleSpineArray)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		__播放Spine动画_数组__FunctionParams* ptr = (__播放Spine动画_数组__FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__播放Spine动画_数组__NativeFunctionPtr), (void*)ptr, 1);
		TArray<SpineThingsInfo>? obj = maleSpineArray;
		if (obj != null)
		{
			TArrayExtensions.MoveTo<SpineThingsInfo>(obj, (nint)(&ptr->maleSpineArray));
		}
		TArray<SpineThingsInfo>? obj2 = femaleSpineArray;
		if (obj2 != null)
		{
			TArrayExtensions.MoveTo<SpineThingsInfo>(obj2, (nint)(&ptr->femaleSpineArray));
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __播放Spine动画_数组__NativeFunctionPtr, (void*)ptr);
		TArray<SpineThingsInfo>? obj3 = maleSpineArray;
		if (obj3 != null)
		{
			((UnrealProxyObject)obj3).MoveAssign((nint)(&ptr->maleSpineArray));
		}
		TArray<SpineThingsInfo>? obj4 = femaleSpineArray;
		if (obj4 != null)
		{
			((UnrealProxyObject)obj4).MoveAssign((nint)(&ptr->femaleSpineArray));
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__播放Spine动画_数组__NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 播放Spine动画_性别_(string maleSpineName1, string femaleSpineName1, bool needLoop)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		__播放Spine动画_性别__FunctionParams* ptr = (__播放Spine动画_性别__FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__播放Spine动画_性别__NativeFunctionPtr), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->maleSpineName1), maleSpineName1);
		FString.CopyFrom((void*)(&ptr->femaleSpineName1), femaleSpineName1);
		ptr->needLoop = needLoop;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __播放Spine动画_性别__NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__播放Spine动画_性别__NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 姓名出场UI(string 姓名文本ID, float 显示时长ms, float offsetX, float offsetY)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		__姓名出场UI_FunctionParams* ptr = (__姓名出场UI_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__姓名出场UI_NativeFunctionPtr), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->姓名文本ID), 姓名文本ID);
		ptr->显示时长ms = 显示时长ms;
		ptr->offsetX = offsetX;
		ptr->offsetY = offsetY;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __姓名出场UI_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__姓名出场UI_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 播放Spine动画(string SpineName, bool needLoop)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		__播放Spine动画_FunctionParams* ptr = (__播放Spine动画_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__播放Spine动画_NativeFunctionPtr), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->SpineName), SpineName);
		ptr->needLoop = needLoop;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __播放Spine动画_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__播放Spine动画_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 执行实体帧事件(string Key, int EntityId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		__执行实体帧事件_FunctionParams* ptr = (__执行实体帧事件_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__执行实体帧事件_NativeFunctionPtr), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->Key), Key);
		ptr->EntityId = EntityId;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __执行实体帧事件_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__执行实体帧事件_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 播放预览图动画(string seqName)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		__播放预览图动画_FunctionParams* ptr = (__播放预览图动画_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__播放预览图动画_NativeFunctionPtr), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->seqName), seqName);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __播放预览图动画_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__播放预览图动画_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 关闭预览图()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __关闭预览图_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 显示预览图_数组_(string MaleAssetPath, string FemaleAssetPath, ref TArray<SpineThingsInfo>? maleSpineArray, ref TArray<SpineThingsInfo>? femaleSpineArray, bool useFullscreenAdaptAnchor)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		__显示预览图_数组__FunctionParams* ptr = (__显示预览图_数组__FunctionParams*)(((long)stackalloc byte[87] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__显示预览图_数组__NativeFunctionPtr), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->MaleAssetPath), MaleAssetPath);
		FString.CopyFrom((void*)(&ptr->FemaleAssetPath), FemaleAssetPath);
		TArray<SpineThingsInfo>? obj = maleSpineArray;
		if (obj != null)
		{
			TArrayExtensions.MoveTo<SpineThingsInfo>(obj, (nint)(&ptr->maleSpineArray));
		}
		TArray<SpineThingsInfo>? obj2 = femaleSpineArray;
		if (obj2 != null)
		{
			TArrayExtensions.MoveTo<SpineThingsInfo>(obj2, (nint)(&ptr->femaleSpineArray));
		}
		ptr->useFullscreenAdaptAnchor = useFullscreenAdaptAnchor;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __显示预览图_数组__NativeFunctionPtr, (void*)ptr);
		TArray<SpineThingsInfo>? obj3 = maleSpineArray;
		if (obj3 != null)
		{
			((UnrealProxyObject)obj3).MoveAssign((nint)(&ptr->maleSpineArray));
		}
		TArray<SpineThingsInfo>? obj4 = femaleSpineArray;
		if (obj4 != null)
		{
			((UnrealProxyObject)obj4).MoveAssign((nint)(&ptr->femaleSpineArray));
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__显示预览图_数组__NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 显示预览图(string MaleAssetPath, string FemaleAssetPath, string maleSpineName, string femaleSpineName, bool needLoop, bool useFullscreenAdaptAnchor)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		__显示预览图_FunctionParams* ptr = (__显示预览图_FunctionParams*)(((long)stackalloc byte[87] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__显示预览图_NativeFunctionPtr), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->MaleAssetPath), MaleAssetPath);
		FString.CopyFrom((void*)(&ptr->FemaleAssetPath), FemaleAssetPath);
		FString.CopyFrom((void*)(&ptr->maleSpineName), maleSpineName);
		FString.CopyFrom((void*)(&ptr->femaleSpineName), femaleSpineName);
		ptr->needLoop = needLoop;
		ptr->useFullscreenAdaptAnchor = useFullscreenAdaptAnchor;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __显示预览图_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__显示预览图_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 展示游戏Logo(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__展示游戏Logo_FunctionParams* ptr = (__展示游戏Logo_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__展示游戏Logo_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __展示游戏Logo_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 打开章节提示(int ChapterState, int ChapterId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__打开章节提示_FunctionParams* ptr = (__打开章节提示_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__打开章节提示_NativeFunctionPtr), (void*)ptr, 1);
		ptr->ChapterState = ChapterState;
		ptr->ChapterId = ChapterId;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __打开章节提示_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 触发切镜()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __触发切镜_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 开始叠化()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __开始叠化_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 执行流程行为(string key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		__执行流程行为_FunctionParams* ptr = (__执行流程行为_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__执行流程行为_NativeFunctionPtr), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->key), key);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __执行流程行为_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__执行流程行为_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 开关人物飘带(bool enable)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__开关人物飘带_FunctionParams* ptr = (__开关人物飘带_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__开关人物飘带_NativeFunctionPtr), (void*)ptr, 1);
		ptr->enable = enable;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __开关人物飘带_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 恢复镜头裁剪距离()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __恢复镜头裁剪距离_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 调整镜头裁剪距离(int NearClip)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__调整镜头裁剪距离_FunctionParams* ptr = (__调整镜头裁剪距离_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__调整镜头裁剪距离_NativeFunctionPtr), (void*)ptr, 1);
		ptr->NearClip = NearClip;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __调整镜头裁剪距离_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 副触发切镜()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __副触发切镜_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 主触发切镜(bool shouldBlend, float blendTime, EViewTargetBlendFunction blendFunction, float blendExp)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		__主触发切镜_FunctionParams* ptr = (__主触发切镜_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__主触发切镜_NativeFunctionPtr), (void*)ptr, 1);
		ptr->shouldBlend = shouldBlend;
		ptr->blendTime = blendTime;
		Unsafe.Write(&ptr->blendFunction, TEnumAsByte<EViewTargetBlendFunction>.op_Implicit(blendFunction));
		ptr->blendExp = blendExp;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __主触发切镜_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 启用动态模糊()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __启用动态模糊_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 禁用动态模糊()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __禁用动态模糊_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveTick(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveTick_Implementation(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveDestroyed()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveDestroyed_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveDestroyed_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveDestroyed_NativeFunctionPtr, (void*)null);
	}

	protected BP_KuroMasterSeqEvent_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
