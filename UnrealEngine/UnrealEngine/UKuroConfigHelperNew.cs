#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroDataBag.KuroConfigHelperNew")]
[UnrealStructLayout(672, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 672)]
public class UKuroConfigHelperNew : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroDataBag.KuroConfigHelperNew";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ReferencedDataObjects;

	private TArray<UObject>? _ReferencedDataObjects;

	public TArray<UObject> ReferencedDataObjects
	{
		get
		{
			FastCheckIsValid();
			return _ReferencedDataObjects ?? (_ReferencedDataObjects = new TArray<UObject>(NativePtr + __PropertyOffset_ReferencedDataObjects, this));
		}
		set
		{
			ReferencedDataObjects.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroConfigHelperNew()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroConfigHelperNew(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetRecordLimit(float InMaxDuration, int InMaxCount)
	{
		__SetRecordLimit_Internal(NativePtr, InMaxDuration, InMaxCount);
	}

	public void SetEnumMapping(UEnum? Enumtype, in TArray<string>? PropertyNames)
	{
		__SetEnumMapping_Internal(NativePtr, Enumtype?.NativePtr ?? IntPtr.Zero, (PropertyNames ?? new TArray<string>()).NativePtr);
	}

	public void RemoveSubConfig(FName KeyName)
	{
		__RemoveSubConfig_Internal(NativePtr, KeyName);
	}

	public void RefreshConfigs()
	{
		__RefreshConfigs_Internal(NativePtr);
	}

	public void InitBase(UObject? InObject, UObject? InData)
	{
		__InitBase_Internal(NativePtr, InObject?.NativePtr ?? IntPtr.Zero, InData?.NativePtr ?? IntPtr.Zero);
	}

	public void ClearRecords()
	{
		__ClearRecords_Internal(NativePtr);
	}

	public void AddSubConfigByNumber(FName KeyName, int Priority, in TArray<int>? PropertyIds, UObject? InData)
	{
		__AddSubConfigByNumber_Internal(NativePtr, KeyName, Priority, (PropertyIds ?? new TArray<int>()).NativePtr, InData?.NativePtr ?? IntPtr.Zero);
	}

	public void AddSubConfigByBag(FName KeyName, int Priority, UKuroDataBag? InBag, EConfigApplyTypeNew ApplyType = EConfigApplyTypeNew.Override)
	{
		__AddSubConfigByBag_Internal(NativePtr, KeyName, Priority, InBag?.NativePtr ?? IntPtr.Zero, ApplyType);
	}

	public void AddSubConfig(FName KeyName, int Priority, in TArray<FName>? PropertyNames, UObject? InData, EConfigApplyTypeNew ApplyType = EConfigApplyTypeNew.Override)
	{
		__AddSubConfig_Internal(NativePtr, KeyName, Priority, (PropertyNames ?? new TArray<FName>()).NativePtr, InData?.NativePtr ?? IntPtr.Zero, ApplyType);
	}

	public void AccumulateRecordTime(float DeltaTime)
	{
		__AccumulateRecordTime_Internal(NativePtr, DeltaTime);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRecordLimit_Internal(nint @this, float InMaxDuration, int InMaxCount);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEnumMapping_Internal(nint @this, nint Enumtype, nint PropertyNames);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveSubConfig_Internal(nint @this, FName KeyName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RefreshConfigs_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InitBase_Internal(nint @this, nint InObject, nint InData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearRecords_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddSubConfigByNumber_Internal(nint @this, FName KeyName, int Priority, nint PropertyIds, nint InData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddSubConfigByBag_Internal(nint @this, FName KeyName, int Priority, nint InBag, EConfigApplyTypeNew ApplyType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddSubConfig_Internal(nint @this, FName KeyName, int Priority, nint PropertyNames, nint InData, EConfigApplyTypeNew ApplyType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AccumulateRecordTime_Internal(nint @this, float DeltaTime);

	static UKuroConfigHelperNew()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroDataBag.KuroConfigHelperNew");
	}

	protected UKuroConfigHelperNew(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
