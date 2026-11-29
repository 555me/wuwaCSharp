#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroData.TraceBaseElement")]
[UnrealStructLayout(232, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 232)]
public class UTraceBaseElement : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroData.TraceBaseElement";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_WorldContextObject;

	internal static int __PropertyOffset_ActorsToIgnore;

	private TArray<AActor>? _ActorsToIgnore;

	internal static int __PropertyOffset_HitResult;

	internal static int __PropertyOffset_StartX;

	internal static int __PropertyOffset_StartY;

	internal static int __PropertyOffset_StartZ;

	internal static int __PropertyOffset_EndX;

	internal static int __PropertyOffset_EndY;

	internal static int __PropertyOffset_EndZ;

	internal static int __PropertyOffset_TraceColor_R;

	internal static int __PropertyOffset_TraceColor_G;

	internal static int __PropertyOffset_TraceColor_B;

	internal static int __PropertyOffset_TraceColor_A;

	internal static int __PropertyOffset_TraceHitColor_R;

	internal static int __PropertyOffset_TraceHitColor_G;

	internal static int __PropertyOffset_TraceHitColor_B;

	internal static int __PropertyOffset_TraceHitColor_A;

	internal static int __PropertyOffset_DrawTime;

	internal static int __PropertyOffset_bTraceComplex;

	internal static int __PropertyOffset_bIgnoreSelf;

	internal static int __PropertyOffset_bIsSingle;

	internal static int __PropertyOffset_bIsBoth;

	internal static int __PropertyOffset_bIsTraceCapsuleAsSphere;

	internal static int __PropertyOffset_bIsProfile;

	internal static int __PropertyOffset_ProfileName;

	public unsafe UObject? WorldContextObject
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UObject>((void**)(NativePtr + __PropertyOffset_WorldContextObject));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_WorldContextObject), value);
		}
	}

	public TArray<AActor> ActorsToIgnore
	{
		get
		{
			FastCheckIsValid();
			return _ActorsToIgnore ?? (_ActorsToIgnore = new TArray<AActor>(NativePtr + __PropertyOffset_ActorsToIgnore, this));
		}
		set
		{
			ActorsToIgnore.CopyAssign(value);
		}
	}

	public unsafe UKuroHitResult? HitResult
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroHitResult>((void**)(NativePtr + __PropertyOffset_HitResult));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_HitResult), value);
		}
	}

	public unsafe double StartX
	{
		get
		{
			return *(double*)(NativePtr + __PropertyOffset_StartX);
		}
		set
		{
			*(double*)(NativePtr + __PropertyOffset_StartX) = value;
		}
	}

	public unsafe double StartY
	{
		get
		{
			return *(double*)(NativePtr + __PropertyOffset_StartY);
		}
		set
		{
			*(double*)(NativePtr + __PropertyOffset_StartY) = value;
		}
	}

	public unsafe double StartZ
	{
		get
		{
			return *(double*)(NativePtr + __PropertyOffset_StartZ);
		}
		set
		{
			*(double*)(NativePtr + __PropertyOffset_StartZ) = value;
		}
	}

	public unsafe double EndX
	{
		get
		{
			return *(double*)(NativePtr + __PropertyOffset_EndX);
		}
		set
		{
			*(double*)(NativePtr + __PropertyOffset_EndX) = value;
		}
	}

	public unsafe double EndY
	{
		get
		{
			return *(double*)(NativePtr + __PropertyOffset_EndY);
		}
		set
		{
			*(double*)(NativePtr + __PropertyOffset_EndY) = value;
		}
	}

	public unsafe double EndZ
	{
		get
		{
			return *(double*)(NativePtr + __PropertyOffset_EndZ);
		}
		set
		{
			*(double*)(NativePtr + __PropertyOffset_EndZ) = value;
		}
	}

	public unsafe float TraceColor_R
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TraceColor_R);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TraceColor_R) = value;
		}
	}

	public unsafe float TraceColor_G
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TraceColor_G);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TraceColor_G) = value;
		}
	}

	public unsafe float TraceColor_B
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TraceColor_B);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TraceColor_B) = value;
		}
	}

	public unsafe float TraceColor_A
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TraceColor_A);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TraceColor_A) = value;
		}
	}

	public unsafe float TraceHitColor_R
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TraceHitColor_R);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TraceHitColor_R) = value;
		}
	}

	public unsafe float TraceHitColor_G
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TraceHitColor_G);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TraceHitColor_G) = value;
		}
	}

	public unsafe float TraceHitColor_B
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TraceHitColor_B);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TraceHitColor_B) = value;
		}
	}

	public unsafe float TraceHitColor_A
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TraceHitColor_A);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TraceHitColor_A) = value;
		}
	}

	public unsafe float DrawTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DrawTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DrawTime) = value;
		}
	}

	public unsafe bool bTraceComplex
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bTraceComplex);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bTraceComplex) = value;
		}
	}

	public unsafe bool bIgnoreSelf
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIgnoreSelf);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIgnoreSelf) = value;
		}
	}

	public unsafe bool bIsSingle
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsSingle);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsSingle) = value;
		}
	}

	public unsafe bool bIsBoth
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsBoth);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsBoth) = value;
		}
	}

	public unsafe bool bIsTraceCapsuleAsSphere
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsTraceCapsuleAsSphere);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsTraceCapsuleAsSphere) = value;
		}
	}

	public unsafe bool bIsProfile
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsProfile);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsProfile) = value;
		}
	}

	public unsafe FName ProfileName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_ProfileName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_ProfileName) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UTraceBaseElement()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UTraceBaseElement(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetTraceTypeQuery(ETraceTypeQuery Type)
	{
		__SetTraceTypeQuery_Internal(NativePtr, Type);
	}

	public void SetTraceHitColor(float R, float G, float B, float A)
	{
		__SetTraceHitColor_Internal(NativePtr, R, G, B, A);
	}

	public void SetTraceColor(float R, float G, float B, float A)
	{
		__SetTraceColor_Internal(NativePtr, R, G, B, A);
	}

	public void SetStartLocation(double X, double Y, double Z)
	{
		__SetStartLocation_Internal(NativePtr, X, Y, Z);
	}

	public void SetObjectTypesQuery(ref TArray<TEnumAsByte<EObjectTypeQuery>>? ObjectTypes)
	{
		__SetObjectTypesQuery_Internal(NativePtr, (ObjectTypes ?? new TArray<TEnumAsByte<EObjectTypeQuery>>()).NativePtr);
	}

	public void SetEndLocation(double X, double Y, double Z)
	{
		__SetEndLocation_Internal(NativePtr, X, Y, Z);
	}

	public void SetDrawDebugTrace(EDrawDebugTrace Type)
	{
		__SetDrawDebugTrace_Internal(NativePtr, Type);
	}

	public void Dispose()
	{
		__Dispose_Internal(NativePtr);
	}

	public void ClearCacheData(bool bClearWorld = false)
	{
		__ClearCacheData_Internal(NativePtr, bClearWorld);
	}

	public void AddObjectTypeQuery(EObjectTypeQuery ObjectType)
	{
		__AddObjectTypeQuery_Internal(NativePtr, ObjectType);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTraceTypeQuery_Internal(nint @this, TEnumAsByte<ETraceTypeQuery> Type);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTraceHitColor_Internal(nint @this, float R, float G, float B, float A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTraceColor_Internal(nint @this, float R, float G, float B, float A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetStartLocation_Internal(nint @this, double X, double Y, double Z);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetObjectTypesQuery_Internal(nint @this, nint ObjectTypes);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEndLocation_Internal(nint @this, double X, double Y, double Z);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDrawDebugTrace_Internal(nint @this, TEnumAsByte<EDrawDebugTrace> Type);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Dispose_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearCacheData_Internal(nint @this, bool bClearWorld);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddObjectTypeQuery_Internal(nint @this, TEnumAsByte<EObjectTypeQuery> ObjectType);

	static UTraceBaseElement()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroData.TraceBaseElement");
	}

	protected UTraceBaseElement(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
