#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroFlowerRoad")]
[UnrealStructLayout(1624, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1624)]
public class AKuroFlowerRoad : AKuroEditorTickActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroFlowerRoad";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ScatterInstanceTemplate;

	internal static int __PropertyOffset_ScatterSpline;

	internal static int __PropertyOffset_ScatterMeshes;

	private TArray<UStaticMesh>? _ScatterMeshes;

	internal static int __PropertyOffset_ScatterMeshComponents;

	private TArray<UInstancedStaticMeshComponent>? _ScatterMeshComponents;

	internal static int __PropertyOffset_ScatterMaterials;

	private TArray<UMaterialInstanceDynamic>? _ScatterMaterials;

	internal static int __PropertyOffset_ScatterPathTexture;

	internal static int __PropertyOffset_ScatterPathRT;

	public unsafe UObject? ScatterInstanceTemplate
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UObject>((void**)(NativePtr + __PropertyOffset_ScatterInstanceTemplate));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ScatterInstanceTemplate), value);
		}
	}

	public unsafe USplineComponent? ScatterSpline
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USplineComponent>((void**)(NativePtr + __PropertyOffset_ScatterSpline));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ScatterSpline), value);
		}
	}

	public TArray<UStaticMesh> ScatterMeshes
	{
		get
		{
			FastCheckIsValid();
			return _ScatterMeshes ?? (_ScatterMeshes = new TArray<UStaticMesh>(NativePtr + __PropertyOffset_ScatterMeshes, this));
		}
		set
		{
			ScatterMeshes.CopyAssign(value);
		}
	}

	public TArray<UInstancedStaticMeshComponent> ScatterMeshComponents
	{
		get
		{
			FastCheckIsValid();
			return _ScatterMeshComponents ?? (_ScatterMeshComponents = new TArray<UInstancedStaticMeshComponent>(NativePtr + __PropertyOffset_ScatterMeshComponents, this));
		}
		set
		{
			ScatterMeshComponents.CopyAssign(value);
		}
	}

	public TArray<UMaterialInstanceDynamic> ScatterMaterials
	{
		get
		{
			FastCheckIsValid();
			return _ScatterMaterials ?? (_ScatterMaterials = new TArray<UMaterialInstanceDynamic>(NativePtr + __PropertyOffset_ScatterMaterials, this));
		}
		set
		{
			ScatterMaterials.CopyAssign(value);
		}
	}

	public unsafe UTexture2D? ScatterPathTexture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture2D>((void**)(NativePtr + __PropertyOffset_ScatterPathTexture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ScatterPathTexture), value);
		}
	}

	public unsafe UTextureRenderTarget2D? ScatterPathRT
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(NativePtr + __PropertyOffset_ScatterPathRT));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ScatterPathRT), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKuroFlowerRoad()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKuroFlowerRoad(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void TickScatter(float DeltaSeconds, bool bEditor = false)
	{
		__TickScatter_Internal(NativePtr, DeltaSeconds, bEditor);
	}

	public void PreviewScatter()
	{
		__PreviewScatter_Internal(NativePtr);
	}

	public bool IsScatterEditor()
	{
		return __IsScatterEditor_Internal(NativePtr);
	}

	public void GenerateScatterMaterials()
	{
		__GenerateScatterMaterials_Internal(NativePtr);
	}

	public void GenerateScatter(int Seed = -1)
	{
		__GenerateScatter_Internal(NativePtr, Seed);
	}

	public void ConstructScatter()
	{
		__ConstructScatter_Internal(NativePtr);
	}

	public void BeginScatterPlay()
	{
		__BeginScatterPlay_Internal(NativePtr);
	}

	public void BakeScatterPath()
	{
		__BakeScatterPath_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __TickScatter_Internal(nint @this, float DeltaSeconds, bool bEditor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PreviewScatter_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsScatterEditor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GenerateScatterMaterials_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GenerateScatter_Internal(nint @this, int Seed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ConstructScatter_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BeginScatterPlay_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BakeScatterPath_Internal(nint @this);

	static AKuroFlowerRoad()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroFlowerRoad");
	}

	protected AKuroFlowerRoad(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
