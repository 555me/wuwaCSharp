#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIDynamicSpriteAtlasMgr")]
[UnrealStructLayout(1136, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1136)]
public class UUIDynamicSpriteAtlasMgr : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIDynamicSpriteAtlasMgr";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_DiffSrcPositions;

	private TMap<FSoftObjectPath, FIntPoint>? _DiffSrcPositions;

	internal static int __PropertyOffset_SpriteDatas;

	private TMap<FSoftObjectPath, UUIDynSpriteData>? _SpriteDatas;

	internal static int __PropertyOffset_SpritePool;

	private TArray<UUIDynSpriteData>? _SpritePool;

	public TMap<FSoftObjectPath, FIntPoint> DiffSrcPositions
	{
		get
		{
			FastCheckIsValid();
			return _DiffSrcPositions ?? (_DiffSrcPositions = new TMap<FSoftObjectPath, FIntPoint>(NativePtr + __PropertyOffset_DiffSrcPositions, this));
		}
		set
		{
			DiffSrcPositions.CopyAssign(value);
		}
	}

	public TMap<FSoftObjectPath, UUIDynSpriteData> SpriteDatas
	{
		get
		{
			FastCheckIsValid();
			return _SpriteDatas ?? (_SpriteDatas = new TMap<FSoftObjectPath, UUIDynSpriteData>(NativePtr + __PropertyOffset_SpriteDatas, this));
		}
		set
		{
			SpriteDatas.CopyAssign(value);
		}
	}

	public TArray<UUIDynSpriteData> SpritePool
	{
		get
		{
			FastCheckIsValid();
			return _SpritePool ?? (_SpritePool = new TArray<UUIDynSpriteData>(NativePtr + __PropertyOffset_SpritePool, this));
		}
		set
		{
			SpritePool.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUIDynamicSpriteAtlasMgr()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUIDynamicSpriteAtlasMgr(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void TestRebuildAtlas()
	{
		__TestRebuildAtlas_Internal(NativePtr);
	}

	public void ReleaseExtraSpriteReference(ref FSoftObjectPath? TexturePath)
	{
		__ReleaseExtraSpriteReference_Internal(NativePtr, (TexturePath ?? new FSoftObjectPath()).NativePtr);
	}

	public unsafe UUIDynSpriteData? GetSpriteData(string SpritePath)
	{
		FString SpritePath2 = FString.AllocTemp(SpritePath);
		UUIDynSpriteData? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UUIDynSpriteData>(__GetSpriteData_Internal(NativePtr, in SpritePath2));
		FString.NativeDestruct(&SpritePath2);
		return orCreateUObjectByNativePointer;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __TestRebuildAtlas_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReleaseExtraSpriteReference_Internal(nint @this, nint TexturePath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSpriteData_Internal(nint @this, in FString SpritePath);

	static UUIDynamicSpriteAtlasMgr()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIDynamicSpriteAtlasMgr");
	}

	protected UUIDynamicSpriteAtlasMgr(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
