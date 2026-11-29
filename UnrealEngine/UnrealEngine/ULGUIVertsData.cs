#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.LGUIVertsData")]
[UnrealStructLayout(88, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 88)]
public class ULGUIVertsData : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.LGUIVertsData";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Points;

	private TArray<FVector2D>? _Points;

	internal static int __PropertyOffset_SourceAsset;

	public TArray<FVector2D> Points
	{
		get
		{
			FastCheckIsValid();
			return _Points ?? (_Points = new TArray<FVector2D>(NativePtr + __PropertyOffset_Points, this));
		}
		set
		{
			Points.CopyAssign(value);
		}
	}

	public unsafe UObject? SourceAsset
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UObject>((void**)(NativePtr + __PropertyOffset_SourceAsset));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SourceAsset), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ULGUIVertsData()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ULGUIVertsData(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public TSoftObjectPtr<UObject> GetSourceAsset()
	{
		return new TSoftObjectPtr<UObject>(__GetSourceAsset_Internal(NativePtr), bWithMoveAssign: true);
	}

	public TArray<FVector2D> GetPoints()
	{
		return new TArray<FVector2D>(__GetPoints_Internal(NativePtr), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSourceAsset_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetPoints_Internal(nint @this);

	static ULGUIVertsData()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.LGUIVertsData");
	}

	protected ULGUIVertsData(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
