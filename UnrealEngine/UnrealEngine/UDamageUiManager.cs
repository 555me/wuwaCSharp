#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplayUI.DamageUiManager")]
[UnrealStructLayout(432, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 432)]
public class UDamageUiManager : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplayUI.DamageUiManager";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_CritNiagaraList;

	private TArray<UNiagaraSystem>? _CritNiagaraList;

	internal static int __PropertyOffset_DamageBatchView;

	internal static int __PropertyOffset_bDamageViewVisible;

	internal static int __PropertyOffset_KscWorld;

	public TArray<UNiagaraSystem> CritNiagaraList
	{
		get
		{
			FastCheckIsValid();
			return _CritNiagaraList ?? (_CritNiagaraList = new TArray<UNiagaraSystem>(NativePtr + __PropertyOffset_CritNiagaraList, this));
		}
		set
		{
			CritNiagaraList.CopyAssign(value);
		}
	}

	public unsafe UDamageBatchView? DamageBatchView
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UDamageBatchView>((void**)(NativePtr + __PropertyOffset_DamageBatchView));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DamageBatchView), value);
		}
	}

	public unsafe bool bDamageViewVisible
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bDamageViewVisible);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bDamageViewVisible) = value;
		}
	}

	public unsafe UKSC_World? KscWorld
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKSC_World>((void**)(NativePtr + __PropertyOffset_KscWorld));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_KscWorld), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UDamageUiManager()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UDamageUiManager(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UpdateKscWorld()
	{
		__UpdateKscWorld_Internal(NativePtr);
	}

	public unsafe void Update(in float DeltaTime, in FVectorDouble CameraLocation, APlayerController? Player)
	{
		fixed (float* ptr = &DeltaTime)
		{
			void* ptr2 = ptr;
			__Update_Internal(NativePtr, in DeltaTime, in CameraLocation, Player?.NativePtr ?? IntPtr.Zero);
		}
	}

	public void InitDamageConfig(in FDamageConfig? InDamageConfig)
	{
		__InitDamageConfig_Internal(NativePtr, (InDamageConfig ?? new FDamageConfig()).NativePtr);
	}

	public void InitAllRes(USceneComponent? Parent, AUIBaseActor? DynamicBatchActor, AUIBaseActor? DamageActor, int PreloadCount, bool bMobilePlatform)
	{
		__InitAllRes_Internal(NativePtr, Parent?.NativePtr ?? IntPtr.Zero, DynamicBatchActor?.NativePtr ?? IntPtr.Zero, DamageActor?.NativePtr ?? IntPtr.Zero, PreloadCount, bMobilePlatform);
	}

	public static UDamageUiManager? GetInstance()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UDamageUiManager>(__GetInstance_Internal());
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void DestroyInstance();

	public static UDamageUiManager? CreateInstance(UObject? Outer)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UDamageUiManager>(__CreateInstance_Internal(Outer?.NativePtr ?? IntPtr.Zero));
	}

	public void ClearDamageInfo()
	{
		__ClearDamageInfo_Internal(NativePtr);
	}

	public void AddDamageViewData(in FDamageViewData? InDamageViewData)
	{
		__AddDamageViewData_Internal(NativePtr, (InDamageViewData ?? new FDamageViewData()).NativePtr);
	}

	public void AddDamageInfo(in FDamageInfo? DamageInfo)
	{
		__AddDamageInfo_Internal(NativePtr, (DamageInfo ?? new FDamageInfo()).NativePtr);
	}

	public void AddCritNiagara(UNiagaraSystem? CritNiagara)
	{
		__AddCritNiagara_Internal(NativePtr, CritNiagara?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateKscWorld_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Update_Internal(nint @this, in float DeltaTime, in FVectorDouble CameraLocation, nint Player);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InitDamageConfig_Internal(nint @this, nint InDamageConfig);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InitAllRes_Internal(nint @this, nint Parent, nint DynamicBatchActor, nint DamageActor, int PreloadCount, bool bMobilePlatform);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetInstance_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __CreateInstance_Internal(nint Outer);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearDamageInfo_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddDamageViewData_Internal(nint @this, nint InDamageViewData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddDamageInfo_Internal(nint @this, nint DamageInfo);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddCritNiagara_Internal(nint @this, nint CritNiagara);

	static UDamageUiManager()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplayUI.DamageUiManager");
	}

	protected UDamageUiManager(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
