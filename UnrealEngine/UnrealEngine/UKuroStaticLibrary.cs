using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroStaticLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroStaticLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroUtility.KuroStaticLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroStaticLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroStaticLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static bool WriteStringToFile(string SaveText, string FileName, bool bPublic = false, bool bWithBom = false)
	{
		FString SaveText2 = FString.AllocTemp(SaveText);
		FString FileName2 = FString.AllocTemp(FileName);
		bool result = __WriteStringToFile_Internal(in SaveText2, in FileName2, bPublic, bWithBom);
		FString.NativeDestruct(&SaveText2);
		FString.NativeDestruct(&FileName2);
		return result;
	}

	public unsafe static void UnRegisterCustomCommandProcessor(string Category)
	{
		FString Category2 = FString.AllocTemp(Category);
		__UnRegisterCustomCommandProcessor_Internal(in Category2);
		FString.NativeDestruct(&Category2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void UnBindDeviceLangChangeDelegate();

	public static int ToUnixTimestamp(FDateTime? InDataTime)
	{
		return __ToUnixTimestamp_Internal((InDataTime ?? new FDateTime()).NativePtr);
	}

	public static bool ToggleSequenceNodeActiveByTag(ALevelSequenceActor? Actor, FName TagName, bool bActive)
	{
		return __ToggleSequenceNodeActiveByTag_Internal(Actor?.NativePtr ?? IntPtr.Zero, TagName, bActive);
	}

	public static void SynchronizeProperties(UWidget? InWidget)
	{
		__SynchronizeProperties_Internal(InWidget?.NativePtr ?? IntPtr.Zero);
	}

	public static void StopAllMontagesBySlotName(UAnimInstance? UAnimInstance, FName InSlotName, float InBlendOutTime)
	{
		__StopAllMontagesBySlotName_Internal(UAnimInstance?.NativePtr ?? IntPtr.Zero, InSlotName, InBlendOutTime);
	}

	public static AActor? SpawnActorFromAnother(AActor? Actor, AActor? Parent = null)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__SpawnActorFromAnother_Internal(Actor?.NativePtr ?? IntPtr.Zero, Parent?.NativePtr ?? IntPtr.Zero));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ShowSoftwareCursor(bool visible);

	public unsafe static void SetThreadPriorityAndPolicyAndAffinity(string ThreadName, int Priority, int Policy, int AffinityHigh, int AffinityLow)
	{
		FString ThreadName2 = FString.AllocTemp(ThreadName);
		__SetThreadPriorityAndPolicyAndAffinity_Internal(in ThreadName2, Priority, Policy, AffinityHigh, AffinityLow);
		FString.NativeDestruct(&ThreadName2);
	}

	public unsafe static void SetThreadPriorityAndPolicy(string ThreadName, int Priority, int Policy)
	{
		FString ThreadName2 = FString.AllocTemp(ThreadName);
		__SetThreadPriorityAndPolicy_Internal(in ThreadName2, Priority, Policy);
		FString.NativeDestruct(&ThreadName2);
	}

	public unsafe static void SetThreadPriority(string ThreadName, int Priority)
	{
		FString ThreadName2 = FString.AllocTemp(ThreadName);
		__SetThreadPriority_Internal(in ThreadName2, Priority);
		FString.NativeDestruct(&ThreadName2);
	}

	public unsafe static void SetThreadPolicy(string ThreadName, int Policy)
	{
		FString ThreadName2 = FString.AllocTemp(ThreadName);
		__SetThreadPolicy_Internal(in ThreadName2, Policy);
		FString.NativeDestruct(&ThreadName2);
	}

	public unsafe static void SetThreadAffinity(string ThreadName, int AffinityHigh, int AffinityLow)
	{
		FString ThreadName2 = FString.AllocTemp(ThreadName);
		__SetThreadAffinity_Internal(in ThreadName2, AffinityHigh, AffinityLow);
		FString.NativeDestruct(&ThreadName2);
	}

	public static void SetStaticMeshVelocity(TArray<AActor>? Actors, FVector NewVelocity)
	{
		__SetStaticMeshVelocity_Internal((Actors ?? new TArray<AActor>()).NativePtr, NewVelocity);
	}

	public static void SetSplinePointsWithType(USplineComponent? Spline, in TArray<FVector>? Points, ESplineCoordinateSpace CoordinateSpace, ESplinePointType Type, bool bUpdateSpline = true)
	{
		__SetSplinePointsWithType_Internal(Spline?.NativePtr ?? IntPtr.Zero, (Points ?? new TArray<FVector>()).NativePtr, CoordinateSpace, Type, bUpdateSpline);
	}

	public static void SetMontageANIndex(UAnimMontage? AnimMontage)
	{
		__SetMontageANIndex_Internal(AnimMontage?.NativePtr ?? IntPtr.Zero);
	}

	public static void SetInputKeyDeadZone(UObject? world, int playerIndex, FKey? key, float deadZone)
	{
		__SetInputKeyDeadZone_Internal(world?.NativePtr ?? IntPtr.Zero, playerIndex, (key ?? new FKey()).NativePtr, deadZone);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetHttpThreadIdleMinimumSleepTimeInSeconds(float InHttpThreadIdleMinimumSleepTimeInSeconds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetHttpThreadActiveMinimumSleepTimeInSeconds(float InHttpThreadActiveMinimumSleepTimeInSeconds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetHangDuration(float HangDuration);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetHangAssertFlag(bool bAssertFlag);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetGameThreadAffinity(bool bIsInFighting);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetEditorWidgetSkipTick(bool bSkipTick);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetCursorVisibility(bool visible);

	public unsafe static void SetConsoleVariableWithCurrentPriority_String(string InCVar, string InValue)
	{
		FString InCVar2 = FString.AllocTemp(InCVar);
		FString InValue2 = FString.AllocTemp(InValue);
		__SetConsoleVariableWithCurrentPriority_String_Internal(in InCVar2, in InValue2);
		FString.NativeDestruct(&InCVar2);
		FString.NativeDestruct(&InValue2);
	}

	public unsafe static void SetConsoleVariableWithCurrentPriority_Int(string InCVar, int InValue)
	{
		FString InCVar2 = FString.AllocTemp(InCVar);
		__SetConsoleVariableWithCurrentPriority_Int_Internal(in InCVar2, InValue);
		FString.NativeDestruct(&InCVar2);
	}

	public unsafe static void SetConsoleVariableWithCurrentPriority_Float(string InCVar, float InValue)
	{
		FString InCVar2 = FString.AllocTemp(InCVar);
		__SetConsoleVariableWithCurrentPriority_Float_Internal(in InCVar2, InValue);
		FString.NativeDestruct(&InCVar2);
	}

	public static void SetBaseAndSaveBaseLocation(UCharacterMovementComponent? CharacterMovementComp, UPrimitiveComponent? NewBase)
	{
		__SetBaseAndSaveBaseLocation_Internal(CharacterMovementComp?.NativePtr ?? IntPtr.Zero, NewBase?.NativePtr ?? IntPtr.Zero);
	}

	public static void SetActorPermanent(AActor? Actor, bool bIsPermanent, bool bWithAllChildren)
	{
		__SetActorPermanent_Internal(Actor?.NativePtr ?? IntPtr.Zero, bIsPermanent, bWithAllChildren);
	}

	public static void SetActorModify(AActor? Actor)
	{
		__SetActorModify_Internal(Actor?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static bool SaveStringToFile(string SaveText, string FileName, bool bWithBom = false)
	{
		FString SaveText2 = FString.AllocTemp(SaveText);
		FString FileName2 = FString.AllocTemp(FileName);
		bool result = __SaveStringToFile_Internal(in SaveText2, in FileName2, bWithBom);
		FString.NativeDestruct(&SaveText2);
		FString.NativeDestruct(&FileName2);
		return result;
	}

	public unsafe static bool SaveBufferToFile(string Path, in FArrayBuffer InBuffer)
	{
		FString Path2 = FString.AllocTemp(Path);
		bool result = __SaveBufferToFile_Internal(in Path2, in InBuffer);
		FString.NativeDestruct(&Path2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ResetHttpMaxFlushTimeSeconds();

	public static void RemoveFromRoot(UObject? InObject)
	{
		__RemoveFromRoot_Internal(InObject?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static void RegisterCustomCommandProcessor(string Category, in FProcessCustomCommandDelegate? Processor)
	{
		FString Category2 = FString.AllocTemp(Category);
		__RegisterCustomCommandProcessor_Internal(in Category2, Processor?.NativePtr ?? 0);
		FString.NativeDestruct(&Category2);
	}

	public unsafe static void PingGateWay(string Address, int Port, float Timeout, string Payload, in FKuroGateWayPingCallBack? PingDelegate)
	{
		FString Address2 = FString.AllocTemp(Address);
		FString Payload2 = FString.AllocTemp(Payload);
		__PingGateWay_Internal(in Address2, Port, Timeout, in Payload2, PingDelegate?.NativePtr ?? 0);
		FString.NativeDestruct(&Address2);
		FString.NativeDestruct(&Payload2);
	}

	public unsafe static string Md5HashUTF8String(string inString)
	{
		FString inString2 = FString.AllocTemp(inString);
		string result = FString.ToStringAndDeleteNativePtr(__Md5HashUTF8String_Internal(in inString2));
		FString.NativeDestruct(&inString2);
		return result;
	}

	public unsafe static string Md5HashAnsiString(string inString)
	{
		FString inString2 = FString.AllocTemp(inString);
		string result = FString.ToStringAndDeleteNativePtr(__Md5HashAnsiString_Internal(in inString2));
		FString.NativeDestruct(&inString2);
		return result;
	}

	public unsafe static bool MakeDirectory(string Path, bool bTree = false)
	{
		FString Path2 = FString.AllocTemp(Path);
		bool result = __MakeDirectory_Internal(in Path2, bTree);
		FString.NativeDestruct(&Path2);
		return result;
	}

	public unsafe static TArray<string> LoadFileToStringArray(string FileRevisionPath)
	{
		FString FileRevisionPath2 = FString.AllocTemp(FileRevisionPath);
		TArray<string> result = new TArray<string>(__LoadFileToStringArray_Internal(in FileRevisionPath2), null);
		FString.NativeDestruct(&FileRevisionPath2);
		return result;
	}

	public unsafe static bool LoadFileToString(ref string Result, string Filename)
	{
		FString Result2 = FString.AllocTemp(Result);
		FString Filename2 = FString.AllocTemp(Filename);
		bool result = __LoadFileToString_Internal(ref Result2, in Filename2);
		Result = FString.ToString(in Result2);
		FString.NativeDestruct(&Result2);
		FString.NativeDestruct(&Filename2);
		return result;
	}

	public unsafe static bool LoadFileToArrayPriorPakChunk(string Path, int PakchunkIndex, ref TArray<byte>? OutArray)
	{
		FString Path2 = FString.AllocTemp(Path);
		bool result = __LoadFileToArrayPriorPakChunk_Internal(in Path2, PakchunkIndex, (OutArray ?? new TArray<byte>()).NativePtr);
		FString.NativeDestruct(&Path2);
		return result;
	}

	public unsafe static bool LoadFileToArray(string Path, ref TArray<byte>? OutArray)
	{
		FString Path2 = FString.AllocTemp(Path);
		bool result = __LoadFileToArray_Internal(in Path2, (OutArray ?? new TArray<byte>()).NativePtr);
		FString.NativeDestruct(&Path2);
		return result;
	}

	public unsafe static TArray<string> LoadFilesRecursive(string Path, string Filter, bool Files, bool Directories)
	{
		FString Path2 = FString.AllocTemp(Path);
		FString Filter2 = FString.AllocTemp(Filter);
		TArray<string> result = new TArray<string>(__LoadFilesRecursive_Internal(in Path2, in Filter2, Files, Directories), null);
		FString.NativeDestruct(&Path2);
		FString.NativeDestruct(&Filter2);
		return result;
	}

	public unsafe static string KuroFormatText(string Format, TArray<string>? Parameters)
	{
		FString Format2 = FString.AllocTemp(Format);
		string result = FString.ToStringAndDeleteNativePtr(__KuroFormatText_Internal(in Format2, (Parameters ?? new TArray<string>()).NativePtr));
		FString.NativeDestruct(&Format2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool KuroEnableCustomAffinity();

	public static bool IsWorldTearingDown(UWorld? World)
	{
		return __IsWorldTearingDown_Internal(World?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsWithEditor();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsViewportFocus();

	public static bool IsObjectClassByName(UObject? Object, FName ClassName)
	{
		return __IsObjectClassByName_Internal(Object?.NativePtr ?? IntPtr.Zero, ClassName);
	}

	public static bool IsMontageContainGivenAnimNotify(UAnimMontage? AnimMontage, in TSet<string>? CheckClassNames)
	{
		return __IsMontageContainGivenAnimNotify_Internal(AnimMontage?.NativePtr ?? IntPtr.Zero, (CheckClassNames ?? new TSet<string>()).NativeSetPtr);
	}

	public unsafe static bool IsModuleLoaded(string ModelName)
	{
		FString ModelName2 = FString.AllocTemp(ModelName);
		bool result = __IsModuleLoaded_Internal(in ModelName2);
		FString.NativeDestruct(&ModelName2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsLowMemoryDevice();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsImplementInterface(UClassStackOnlyPtr InClass, UClassStackOnlyPtr InInterfaceClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsForegroundWindow();

	public static bool IsEditor(UObject? WorldContextObject)
	{
		return __IsEditor_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static void IcmpPing(string IpAddress, float Timeout, in FPingCallExDelegate? InDelegate)
	{
		FString IpAddress2 = FString.AllocTemp(IpAddress);
		__IcmpPing_Internal(in IpAddress2, Timeout, InDelegate?.NativePtr ?? 0);
		FString.NativeDestruct(&IpAddress2);
	}

	public unsafe static string HashStringWithSHA1(string inString)
	{
		FString inString2 = FString.AllocTemp(inString);
		string result = FString.ToStringAndDeleteNativePtr(__HashStringWithSHA1_Internal(in inString2));
		FString.NativeDestruct(&inString2);
		return result;
	}

	public unsafe static bool HasBlueprintOverrideFunction(UClassStackOnlyPtr ObjectClass, string FunctionName)
	{
		FString FunctionName2 = FString.AllocTemp(FunctionName);
		bool result = __HasBlueprintOverrideFunction_Internal(ObjectClass._NativePtr, in FunctionName2);
		FString.NativeDestruct(&FunctionName2);
		return result;
	}

	public unsafe static string GetWholeStatUnitInfo(float Timespan)
	{
		return FString.ToStringAndDeleteNativePtr(__GetWholeStatUnitInfo_Internal(Timespan));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool GetViewPortMousePosition2(ref FVector2D MousePos);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2D GetViewPortMousePosition();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetVideoMemoryGB();

	public unsafe static string GetVendorInfo()
	{
		return FString.ToStringAndDeleteNativePtr(__GetVendorInfo_Internal());
	}

	public static UMovieSceneTrack? GetTrackByClass(TArray<UMovieSceneTrack>? Tracks, TSubclassOf<UMovieSceneTrack> Class)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UMovieSceneTrack>(__GetTrackByClass_Internal((Tracks ?? new TArray<UMovieSceneTrack>()).NativePtr, Class._NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern long GetTotalPhysicalMemory();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double GetTimeSinceGameStartInSeconds();

	public unsafe static string GetSysUUID()
	{
		return FString.ToStringAndDeleteNativePtr(__GetSysUUID_Internal());
	}

	public unsafe static string GetStatUnitInfo()
	{
		return FString.ToStringAndDeleteNativePtr(__GetStatUnitInfo_Internal());
	}

	public static FRotator GetSplineRotationAtSplinePoint(USplineComponent? Spline, int PointIndex, ESplineCoordinateSpace CoordinateSpace)
	{
		return __GetSplineRotationAtSplinePoint_Internal(Spline?.NativePtr ?? IntPtr.Zero, PointIndex, CoordinateSpace);
	}

	public static void GetSlotNamesByAnimMontage(UAnimMontage? AnimMontage, ref TArray<FName>? OutSlotNames)
	{
		__GetSlotNamesByAnimMontage_Internal(AnimMontage?.NativePtr ?? IntPtr.Zero, (OutSlotNames ?? new TArray<FName>()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2D GetSlateApplicationCursorPos();

	public static TArray<UMovieSceneTrack> GetSequenceTracksForObjectBindingID(ALevelSequenceActor? Actor, FName TagName)
	{
		return new TArray<UMovieSceneTrack>(__GetSequenceTracksForObjectBindingID_Internal(Actor?.NativePtr ?? IntPtr.Zero, TagName), null);
	}

	public unsafe static string GetProcessorId()
	{
		return FString.ToStringAndDeleteNativePtr(__GetProcessorId_Internal());
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetPlatformTimeInSeconds();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetPIEStartTimeInSeconds();

	public unsafe static string GetOSVersion()
	{
		return FString.ToStringAndDeleteNativePtr(__GetOSVersion_Internal());
	}

	public static TArray<FVector> GetNavPointData(UObject? WorldContextObject, int XNumber, int YNumber, int Dis, ANavigationData? NavData, FVector Point, FVector QueryExtent, TSubclassOf<UNavigationQueryFilter> FilterClass)
	{
		return new TArray<FVector>(__GetNavPointData_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, XNumber, YNumber, Dis, NavData?.NativePtr ?? IntPtr.Zero, Point, QueryExtent, FilterClass._NativePtr), null);
	}

	public unsafe static string GetMacAddress()
	{
		return FString.ToStringAndDeleteNativePtr(__GetMacAddress_Internal());
	}

	public static void GetLocalHostAddresses(ref TArray<string>? OutAddresses, bool bAppendPort = false)
	{
		__GetLocalHostAddresses_Internal((OutAddresses ?? new TArray<string>()).NativePtr, bAppendPort);
	}

	public static bool GetLocalAdapterAddressesUint32(ref TArray<int>? OutAddresses)
	{
		return __GetLocalAdapterAddressesUint32_Internal((OutAddresses ?? new TArray<int>()).NativePtr);
	}

	public static AActor? GetLevelPrefabShowActor(AActor? Actor)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__GetLevelPrefabShowActor_Internal(Actor?.NativePtr ?? IntPtr.Zero));
	}

	public unsafe static string GetLevelPath(UObject? WorldContextObject)
	{
		return FString.ToStringAndDeleteNativePtr(__GetLevelPath_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero));
	}

	public unsafe static string GetGPUInfo()
	{
		return FString.ToStringAndDeleteNativePtr(__GetGPUInfo_Internal());
	}

	public static UGameViewportClient? GetGameViewPort()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UGameViewportClient>(__GetGameViewPort_Internal());
	}

	public static FVector GetFirstLocationFromSeqTrack(UMovieScene3DTransformTrack? TransformTrack)
	{
		return __GetFirstLocationFromSeqTrack_Internal(TransformTrack?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static TArray<string> GetFilesRecursive(string Path, string Filter, bool Files, bool Directories)
	{
		FString Path2 = FString.AllocTemp(Path);
		FString Filter2 = FString.AllocTemp(Filter);
		TArray<string> result = new TArray<string>(__GetFilesRecursive_Internal(in Path2, in Filter2, Files, Directories), null);
		FString.NativeDestruct(&Path2);
		FString.NativeDestruct(&Filter2);
		return result;
	}

	public unsafe static TArray<string> GetFiles(string Path, string Extension)
	{
		FString Path2 = FString.AllocTemp(Path);
		FString Extension2 = FString.AllocTemp(Extension);
		TArray<string> result = new TArray<string>(__GetFiles_Internal(in Path2, in Extension2), null);
		FString.NativeDestruct(&Path2);
		FString.NativeDestruct(&Extension2);
		return result;
	}

	public unsafe static string GetFileModificationTime(string Path)
	{
		FString Path2 = FString.AllocTemp(Path);
		string result = FString.ToStringAndDeleteNativePtr(__GetFileModificationTime_Internal(in Path2));
		FString.NativeDestruct(&Path2);
		return result;
	}

	public unsafe static string GetFileCreationTime(string Path)
	{
		FString Path2 = FString.AllocTemp(Path);
		string result = FString.ToStringAndDeleteNativePtr(__GetFileCreationTime_Internal(in Path2));
		FString.NativeDestruct(&Path2);
		return result;
	}

	public unsafe static string GetFileAccessTime(string Path)
	{
		FString Path2 = FString.AllocTemp(Path);
		string result = FString.ToStringAndDeleteNativePtr(__GetFileAccessTime_Internal(in Path2));
		FString.NativeDestruct(&Path2);
		return result;
	}

	public static bool GetEnableMobileLowStreaming(ULevelSequence? Sequence)
	{
		return __GetEnableMobileLowStreaming_Internal(Sequence?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static string GetDiskSerialNo()
	{
		return FString.ToStringAndDeleteNativePtr(__GetDiskSerialNo_Internal());
	}

	public unsafe static TArray<string> GetDirectories(string Path)
	{
		FString Path2 = FString.AllocTemp(Path);
		TArray<string> result = new TArray<string>(__GetDirectories_Internal(in Path2), null);
		FString.NativeDestruct(&Path2);
		return result;
	}

	public unsafe static string GetDeviceCPU()
	{
		return FString.ToStringAndDeleteNativePtr(__GetDeviceCPU_Internal());
	}

	public static UObject? GetDefaultObject(UClassStackOnlyPtr Class)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__GetDefaultObject_Internal(Class._NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetCurCPUFrequency();

	public unsafe static string GetCultureRegion()
	{
		return FString.ToStringAndDeleteNativePtr(__GetCultureRegion_Internal());
	}

	public unsafe static void GetCreatureGenDirectoryByMap(string Path, int MapID, ref bool Exist, ref string Directory)
	{
		FString Path2 = FString.AllocTemp(Path);
		FString Directory2 = FString.AllocTemp(Directory);
		fixed (bool* ptr = &Exist)
		{
			void* ptr2 = ptr;
			__GetCreatureGenDirectoryByMap_Internal(in Path2, MapID, ref Exist, ref Directory2);
			FString.NativeDestruct(&Path2);
			Directory = FString.ToString(in Directory2);
			FString.NativeDestruct(&Directory2);
		}
	}

	public unsafe static string GetConsoleModelName()
	{
		return FString.ToStringAndDeleteNativePtr(__GetConsoleModelName_Internal());
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void GetCharacterAnimClass(in TSubclassOf<AActor> InActorClass, ref TSubclassOf<UAnimInstance> OutAnimClass);

	public static bool GetCameraShakeInfo(TSubclassOf<UCameraShakeBase> CameraShakeClass, ref FCameraShakeInfo? OutInfo)
	{
		return __GetCameraShakeInfo_Internal(CameraShakeClass._NativePtr, (OutInfo ?? new FCameraShakeInfo()).NativePtr);
	}

	public unsafe static string GetBlueprintCallstack()
	{
		return FString.ToStringAndDeleteNativePtr(__GetBlueprintCallstack_Internal());
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetBatteryLevel();

	public unsafe static string GetBaseBoardInfo()
	{
		return FString.ToStringAndDeleteNativePtr(__GetBaseBoardInfo_Internal());
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern long GetAvailablePhysicalMemoryBytes();

	public static void GetAnimSequencesByAnimMontage(UAnimMontage? AnimMontage, ref TArray<UAnimSequenceBase>? OutAnimSequences)
	{
		__GetAnimSequencesByAnimMontage_Internal(AnimMontage?.NativePtr ?? IntPtr.Zero, (OutAnimSequences ?? new TArray<UAnimSequenceBase>()).NativePtr);
	}

	public static void GetAnimSequenceNotifies(UAnimSequenceBase? AnimSequence, ref TArray<FAnimNotifyEvent>? OutNotifies)
	{
		__GetAnimSequenceNotifies_Internal(AnimSequence?.NativePtr ?? IntPtr.Zero, (OutNotifies ?? new TArray<FAnimNotifyEvent>()).NativePtr);
	}

	public static void GetAnimMontageNotifies(UAnimMontage? AnimMontage, ref TArray<FAnimNotifyEvent>? OutNotifies)
	{
		__GetAnimMontageNotifies_Internal(AnimMontage?.NativePtr ?? IntPtr.Zero, (OutNotifies ?? new TArray<FAnimNotifyEvent>()).NativePtr);
	}

	public static void GetAnimAssetsByAnimInstance(UAnimInstance? InAnimInstance, ref TSet<UAnimationAsset>? OutAnimationAssets)
	{
		__GetAnimAssetsByAnimInstance_Internal(InAnimInstance?.NativePtr ?? IntPtr.Zero, (OutAnimationAssets ?? new TSet<UAnimationAsset>()).NativeSetPtr);
	}

	public unsafe static void GetAnimAssetsByAnimBlueprintClass(in TSubclassOf<UAnimInstance> InAnimClass, ref TSet<UAnimationAsset>? OutAnimationAssets)
	{
		fixed (TSubclassOf<UAnimInstance>* ptr = &InAnimClass)
		{
			void* ptr2 = ptr;
			__GetAnimAssetsByAnimBlueprintClass_Internal(in InAnimClass._NativePtr, (OutAnimationAssets ?? new TSet<UAnimationAsset>()).NativeSetPtr);
		}
	}

	public static void GetAnimAssets(UAnimBlueprint? InAnimBlueprint, ref TSet<UAnimationAsset>? OutAnimationAssets)
	{
		__GetAnimAssets_Internal(InAnimBlueprint?.NativePtr ?? IntPtr.Zero, (OutAnimationAssets ?? new TSet<UAnimationAsset>()).NativeSetPtr);
	}

	public static FDateTime FromUnixTimestamp(int Timestamp)
	{
		return new FDateTime(__FromUnixTimestamp_Internal(Timestamp), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ForceGarbageCollection(bool bFullPurge = false);

	public unsafe static TArray<string> FindFilesSorted(string Path, string Extension)
	{
		FString Path2 = FString.AllocTemp(Path);
		FString Extension2 = FString.AllocTemp(Extension);
		TArray<string> result = new TArray<string>(__FindFilesSorted_Internal(in Path2, in Extension2), null);
		FString.NativeDestruct(&Path2);
		FString.NativeDestruct(&Extension2);
		return result;
	}

	public unsafe static bool FileExists(string Path)
	{
		FString Path2 = FString.AllocTemp(Path);
		bool result = __FileExists_Internal(in Path2);
		FString.NativeDestruct(&Path2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ExitGame(bool force);

	public unsafe static bool ExecuteFunctionByName(UObject? Object, string FunctionName, ref string Result)
	{
		FString FunctionName2 = FString.AllocTemp(FunctionName);
		FString Result2 = FString.AllocTemp(Result);
		bool result = __ExecuteFunctionByName_Internal(Object?.NativePtr ?? IntPtr.Zero, in FunctionName2, ref Result2);
		FString.NativeDestruct(&FunctionName2);
		Result = FString.ToString(in Result2);
		FString.NativeDestruct(&Result2);
		return result;
	}

	public unsafe static bool ExecProcess(string URL, string Params, ref int ReturnCode, ref string OutStd, ref string OutErr)
	{
		FString URL2 = FString.AllocTemp(URL);
		FString Params2 = FString.AllocTemp(Params);
		FString OutStd2 = FString.AllocTemp(OutStd);
		FString OutErr2 = FString.AllocTemp(OutErr);
		fixed (int* ptr = &ReturnCode)
		{
			void* ptr2 = ptr;
			bool result = __ExecProcess_Internal(in URL2, in Params2, ref ReturnCode, ref OutStd2, ref OutErr2);
			FString.NativeDestruct(&URL2);
			FString.NativeDestruct(&Params2);
			OutStd = FString.ToString(in OutStd2);
			FString.NativeDestruct(&OutStd2);
			OutErr = FString.ToString(in OutErr2);
			FString.NativeDestruct(&OutErr2);
			return result;
		}
	}

	public static bool EncompassesPoint(AVolume? Volume, FVector Point, float SphereRadius = 0f)
	{
		return __EncompassesPoint_Internal(Volume?.NativePtr ?? IntPtr.Zero, Point, SphereRadius);
	}

	public unsafe static void DumpStackTrace(string Str)
	{
		FString Str2 = FString.AllocTemp(Str);
		__DumpStackTrace_Internal(in Str2);
		FString.NativeDestruct(&Str2);
	}

	public static void DoGameViewPortMouseEnter(UGameViewportClient? InViewport, int x, int y)
	{
		__DoGameViewPortMouseEnter_Internal(InViewport?.NativePtr ?? IntPtr.Zero, x, y);
	}

	public unsafe static bool DirectoryExists(string Path)
	{
		FString Path2 = FString.AllocTemp(Path);
		bool result = __DirectoryExists_Internal(in Path2);
		FString.NativeDestruct(&Path2);
		return result;
	}

	public static void DestroyObject(UObject? Object)
	{
		__DestroyObject_Internal(Object?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static bool DeleteFolder(string Path, bool bRequireExists = false, bool bTree = false)
	{
		FString Path2 = FString.AllocTemp(Path);
		bool result = __DeleteFolder_Internal(in Path2, bRequireExists, bTree);
		FString.NativeDestruct(&Path2);
		return result;
	}

	public unsafe static bool DeleteFile(string Path, bool bRequireExists = false, bool bEvenReadOnly = false, bool bQuiet = false)
	{
		FString Path2 = FString.AllocTemp(Path);
		bool result = __DeleteFile_Internal(in Path2, bRequireExists, bEvenReadOnly, bQuiet);
		FString.NativeDestruct(&Path2);
		return result;
	}

	public static FVectorDouble D_GetFirstLocationFromSeqTrack(UMovieScene3DTransformTrack? TransformTrack)
	{
		return __D_GetFirstLocationFromSeqTrack_Internal(TransformTrack?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static bool CopyFile(string SourcePath, string DstPath)
	{
		FString SourcePath2 = FString.AllocTemp(SourcePath);
		FString DstPath2 = FString.AllocTemp(DstPath);
		bool result = __CopyFile_Internal(in SourcePath2, in DstPath2);
		FString.NativeDestruct(&SourcePath2);
		FString.NativeDestruct(&DstPath2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern TEnumAsByte<ETraceTypeQuery> ConvertToTraceType(ECollisionChannel InCollisionChannel);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern TEnumAsByte<EObjectTypeQuery> ConvertToObjectType(ECollisionChannel InCollisionChannel);

	public static void ClearPlayerInputCache(ref APlayerController? PC)
	{
		nint PC2 = PC?.NativePtr ?? IntPtr.Zero;
		__ClearPlayerInputCache_Internal(ref PC2);
		PC = BuiltinUtils.GetOrCreateUObjectByNativePointer<APlayerController>(PC2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ClearCustomGetTimeBetweenGarbageCollectionPassesDelegate();

	public static void BindDeviceLangChangeDelegate(in FDeviceLangChange? Delegate)
	{
		__BindDeviceLangChangeDelegate_Internal(Delegate?.NativePtr ?? 0);
	}

	public static void BindCustomGetTimeBetweenGarbageCollectionPassesDelegate(in FCustomGCTimeDelegate? Delegate)
	{
		__BindCustomGetTimeBetweenGarbageCollectionPassesDelegate_Internal(Delegate?.NativePtr ?? 0);
	}

	public unsafe static string Base64EncodeWithSpecifyCharWithConvertToUTF8(string inString, string SpecifyChar)
	{
		FString inString2 = FString.AllocTemp(inString);
		FString SpecifyChar2 = FString.AllocTemp(SpecifyChar);
		string result = FString.ToStringAndDeleteNativePtr(__Base64EncodeWithSpecifyCharWithConvertToUTF8_Internal(in inString2, in SpecifyChar2));
		FString.NativeDestruct(&inString2);
		FString.NativeDestruct(&SpecifyChar2);
		return result;
	}

	public unsafe static string Base64EncodeWithSpecifyChar(in TArray<byte>? ByteArray, string SpecifyChar)
	{
		FString SpecifyChar2 = FString.AllocTemp(SpecifyChar);
		string result = FString.ToStringAndDeleteNativePtr(__Base64EncodeWithSpecifyChar_Internal((ByteArray ?? new TArray<byte>()).NativePtr, in SpecifyChar2));
		FString.NativeDestruct(&SpecifyChar2);
		return result;
	}

	public unsafe static string Base64EncodeWithConvertToUTF8(string inString)
	{
		FString inString2 = FString.AllocTemp(inString);
		string result = FString.ToStringAndDeleteNativePtr(__Base64EncodeWithConvertToUTF8_Internal(in inString2));
		FString.NativeDestruct(&inString2);
		return result;
	}

	public unsafe static string Base64EncodeBinary(in FArrayBuffer InBuffer)
	{
		return FString.ToStringAndDeleteNativePtr(__Base64EncodeBinary_Internal(in InBuffer));
	}

	public unsafe static string Base64Encode(string inString)
	{
		FString inString2 = FString.AllocTemp(inString);
		string result = FString.ToStringAndDeleteNativePtr(__Base64Encode_Internal(in inString2));
		FString.NativeDestruct(&inString2);
		return result;
	}

	public unsafe static string Base64Decode(string inString)
	{
		FString inString2 = FString.AllocTemp(inString);
		string result = FString.ToStringAndDeleteNativePtr(__Base64Decode_Internal(in inString2));
		FString.NativeDestruct(&inString2);
		return result;
	}

	public static FArrayBuffer ArrayToBuffer(ref TArray<byte>? InArray)
	{
		return __ArrayToBuffer_Internal((InArray ?? new TArray<byte>()).NativePtr);
	}

	public static void ApplyChangeToBlueprint(AActor? Actor)
	{
		__ApplyChangeToBlueprint_Internal(Actor?.NativePtr ?? IntPtr.Zero);
	}

	public static void AddToRoot(UObject? InObject)
	{
		__AddToRoot_Internal(InObject?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __WriteStringToFile_Internal(in FString SaveText, in FString FileName, bool bPublic, bool bWithBom);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnRegisterCustomCommandProcessor_Internal(in FString Category);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __ToUnixTimestamp_Internal(nint InDataTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ToggleSequenceNodeActiveByTag_Internal(nint Actor, FName TagName, bool bActive);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SynchronizeProperties_Internal(nint InWidget);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopAllMontagesBySlotName_Internal(nint UAnimInstance, FName InSlotName, float InBlendOutTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SpawnActorFromAnother_Internal(nint Actor, nint Parent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetThreadPriorityAndPolicyAndAffinity_Internal(in FString ThreadName, int Priority, int Policy, int AffinityHigh, int AffinityLow);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetThreadPriorityAndPolicy_Internal(in FString ThreadName, int Priority, int Policy);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetThreadPriority_Internal(in FString ThreadName, int Priority);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetThreadPolicy_Internal(in FString ThreadName, int Policy);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetThreadAffinity_Internal(in FString ThreadName, int AffinityHigh, int AffinityLow);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetStaticMeshVelocity_Internal(nint Actors, FVector NewVelocity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSplinePointsWithType_Internal(nint Spline, nint Points, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, TEnumAsByte<ESplinePointType> Type, bool bUpdateSpline);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMontageANIndex_Internal(nint AnimMontage);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetInputKeyDeadZone_Internal(nint world, int playerIndex, nint key, float deadZone);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetConsoleVariableWithCurrentPriority_String_Internal(in FString InCVar, in FString InValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetConsoleVariableWithCurrentPriority_Int_Internal(in FString InCVar, int InValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetConsoleVariableWithCurrentPriority_Float_Internal(in FString InCVar, float InValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBaseAndSaveBaseLocation_Internal(nint CharacterMovementComp, nint NewBase);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetActorPermanent_Internal(nint Actor, bool bIsPermanent, bool bWithAllChildren);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetActorModify_Internal(nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SaveStringToFile_Internal(in FString SaveText, in FString FileName, bool bWithBom);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SaveBufferToFile_Internal(in FString Path, in FArrayBuffer InBuffer);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveFromRoot_Internal(nint InObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterCustomCommandProcessor_Internal(in FString Category, nint Processor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PingGateWay_Internal(in FString Address, int Port, float Timeout, in FString Payload, nint PingDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Md5HashUTF8String_Internal(in FString inString);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Md5HashAnsiString_Internal(in FString inString);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __MakeDirectory_Internal(in FString Path, bool bTree);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __LoadFileToStringArray_Internal(in FString FileRevisionPath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __LoadFileToString_Internal(ref FString Result, in FString Filename);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __LoadFileToArrayPriorPakChunk_Internal(in FString Path, int PakchunkIndex, nint OutArray);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __LoadFileToArray_Internal(in FString Path, nint OutArray);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __LoadFilesRecursive_Internal(in FString Path, in FString Filter, bool Files, bool Directories);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __KuroFormatText_Internal(in FString Format, nint Parameters);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsWorldTearingDown_Internal(nint World);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsObjectClassByName_Internal(nint Object, FName ClassName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsMontageContainGivenAnimNotify_Internal(nint AnimMontage, nint CheckClassNames);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsModuleLoaded_Internal(in FString ModelName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsEditor_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __IcmpPing_Internal(in FString IpAddress, float Timeout, nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __HashStringWithSHA1_Internal(in FString inString);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasBlueprintOverrideFunction_Internal(nint ObjectClass, in FString FunctionName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetWholeStatUnitInfo_Internal(float Timespan);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetVendorInfo_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetTrackByClass_Internal(nint Tracks, nint Class);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetSysUUID_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetStatUnitInfo_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator __GetSplineRotationAtSplinePoint_Internal(nint Spline, int PointIndex, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetSlotNamesByAnimMontage_Internal(nint AnimMontage, nint OutSlotNames);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSequenceTracksForObjectBindingID_Internal(nint Actor, FName TagName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetProcessorId_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetOSVersion_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetNavPointData_Internal(nint WorldContextObject, int XNumber, int YNumber, int Dis, nint NavData, FVector Point, FVector QueryExtent, nint FilterClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetMacAddress_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetLocalHostAddresses_Internal(nint OutAddresses, bool bAppendPort);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetLocalAdapterAddressesUint32_Internal(nint OutAddresses);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetLevelPrefabShowActor_Internal(nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetLevelPath_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetGPUInfo_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetGameViewPort_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetFirstLocationFromSeqTrack_Internal(nint TransformTrack);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetFilesRecursive_Internal(in FString Path, in FString Filter, bool Files, bool Directories);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetFiles_Internal(in FString Path, in FString Extension);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetFileModificationTime_Internal(in FString Path);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetFileCreationTime_Internal(in FString Path);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetFileAccessTime_Internal(in FString Path);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetEnableMobileLowStreaming_Internal(nint Sequence);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetDiskSerialNo_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetDirectories_Internal(in FString Path);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetDeviceCPU_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetDefaultObject_Internal(nint Class);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetCultureRegion_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetCreatureGenDirectoryByMap_Internal(in FString Path, int MapID, ref bool Exist, ref FString Directory);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetConsoleModelName_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetCameraShakeInfo_Internal(nint CameraShakeClass, nint OutInfo);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetBlueprintCallstack_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetBaseBoardInfo_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetAnimSequencesByAnimMontage_Internal(nint AnimMontage, nint OutAnimSequences);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetAnimSequenceNotifies_Internal(nint AnimSequence, nint OutNotifies);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetAnimMontageNotifies_Internal(nint AnimMontage, nint OutNotifies);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetAnimAssetsByAnimInstance_Internal(nint InAnimInstance, nint OutAnimationAssets);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetAnimAssetsByAnimBlueprintClass_Internal(in nint InAnimClass, nint OutAnimationAssets);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetAnimAssets_Internal(nint InAnimBlueprint, nint OutAnimationAssets);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __FromUnixTimestamp_Internal(int Timestamp);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __FindFilesSorted_Internal(in FString Path, in FString Extension);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __FileExists_Internal(in FString Path);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ExecuteFunctionByName_Internal(nint Object, in FString FunctionName, ref FString Result);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ExecProcess_Internal(in FString URL, in FString Params, ref int ReturnCode, ref FString OutStd, ref FString OutErr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __EncompassesPoint_Internal(nint Volume, FVector Point, float SphereRadius);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DumpStackTrace_Internal(in FString Str);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DoGameViewPortMouseEnter_Internal(nint InViewport, int x, int y);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __DirectoryExists_Internal(in FString Path);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DestroyObject_Internal(nint Object);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __DeleteFolder_Internal(in FString Path, bool bRequireExists, bool bTree);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __DeleteFile_Internal(in FString Path, bool bRequireExists, bool bEvenReadOnly, bool bQuiet);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetFirstLocationFromSeqTrack_Internal(nint TransformTrack);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CopyFile_Internal(in FString SourcePath, in FString DstPath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearPlayerInputCache_Internal(ref nint PC);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BindDeviceLangChangeDelegate_Internal(nint Delegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BindCustomGetTimeBetweenGarbageCollectionPassesDelegate_Internal(nint Delegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Base64EncodeWithSpecifyCharWithConvertToUTF8_Internal(in FString inString, in FString SpecifyChar);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Base64EncodeWithSpecifyChar_Internal(nint ByteArray, in FString SpecifyChar);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Base64EncodeWithConvertToUTF8_Internal(in FString inString);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Base64EncodeBinary_Internal(in FArrayBuffer InBuffer);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Base64Encode_Internal(in FString inString);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Base64Decode_Internal(in FString inString);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FArrayBuffer __ArrayToBuffer_Internal(nint InArray);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyChangeToBlueprint_Internal(nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddToRoot_Internal(nint InObject);

	static UKuroStaticLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.KuroStaticLibrary");
	}

	protected UKuroStaticLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
