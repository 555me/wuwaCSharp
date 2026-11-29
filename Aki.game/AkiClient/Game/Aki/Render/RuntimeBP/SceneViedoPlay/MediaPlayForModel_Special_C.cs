using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Render.RuntimeBP.Scene.Interface;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.SceneViedoPlay;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/SceneViedoPlay/MediaPlayForModel_Special.MediaPlayForModel_Special_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class MediaPlayForModel_Special_C : AKuroEditorTickActor, IUnrealUObject, IUnrealObject, IBPI_SceneBp_C, IUnrealBlueprintInterface, IUnrealInterface
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ShouldStopOnHide_FunctionParams
	{
		[FieldOffset(0)]
		public bool ret;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetAoiRange_FunctionParams
	{
		[FieldOffset(0)]
		public int ret;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetSource_FunctionParams
	{
		[FieldOffset(0)]
		public nint MediaSource;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __AllocatePlayerAsset_FunctionParams
	{
		[FieldOffset(0)]
		public nint player;

		[FieldOffset(8)]
		public nint texture;
	}

	[StructLayout(LayoutKind.Explicit, Size = 112)]
	protected ref struct __OpenSource_FunctionParams
	{
		[FieldOffset(0)]
		public bool Successs;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __EditorTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __ReceiveEndPlay_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EEndPlayReason> EndPlayReason;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OnMp4PlayRequested_FunctionParams
	{
		[FieldOffset(0)]
		public nint InPlayer;

		[FieldOffset(8)]
		public nint InTexture;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/SceneViedoPlay/MediaPlayForModel_Special.MediaPlayForModel_Special_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_VolumeLightSoucePos;

	internal static int __PropertyOffset_VolumeMesh;

	internal static int __PropertyOffset_Ak;

	internal static int __PropertyOffset_StaticMesh;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_ViedoMaterialTranSlucentTwoSide;

	internal static int __PropertyOffset_ViedoMaterialTranSlucent;

	internal static int __PropertyOffset_ViedoMaterial;

	internal static int __PropertyOffset_Intensity;

	internal static int __PropertyOffset_DarkIntensity;

	internal static int __PropertyOffset_AoiDistance;

	internal static int __PropertyOffset_Translucent;

	internal static int __PropertyOffset_TwoSide;

	internal static int __PropertyOffset_Opacity;

	internal static int __PropertyOffset_MediaPlayDataAsset;

	internal static int __PropertyOffset_ShareMediaPlayer;

	internal static int __PropertyOffset_ShareMediaTexture;

	internal static int __PropertyOffset_IsMainPlayer;

	internal static int __PropertyOffset_isPlaying;

	internal static int __PropertyOffset_DrawDebugAoi;

	internal static int __PropertyOffset_isStopOnHide;

	internal static int __PropertyOffset_enableQualityLevel;

	internal static int __PropertyOffset_QualityDistanceList;

	private TArray<int>? _QualityDistanceList;

	internal static int __PropertyOffset_DynamicMaterialInstance;

	internal static int __PropertyOffset_MP4编辑器最大预览距离;

	internal static int __PropertyOffset_bPostProcess;

	internal static int __PropertyOffset_VolumeLightMaterial;

	internal static int __PropertyOffset_VolumeLightMID;

	internal static int __PropertyOffset_MediaTexPostProcessDMI;

	internal static int __PropertyOffset_MediaTexPostProcessMaterial;

	internal static int __PropertyOffset_PostTexHeight;

	internal static int __PropertyOffset_PostTexWidth;

	internal static int __PropertyOffset_MediaTexPostProcessRT;

	internal static int __PropertyOffset_bEnableVolumeLight;

	internal static int __PropertyOffset_ShareMediaPlayer_EditorPreview;

	internal static int __PropertyOffset_ShareMediaTexture_EditorPreview;

	private static nint __ShouldStopOnHide_NativeFunctionPtr;

	private static nint __GetAoiRange_NativeFunctionPtr;

	private static nint __DownSampleMediaTex_NativeFunctionPtr;

	private static nint __编辑器强制停止_NativeFunctionPtr;

	private static nint __编辑器强制播放_NativeFunctionPtr;

	private static nint __编辑器_MP4播放器初始化_NativeFunctionPtr;

	private static nint __编辑器MP4播放器停止预览_NativeFunctionPtr;

	private static nint __编辑器MP4播放器开始预览_NativeFunctionPtr;

	private static nint __GetSource_NativeFunctionPtr;

	private static nint __Init_NativeFunctionPtr;

	private static nint __HideVolumeLight_NativeFunctionPtr;

	private static nint __ShowVolumeLight_NativeFunctionPtr;

	private static nint __Release_Player_Asset_NativeFunctionPtr;

	private static nint __AllocatePlayerAsset_NativeFunctionPtr;

	private static nint __OpenSource_NativeFunctionPtr;

	private static nint __CloseSource_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __TickOutside_NativeFunctionPtr;

	private static nint __Pause_NativeFunctionPtr;

	private static nint __Resume_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __EditorTick_NativeFunctionPtr;

	private static nint __Start_NativeFunctionPtr;

	private static nint __Stop_NativeFunctionPtr;

	private static nint __ReceiveEndPlay_NativeFunctionPtr;

	private static nint __PlaySound_NativeFunctionPtr;

	private static nint __CloseSound_NativeFunctionPtr;

	private static nint __OnMp4PlayRequested_NativeFunctionPtr;

	private static nint __OnMp4StopRequested_NativeFunctionPtr;

	private static nint __EditorInit_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	private static nint __OnMediaAsyncClosed_NativeFunctionPtr;

	private static nint __CustomEvent_0_NativeFunctionPtr;

	public unsafe USceneComponent? VolumeLightSoucePos
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_VolumeLightSoucePos));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_VolumeLightSoucePos), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UStaticMeshComponent? VolumeMesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_VolumeMesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_VolumeMesh), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UAkComponent? Ak
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAkComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Ak));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Ak), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UStaticMeshComponent? StaticMesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_StaticMesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_StaticMesh), (IUnrealUObject)(object)value);
		}
	}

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

	public unsafe UMaterial? ViedoMaterialTranSlucentTwoSide
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterial>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ViedoMaterialTranSlucentTwoSide));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ViedoMaterialTranSlucentTwoSide), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterial? ViedoMaterialTranSlucent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterial>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ViedoMaterialTranSlucent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ViedoMaterialTranSlucent), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterial? ViedoMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterial>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ViedoMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ViedoMaterial), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float Intensity
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Intensity);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Intensity) = value;
		}
	}

	public unsafe float DarkIntensity
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DarkIntensity);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DarkIntensity) = value;
		}
	}

	public unsafe int AoiDistance
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AoiDistance);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AoiDistance) = value;
		}
	}

	public unsafe bool Translucent
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Translucent);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Translucent) = value;
		}
	}

	public unsafe bool TwoSide
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_TwoSide);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_TwoSide) = value;
		}
	}

	public unsafe float Opacity
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Opacity);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Opacity) = value;
		}
	}

	public unsafe PDA_MediaPlayDataAsset_C? MediaPlayDataAsset
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<PDA_MediaPlayDataAsset_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MediaPlayDataAsset));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MediaPlayDataAsset), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMediaPlayer? ShareMediaPlayer
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMediaPlayer>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ShareMediaPlayer));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ShareMediaPlayer), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMediaTexture? ShareMediaTexture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMediaTexture>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ShareMediaTexture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ShareMediaTexture), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool IsMainPlayer
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsMainPlayer);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsMainPlayer) = value;
		}
	}

	public unsafe bool isPlaying
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_isPlaying);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_isPlaying) = value;
		}
	}

	public unsafe bool DrawDebugAoi
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DrawDebugAoi);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DrawDebugAoi) = value;
		}
	}

	public unsafe bool isStopOnHide
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_isStopOnHide);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_isStopOnHide) = value;
		}
	}

	public unsafe bool enableQualityLevel
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_enableQualityLevel);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_enableQualityLevel) = value;
		}
	}

	public TArray<int> QualityDistanceList
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _QualityDistanceList ?? (_QualityDistanceList = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_QualityDistanceList, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<int>(QualityDistanceList, value);
		}
	}

	public unsafe UMaterialInstanceDynamic? DynamicMaterialInstance
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DynamicMaterialInstance));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DynamicMaterialInstance), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float MP4编辑器最大预览距离
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MP4编辑器最大预览距离);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MP4编辑器最大预览距离) = value;
		}
	}

	public unsafe bool bPostProcess
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bPostProcess);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bPostProcess) = value;
		}
	}

	public unsafe UMaterialInstance? VolumeLightMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstance>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_VolumeLightMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_VolumeLightMaterial), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInstanceDynamic? VolumeLightMID
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_VolumeLightMID));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_VolumeLightMID), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInstanceDynamic? MediaTexPostProcessDMI
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MediaTexPostProcessDMI));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MediaTexPostProcessDMI), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInterface? MediaTexPostProcessMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MediaTexPostProcessMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MediaTexPostProcessMaterial), (IUnrealUObject)(object)value);
		}
	}

	public unsafe int PostTexHeight
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_PostTexHeight);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_PostTexHeight) = value;
		}
	}

	public unsafe int PostTexWidth
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_PostTexWidth);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_PostTexWidth) = value;
		}
	}

	public unsafe UTextureRenderTarget2D? MediaTexPostProcessRT
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MediaTexPostProcessRT));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MediaTexPostProcessRT), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool bEnableVolumeLight
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bEnableVolumeLight);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bEnableVolumeLight) = value;
		}
	}

	public unsafe UMediaPlayer? ShareMediaPlayer_EditorPreview
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMediaPlayer>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ShareMediaPlayer_EditorPreview));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ShareMediaPlayer_EditorPreview), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMediaTexture? ShareMediaTexture_EditorPreview
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMediaTexture>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ShareMediaTexture_EditorPreview));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ShareMediaTexture_EditorPreview), (IUnrealUObject)(object)value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/SceneViedoPlay/MediaPlayForModel_Special.MediaPlayForModel_Special_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public MediaPlayForModel_Special_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public MediaPlayForModel_Special_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void ShouldStopOnHide(ref bool ret)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ShouldStopOnHide_FunctionParams* ptr = (__ShouldStopOnHide_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ShouldStopOnHide_NativeFunctionPtr), (void*)ptr, 1);
		ptr->ret = ret;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ShouldStopOnHide_NativeFunctionPtr, (void*)ptr);
		ret = ptr->ret;
	}

	[SkipLocalsInit]
	public unsafe virtual void GetAoiRange(ref int ret)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetAoiRange_FunctionParams* ptr = (__GetAoiRange_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetAoiRange_NativeFunctionPtr), (void*)ptr, 1);
		ptr->ret = ret;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetAoiRange_NativeFunctionPtr, (void*)ptr);
		ret = ptr->ret;
	}

	[SkipLocalsInit]
	public unsafe virtual void DownSampleMediaTex()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __DownSampleMediaTex_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 编辑器强制停止()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __编辑器强制停止_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 编辑器强制播放()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __编辑器强制播放_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 编辑器_MP4播放器初始化()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __编辑器_MP4播放器初始化_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 编辑器MP4播放器停止预览()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __编辑器MP4播放器停止预览_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 编辑器MP4播放器开始预览()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __编辑器MP4播放器开始预览_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void GetSource(ref UMediaSource? MediaSource)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetSource_FunctionParams* ptr = (__GetSource_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetSource_NativeFunctionPtr), (void*)ptr, 1);
		UMediaSource? obj = MediaSource;
		ptr->MediaSource = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetSource_NativeFunctionPtr, (void*)ptr);
		MediaSource = BuiltinUtils.GetOrCreateUObjectByNativePointer<UMediaSource>(ptr->MediaSource);
	}

	[SkipLocalsInit]
	public unsafe virtual void Init()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Init_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void HideVolumeLight()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __HideVolumeLight_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void ShowVolumeLight()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ShowVolumeLight_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Release_Player_Asset()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Release_Player_Asset_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void AllocatePlayerAsset(UMediaPlayer? player, UMediaTexture? texture)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__AllocatePlayerAsset_FunctionParams* ptr = (__AllocatePlayerAsset_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__AllocatePlayerAsset_NativeFunctionPtr), (void*)ptr, 1);
		ptr->player = ((player != null) ? ((UnrealObject)player).NativePtr : IntPtr.Zero);
		ptr->texture = ((texture != null) ? ((UnrealObject)texture).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __AllocatePlayerAsset_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void OpenSource(ref bool Successs)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__OpenSource_FunctionParams* ptr = (__OpenSource_FunctionParams*)(((long)stackalloc byte[127] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OpenSource_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Successs = Successs;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OpenSource_NativeFunctionPtr, (void*)ptr);
		Successs = ptr->Successs;
	}

	[SkipLocalsInit]
	public unsafe virtual void CloseSource()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CloseSource_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void UserConstructionScript()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UserConstructionScript_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void UserConstructionScript_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __UserConstructionScript_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void TickOutside()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __TickOutside_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Pause()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Pause_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Resume()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Resume_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveBeginPlay()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveBeginPlay_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void EditorTick(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__EditorTick_FunctionParams* ptr = (__EditorTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__EditorTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EditorTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void EditorTick_Implementation(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__EditorTick_FunctionParams* ptr = (__EditorTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__EditorTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __EditorTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void Start()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Start_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Stop()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Stop_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveEndPlay(EEndPlayReason EndPlayReason)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveEndPlay_FunctionParams* ptr = (__ReceiveEndPlay_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveEndPlay_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->EndPlayReason, TEnumAsByte<EEndPlayReason>.op_Implicit(EndPlayReason));
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveEndPlay_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveEndPlay_Implementation(EEndPlayReason EndPlayReason)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveEndPlay_FunctionParams* ptr = (__ReceiveEndPlay_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveEndPlay_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->EndPlayReason, TEnumAsByte<EEndPlayReason>.op_Implicit(EndPlayReason));
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveEndPlay_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void PlaySound()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __PlaySound_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void CloseSound()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CloseSound_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnMp4PlayRequested(UMediaPlayer? InPlayer, UMediaTexture? InTexture)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__OnMp4PlayRequested_FunctionParams* ptr = (__OnMp4PlayRequested_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnMp4PlayRequested_NativeFunctionPtr), (void*)ptr, 1);
		ptr->InPlayer = ((InPlayer != null) ? ((UnrealObject)InPlayer).NativePtr : IntPtr.Zero);
		ptr->InTexture = ((InTexture != null) ? ((UnrealObject)InTexture).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnMp4PlayRequested_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void OnMp4PlayRequested_Implementation(UMediaPlayer? InPlayer, UMediaTexture? InTexture)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__OnMp4PlayRequested_FunctionParams* ptr = (__OnMp4PlayRequested_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnMp4PlayRequested_NativeFunctionPtr), (void*)ptr, 1);
		ptr->InPlayer = ((InPlayer != null) ? ((UnrealObject)InPlayer).NativePtr : IntPtr.Zero);
		ptr->InTexture = ((InTexture != null) ? ((UnrealObject)InTexture).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __OnMp4PlayRequested_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnMp4StopRequested()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnMp4StopRequested_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void OnMp4StopRequested_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __OnMp4StopRequested_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void EditorInit()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EditorInit_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void EditorInit_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __EditorInit_NativeFunctionPtr, (void*)null);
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
	public unsafe virtual void OnMediaAsyncClosed()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnMediaAsyncClosed_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void CustomEvent_0()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CustomEvent_0_NativeFunctionPtr, (void*)null);
	}

	protected MediaPlayForModel_Special_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
