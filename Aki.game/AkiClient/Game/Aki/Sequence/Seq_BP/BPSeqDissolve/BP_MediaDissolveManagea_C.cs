using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Sequence.Seq_BP.BPSeqDissolve;

[UnrealObjectPath("/Game/Aki/Sequence/Seq_BP/BPSeqDissolve/BP_MediaDissolveManagea.BP_MediaDissolveManagea_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_MediaDissolveManagea_C : AKuroEditorTickActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 88)]
	protected ref struct __PlayEffect_FunctionParams
	{
		[FieldOffset(0)]
		public FString Name;

		[FieldOffset(16)]
		public FVector2D CenterPos;

		[FieldOffset(24)]
		public float MediaScale;

		[FieldOffset(28)]
		public float FadeinTime;

		[FieldOffset(32)]
		public float FadeOutTime;

		[FieldOffset(40)]
		public nint MediaSource;

		[FieldOffset(48)]
		public bool SphereOrFullScreen;

		[FieldOffset(49)]
		public bool PlayInActorPos;

		[FieldOffset(52)]
		public FVector2D AspectRatio;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __SetOpacity_FunctionParams
	{
		[FieldOffset(0)]
		public nint MaterialInstanceDynamic;

		[FieldOffset(8)]
		public bool IsOpen;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __Play_FunctionParams
	{
		[FieldOffset(0)]
		public nint MediaSource;

		[FieldOffset(8)]
		public nint MediaPlayer;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __EditorTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OnMediaOpened_FunctionParams
	{
		[FieldOffset(0)]
		public FString OpenedUrl;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OpenFailed_FunctionParams
	{
		[FieldOffset(0)]
		public FString FailedUrl;
	}

	public const string __ObjectPath = "/Game/Aki/Sequence/Seq_BP/BPSeqDissolve/BP_MediaDissolveManagea.BP_MediaDissolveManagea_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_KuroPostProcess;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_MainMediaSource;

	internal static int __PropertyOffset_MediaPlayer;

	internal static int __PropertyOffset_BoundMediaPlayer;

	internal static int __PropertyOffset_MediaPlayerTex;

	internal static int __PropertyOffset_MediaPlayerTex_NewStyle;

	internal static int __PropertyOffset_PostMaterial;

	internal static int __PropertyOffset_PostMaterial_NewStyle;

	internal static int __PropertyOffset_DynamicMaterialInstance;

	internal static int __PropertyOffset_IsPlayInActorPos;

	internal static int __PropertyOffset_IsNewStyleMediaTexture;

	internal static int __PropertyOffset_Intensity;

	internal static int __PropertyOffset_MediaScale;

	internal static int __PropertyOffset_Opacity;

	internal static int __PropertyOffset_SphereSize;

	internal static int __PropertyOffset_Speed;

	internal static int __PropertyOffset_OutSpeed;

	internal static int __PropertyOffset_CenterPos;

	internal static int __PropertyOffset_MP4宽高比;

	internal static int __PropertyOffset_IsMaterialTick;

	internal static int __PropertyOffset_IsChangeSceneColorTint;

	internal static int __PropertyOffset_Is_Open;

	internal static int __PropertyOffset_Sphere_Or_Full_Screen;

	internal static int __PropertyOffset_Name;

	internal static int __PropertyOffset_FadeinTime;

	internal static int __PropertyOffset_FadeOutTime;

	internal static int __PropertyOffset_IsReadyToPlay;

	private static nint __PlayEffect_NativeFunctionPtr;

	private static nint __SetOpacity_NativeFunctionPtr;

	private static nint __Set_Post_Material_NativeFunctionPtr;

	private static nint __Play_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	private static nint __OnVideoEnd_NativeFunctionPtr;

	private static nint __EditorTick_NativeFunctionPtr;

	private static nint __ReceiveDestroyed_NativeFunctionPtr;

	private static nint __OnMediaOpened_NativeFunctionPtr;

	private static nint __OpenFailed_NativeFunctionPtr;

	private static nint __UpdateBoundMediaPlayerEvent_NativeFunctionPtr;

	public unsafe UKuroPostProcessComponent? KuroPostProcess
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroPostProcessComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroPostProcess));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroPostProcess), (IUnrealUObject)(object)value);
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

	public unsafe UMediaSource? MainMediaSource
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMediaSource>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MainMediaSource));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MainMediaSource), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMediaPlayer? MediaPlayer
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMediaPlayer>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MediaPlayer));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MediaPlayer), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMediaPlayer? BoundMediaPlayer
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMediaPlayer>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BoundMediaPlayer));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BoundMediaPlayer), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMediaTexture? MediaPlayerTex
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMediaTexture>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MediaPlayerTex));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MediaPlayerTex), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMediaTexture? MediaPlayerTex_NewStyle
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMediaTexture>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MediaPlayerTex_NewStyle));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MediaPlayerTex_NewStyle), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInterface? PostMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PostMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PostMaterial), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInterface? PostMaterial_NewStyle
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PostMaterial_NewStyle));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PostMaterial_NewStyle), (IUnrealUObject)(object)value);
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

	public unsafe bool IsPlayInActorPos
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsPlayInActorPos);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsPlayInActorPos) = value;
		}
	}

	public unsafe bool IsNewStyleMediaTexture
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsNewStyleMediaTexture);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsNewStyleMediaTexture) = value;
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

	public unsafe float MediaScale
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MediaScale);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MediaScale) = value;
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

	public unsafe float SphereSize
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SphereSize);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SphereSize) = value;
		}
	}

	public unsafe float Speed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Speed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Speed) = value;
		}
	}

	public unsafe float OutSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OutSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OutSpeed) = value;
		}
	}

	public unsafe FVector2D CenterPos
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CenterPos));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CenterPos), value);
		}
	}

	public unsafe FVector2D MP4宽高比
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MP4宽高比));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MP4宽高比), value);
		}
	}

	public unsafe bool IsMaterialTick
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsMaterialTick);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsMaterialTick) = value;
		}
	}

	public unsafe bool IsChangeSceneColorTint
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsChangeSceneColorTint);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsChangeSceneColorTint) = value;
		}
	}

	public unsafe bool Is_Open
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Is_Open);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Is_Open) = value;
		}
	}

	public unsafe bool Sphere_Or_Full_Screen
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Sphere_Or_Full_Screen);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Sphere_Or_Full_Screen) = value;
		}
	}

	public unsafe string Name
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Name));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Name), value);
		}
	}

	public unsafe float FadeinTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FadeinTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FadeinTime) = value;
		}
	}

	public unsafe float FadeOutTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FadeOutTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FadeOutTime) = value;
		}
	}

	public unsafe bool IsReadyToPlay
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsReadyToPlay);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsReadyToPlay) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Sequence/Seq_BP/BPSeqDissolve/BP_MediaDissolveManagea.BP_MediaDissolveManagea_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_MediaDissolveManagea_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_MediaDissolveManagea_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void PlayEffect(string Name, FVector2D CenterPos, float MediaScale, float FadeinTime, float FadeOutTime, UMediaSource? MediaSource, bool SphereOrFullScreen, bool PlayInActorPos, FVector2D AspectRatio)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		__PlayEffect_FunctionParams* ptr = (__PlayEffect_FunctionParams*)(((long)stackalloc byte[103] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__PlayEffect_NativeFunctionPtr), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->Name), Name);
		Unsafe.Write(&ptr->CenterPos, CenterPos);
		ptr->MediaScale = MediaScale;
		ptr->FadeinTime = FadeinTime;
		ptr->FadeOutTime = FadeOutTime;
		ptr->MediaSource = ((MediaSource != null) ? ((UnrealObject)MediaSource).NativePtr : IntPtr.Zero);
		ptr->SphereOrFullScreen = SphereOrFullScreen;
		ptr->PlayInActorPos = PlayInActorPos;
		Unsafe.Write(&ptr->AspectRatio, AspectRatio);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __PlayEffect_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__PlayEffect_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetOpacity(UMaterialInstanceDynamic? MaterialInstanceDynamic, bool IsOpen)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetOpacity_FunctionParams* ptr = (__SetOpacity_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetOpacity_NativeFunctionPtr), (void*)ptr, 1);
		ptr->MaterialInstanceDynamic = ((MaterialInstanceDynamic != null) ? ((UnrealObject)MaterialInstanceDynamic).NativePtr : IntPtr.Zero);
		ptr->IsOpen = IsOpen;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetOpacity_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void Set_Post_Material()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Set_Post_Material_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Play(UMediaSource? MediaSource, ref UMediaPlayer? MediaPlayer)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__Play_FunctionParams* ptr = (__Play_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Play_NativeFunctionPtr), (void*)ptr, 1);
		ptr->MediaSource = ((MediaSource != null) ? ((UnrealObject)MediaSource).NativePtr : IntPtr.Zero);
		UMediaPlayer? obj = MediaPlayer;
		ptr->MediaPlayer = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Play_NativeFunctionPtr, (void*)ptr);
		MediaPlayer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UMediaPlayer>(ptr->MediaPlayer);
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
	public unsafe virtual void OnVideoEnd()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnVideoEnd_NativeFunctionPtr, (void*)null);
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
	public unsafe override void ReceiveDestroyed()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveDestroyed_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveDestroyed_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveDestroyed_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnMediaOpened(string OpenedUrl)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		__OnMediaOpened_FunctionParams* ptr = (__OnMediaOpened_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnMediaOpened_NativeFunctionPtr), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->OpenedUrl), OpenedUrl);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnMediaOpened_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnMediaOpened_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void OpenFailed(string FailedUrl)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		__OpenFailed_FunctionParams* ptr = (__OpenFailed_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OpenFailed_NativeFunctionPtr), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->FailedUrl), FailedUrl);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OpenFailed_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__OpenFailed_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateBoundMediaPlayerEvent()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateBoundMediaPlayerEvent_NativeFunctionPtr, (void*)null);
	}

	protected BP_MediaDissolveManagea_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
