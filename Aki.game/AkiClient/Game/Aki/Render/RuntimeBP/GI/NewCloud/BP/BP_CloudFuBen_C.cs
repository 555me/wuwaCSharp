using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.GI.NewCloud.BP;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/GI/NewCloud/BP/BP_CloudFuBen.BP_CloudFuBen_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_CloudFuBen_C : AKuroEditorTickActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __Timer_FunctionParams
	{
		[FieldOffset(0)]
		public float ElapsedTime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 28)]
	protected ref struct __ChangeSky_FunctionParams
	{
		[FieldOffset(0)]
		public bool IsTick;
	}

	[StructLayout(LayoutKind.Explicit, Size = 248)]
	protected ref struct __Special_Parameters_Initial_FunctionParams
	{
		[FieldOffset(0)]
		public nint DMI;

		[FieldOffset(8)]
		public nint Mesh;

		[FieldOffset(16)]
		public nint Texture;

		[FieldOffset(24)]
		public FRotator POIRotation;

		[FieldOffset(36)]
		public float Intensity;

		[FieldOffset(40)]
		public FVector Scale;

		[FieldOffset(56)]
		public nint NoiseTex;

		[FieldOffset(64)]
		public float NoiseSpeed;

		[FieldOffset(68)]
		public float NoiseStrength;

		[FieldOffset(72)]
		public float NoiseTilling;

		[FieldOffset(76)]
		public FLinearColor Color;
	}

	[StructLayout(LayoutKind.Explicit, Size = 216)]
	protected ref struct __SunMoon_Parameters_Initial_FunctionParams
	{
		[FieldOffset(0)]
		public nint DMI;

		[FieldOffset(8)]
		public nint Mesh;

		[FieldOffset(16)]
		public nint Texture;

		[FieldOffset(24)]
		public FRotator POIRotation;

		[FieldOffset(36)]
		public float Intensity;
	}

	[StructLayout(LayoutKind.Explicit, Size = 192)]
	protected ref struct __Single_POI_Parameters_Initial_FunctionParams
	{
		[FieldOffset(0)]
		public nint DMI;

		[FieldOffset(8)]
		public nint Mesh;

		[FieldOffset(16)]
		public nint Texture;

		[FieldOffset(24)]
		public FRotator POIRotation;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __CreateDMI_FunctionParams
	{
		[FieldOffset(0)]
		public nint Mesh;

		[FieldOffset(8)]
		public nint Material;

		[FieldOffset(16)]
		public nint DMI;
	}

	[StructLayout(LayoutKind.Explicit, Size = 72)]
	protected ref struct __Single_Cloud_Parameters_Initial_FunctionParams
	{
		[FieldOffset(0)]
		public nint DMI;

		[FieldOffset(8)]
		public nint Mesh;

		[FieldOffset(16)]
		public nint Texture;

		[FieldOffset(24)]
		public bool UV1UV2_;

		[FieldOffset(28)]
		public float CloudSpeed;

		[FieldOffset(32)]
		public float Top_Rotation;

		[FieldOffset(36)]
		public float UVTiling;

		[FieldOffset(40)]
		public float NoiseStrength;

		[FieldOffset(44)]
		public float NoiseSpeed;

		[FieldOffset(48)]
		public float NoiseTilling;

		[FieldOffset(56)]
		public nint NoiseTex;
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

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/GI/NewCloud/BP/BP_CloudFuBen.BP_CloudFuBen_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Cloud_Anomalies;

	internal static int __PropertyOffset_Sun_Moon;

	internal static int __PropertyOffset_Cloud_BigShape;

	internal static int __PropertyOffset_Cloud_Special;

	internal static int __PropertyOffset_Cloud_Top;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_DMI_Top;

	internal static int __PropertyOffset_DMI_Anomalies;

	internal static int __PropertyOffset_DMI_SunMoon;

	internal static int __PropertyOffset_DMI_BigShape;

	internal static int __PropertyOffset_UpdatePerFourFrame01;

	internal static int __PropertyOffset_UpdatePerFourFrame02;

	internal static int __PropertyOffset_Top_Texture;

	internal static int __PropertyOffset_POI_Texture;

	internal static int __PropertyOffset_POI_Rotation;

	internal static int __PropertyOffset_TOP_Material;

	internal static int __PropertyOffset_UV1UV2_;

	internal static int __PropertyOffset_UVTiling;

	internal static int __PropertyOffset_CloudSpeed;

	internal static int __PropertyOffset_Top_Rotation;

	internal static int __PropertyOffset_Special_Texture;

	internal static int __PropertyOffset_Special_Material;

	internal static int __PropertyOffset_Special_Rotation;

	internal static int __PropertyOffset_Intensity;

	internal static int __PropertyOffset_TransSortNumber;

	internal static int __PropertyOffset_CloudSpecialMesh;

	internal static int __PropertyOffset_Noise_Texture;

	internal static int __PropertyOffset_NoiseStrength;

	internal static int __PropertyOffset_NoiseSpeed;

	internal static int __PropertyOffset_NoiseTilling;

	internal static int __PropertyOffset_Anomalies_Texture;

	internal static int __PropertyOffset_Color;

	internal static int __PropertyOffset_Anomalies_Rotation;

	internal static int __PropertyOffset_Anomalies_Intensity;

	internal static int __PropertyOffset_Anomalies_Scale;

	internal static int __PropertyOffset_Sky;

	private FKuroCurveFloat? _Sky;

	internal static int __PropertyOffset_StarTrails;

	private FKuroCurveFloat? _StarTrails;

	internal static int __PropertyOffset_Delta_Seconds;

	internal static int __PropertyOffset_Time;

	internal static int __PropertyOffset_Duration;

	internal static int __PropertyOffset_IsTick;

	internal static int __PropertyOffset_Anomalies_NoiseSpeed;

	internal static int __PropertyOffset_Anomalies_NoiseStrength;

	internal static int __PropertyOffset_Anomalies_NoiseTilling;

	internal static int __PropertyOffset_Anomalies_NoiseTex;

	internal static int __PropertyOffset_LevelLog;

	internal static int __PropertyOffset_Translucent;

	private static nint __Timer_NativeFunctionPtr;

	private static nint __ChangeSky_NativeFunctionPtr;

	private static nint __Special_Parameters_Initial_NativeFunctionPtr;

	private static nint __SunMoon_Parameters_Initial_NativeFunctionPtr;

	private static nint __Single_POI_Parameters_Initial_NativeFunctionPtr;

	private static nint __UpdatePerFourFrame_NativeFunctionPtr;

	private static nint __CreateDMI_NativeFunctionPtr;

	private static nint __Single_Cloud_Parameters_Initial_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	private static nint __EditorTick_NativeFunctionPtr;

	private static nint __Init_NativeFunctionPtr;

	public unsafe UStaticMeshComponent? Cloud_Anomalies
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Cloud_Anomalies));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Cloud_Anomalies), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UStaticMeshComponent? Sun_Moon
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Sun_Moon));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Sun_Moon), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UStaticMeshComponent? Cloud_BigShape
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Cloud_BigShape));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Cloud_BigShape), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UStaticMeshComponent? Cloud_Special
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Cloud_Special));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Cloud_Special), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UStaticMeshComponent? Cloud_Top
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Cloud_Top));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Cloud_Top), (IUnrealUObject)(object)value);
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

	public unsafe UMaterialInstanceDynamic? DMI_Top
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DMI_Top));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DMI_Top), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInstanceDynamic? DMI_Anomalies
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DMI_Anomalies));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DMI_Anomalies), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInstanceDynamic? DMI_SunMoon
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DMI_SunMoon));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DMI_SunMoon), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInstanceDynamic? DMI_BigShape
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DMI_BigShape));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DMI_BigShape), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool UpdatePerFourFrame01
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UpdatePerFourFrame01);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UpdatePerFourFrame01) = value;
		}
	}

	public unsafe bool UpdatePerFourFrame02
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UpdatePerFourFrame02);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UpdatePerFourFrame02) = value;
		}
	}

	public unsafe UTexture2D? Top_Texture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture2D>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Top_Texture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Top_Texture), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UTexture2D? POI_Texture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture2D>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_POI_Texture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_POI_Texture), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FRotator POI_Rotation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_POI_Rotation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_POI_Rotation), value);
		}
	}

	public unsafe UMaterialInstance? TOP_Material
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstance>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_TOP_Material));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_TOP_Material), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool UV1UV2_
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UV1UV2_);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UV1UV2_) = value;
		}
	}

	public unsafe float UVTiling
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_UVTiling);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_UVTiling) = value;
		}
	}

	public unsafe float CloudSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CloudSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CloudSpeed) = value;
		}
	}

	public unsafe float Top_Rotation
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Top_Rotation);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Top_Rotation) = value;
		}
	}

	public unsafe UTexture2D? Special_Texture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture2D>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Special_Texture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Special_Texture), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInstance? Special_Material
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstance>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Special_Material));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Special_Material), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FRotator Special_Rotation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Special_Rotation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Special_Rotation), value);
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

	public unsafe int TransSortNumber
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_TransSortNumber);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_TransSortNumber) = value;
		}
	}

	public unsafe UStaticMesh? CloudSpecialMesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMesh>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CloudSpecialMesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CloudSpecialMesh), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UTexture2D? Noise_Texture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture2D>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Noise_Texture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Noise_Texture), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float NoiseStrength
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_NoiseStrength);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_NoiseStrength) = value;
		}
	}

	public unsafe float NoiseSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_NoiseSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_NoiseSpeed) = value;
		}
	}

	public unsafe float NoiseTilling
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_NoiseTilling);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_NoiseTilling) = value;
		}
	}

	public unsafe UTexture2D? Anomalies_Texture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture2D>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Anomalies_Texture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Anomalies_Texture), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FLinearColor Color
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Color));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Color), value);
		}
	}

	public unsafe FRotator Anomalies_Rotation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Anomalies_Rotation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Anomalies_Rotation), value);
		}
	}

	public unsafe float Anomalies_Intensity
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Anomalies_Intensity);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Anomalies_Intensity) = value;
		}
	}

	public unsafe FVector Anomalies_Scale
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Anomalies_Scale));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Anomalies_Scale), value);
		}
	}

	public FKuroCurveFloat Sky
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveFloat obj = _Sky;
			if (obj == null)
			{
				FKuroCurveFloat val = new FKuroCurveFloat(((UnrealObject)this).NativePtr + __PropertyOffset_Sky, (UnrealObject)(object)this);
				FKuroCurveFloat val2 = val;
				_Sky = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_Sky, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public FKuroCurveFloat StarTrails
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveFloat obj = _StarTrails;
			if (obj == null)
			{
				FKuroCurveFloat val = new FKuroCurveFloat(((UnrealObject)this).NativePtr + __PropertyOffset_StarTrails, (UnrealObject)(object)this);
				FKuroCurveFloat val2 = val;
				_StarTrails = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_StarTrails, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe float Delta_Seconds
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Delta_Seconds);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Delta_Seconds) = value;
		}
	}

	public unsafe float Time
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Time);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Time) = value;
		}
	}

	public unsafe float Duration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Duration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Duration) = value;
		}
	}

	public unsafe bool IsTick
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsTick);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsTick) = value;
		}
	}

	public unsafe float Anomalies_NoiseSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Anomalies_NoiseSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Anomalies_NoiseSpeed) = value;
		}
	}

	public unsafe float Anomalies_NoiseStrength
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Anomalies_NoiseStrength);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Anomalies_NoiseStrength) = value;
		}
	}

	public unsafe float Anomalies_NoiseTilling
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Anomalies_NoiseTilling);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Anomalies_NoiseTilling) = value;
		}
	}

	public unsafe UTexture2D? Anomalies_NoiseTex
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture2D>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Anomalies_NoiseTex));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Anomalies_NoiseTex), (IUnrealUObject)(object)value);
		}
	}

	public unsafe string LevelLog
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LevelLog));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LevelLog), value);
		}
	}

	public unsafe float Translucent
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Translucent);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Translucent) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/GI/NewCloud/BP/BP_CloudFuBen.BP_CloudFuBen_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_CloudFuBen_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_CloudFuBen_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void Timer(ref float ElapsedTime)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__Timer_FunctionParams* ptr = (__Timer_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Timer_NativeFunctionPtr), (void*)ptr, 1);
		ptr->ElapsedTime = ElapsedTime;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Timer_NativeFunctionPtr, (void*)ptr);
		ElapsedTime = ptr->ElapsedTime;
	}

	[SkipLocalsInit]
	public unsafe virtual void ChangeSky(bool IsTick)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ChangeSky_FunctionParams* ptr = (__ChangeSky_FunctionParams*)(((long)stackalloc byte[43] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ChangeSky_NativeFunctionPtr), (void*)ptr, 1);
		ptr->IsTick = IsTick;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ChangeSky_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void Special_Parameters_Initial(UMaterialInstanceDynamic? DMI, UStaticMeshComponent? Mesh, UTexture2D? Texture, FRotator POIRotation, float Intensity, FVector Scale, UTexture2D? NoiseTex, float NoiseSpeed, float NoiseStrength, float NoiseTilling, FLinearColor Color)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		__Special_Parameters_Initial_FunctionParams* ptr = (__Special_Parameters_Initial_FunctionParams*)(((long)stackalloc byte[263] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Special_Parameters_Initial_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DMI = ((DMI != null) ? ((UnrealObject)DMI).NativePtr : IntPtr.Zero);
		ptr->Mesh = ((Mesh != null) ? ((UnrealObject)Mesh).NativePtr : IntPtr.Zero);
		ptr->Texture = ((Texture != null) ? ((UnrealObject)Texture).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->POIRotation, POIRotation);
		ptr->Intensity = Intensity;
		Unsafe.Write(&ptr->Scale, Scale);
		ptr->NoiseTex = ((NoiseTex != null) ? ((UnrealObject)NoiseTex).NativePtr : IntPtr.Zero);
		ptr->NoiseSpeed = NoiseSpeed;
		ptr->NoiseStrength = NoiseStrength;
		ptr->NoiseTilling = NoiseTilling;
		Unsafe.Write(&ptr->Color, Color);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Special_Parameters_Initial_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SunMoon_Parameters_Initial(UMaterialInstanceDynamic? DMI, UStaticMeshComponent? Mesh, UTexture2D? Texture, FRotator POIRotation, float Intensity)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		__SunMoon_Parameters_Initial_FunctionParams* ptr = (__SunMoon_Parameters_Initial_FunctionParams*)(((long)stackalloc byte[231] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SunMoon_Parameters_Initial_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DMI = ((DMI != null) ? ((UnrealObject)DMI).NativePtr : IntPtr.Zero);
		ptr->Mesh = ((Mesh != null) ? ((UnrealObject)Mesh).NativePtr : IntPtr.Zero);
		ptr->Texture = ((Texture != null) ? ((UnrealObject)Texture).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->POIRotation, POIRotation);
		ptr->Intensity = Intensity;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SunMoon_Parameters_Initial_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void Single_POI_Parameters_Initial(UMaterialInstanceDynamic? DMI, UStaticMeshComponent? Mesh, UTexture2D? Texture, FRotator POIRotation)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		__Single_POI_Parameters_Initial_FunctionParams* ptr = (__Single_POI_Parameters_Initial_FunctionParams*)(((long)stackalloc byte[207] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Single_POI_Parameters_Initial_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DMI = ((DMI != null) ? ((UnrealObject)DMI).NativePtr : IntPtr.Zero);
		ptr->Mesh = ((Mesh != null) ? ((UnrealObject)Mesh).NativePtr : IntPtr.Zero);
		ptr->Texture = ((Texture != null) ? ((UnrealObject)Texture).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->POIRotation, POIRotation);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Single_POI_Parameters_Initial_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdatePerFourFrame()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdatePerFourFrame_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void CreateDMI(UStaticMeshComponent? Mesh, UMaterialInstance? Material, ref UMaterialInstanceDynamic? DMI)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__CreateDMI_FunctionParams* ptr = (__CreateDMI_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__CreateDMI_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Mesh = ((Mesh != null) ? ((UnrealObject)Mesh).NativePtr : IntPtr.Zero);
		ptr->Material = ((Material != null) ? ((UnrealObject)Material).NativePtr : IntPtr.Zero);
		UMaterialInstanceDynamic? obj = DMI;
		ptr->DMI = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CreateDMI_NativeFunctionPtr, (void*)ptr);
		DMI = BuiltinUtils.GetOrCreateUObjectByNativePointer<UMaterialInstanceDynamic>(ptr->DMI);
	}

	[SkipLocalsInit]
	public unsafe virtual void Single_Cloud_Parameters_Initial(UMaterialInstanceDynamic? DMI, UStaticMeshComponent? Mesh, UTexture2D? Texture, bool UV1UV2_, float CloudSpeed, float Top_Rotation, float UVTiling, float NoiseStrength, float NoiseSpeed, float NoiseTilling, UTexture2D? NoiseTex)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__Single_Cloud_Parameters_Initial_FunctionParams* ptr = (__Single_Cloud_Parameters_Initial_FunctionParams*)(((long)stackalloc byte[87] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Single_Cloud_Parameters_Initial_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DMI = ((DMI != null) ? ((UnrealObject)DMI).NativePtr : IntPtr.Zero);
		ptr->Mesh = ((Mesh != null) ? ((UnrealObject)Mesh).NativePtr : IntPtr.Zero);
		ptr->Texture = ((Texture != null) ? ((UnrealObject)Texture).NativePtr : IntPtr.Zero);
		ptr->UV1UV2_ = UV1UV2_;
		ptr->CloudSpeed = CloudSpeed;
		ptr->Top_Rotation = Top_Rotation;
		ptr->UVTiling = UVTiling;
		ptr->NoiseStrength = NoiseStrength;
		ptr->NoiseSpeed = NoiseSpeed;
		ptr->NoiseTilling = NoiseTilling;
		ptr->NoiseTex = ((NoiseTex != null) ? ((UnrealObject)NoiseTex).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Single_Cloud_Parameters_Initial_NativeFunctionPtr, (void*)ptr);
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
	public unsafe virtual void Init()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Init_NativeFunctionPtr, (void*)null);
	}

	protected BP_CloudFuBen_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
