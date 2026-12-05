using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.KismetSystemLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKismetSystemLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 72)]
	protected ref struct __SetFieldPathPropertyByName_FunctionParams
	{
		[FieldOffset(0)]
		public nint Object;

		[FieldOffset(8)]
		public FName PropertyName;

		[FieldOffset(24)]
		public Unusable Value;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SetCollisionProfileNameProperty_FunctionParams
	{
		[FieldOffset(0)]
		public nint Object;

		[FieldOffset(8)]
		public FName PropertyName;

		[FieldOffset(20)]
		public byte Value;
	}

	public new const string __ObjectPath = "/Script/Engine.KismetSystemLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public static nint __OnAssetLoaded__DelegateSignature_NativeFunctionPtr;

	public static nint __OnAssetClassLoaded__DelegateSignature_NativeFunctionPtr;

	private static nint __StackTrace_NativeFunctionPtr;

	private static nint __SetFieldPathPropertyByName_NativeFunctionPtr;

	private static nint __SetCollisionProfileNameProperty_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKismetSystemLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKismetSystemLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void UnregisterForRemoteNotifications();

	public static void UnloadPrimaryAssetList(in TArray<FPrimaryAssetId>? PrimaryAssetIdList)
	{
		__UnloadPrimaryAssetList_Internal((PrimaryAssetIdList ?? new TArray<FPrimaryAssetId>()).NativePtr);
	}

	public static void UnloadPrimaryAsset(FPrimaryAssetId? PrimaryAssetId)
	{
		__UnloadPrimaryAsset_Internal((PrimaryAssetId ?? new FPrimaryAssetId()).NativePtr);
	}

	public static void TransactObject(UObject? Object)
	{
		__TransactObject_Internal(Object?.NativePtr ?? IntPtr.Zero);
	}

	[SkipLocalsInit]
	public unsafe static void StackTrace()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __StackTrace_NativeFunctionPtr, null);
	}

	public static bool SphereTraceSingleForObjects(UObject? WorldContextObject, FVector Start, FVector End, float Radius, in TArray<TEnumAsByte<EObjectTypeQuery>>? ObjectTypes, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref FHitResult? OutHit, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __SphereTraceSingleForObjects_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, Radius, (ObjectTypes ?? new TArray<TEnumAsByte<EObjectTypeQuery>>()).NativePtr, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHit ?? new FHitResult()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool SphereTraceSingleByProfile(UObject? WorldContextObject, FVector Start, FVector End, float Radius, FName ProfileName, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref FHitResult? OutHit, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __SphereTraceSingleByProfile_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, Radius, ProfileName, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHit ?? new FHitResult()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool SphereTraceSingle(UObject? WorldContextObject, FVector Start, FVector End, float Radius, ETraceTypeQuery TraceChannel, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref FHitResult? OutHit, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __SphereTraceSingle_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, Radius, TraceChannel, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHit ?? new FHitResult()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool SphereTraceMultiForObjects(UObject? WorldContextObject, FVector Start, FVector End, float Radius, in TArray<TEnumAsByte<EObjectTypeQuery>>? ObjectTypes, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref TArray<FHitResult>? OutHits, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __SphereTraceMultiForObjects_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, Radius, (ObjectTypes ?? new TArray<TEnumAsByte<EObjectTypeQuery>>()).NativePtr, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHits ?? new TArray<FHitResult>()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool SphereTraceMultiByProfile(UObject? WorldContextObject, FVector Start, FVector End, float Radius, FName ProfileName, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref TArray<FHitResult>? OutHits, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __SphereTraceMultiByProfile_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, Radius, ProfileName, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHits ?? new TArray<FHitResult>()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool SphereTraceMulti(UObject? WorldContextObject, FVector Start, FVector End, float Radius, ETraceTypeQuery TraceChannel, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref TArray<FHitResult>? OutHits, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __SphereTraceMulti_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, Radius, TraceChannel, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHits ?? new TArray<FHitResult>()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool SphereOverlapComponents(UObject? WorldContextObject, FVector SpherePos, float SphereRadius, in TArray<TEnumAsByte<EObjectTypeQuery>>? ObjectTypes, UClassStackOnlyPtr ComponentClassFilter, in TArray<AActor>? ActorsToIgnore, ref TArray<UPrimitiveComponent>? OutComponents)
	{
		return __SphereOverlapComponents_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, SpherePos, SphereRadius, (ObjectTypes ?? new TArray<TEnumAsByte<EObjectTypeQuery>>()).NativePtr, ComponentClassFilter._NativePtr, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, (OutComponents ?? new TArray<UPrimitiveComponent>()).NativePtr);
	}

	public static bool SphereOverlapActors(UObject? WorldContextObject, FVector SpherePos, float SphereRadius, in TArray<TEnumAsByte<EObjectTypeQuery>>? ObjectTypes, UClassStackOnlyPtr ActorClassFilter, in TArray<AActor>? ActorsToIgnore, ref TArray<AActor>? OutActors)
	{
		return __SphereOverlapActors_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, SpherePos, SphereRadius, (ObjectTypes ?? new TArray<TEnumAsByte<EObjectTypeQuery>>()).NativePtr, ActorClassFilter._NativePtr, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, (OutActors ?? new TArray<AActor>()).NativePtr);
	}

	public static void SnapshotObject(UObject? Object)
	{
		__SnapshotObject_Internal(Object?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static void ShowPlatformSpecificLeaderboardScreen(string CategoryName)
	{
		FString CategoryName2 = FString.AllocTemp(CategoryName);
		__ShowPlatformSpecificLeaderboardScreen_Internal(in CategoryName2);
		FString.NativeDestruct(&CategoryName2);
	}

	public static void ShowPlatformSpecificAchievementsScreen(APlayerController? SpecificPlayer)
	{
		__ShowPlatformSpecificAchievementsScreen_Internal(SpecificPlayer?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ShowInterstitialAd();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ShowAdBanner(int AdIdIndex, bool bShowOnBottomOfScreen);

	public static void SetWindowTitle(in FText Title)
	{
		__SetWindowTitle_Internal(Title?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetVolumeButtonsHandledBySystem(bool bEnabled);

	public static void SetVectorPropertyByName(UObject? Object, FName PropertyName, in FVector Value)
	{
		__SetVectorPropertyByName_Internal(Object?.NativePtr ?? IntPtr.Zero, PropertyName, in Value);
	}

	public static void SetVectorDoublePropertyByName(UObject? Object, FName PropertyName, in FVectorDouble Value)
	{
		__SetVectorDoublePropertyByName_Internal(Object?.NativePtr ?? IntPtr.Zero, PropertyName, in Value);
	}

	public unsafe static void SetTransformPropertyByName(UObject? Object, FName PropertyName, in FTransform Value)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = Value;
		__SetTransformPropertyByName_Internal(Object?.NativePtr ?? IntPtr.Zero, PropertyName, in reference);
	}

	public unsafe static void SetTransformDoublePropertyByName(UObject? Object, FName PropertyName, in FTransformDouble Value)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = Value;
		__SetTransformDoublePropertyByName_Internal(Object?.NativePtr ?? IntPtr.Zero, PropertyName, in reference);
	}

	public static void SetTextPropertyByName(UObject? Object, FName PropertyName, in FText Value)
	{
		__SetTextPropertyByName_Internal(Object?.NativePtr ?? IntPtr.Zero, PropertyName, Value?.NativePtr ?? IntPtr.Zero);
	}

	public static void SetSuppressViewportTransitionMessage(UObject? WorldContextObject, bool bState)
	{
		__SetSuppressViewportTransitionMessage_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, bState);
	}

	public unsafe static void SetStringPropertyByName(UObject? Object, FName PropertyName, string Value)
	{
		FString Value2 = FString.AllocTemp(Value);
		__SetStringPropertyByName_Internal(Object?.NativePtr ?? IntPtr.Zero, PropertyName, in Value2);
		FString.NativeDestruct(&Value2);
	}

	public static void SetSoftObjectPropertyByName(UObject? Object, FName PropertyName, in TSoftObjectPtr<UObject> Value)
	{
		__SetSoftObjectPropertyByName_Internal(Object?.NativePtr ?? IntPtr.Zero, PropertyName, (Value ?? new TSoftObjectPtr<UObject>()).NativePtr);
	}

	public static void SetSoftClassPropertyByName(UObject? Object, FName PropertyName, in TSoftClassPtr<UObject> Value)
	{
		__SetSoftClassPropertyByName_Internal(Object?.NativePtr ?? IntPtr.Zero, PropertyName, (Value ?? new TSoftClassPtr<UObject>()).NativePtr);
	}

	public static void SetRotatorPropertyByName(UObject? Object, FName PropertyName, in FRotator Value)
	{
		__SetRotatorPropertyByName_Internal(Object?.NativePtr ?? IntPtr.Zero, PropertyName, in Value);
	}

	public static void SetObjectPropertyByName(UObject? Object, FName PropertyName, UObject? Value)
	{
		__SetObjectPropertyByName_Internal(Object?.NativePtr ?? IntPtr.Zero, PropertyName, Value?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static void SetNamePropertyByName(UObject? Object, FName PropertyName, in FName Value)
	{
		fixed (FName* ptr = &Value)
		{
			void* ptr2 = ptr;
			__SetNamePropertyByName_Internal(Object?.NativePtr ?? IntPtr.Zero, PropertyName, in Value);
		}
	}

	public static void SetLinearColorPropertyByName(UObject? Object, FName PropertyName, in FLinearColor Value)
	{
		__SetLinearColorPropertyByName_Internal(Object?.NativePtr ?? IntPtr.Zero, PropertyName, in Value);
	}

	public static void SetIntPropertyByName(UObject? Object, FName PropertyName, int Value)
	{
		__SetIntPropertyByName_Internal(Object?.NativePtr ?? IntPtr.Zero, PropertyName, Value);
	}

	public unsafe static void SetInterfacePropertyByName(UObject? Object, FName PropertyName, in FScriptInterface Value)
	{
		fixed (FScriptInterface* ptr = &Value)
		{
			void* ptr2 = ptr;
			__SetInterfacePropertyByName_Internal(Object?.NativePtr ?? IntPtr.Zero, PropertyName, in Value);
		}
	}

	public static void SetInt64PropertyByName(UObject? Object, FName PropertyName, long Value)
	{
		__SetInt64PropertyByName_Internal(Object?.NativePtr ?? IntPtr.Zero, PropertyName, Value);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetGamepadsBlockDeviceFeedback(bool bBlock);

	public static void SetFloatPropertyByName(UObject? Object, FName PropertyName, float Value)
	{
		__SetFloatPropertyByName_Internal(Object?.NativePtr ?? IntPtr.Zero, PropertyName, Value);
	}

	[SkipLocalsInit]
	public unsafe static void SetFieldPathPropertyByName(UObject? Object, FName PropertyName, in Unusable Value)
	{
		__SetFieldPathPropertyByName_FunctionParams* ptr = (__SetFieldPathPropertyByName_FunctionParams*)(((long)stackalloc byte[87] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetFieldPathPropertyByName_NativeFunctionPtr, ptr);
		ptr->Object = Object?.NativePtr ?? IntPtr.Zero;
		ptr->PropertyName = PropertyName;
		Unsafe.Write(&ptr->Value, Value);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetFieldPathPropertyByName_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetFieldPathPropertyByName_NativeFunctionPtr, ptr);
	}

	public static void SetDoublePropertyByName(UObject? Object, FName PropertyName, double Value)
	{
		__SetDoublePropertyByName_Internal(Object?.NativePtr ?? IntPtr.Zero, PropertyName, Value);
	}

	public static void SetColorPropertyByName(UObject? Object, FName PropertyName, in FColor Value)
	{
		__SetColorPropertyByName_Internal(Object?.NativePtr ?? IntPtr.Zero, PropertyName, in Value);
	}

	[SkipLocalsInit]
	public unsafe static void SetCollisionProfileNameProperty(UObject? Object, FName PropertyName, in FCollisionProfileName? Value)
	{
		__SetCollisionProfileNameProperty_FunctionParams* ptr = (__SetCollisionProfileNameProperty_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetCollisionProfileNameProperty_NativeFunctionPtr, ptr);
		ptr->Object = Object?.NativePtr ?? IntPtr.Zero;
		ptr->PropertyName = PropertyName;
		if (Value != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FCollisionProfileName.StaticStruct(), (nint)(&ptr->Value), Value.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetCollisionProfileNameProperty_NativeFunctionPtr, ptr);
	}

	public static void SetClassPropertyByName(UObject? Object, FName PropertyName, UClassStackOnlyPtr Value)
	{
		__SetClassPropertyByName_Internal(Object?.NativePtr ?? IntPtr.Zero, PropertyName, Value._NativePtr);
	}

	public static void SetBytePropertyByName(UObject? Object, FName PropertyName, byte Value)
	{
		__SetBytePropertyByName_Internal(Object?.NativePtr ?? IntPtr.Zero, PropertyName, Value);
	}

	public static void SetBoolPropertyByName(UObject? Object, FName PropertyName, bool Value)
	{
		__SetBoolPropertyByName_Internal(Object?.NativePtr ?? IntPtr.Zero, PropertyName, Value);
	}

	public static bool SetAllChannels(ref FCollisionResponseContainer? ResponseToChannels, ECollisionResponse NewResponse)
	{
		return __SetAllChannels_Internal((ResponseToChannels ?? new FCollisionResponseContainer()).NativePtr, NewResponse);
	}

	public unsafe static string RHIName()
	{
		return FString.ToStringAndDeleteNativePtr(__RHIName_Internal());
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ResetGamepadAssignmentToController(int ControllerId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ResetGamepadAssignments();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void RegisterForRemoteNotifications();

	public static void QuitGame(UObject? WorldContextObject, APlayerController? SpecificPlayer, EQuitPreference QuitPreference, bool bIgnorePlatformRestrictions)
	{
		__QuitGame_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, SpecificPlayer?.NativePtr ?? IntPtr.Zero, QuitPreference, bIgnorePlatformRestrictions);
	}

	public unsafe static void PrintWarning(string InString)
	{
		FString InString2 = FString.AllocTemp(InString);
		__PrintWarning_Internal(in InString2);
		FString.NativeDestruct(&InString2);
	}

	public static void PrintText(UObject? WorldContextObject, FText InText, bool bPrintToScreen = true, bool bPrintToLog = true, FLinearColor? TextColor = null, float Duration = 2f)
	{
		__PrintText_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, InText?.NativePtr ?? IntPtr.Zero, bPrintToScreen, bPrintToLog, TextColor ?? new FLinearColor
		{
			R = 0f,
			G = 0.66f,
			B = 1f,
			A = 1f
		}, Duration);
	}

	public unsafe static void PrintString(UObject? WorldContextObject, string InString = "Hello", bool bPrintToScreen = true, bool bPrintToLog = true, FLinearColor? TextColor = null, float Duration = 2f)
	{
		FString InString2 = FString.AllocTemp(InString);
		__PrintString_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in InString2, bPrintToScreen, bPrintToLog, TextColor ?? new FLinearColor
		{
			R = 0f,
			G = 0.66f,
			B = 1f,
			A = 1f
		}, Duration);
		FString.NativeDestruct(&InString2);
	}

	public unsafe static bool ParseParamValue(string InString, string InParam, ref string OutValue)
	{
		FString InString2 = FString.AllocTemp(InString);
		FString InParam2 = FString.AllocTemp(InParam);
		FString OutValue2 = FString.AllocTemp(OutValue);
		bool result = __ParseParamValue_Internal(in InString2, in InParam2, ref OutValue2);
		FString.NativeDestruct(&InString2);
		FString.NativeDestruct(&InParam2);
		OutValue = FString.ToString(in OutValue2);
		FString.NativeDestruct(&OutValue2);
		return result;
	}

	public unsafe static bool ParseParam(string InString, string InParam)
	{
		FString InString2 = FString.AllocTemp(InString);
		FString InParam2 = FString.AllocTemp(InParam);
		bool result = __ParseParam_Internal(in InString2, in InParam2);
		FString.NativeDestruct(&InString2);
		FString.NativeDestruct(&InParam2);
		return result;
	}

	public unsafe static void ParseCommandLine(string InCmdLine, ref TArray<string>? OutTokens, ref TArray<string>? OutSwitches, ref TMap<string, string>? OutParams)
	{
		FString InCmdLine2 = FString.AllocTemp(InCmdLine);
		__ParseCommandLine_Internal(in InCmdLine2, (OutTokens ?? new TArray<string>()).NativePtr, (OutSwitches ?? new TArray<string>()).NativePtr, (OutParams ?? new TMap<string, string>()).NativeMapPtr);
		FString.NativeDestruct(&InCmdLine2);
	}

	public static bool NotEqual_SoftObjectReference(in TSoftObjectPtr<UObject> A, in TSoftObjectPtr<UObject> B)
	{
		return __NotEqual_SoftObjectReference_Internal((A ?? new TSoftObjectPtr<UObject>()).NativePtr, (B ?? new TSoftObjectPtr<UObject>()).NativePtr);
	}

	public static bool NotEqual_SoftClassReference(in TSoftClassPtr<UObject> A, in TSoftClassPtr<UObject> B)
	{
		return __NotEqual_SoftClassReference_Internal((A ?? new TSoftClassPtr<UObject>()).NativePtr, (B ?? new TSoftClassPtr<UObject>()).NativePtr);
	}

	public static bool NotEqual_PrimaryAssetType(FPrimaryAssetType? A, FPrimaryAssetType? B)
	{
		return __NotEqual_PrimaryAssetType_Internal((A ?? new FPrimaryAssetType()).NativePtr, (B ?? new FPrimaryAssetType()).NativePtr);
	}

	public static bool NotEqual_PrimaryAssetId(FPrimaryAssetId? A, FPrimaryAssetId? B)
	{
		return __NotEqual_PrimaryAssetId_Internal((A ?? new FPrimaryAssetId()).NativePtr, (B ?? new FPrimaryAssetId()).NativePtr);
	}

	public unsafe static string NormalizeFilename(string InFilename)
	{
		FString InFilename2 = FString.AllocTemp(InFilename);
		string result = FString.ToStringAndDeleteNativePtr(__NormalizeFilename_Internal(in InFilename2));
		FString.NativeDestruct(&InFilename2);
		return result;
	}

	public unsafe static FTopLevelAssetPath MakeTopLevelAssetPath(string PackageName, string AssetName)
	{
		FString PackageName2 = FString.AllocTemp(PackageName);
		FString AssetName2 = FString.AllocTemp(AssetName);
		FTopLevelAssetPath result = new FTopLevelAssetPath(__MakeTopLevelAssetPath_Internal(in PackageName2, in AssetName2), null);
		FString.NativeDestruct(&PackageName2);
		FString.NativeDestruct(&AssetName2);
		return result;
	}

	public unsafe static FSoftObjectPath MakeSoftObjectPath(string PathString)
	{
		FString PathString2 = FString.AllocTemp(PathString);
		FSoftObjectPath result = new FSoftObjectPath(__MakeSoftObjectPath_Internal(in PathString2), null);
		FString.NativeDestruct(&PathString2);
		return result;
	}

	public unsafe static FSoftClassPath MakeSoftClassPath(string PathString)
	{
		FString PathString2 = FString.AllocTemp(PathString);
		FSoftClassPath result = new FSoftClassPath(__MakeSoftClassPath_Internal(in PathString2), null);
		FString.NativeDestruct(&PathString2);
		return result;
	}

	public static FText MakeLiteralText(FText Value)
	{
		return new FText(__MakeLiteralText_Internal(Value?.NativePtr ?? IntPtr.Zero), null);
	}

	public unsafe static string MakeLiteralString(string Value)
	{
		FString Value2 = FString.AllocTemp(Value);
		string result = FString.ToStringAndDeleteNativePtr(__MakeLiteralString_Internal(in Value2));
		FString.NativeDestruct(&Value2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FName MakeLiteralName(FName Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int MakeLiteralInt(int Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float MakeLiteralFloat(float Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double MakeLiteralDouble(double Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern byte MakeLiteralByte(byte Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool MakeLiteralBool(bool Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void LoadInterstitialAd(int AdIdIndex);

	public static UClassStackOnlyPtr LoadClassAsset_Blocking(TSoftClassPtr<UObject> AssetClass)
	{
		return __LoadClassAsset_Blocking_Internal((AssetClass ?? new TSoftClassPtr<UObject>()).NativePtr);
	}

	public static UObject? LoadAsset_Blocking(TSoftObjectPtr<UObject> Asset)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__LoadAsset_Blocking_Internal((Asset ?? new TSoftObjectPtr<UObject>()).NativePtr));
	}

	public static bool LineTraceSingleForObjects(UObject? WorldContextObject, FVector Start, FVector End, in TArray<TEnumAsByte<EObjectTypeQuery>>? ObjectTypes, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref FHitResult? OutHit, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __LineTraceSingleForObjects_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, (ObjectTypes ?? new TArray<TEnumAsByte<EObjectTypeQuery>>()).NativePtr, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHit ?? new FHitResult()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool LineTraceSingleByProfile(UObject? WorldContextObject, FVector Start, FVector End, FName ProfileName, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref FHitResult? OutHit, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __LineTraceSingleByProfile_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, ProfileName, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHit ?? new FHitResult()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool LineTraceSingle(UObject? WorldContextObject, FVector Start, FVector End, ETraceTypeQuery TraceChannel, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref FHitResult? OutHit, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __LineTraceSingle_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, TraceChannel, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHit ?? new FHitResult()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool LineTraceMultiForObjects(UObject? WorldContextObject, FVector Start, FVector End, in TArray<TEnumAsByte<EObjectTypeQuery>>? ObjectTypes, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref TArray<FHitResult>? OutHits, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __LineTraceMultiForObjects_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, (ObjectTypes ?? new TArray<TEnumAsByte<EObjectTypeQuery>>()).NativePtr, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHits ?? new TArray<FHitResult>()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool LineTraceMultiByProfile(UObject? WorldContextObject, FVector Start, FVector End, FName ProfileName, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref TArray<FHitResult>? OutHits, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __LineTraceMultiByProfile_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, ProfileName, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHits ?? new TArray<FHitResult>()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool LineTraceMulti(UObject? WorldContextObject, FVector Start, FVector End, ETraceTypeQuery TraceChannel, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref TArray<FHitResult>? OutHits, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __LineTraceMulti_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, TraceChannel, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHits ?? new TArray<FHitResult>()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public unsafe static void LaunchURL(string URL)
	{
		FString URL2 = FString.AllocTemp(URL);
		__LaunchURL_Internal(in URL2);
		FString.NativeDestruct(&URL2);
	}

	public static void K2_UnPauseTimerDelegate(FTimerDynamicDelegate? Delegate)
	{
		__K2_UnPauseTimerDelegate_Internal(Delegate?.NativePtr ?? 0);
	}

	public unsafe static void K2_UnPauseTimer(UObject? Object, string FunctionName)
	{
		FString FunctionName2 = FString.AllocTemp(FunctionName);
		__K2_UnPauseTimer_Internal(Object?.NativePtr ?? IntPtr.Zero, in FunctionName2);
		FString.NativeDestruct(&FunctionName2);
	}

	public static bool K2_TimerExistsDelegate(FTimerDynamicDelegate? Delegate)
	{
		return __K2_TimerExistsDelegate_Internal(Delegate?.NativePtr ?? 0);
	}

	public unsafe static bool K2_TimerExists(UObject? Object, string FunctionName)
	{
		FString FunctionName2 = FString.AllocTemp(FunctionName);
		bool result = __K2_TimerExists_Internal(Object?.NativePtr ?? IntPtr.Zero, in FunctionName2);
		FString.NativeDestruct(&FunctionName2);
		return result;
	}

	public static void K2_PauseTimerDelegate(FTimerDynamicDelegate? Delegate)
	{
		__K2_PauseTimerDelegate_Internal(Delegate?.NativePtr ?? 0);
	}

	public unsafe static void K2_PauseTimer(UObject? Object, string FunctionName)
	{
		FString FunctionName2 = FString.AllocTemp(FunctionName);
		__K2_PauseTimer_Internal(Object?.NativePtr ?? IntPtr.Zero, in FunctionName2);
		FString.NativeDestruct(&FunctionName2);
	}

	public static bool K2_IsTimerPausedDelegate(FTimerDynamicDelegate? Delegate)
	{
		return __K2_IsTimerPausedDelegate_Internal(Delegate?.NativePtr ?? 0);
	}

	public unsafe static bool K2_IsTimerPaused(UObject? Object, string FunctionName)
	{
		FString FunctionName2 = FString.AllocTemp(FunctionName);
		bool result = __K2_IsTimerPaused_Internal(Object?.NativePtr ?? IntPtr.Zero, in FunctionName2);
		FString.NativeDestruct(&FunctionName2);
		return result;
	}

	public static bool K2_IsTimerActiveDelegate(FTimerDynamicDelegate? Delegate)
	{
		return __K2_IsTimerActiveDelegate_Internal(Delegate?.NativePtr ?? 0);
	}

	public unsafe static bool K2_IsTimerActive(UObject? Object, string FunctionName)
	{
		FString FunctionName2 = FString.AllocTemp(FunctionName);
		bool result = __K2_IsTimerActive_Internal(Object?.NativePtr ?? IntPtr.Zero, in FunctionName2);
		FString.NativeDestruct(&FunctionName2);
		return result;
	}

	public static float K2_GetTimerRemainingTimeDelegate(FTimerDynamicDelegate? Delegate)
	{
		return __K2_GetTimerRemainingTimeDelegate_Internal(Delegate?.NativePtr ?? 0);
	}

	public unsafe static float K2_GetTimerRemainingTime(UObject? Object, string FunctionName)
	{
		FString FunctionName2 = FString.AllocTemp(FunctionName);
		float result = __K2_GetTimerRemainingTime_Internal(Object?.NativePtr ?? IntPtr.Zero, in FunctionName2);
		FString.NativeDestruct(&FunctionName2);
		return result;
	}

	public static float K2_GetTimerElapsedTimeDelegate(FTimerDynamicDelegate? Delegate)
	{
		return __K2_GetTimerElapsedTimeDelegate_Internal(Delegate?.NativePtr ?? 0);
	}

	public unsafe static float K2_GetTimerElapsedTime(UObject? Object, string FunctionName)
	{
		FString FunctionName2 = FString.AllocTemp(FunctionName);
		float result = __K2_GetTimerElapsedTime_Internal(Object?.NativePtr ?? IntPtr.Zero, in FunctionName2);
		FString.NativeDestruct(&FunctionName2);
		return result;
	}

	public static void K2_ClearTimerDelegate(FTimerDynamicDelegate? Delegate)
	{
		__K2_ClearTimerDelegate_Internal(Delegate?.NativePtr ?? 0);
	}

	public unsafe static void K2_ClearTimer(UObject? Object, string FunctionName)
	{
		FString FunctionName2 = FString.AllocTemp(FunctionName);
		__K2_ClearTimer_Internal(Object?.NativePtr ?? IntPtr.Zero, in FunctionName2);
		FString.NativeDestruct(&FunctionName2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsVulkanAutoDetectMode();

	public static bool IsValidSoftObjectReference(in TSoftObjectPtr<UObject> SoftObjectReference)
	{
		return __IsValidSoftObjectReference_Internal((SoftObjectReference ?? new TSoftObjectPtr<UObject>()).NativePtr);
	}

	public static bool IsValidSoftClassReference(in TSoftClassPtr<UObject> SoftClassReference)
	{
		return __IsValidSoftClassReference_Internal((SoftClassReference ?? new TSoftClassPtr<UObject>()).NativePtr);
	}

	public static bool IsValidPrimaryAssetType(FPrimaryAssetType? PrimaryAssetType)
	{
		return __IsValidPrimaryAssetType_Internal((PrimaryAssetType ?? new FPrimaryAssetType()).NativePtr);
	}

	public static bool IsValidPrimaryAssetId(FPrimaryAssetId? PrimaryAssetId)
	{
		return __IsValidPrimaryAssetId_Internal((PrimaryAssetId ?? new FPrimaryAssetId()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsValidClass(UClassStackOnlyPtr Class);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsUnattended();

	public static bool IsStandalone(UObject? WorldContextObject)
	{
		return __IsStandalone_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public static bool IsSplitScreen(UObject? WorldContextObject)
	{
		return __IsSplitScreen_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public static bool IsServer(UObject? WorldContextObject)
	{
		return __IsServer_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsScreensaverEnabled();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsPackagedForDistribution();

	public static bool IsLoggedIn(APlayerController? SpecificPlayer)
	{
		return __IsLoggedIn_Internal(SpecificPlayer?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsInterstitialAdRequested();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsInterstitialAdAvailable();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsGamepadAttached();

	public static bool IsDedicatedServer(UObject? WorldContextObject)
	{
		return __IsDedicatedServer_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsControllerAssignedToGamepad(int ControllerId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void HideAdBanner();

	public static TArray<string> GetVulkanBlockedModels()
	{
		return new TArray<string>(__GetVulkanBlockedModels_Internal(), null);
	}

	public static TArray<string> GetVulkanAllowedModels()
	{
		return new TArray<string>(__GetVulkanAllowedModels_Internal(), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool GetVolumeButtonsHandledBySystem();

	public unsafe static string GetUniqueDeviceId()
	{
		return FString.ToStringAndDeleteNativePtr(__GetUniqueDeviceId_Internal());
	}

	public unsafe static string GetSystemPath(UObject? Object)
	{
		return FString.ToStringAndDeleteNativePtr(__GetSystemPath_Internal(Object?.NativePtr ?? IntPtr.Zero));
	}

	public static bool GetSupportedFullscreenResolutions(ref TArray<FIntPoint>? Resolutions)
	{
		return __GetSupportedFullscreenResolutions_Internal((Resolutions ?? new TArray<FIntPoint>()).NativePtr);
	}

	public static TSoftObjectPtr<UObject> GetSoftObjectReferenceFromPrimaryAssetId(FPrimaryAssetId? PrimaryAssetId)
	{
		return new TSoftObjectPtr<UObject>(__GetSoftObjectReferenceFromPrimaryAssetId_Internal((PrimaryAssetId ?? new FPrimaryAssetId()).NativePtr), bWithMoveAssign: true);
	}

	public static TSoftClassPtr<UObject> GetSoftClassReferenceFromPrimaryAssetId(FPrimaryAssetId? PrimaryAssetId)
	{
		return new TSoftClassPtr<UObject>(__GetSoftClassReferenceFromPrimaryAssetId_Internal((PrimaryAssetId ?? new FPrimaryAssetId()).NativePtr), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetRenderingMaterialQualityLevel();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetRenderingDetailMode();

	public unsafe static string GetProjectSavedDirectory()
	{
		return FString.ToStringAndDeleteNativePtr(__GetProjectSavedDirectory_Internal());
	}

	public unsafe static string GetProjectDirectory()
	{
		return FString.ToStringAndDeleteNativePtr(__GetProjectDirectory_Internal());
	}

	public unsafe static string GetProjectContentDirectory()
	{
		return FString.ToStringAndDeleteNativePtr(__GetProjectContentDirectory_Internal());
	}

	public static void GetPrimaryAssetsWithBundleState(in TArray<FName>? RequiredBundles, in TArray<FName>? ExcludedBundles, in TArray<FPrimaryAssetType>? ValidTypes, bool bForceCurrentState, ref TArray<FPrimaryAssetId>? OutPrimaryAssetIdList)
	{
		__GetPrimaryAssetsWithBundleState_Internal((RequiredBundles ?? new TArray<FName>()).NativePtr, (ExcludedBundles ?? new TArray<FName>()).NativePtr, (ValidTypes ?? new TArray<FPrimaryAssetType>()).NativePtr, bForceCurrentState, (OutPrimaryAssetIdList ?? new TArray<FPrimaryAssetId>()).NativePtr);
	}

	public static void GetPrimaryAssetIdList(FPrimaryAssetType? PrimaryAssetType, ref TArray<FPrimaryAssetId>? OutPrimaryAssetIdList)
	{
		__GetPrimaryAssetIdList_Internal((PrimaryAssetType ?? new FPrimaryAssetType()).NativePtr, (OutPrimaryAssetIdList ?? new TArray<FPrimaryAssetId>()).NativePtr);
	}

	public static FPrimaryAssetId GetPrimaryAssetIdFromSoftObjectReference(TSoftObjectPtr<UObject> SoftObjectReference)
	{
		return new FPrimaryAssetId(__GetPrimaryAssetIdFromSoftObjectReference_Internal((SoftObjectReference ?? new TSoftObjectPtr<UObject>()).NativePtr), null);
	}

	public static FPrimaryAssetId GetPrimaryAssetIdFromSoftClassReference(TSoftClassPtr<UObject> SoftClassReference)
	{
		return new FPrimaryAssetId(__GetPrimaryAssetIdFromSoftClassReference_Internal((SoftClassReference ?? new TSoftClassPtr<UObject>()).NativePtr), null);
	}

	public static FPrimaryAssetId GetPrimaryAssetIdFromObject(UObject? Object)
	{
		return new FPrimaryAssetId(__GetPrimaryAssetIdFromObject_Internal(Object?.NativePtr ?? IntPtr.Zero), null);
	}

	public static FPrimaryAssetId GetPrimaryAssetIdFromClass(UClassStackOnlyPtr Class)
	{
		return new FPrimaryAssetId(__GetPrimaryAssetIdFromClass_Internal(Class._NativePtr), null);
	}

	public static TArray<string> GetPreferredLanguages()
	{
		return new TArray<string>(__GetPreferredLanguages_Internal(), null);
	}

	public unsafe static string GetPlatformUserName()
	{
		return FString.ToStringAndDeleteNativePtr(__GetPlatformUserName_Internal());
	}

	public unsafe static string GetPlatformUserDir()
	{
		return FString.ToStringAndDeleteNativePtr(__GetPlatformUserDir_Internal());
	}

	public unsafe static string GetPathName(UObject? Object)
	{
		return FString.ToStringAndDeleteNativePtr(__GetPathName_Internal(Object?.NativePtr ?? IntPtr.Zero));
	}

	public static UObject? GetOuterObject(UObject? Object)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__GetOuterObject_Internal(Object?.NativePtr ?? IntPtr.Zero));
	}

	public unsafe static string GetObjectName(UObject? Object)
	{
		return FString.ToStringAndDeleteNativePtr(__GetObjectName_Internal(Object?.NativePtr ?? IntPtr.Zero));
	}

	public static UObject? GetObjectFromPrimaryAssetId(FPrimaryAssetId? PrimaryAssetId)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__GetObjectFromPrimaryAssetId_Internal((PrimaryAssetId ?? new FPrimaryAssetId()).NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetMinYResolutionForUI();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetMinYResolutionFor3DView();

	public unsafe static string GetLocalCurrencySymbol()
	{
		return FString.ToStringAndDeleteNativePtr(__GetLocalCurrencySymbol_Internal());
	}

	public unsafe static string GetLocalCurrencyCode()
	{
		return FString.ToStringAndDeleteNativePtr(__GetLocalCurrencyCode_Internal());
	}

	public static float GetGameTimeInSeconds(UObject? WorldContextObject)
	{
		return __GetGameTimeInSeconds_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static string GetGamepadControllerName(int ControllerId)
	{
		return FString.ToStringAndDeleteNativePtr(__GetGamepadControllerName_Internal(ControllerId));
	}

	public unsafe static UTexture2D? GetGamepadButtonGlyph(string ButtonKey, int ControllerIndex)
	{
		FString ButtonKey2 = FString.AllocTemp(ButtonKey);
		UTexture2D? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UTexture2D>(__GetGamepadButtonGlyph_Internal(in ButtonKey2, ControllerIndex));
		FString.NativeDestruct(&ButtonKey2);
		return orCreateUObjectByNativePointer;
	}

	public unsafe static string GetGameName()
	{
		return FString.ToStringAndDeleteNativePtr(__GetGameName_Internal());
	}

	public unsafe static string GetGameBundleId()
	{
		return FString.ToStringAndDeleteNativePtr(__GetGameBundleId_Internal());
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern long GetFrameCount();

	public unsafe static string GetEngineVersion()
	{
		return FString.ToStringAndDeleteNativePtr(__GetEngineVersion_Internal());
	}

	public unsafe static string GetDisplayName(UObject? Object)
	{
		return FString.ToStringAndDeleteNativePtr(__GetDisplayName_Internal(Object?.NativePtr ?? IntPtr.Zero));
	}

	public unsafe static string GetDeviceId()
	{
		return FString.ToStringAndDeleteNativePtr(__GetDeviceId_Internal());
	}

	public unsafe static string GetDefaultLocale()
	{
		return FString.ToStringAndDeleteNativePtr(__GetDefaultLocale_Internal());
	}

	public unsafe static string GetDefaultLanguage()
	{
		return FString.ToStringAndDeleteNativePtr(__GetDefaultLanguage_Internal());
	}

	public static bool GetCurrentBundleState(FPrimaryAssetId? PrimaryAssetId, bool bForceCurrentState, ref TArray<FName>? OutBundles)
	{
		return __GetCurrentBundleState_Internal((PrimaryAssetId ?? new FPrimaryAssetId()).NativePtr, bForceCurrentState, (OutBundles ?? new TArray<FName>()).NativePtr);
	}

	public unsafe static string GetCurrentActiveGamepadName()
	{
		return FString.ToStringAndDeleteNativePtr(__GetCurrentActiveGamepadName_Internal());
	}

	public static bool GetConvenientWindowedResolutions(ref TArray<FIntPoint>? Resolutions)
	{
		return __GetConvenientWindowedResolutions_Internal((Resolutions ?? new TArray<FIntPoint>()).NativePtr);
	}

	public unsafe static int GetConsoleVariableIntValue(string VariableName)
	{
		FString VariableName2 = FString.AllocTemp(VariableName);
		int result = __GetConsoleVariableIntValue_Internal(in VariableName2);
		FString.NativeDestruct(&VariableName2);
		return result;
	}

	public unsafe static float GetConsoleVariableFloatValue(string VariableName)
	{
		FString VariableName2 = FString.AllocTemp(VariableName);
		float result = __GetConsoleVariableFloatValue_Internal(in VariableName2);
		FString.NativeDestruct(&VariableName2);
		return result;
	}

	public unsafe static bool GetConsoleVariableBoolValue(string VariableName)
	{
		FString VariableName2 = FString.AllocTemp(VariableName);
		bool result = __GetConsoleVariableBoolValue_Internal(in VariableName2);
		FString.NativeDestruct(&VariableName2);
		return result;
	}

	public unsafe static void GetComponentBounds(USceneComponent? Component, ref FVector Origin, ref FVector BoxExtent, ref float SphereRadius)
	{
		fixed (FVector* ptr = &Origin)
		{
			void* ptr2 = ptr;
			fixed (FVector* ptr3 = &BoxExtent)
			{
				void* ptr4 = ptr3;
				fixed (float* ptr5 = &SphereRadius)
				{
					void* ptr6 = ptr5;
					__GetComponentBounds_Internal(Component?.NativePtr ?? IntPtr.Zero, ref Origin, ref BoxExtent, ref SphereRadius);
				}
			}
		}
	}

	public unsafe static string GetCommandLine()
	{
		return FString.ToStringAndDeleteNativePtr(__GetCommandLine_Internal());
	}

	public static UClassStackOnlyPtr GetClassFromPrimaryAssetId(FPrimaryAssetId? PrimaryAssetId)
	{
		return __GetClassFromPrimaryAssetId_Internal((PrimaryAssetId ?? new FPrimaryAssetId()).NativePtr);
	}

	public unsafe static string GetClassDisplayName(UClassStackOnlyPtr Class)
	{
		return FString.ToStringAndDeleteNativePtr(__GetClassDisplayName_Internal(Class._NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetAdIDCount();

	public static void GetActorListFromComponentList(in TArray<UPrimitiveComponent>? ComponentList, UClassStackOnlyPtr ActorClassFilter, ref TArray<AActor>? OutActorList)
	{
		__GetActorListFromComponentList_Internal((ComponentList ?? new TArray<UPrimitiveComponent>()).NativePtr, ActorClassFilter._NativePtr, (OutActorList ?? new TArray<AActor>()).NativePtr);
	}

	public unsafe static void GetActorBounds(AActor? Actor, ref FVector Origin, ref FVector BoxExtent)
	{
		fixed (FVector* ptr = &Origin)
		{
			void* ptr2 = ptr;
			fixed (FVector* ptr3 = &BoxExtent)
			{
				void* ptr4 = ptr3;
				__GetActorBounds_Internal(Actor?.NativePtr ?? IntPtr.Zero, ref Origin, ref BoxExtent);
			}
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ForceCloseAdBanner();

	public static void FlushPersistentDebugLines(UObject? WorldContextObject)
	{
		__FlushPersistentDebugLines_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public static void FlushDebugStrings(UObject? WorldContextObject)
	{
		__FlushDebugStrings_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static void ExecuteConsoleCommandFromUserInput(UObject? WorldContextObject, string Command, APlayerController? SpecificPlayer = null)
	{
		FString Command2 = FString.AllocTemp(Command);
		__ExecuteConsoleCommandFromUserInput_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in Command2, SpecificPlayer?.NativePtr ?? IntPtr.Zero);
		FString.NativeDestruct(&Command2);
	}

	public unsafe static void ExecuteConsoleCommand(UObject? WorldContextObject, string Command, APlayerController? SpecificPlayer = null)
	{
		FString Command2 = FString.AllocTemp(Command);
		__ExecuteConsoleCommand_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in Command2, SpecificPlayer?.NativePtr ?? IntPtr.Zero);
		FString.NativeDestruct(&Command2);
	}

	public static bool EqualEqual_SoftObjectReference(in TSoftObjectPtr<UObject> A, in TSoftObjectPtr<UObject> B)
	{
		return __EqualEqual_SoftObjectReference_Internal((A ?? new TSoftObjectPtr<UObject>()).NativePtr, (B ?? new TSoftObjectPtr<UObject>()).NativePtr);
	}

	public static bool EqualEqual_SoftClassReference(in TSoftClassPtr<UObject> A, in TSoftClassPtr<UObject> B)
	{
		return __EqualEqual_SoftClassReference_Internal((A ?? new TSoftClassPtr<UObject>()).NativePtr, (B ?? new TSoftClassPtr<UObject>()).NativePtr);
	}

	public static bool EqualEqual_PrimaryAssetType(FPrimaryAssetType? A, FPrimaryAssetType? B)
	{
		return __EqualEqual_PrimaryAssetType_Internal((A ?? new FPrimaryAssetType()).NativePtr, (B ?? new FPrimaryAssetType()).NativePtr);
	}

	public static bool EqualEqual_PrimaryAssetId(FPrimaryAssetId? A, FPrimaryAssetId? B)
	{
		return __EqualEqual_PrimaryAssetId_Internal((A ?? new FPrimaryAssetId()).NativePtr, (B ?? new FPrimaryAssetId()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int EndTransaction();

	public unsafe static void DynamicQueueSubtitles(UObject? WorldContextObject, string InString = "Hello", float Duration = 2f, int FontSize = 18)
	{
		FString InString2 = FString.AllocTemp(InString);
		__DynamicQueueSubtitles_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in InString2, Duration, FontSize);
		FString.NativeDestruct(&InString2);
	}

	public unsafe static void DrawDebugString(UObject? WorldContextObject, FVector TextLocation, string Text, AActor? TestBaseActor = null, FLinearColor? TextColor = null, float Duration = 0f)
	{
		FString Text2 = FString.AllocTemp(Text);
		__DrawDebugString_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, TextLocation, in Text2, TestBaseActor?.NativePtr ?? IntPtr.Zero, TextColor ?? new FLinearColor
		{
			R = 1f,
			G = 1f,
			B = 1f,
			A = 1f
		}, Duration);
		FString.NativeDestruct(&Text2);
	}

	public static void DrawDebugSphere(UObject? WorldContextObject, FVector Center, float Radius = 100f, int Segments = 12, FLinearColor? LineColor = null, float Duration = 0f, float Thickness = 0f)
	{
		__DrawDebugSphere_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Center, Radius, Segments, LineColor ?? new FLinearColor
		{
			R = 1f,
			G = 1f,
			B = 1f,
			A = 1f
		}, Duration, Thickness);
	}

	public static void DrawDebugPoint(UObject? WorldContextObject, FVector Position, float Size, FLinearColor PointColor, float Duration = 0f)
	{
		__DrawDebugPoint_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Position, Size, PointColor, Duration);
	}

	public unsafe static void DrawDebugPlane(UObject? WorldContextObject, in FPlane PlaneCoordinates, FVector Location, float Size, FLinearColor? PlaneColor = null, float Duration = 0f)
	{
		ref FPlane reference = ref *(FPlane*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = PlaneCoordinates;
		__DrawDebugPlane_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in reference, Location, Size, PlaneColor ?? new FLinearColor
		{
			R = 1f,
			G = 1f,
			B = 1f,
			A = 1f
		}, Duration);
	}

	public static void DrawDebugLine(UObject? WorldContextObject, FVector LineStart, FVector LineEnd, FLinearColor LineColor, float Duration = 0f, float Thickness = 0f)
	{
		__DrawDebugLine_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, LineStart, LineEnd, LineColor, Duration, Thickness);
	}

	public unsafe static void DrawDebugFrustum(UObject? WorldContextObject, in FTransform FrustumTransform, FLinearColor? FrustumColor = null, float Duration = 0f, float Thickness = 0f)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = FrustumTransform;
		__DrawDebugFrustum_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in reference, FrustumColor ?? new FLinearColor
		{
			R = 1f,
			G = 1f,
			B = 1f,
			A = 1f
		}, Duration, Thickness);
	}

	public static void DrawDebugCylinder(UObject? WorldContextObject, FVector Start, FVector End, float Radius = 100f, int Segments = 12, FLinearColor? LineColor = null, float Duration = 0f, float Thickness = 0f)
	{
		__DrawDebugCylinder_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, Radius, Segments, LineColor ?? new FLinearColor
		{
			R = 1f,
			G = 1f,
			B = 1f,
			A = 1f
		}, Duration, Thickness);
	}

	public static void DrawDebugCoordinateSystem(UObject? WorldContextObject, FVector AxisLoc, FRotator AxisRot, float Scale = 1f, float Duration = 0f, float Thickness = 0f)
	{
		__DrawDebugCoordinateSystem_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, AxisLoc, AxisRot, Scale, Duration, Thickness);
	}

	public static void DrawDebugConeInDegrees(UObject? WorldContextObject, FVector Origin, FVector Direction, float Length = 100f, float AngleWidth = 45f, float AngleHeight = 45f, int NumSides = 12, FLinearColor? LineColor = null, float Duration = 0f, float Thickness = 0f)
	{
		__DrawDebugConeInDegrees_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Origin, Direction, Length, AngleWidth, AngleHeight, NumSides, LineColor ?? new FLinearColor
		{
			R = 1f,
			G = 1f,
			B = 1f,
			A = 1f
		}, Duration, Thickness);
	}

	public static void DrawDebugCone(UObject? WorldContextObject, FVector Origin, FVector Direction, float Length, float AngleWidth, float AngleHeight, int NumSides, FLinearColor LineColor, float Duration = 0f, float Thickness = 0f)
	{
		__DrawDebugCone_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Origin, Direction, Length, AngleWidth, AngleHeight, NumSides, LineColor, Duration, Thickness);
	}

	public static void DrawDebugCircle(UObject? WorldContextObject, FVector Center, float Radius, int NumSegments = 12, FLinearColor? LineColor = null, float Duration = 0f, float Thickness = 0f, FVector? YAxis = null, FVector? ZAxis = null, bool bDrawAxis = false)
	{
		__DrawDebugCircle_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Center, Radius, NumSegments, LineColor ?? new FLinearColor
		{
			R = 1f,
			G = 1f,
			B = 1f,
			A = 1f
		}, Duration, Thickness, YAxis ?? new FVector(0f, 1f, 0f), ZAxis ?? new FVector(0f, 0f, 1f), bDrawAxis);
	}

	public static void DrawDebugCapsule(UObject? WorldContextObject, FVector Center, float HalfHeight, float Radius, FRotator Rotation, FLinearColor? LineColor = null, float Duration = 0f, float Thickness = 0f)
	{
		__DrawDebugCapsule_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Center, HalfHeight, Radius, Rotation, LineColor ?? new FLinearColor
		{
			R = 1f,
			G = 1f,
			B = 1f,
			A = 1f
		}, Duration, Thickness);
	}

	public static void DrawDebugCamera(ACameraActor? CameraActor, FLinearColor? CameraColor = null, float Duration = 0f)
	{
		__DrawDebugCamera_Internal(CameraActor?.NativePtr ?? IntPtr.Zero, CameraColor ?? new FLinearColor
		{
			R = 1f,
			G = 1f,
			B = 1f,
			A = 1f
		}, Duration);
	}

	public static void DrawDebugBox(UObject? WorldContextObject, FVector Center, FVector Extent, FLinearColor LineColor, FRotator Rotation = default(FRotator), float Duration = 0f, float Thickness = 0f)
	{
		__DrawDebugBox_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Center, Extent, LineColor, Rotation, Duration, Thickness);
	}

	public static void DrawDebugArrow(UObject? WorldContextObject, FVector LineStart, FVector LineEnd, float ArrowSize, FLinearColor LineColor, float Duration = 0f, float Thickness = 0f)
	{
		__DrawDebugArrow_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, LineStart, LineEnd, ArrowSize, LineColor, Duration, Thickness);
	}

	public static bool DoesImplementInterface(UObject? TestObject, UClassStackOnlyPtr Interface)
	{
		return __DoesImplementInterface_Internal(TestObject?.NativePtr ?? IntPtr.Zero, Interface._NativePtr);
	}

	public static bool D_SphereTraceSingleForObjects(UObject? WorldContextObject, FVectorDouble Start, FVectorDouble End, float Radius, in TArray<TEnumAsByte<EObjectTypeQuery>>? ObjectTypes, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref FHitResult? OutHit, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __D_SphereTraceSingleForObjects_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, Radius, (ObjectTypes ?? new TArray<TEnumAsByte<EObjectTypeQuery>>()).NativePtr, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHit ?? new FHitResult()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool D_SphereTraceSingleByProfile(UObject? WorldContextObject, FVectorDouble Start, FVectorDouble End, float Radius, FName ProfileName, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref FHitResult? OutHit, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __D_SphereTraceSingleByProfile_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, Radius, ProfileName, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHit ?? new FHitResult()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool D_SphereTraceSingle(UObject? WorldContextObject, FVectorDouble Start, FVectorDouble End, float Radius, ETraceTypeQuery TraceChannel, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref FHitResult? OutHit, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __D_SphereTraceSingle_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, Radius, TraceChannel, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHit ?? new FHitResult()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool D_SphereTraceMultiForObjects(UObject? WorldContextObject, FVectorDouble Start, FVectorDouble End, float Radius, in TArray<TEnumAsByte<EObjectTypeQuery>>? ObjectTypes, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref TArray<FHitResult>? OutHits, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __D_SphereTraceMultiForObjects_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, Radius, (ObjectTypes ?? new TArray<TEnumAsByte<EObjectTypeQuery>>()).NativePtr, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHits ?? new TArray<FHitResult>()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool D_SphereTraceMultiByProfile(UObject? WorldContextObject, FVectorDouble Start, FVectorDouble End, float Radius, FName ProfileName, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref TArray<FHitResult>? OutHits, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __D_SphereTraceMultiByProfile_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, Radius, ProfileName, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHits ?? new TArray<FHitResult>()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool D_SphereTraceMulti(UObject? WorldContextObject, FVectorDouble Start, FVectorDouble End, float Radius, ETraceTypeQuery TraceChannel, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref TArray<FHitResult>? OutHits, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __D_SphereTraceMulti_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, Radius, TraceChannel, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHits ?? new TArray<FHitResult>()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool D_LineTraceSingleForObjects(UObject? WorldContextObject, FVectorDouble Start, FVectorDouble End, in TArray<TEnumAsByte<EObjectTypeQuery>>? ObjectTypes, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref FHitResult? OutHit, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __D_LineTraceSingleForObjects_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, (ObjectTypes ?? new TArray<TEnumAsByte<EObjectTypeQuery>>()).NativePtr, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHit ?? new FHitResult()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool D_LineTraceSingleByProfile(UObject? WorldContextObject, FVectorDouble Start, FVectorDouble End, FName ProfileName, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref FHitResult? OutHit, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __D_LineTraceSingleByProfile_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, ProfileName, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHit ?? new FHitResult()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool D_LineTraceSingle(UObject? WorldContextObject, FVectorDouble Start, FVectorDouble End, ETraceTypeQuery TraceChannel, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref FHitResult? OutHit, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __D_LineTraceSingle_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, TraceChannel, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHit ?? new FHitResult()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool D_LineTraceMultiForObjects(UObject? WorldContextObject, FVectorDouble Start, FVectorDouble End, in TArray<TEnumAsByte<EObjectTypeQuery>>? ObjectTypes, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref TArray<FHitResult>? OutHits, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __D_LineTraceMultiForObjects_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, (ObjectTypes ?? new TArray<TEnumAsByte<EObjectTypeQuery>>()).NativePtr, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHits ?? new TArray<FHitResult>()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool D_LineTraceMultiByProfile(UObject? WorldContextObject, FVectorDouble Start, FVectorDouble End, FName ProfileName, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref TArray<FHitResult>? OutHits, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __D_LineTraceMultiByProfile_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, ProfileName, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHits ?? new TArray<FHitResult>()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool D_LineTraceMulti(UObject? WorldContextObject, FVectorDouble Start, FVectorDouble End, ETraceTypeQuery TraceChannel, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref TArray<FHitResult>? OutHits, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __D_LineTraceMulti_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, TraceChannel, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHits ?? new TArray<FHitResult>()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public unsafe static void D_DrawDebugString(UObject? WorldContextObject, FVectorDouble TextLocation, string Text, AActor? TestBaseActor = null, FLinearColor? TextColor = null, float Duration = 0f)
	{
		FString Text2 = FString.AllocTemp(Text);
		__D_DrawDebugString_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, TextLocation, in Text2, TestBaseActor?.NativePtr ?? IntPtr.Zero, TextColor ?? new FLinearColor
		{
			R = 1f,
			G = 1f,
			B = 1f,
			A = 1f
		}, Duration);
		FString.NativeDestruct(&Text2);
	}

	public static void D_DrawDebugSphere(UObject? WorldContextObject, FVectorDouble Center, float Radius = 100f, int Segments = 12, FLinearColor? LineColor = null, float Duration = 0f, float Thickness = 0f)
	{
		__D_DrawDebugSphere_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Center, Radius, Segments, LineColor ?? new FLinearColor
		{
			R = 1f,
			G = 1f,
			B = 1f,
			A = 1f
		}, Duration, Thickness);
	}

	public static void D_DrawDebugPoint(UObject? WorldContextObject, FVectorDouble Position, float Size, FLinearColor PointColor, float Duration = 0f)
	{
		__D_DrawDebugPoint_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Position, Size, PointColor, Duration);
	}

	public unsafe static void D_DrawDebugPlane(UObject? WorldContextObject, in FPlane PlaneCoordinates, FVectorDouble Location, float Size, FLinearColor? PlaneColor = null, float Duration = 0f)
	{
		ref FPlane reference = ref *(FPlane*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = PlaneCoordinates;
		__D_DrawDebugPlane_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in reference, Location, Size, PlaneColor ?? new FLinearColor
		{
			R = 1f,
			G = 1f,
			B = 1f,
			A = 1f
		}, Duration);
	}

	public static void D_DrawDebugLine(UObject? WorldContextObject, FVectorDouble LineStart, FVectorDouble LineEnd, FLinearColor LineColor, float Duration = 0f, float Thickness = 0f)
	{
		__D_DrawDebugLine_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, LineStart, LineEnd, LineColor, Duration, Thickness);
	}

	public static void D_DrawDebugCylinder(UObject? WorldContextObject, FVectorDouble Start, FVectorDouble End, float Radius = 100f, int Segments = 12, FLinearColor? LineColor = null, float Duration = 0f, float Thickness = 0f)
	{
		__D_DrawDebugCylinder_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, Radius, Segments, LineColor ?? new FLinearColor
		{
			R = 1f,
			G = 1f,
			B = 1f,
			A = 1f
		}, Duration, Thickness);
	}

	public static void D_DrawDebugCoordinateSystem(UObject? WorldContextObject, FVectorDouble AxisLoc, FRotator AxisRot, float Scale = 1f, float Duration = 0f, float Thickness = 0f)
	{
		__D_DrawDebugCoordinateSystem_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, AxisLoc, AxisRot, Scale, Duration, Thickness);
	}

	public static void D_DrawDebugConeInDegrees(UObject? WorldContextObject, FVectorDouble Origin, FVectorDouble Direction, float Length = 100f, float AngleWidth = 45f, float AngleHeight = 45f, int NumSides = 12, FLinearColor? LineColor = null, float Duration = 0f, float Thickness = 0f)
	{
		__D_DrawDebugConeInDegrees_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Origin, Direction, Length, AngleWidth, AngleHeight, NumSides, LineColor ?? new FLinearColor
		{
			R = 1f,
			G = 1f,
			B = 1f,
			A = 1f
		}, Duration, Thickness);
	}

	public static void D_DrawDebugCone(UObject? WorldContextObject, FVectorDouble Origin, FVectorDouble Direction, float Length, float AngleWidth, float AngleHeight, int NumSides, FLinearColor LineColor, float Duration = 0f, float Thickness = 0f)
	{
		__D_DrawDebugCone_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Origin, Direction, Length, AngleWidth, AngleHeight, NumSides, LineColor, Duration, Thickness);
	}

	public static void D_DrawDebugCircle(UObject? WorldContextObject, FVectorDouble Center, float Radius, int NumSegments = 12, FLinearColor? LineColor = null, float Duration = 0f, float Thickness = 0f, FVectorDouble? YAxis = null, FVectorDouble? ZAxis = null, bool bDrawAxis = false)
	{
		__D_DrawDebugCircle_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Center, Radius, NumSegments, LineColor ?? new FLinearColor
		{
			R = 1f,
			G = 1f,
			B = 1f,
			A = 1f
		}, Duration, Thickness, YAxis ?? new FVectorDouble(0.0, 1.0, 0.0), ZAxis ?? new FVectorDouble(0.0, 0.0, 1.0), bDrawAxis);
	}

	public static void D_DrawDebugCapsule(UObject? WorldContextObject, FVectorDouble Center, float HalfHeight, float Radius, FRotator Rotation, FLinearColor? LineColor = null, float Duration = 0f, float Thickness = 0f)
	{
		__D_DrawDebugCapsule_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Center, HalfHeight, Radius, Rotation, LineColor ?? new FLinearColor
		{
			R = 1f,
			G = 1f,
			B = 1f,
			A = 1f
		}, Duration, Thickness);
	}

	public static void D_DrawDebugBox(UObject? WorldContextObject, FVectorDouble Center, FVectorDouble Extent, FLinearColor LineColor, FRotator Rotation = default(FRotator), float Duration = 0f, float Thickness = 0f)
	{
		__D_DrawDebugBox_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Center, Extent, LineColor, Rotation, Duration, Thickness);
	}

	public static void D_DrawDebugArrow(UObject? WorldContextObject, FVectorDouble LineStart, FVectorDouble LineEnd, float ArrowSize, FLinearColor LineColor, float Duration = 0f, float Thickness = 0f)
	{
		__D_DrawDebugArrow_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, LineStart, LineEnd, ArrowSize, LineColor, Duration, Thickness);
	}

	public static bool D_CapsuleTraceSingleForObjects(UObject? WorldContextObject, FVectorDouble Start, FVectorDouble End, float Radius, float HalfHeight, in TArray<TEnumAsByte<EObjectTypeQuery>>? ObjectTypes, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref FHitResult? OutHit, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __D_CapsuleTraceSingleForObjects_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, Radius, HalfHeight, (ObjectTypes ?? new TArray<TEnumAsByte<EObjectTypeQuery>>()).NativePtr, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHit ?? new FHitResult()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool D_CapsuleTraceSingleByProfile(UObject? WorldContextObject, FVectorDouble Start, FVectorDouble End, float Radius, float HalfHeight, FName ProfileName, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref FHitResult? OutHit, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __D_CapsuleTraceSingleByProfile_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, Radius, HalfHeight, ProfileName, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHit ?? new FHitResult()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool D_CapsuleTraceSingle(UObject? WorldContextObject, FVectorDouble Start, FVectorDouble End, float Radius, float HalfHeight, ETraceTypeQuery TraceChannel, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref FHitResult? OutHit, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __D_CapsuleTraceSingle_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, Radius, HalfHeight, TraceChannel, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHit ?? new FHitResult()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool D_CapsuleTraceMultiForObjects(UObject? WorldContextObject, FVectorDouble Start, FVectorDouble End, float Radius, float HalfHeight, in TArray<TEnumAsByte<EObjectTypeQuery>>? ObjectTypes, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref TArray<FHitResult>? OutHits, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __D_CapsuleTraceMultiForObjects_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, Radius, HalfHeight, (ObjectTypes ?? new TArray<TEnumAsByte<EObjectTypeQuery>>()).NativePtr, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHits ?? new TArray<FHitResult>()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool D_CapsuleTraceMultiByProfile(UObject? WorldContextObject, FVectorDouble Start, FVectorDouble End, float Radius, float HalfHeight, FName ProfileName, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref TArray<FHitResult>? OutHits, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __D_CapsuleTraceMultiByProfile_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, Radius, HalfHeight, ProfileName, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHits ?? new TArray<FHitResult>()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool D_CapsuleTraceMulti(UObject? WorldContextObject, FVectorDouble Start, FVectorDouble End, float Radius, float HalfHeight, ETraceTypeQuery TraceChannel, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref TArray<FHitResult>? OutHits, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __D_CapsuleTraceMulti_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, Radius, HalfHeight, TraceChannel, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHits ?? new TArray<FHitResult>()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool D_BoxTraceSingleForObjects(UObject? WorldContextObject, FVectorDouble Start, FVectorDouble End, FVector HalfSize, FRotator Orientation, in TArray<TEnumAsByte<EObjectTypeQuery>>? ObjectTypes, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref FHitResult? OutHit, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __D_BoxTraceSingleForObjects_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, HalfSize, Orientation, (ObjectTypes ?? new TArray<TEnumAsByte<EObjectTypeQuery>>()).NativePtr, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHit ?? new FHitResult()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool D_BoxTraceSingleByProfile(UObject? WorldContextObject, FVectorDouble Start, FVectorDouble End, FVector HalfSize, FRotator Orientation, FName ProfileName, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref FHitResult? OutHit, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __D_BoxTraceSingleByProfile_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, HalfSize, Orientation, ProfileName, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHit ?? new FHitResult()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool D_BoxTraceSingle(UObject? WorldContextObject, FVectorDouble Start, FVectorDouble End, FVector HalfSize, FRotator Orientation, ETraceTypeQuery TraceChannel, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref FHitResult? OutHit, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __D_BoxTraceSingle_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, HalfSize, Orientation, TraceChannel, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHit ?? new FHitResult()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool D_BoxTraceMultiForObjects(UObject? WorldContextObject, FVectorDouble Start, FVectorDouble End, FVector HalfSize, FRotator Orientation, in TArray<TEnumAsByte<EObjectTypeQuery>>? ObjectTypes, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref TArray<FHitResult>? OutHits, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __D_BoxTraceMultiForObjects_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, HalfSize, Orientation, (ObjectTypes ?? new TArray<TEnumAsByte<EObjectTypeQuery>>()).NativePtr, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHits ?? new TArray<FHitResult>()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool D_BoxTraceMultiByProfile(UObject? WorldContextObject, FVectorDouble Start, FVectorDouble End, FVector HalfSize, FRotator Orientation, FName ProfileName, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref TArray<FHitResult>? OutHits, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __D_BoxTraceMultiByProfile_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, HalfSize, Orientation, ProfileName, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHits ?? new TArray<FHitResult>()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool D_BoxTraceMulti(UObject? WorldContextObject, FVectorDouble Start, FVectorDouble End, FVector HalfSize, FRotator Orientation, ETraceTypeQuery TraceChannel, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref TArray<FHitResult>? OutHits, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __D_BoxTraceMulti_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, HalfSize, Orientation, TraceChannel, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHits ?? new TArray<FHitResult>()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static void CreateCopyForUndoBuffer(UObject? ObjectToModify)
	{
		__CreateCopyForUndoBuffer_Internal(ObjectToModify?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static string ConvertToRelativePath(string Filename)
	{
		FString Filename2 = FString.AllocTemp(Filename);
		string result = FString.ToStringAndDeleteNativePtr(__ConvertToRelativePath_Internal(in Filename2));
		FString.NativeDestruct(&Filename2);
		return result;
	}

	public unsafe static string ConvertToAbsolutePath(string Filename)
	{
		FString Filename2 = FString.AllocTemp(Filename);
		string result = FString.ToStringAndDeleteNativePtr(__ConvertToAbsolutePath_Internal(in Filename2));
		FString.NativeDestruct(&Filename2);
		return result;
	}

	public static TSoftObjectPtr<UObject> Conv_SoftObjPathToSoftObjRef(in FSoftObjectPath? SoftObjectPath)
	{
		return new TSoftObjectPtr<UObject>(__Conv_SoftObjPathToSoftObjRef_Internal((SoftObjectPath ?? new FSoftObjectPath()).NativePtr), bWithMoveAssign: true);
	}

	public unsafe static string Conv_SoftObjectReferenceToString(in TSoftObjectPtr<UObject> SoftObjectReference)
	{
		return FString.ToStringAndDeleteNativePtr(__Conv_SoftObjectReferenceToString_Internal((SoftObjectReference ?? new TSoftObjectPtr<UObject>()).NativePtr));
	}

	public static UObject? Conv_SoftObjectReferenceToObject(in TSoftObjectPtr<UObject> SoftObject)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__Conv_SoftObjectReferenceToObject_Internal((SoftObject ?? new TSoftObjectPtr<UObject>()).NativePtr));
	}

	public unsafe static string Conv_SoftClassReferenceToString(in TSoftClassPtr<UObject> SoftClassReference)
	{
		return FString.ToStringAndDeleteNativePtr(__Conv_SoftClassReferenceToString_Internal((SoftClassReference ?? new TSoftClassPtr<UObject>()).NativePtr));
	}

	public static UClassStackOnlyPtr Conv_SoftClassReferenceToClass(in TSoftClassPtr<UObject> SoftClass)
	{
		return __Conv_SoftClassReferenceToClass_Internal((SoftClass ?? new TSoftClassPtr<UObject>()).NativePtr);
	}

	public static TSoftClassPtr<UObject> Conv_SoftClassPathToSoftClassRef(in FSoftClassPath? SoftClassPath)
	{
		return new TSoftClassPtr<UObject>(__Conv_SoftClassPathToSoftClassRef_Internal((SoftClassPath ?? new FSoftClassPath()).NativePtr), null);
	}

	public unsafe static string Conv_PrimaryAssetTypeToString(FPrimaryAssetType? PrimaryAssetType)
	{
		return FString.ToStringAndDeleteNativePtr(__Conv_PrimaryAssetTypeToString_Internal((PrimaryAssetType ?? new FPrimaryAssetType()).NativePtr));
	}

	public unsafe static string Conv_PrimaryAssetIdToString(FPrimaryAssetId? PrimaryAssetId)
	{
		return FString.ToStringAndDeleteNativePtr(__Conv_PrimaryAssetIdToString_Internal((PrimaryAssetId ?? new FPrimaryAssetId()).NativePtr));
	}

	public static TSoftObjectPtr<UObject> Conv_ObjectToSoftObjectReference(UObject? Object)
	{
		return new TSoftObjectPtr<UObject>(__Conv_ObjectToSoftObjectReference_Internal(Object?.NativePtr ?? IntPtr.Zero), bWithMoveAssign: true);
	}

	public unsafe static UObject? Conv_InterfaceToObject(in FScriptInterface Interface)
	{
		fixed (FScriptInterface* ptr = &Interface)
		{
			void* ptr2 = ptr;
			return BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__Conv_InterfaceToObject_Internal(in Interface));
		}
	}

	public unsafe static TSoftClassPtr<UObject> Conv_ClassToSoftClassReference(in UClassStackOnlyPtr Class)
	{
		fixed (UClassStackOnlyPtr* ptr = &Class)
		{
			void* ptr2 = ptr;
			return new TSoftClassPtr<UObject>(__Conv_ClassToSoftClassReference_Internal(in Class._NativePtr), null);
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ControlScreensaver(bool bAllowScreenSaver);

	public unsafe static bool ComponentOverlapComponents(UPrimitiveComponent? Component, in FTransform ComponentTransform, in TArray<TEnumAsByte<EObjectTypeQuery>>? ObjectTypes, UClassStackOnlyPtr ComponentClassFilter, in TArray<AActor>? ActorsToIgnore, ref TArray<UPrimitiveComponent>? OutComponents)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = ComponentTransform;
		return __ComponentOverlapComponents_Internal(Component?.NativePtr ?? IntPtr.Zero, in reference, (ObjectTypes ?? new TArray<TEnumAsByte<EObjectTypeQuery>>()).NativePtr, ComponentClassFilter._NativePtr, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, (OutComponents ?? new TArray<UPrimitiveComponent>()).NativePtr);
	}

	public unsafe static bool ComponentOverlapActors(UPrimitiveComponent? Component, in FTransform ComponentTransform, in TArray<TEnumAsByte<EObjectTypeQuery>>? ObjectTypes, UClassStackOnlyPtr ActorClassFilter, in TArray<AActor>? ActorsToIgnore, ref TArray<AActor>? OutActors)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = ComponentTransform;
		return __ComponentOverlapActors_Internal(Component?.NativePtr ?? IntPtr.Zero, in reference, (ObjectTypes ?? new TArray<TEnumAsByte<EObjectTypeQuery>>()).NativePtr, ActorClassFilter._NativePtr, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, (OutActors ?? new TArray<AActor>()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void CollectGarbage();

	public static bool CapsuleTraceSingleForObjects(UObject? WorldContextObject, FVector Start, FVector End, float Radius, float HalfHeight, in TArray<TEnumAsByte<EObjectTypeQuery>>? ObjectTypes, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref FHitResult? OutHit, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __CapsuleTraceSingleForObjects_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, Radius, HalfHeight, (ObjectTypes ?? new TArray<TEnumAsByte<EObjectTypeQuery>>()).NativePtr, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHit ?? new FHitResult()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool CapsuleTraceSingleByProfile(UObject? WorldContextObject, FVector Start, FVector End, float Radius, float HalfHeight, FName ProfileName, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref FHitResult? OutHit, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __CapsuleTraceSingleByProfile_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, Radius, HalfHeight, ProfileName, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHit ?? new FHitResult()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool CapsuleTraceSingle(UObject? WorldContextObject, FVector Start, FVector End, float Radius, float HalfHeight, ETraceTypeQuery TraceChannel, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref FHitResult? OutHit, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __CapsuleTraceSingle_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, Radius, HalfHeight, TraceChannel, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHit ?? new FHitResult()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool CapsuleTraceMultiForObjects(UObject? WorldContextObject, FVector Start, FVector End, float Radius, float HalfHeight, in TArray<TEnumAsByte<EObjectTypeQuery>>? ObjectTypes, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref TArray<FHitResult>? OutHits, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __CapsuleTraceMultiForObjects_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, Radius, HalfHeight, (ObjectTypes ?? new TArray<TEnumAsByte<EObjectTypeQuery>>()).NativePtr, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHits ?? new TArray<FHitResult>()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool CapsuleTraceMultiByProfile(UObject? WorldContextObject, FVector Start, FVector End, float Radius, float HalfHeight, FName ProfileName, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref TArray<FHitResult>? OutHits, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __CapsuleTraceMultiByProfile_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, Radius, HalfHeight, ProfileName, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHits ?? new TArray<FHitResult>()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool CapsuleTraceMulti(UObject? WorldContextObject, FVector Start, FVector End, float Radius, float HalfHeight, ETraceTypeQuery TraceChannel, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref TArray<FHitResult>? OutHits, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __CapsuleTraceMulti_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, Radius, HalfHeight, TraceChannel, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHits ?? new TArray<FHitResult>()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool CapsuleOverlapComponents(UObject? WorldContextObject, FVector CapsulePos, float Radius, float HalfHeight, in TArray<TEnumAsByte<EObjectTypeQuery>>? ObjectTypes, UClassStackOnlyPtr ComponentClassFilter, in TArray<AActor>? ActorsToIgnore, ref TArray<UPrimitiveComponent>? OutComponents)
	{
		return __CapsuleOverlapComponents_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, CapsulePos, Radius, HalfHeight, (ObjectTypes ?? new TArray<TEnumAsByte<EObjectTypeQuery>>()).NativePtr, ComponentClassFilter._NativePtr, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, (OutComponents ?? new TArray<UPrimitiveComponent>()).NativePtr);
	}

	public static bool CapsuleOverlapActors(UObject? WorldContextObject, FVector CapsulePos, float Radius, float HalfHeight, in TArray<TEnumAsByte<EObjectTypeQuery>>? ObjectTypes, UClassStackOnlyPtr ActorClassFilter, in TArray<AActor>? ActorsToIgnore, ref TArray<AActor>? OutActors)
	{
		return __CapsuleOverlapActors_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, CapsulePos, Radius, HalfHeight, (ObjectTypes ?? new TArray<TEnumAsByte<EObjectTypeQuery>>()).NativePtr, ActorClassFilter._NativePtr, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, (OutActors ?? new TArray<AActor>()).NativePtr);
	}

	public unsafe static bool CanLaunchURL(string URL)
	{
		FString URL2 = FString.AllocTemp(URL);
		bool result = __CanLaunchURL_Internal(in URL2);
		FString.NativeDestruct(&URL2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void CancelTransaction(int Index);

	public unsafe static void BreakTopLevelAssetPath(in FTopLevelAssetPath? TopLevelAssetPath, ref string PathString)
	{
		FString PathString2 = FString.AllocTemp(PathString);
		__BreakTopLevelAssetPath_Internal((TopLevelAssetPath ?? new FTopLevelAssetPath()).NativePtr, ref PathString2);
		PathString = FString.ToString(in PathString2);
		FString.NativeDestruct(&PathString2);
	}

	public unsafe static void BreakSoftObjectPath(FSoftObjectPath? InSoftObjectPath, ref string PathString)
	{
		FString PathString2 = FString.AllocTemp(PathString);
		__BreakSoftObjectPath_Internal((InSoftObjectPath ?? new FSoftObjectPath()).NativePtr, ref PathString2);
		PathString = FString.ToString(in PathString2);
		FString.NativeDestruct(&PathString2);
	}

	public unsafe static void BreakSoftClassPath(FSoftClassPath? InSoftClassPath, ref string PathString)
	{
		FString PathString2 = FString.AllocTemp(PathString);
		__BreakSoftClassPath_Internal((InSoftClassPath ?? new FSoftClassPath()).NativePtr, ref PathString2);
		PathString = FString.ToString(in PathString2);
		FString.NativeDestruct(&PathString2);
	}

	public static bool BoxTraceSingleForObjects(UObject? WorldContextObject, FVector Start, FVector End, FVector HalfSize, FRotator Orientation, in TArray<TEnumAsByte<EObjectTypeQuery>>? ObjectTypes, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref FHitResult? OutHit, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __BoxTraceSingleForObjects_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, HalfSize, Orientation, (ObjectTypes ?? new TArray<TEnumAsByte<EObjectTypeQuery>>()).NativePtr, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHit ?? new FHitResult()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool BoxTraceSingleByProfile(UObject? WorldContextObject, FVector Start, FVector End, FVector HalfSize, FRotator Orientation, FName ProfileName, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref FHitResult? OutHit, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __BoxTraceSingleByProfile_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, HalfSize, Orientation, ProfileName, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHit ?? new FHitResult()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool BoxTraceSingle(UObject? WorldContextObject, FVector Start, FVector End, FVector HalfSize, FRotator Orientation, ETraceTypeQuery TraceChannel, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref FHitResult? OutHit, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __BoxTraceSingle_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, HalfSize, Orientation, TraceChannel, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHit ?? new FHitResult()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool BoxTraceMultiForObjects(UObject? WorldContextObject, FVector Start, FVector End, FVector HalfSize, FRotator Orientation, in TArray<TEnumAsByte<EObjectTypeQuery>>? ObjectTypes, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref TArray<FHitResult>? OutHits, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __BoxTraceMultiForObjects_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, HalfSize, Orientation, (ObjectTypes ?? new TArray<TEnumAsByte<EObjectTypeQuery>>()).NativePtr, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHits ?? new TArray<FHitResult>()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool BoxTraceMultiByProfile(UObject? WorldContextObject, FVector Start, FVector End, FVector HalfSize, FRotator Orientation, FName ProfileName, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref TArray<FHitResult>? OutHits, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __BoxTraceMultiByProfile_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, HalfSize, Orientation, ProfileName, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHits ?? new TArray<FHitResult>()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool BoxTraceMulti(UObject? WorldContextObject, FVector Start, FVector End, FVector HalfSize, FRotator Orientation, ETraceTypeQuery TraceChannel, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, ref TArray<FHitResult>? OutHits, bool bIgnoreSelf, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null, float DrawTime = 5f)
	{
		return __BoxTraceMulti_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Start, End, HalfSize, Orientation, TraceChannel, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, (OutHits ?? new TArray<FHitResult>()).NativePtr, bIgnoreSelf, TraceColor ?? new FLinearColor
		{
			R = 1f,
			G = 0f,
			B = 0f,
			A = 1f
		}, TraceHitColor ?? new FLinearColor
		{
			R = 0f,
			G = 1f,
			B = 0f,
			A = 1f
		}, DrawTime);
	}

	public static bool BoxOverlapComponents(UObject? WorldContextObject, FVector BoxPos, FVector Extent, in TArray<TEnumAsByte<EObjectTypeQuery>>? ObjectTypes, UClassStackOnlyPtr ComponentClassFilter, in TArray<AActor>? ActorsToIgnore, ref TArray<UPrimitiveComponent>? OutComponents)
	{
		return __BoxOverlapComponents_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, BoxPos, Extent, (ObjectTypes ?? new TArray<TEnumAsByte<EObjectTypeQuery>>()).NativePtr, ComponentClassFilter._NativePtr, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, (OutComponents ?? new TArray<UPrimitiveComponent>()).NativePtr);
	}

	public static bool BoxOverlapActors(UObject? WorldContextObject, FVector BoxPos, FVector BoxExtent, in TArray<TEnumAsByte<EObjectTypeQuery>>? ObjectTypes, UClassStackOnlyPtr ActorClassFilter, in TArray<AActor>? ActorsToIgnore, ref TArray<AActor>? OutActors)
	{
		return __BoxOverlapActors_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, BoxPos, BoxExtent, (ObjectTypes ?? new TArray<TEnumAsByte<EObjectTypeQuery>>()).NativePtr, ActorClassFilter._NativePtr, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, (OutActors ?? new TArray<AActor>()).NativePtr);
	}

	public unsafe static int BeginTransaction(string Context, FText Description, UObject? PrimaryObject)
	{
		FString Context2 = FString.AllocTemp(Context);
		int result = __BeginTransaction_Internal(in Context2, Description?.NativePtr ?? IntPtr.Zero, PrimaryObject?.NativePtr ?? IntPtr.Zero);
		FString.NativeDestruct(&Context2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnloadPrimaryAssetList_Internal(nint PrimaryAssetIdList);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnloadPrimaryAsset_Internal(nint PrimaryAssetId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __TransactObject_Internal(nint Object);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SphereTraceSingleForObjects_Internal(nint WorldContextObject, FVector Start, FVector End, float Radius, nint ObjectTypes, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHit, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SphereTraceSingleByProfile_Internal(nint WorldContextObject, FVector Start, FVector End, float Radius, FName ProfileName, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHit, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SphereTraceSingle_Internal(nint WorldContextObject, FVector Start, FVector End, float Radius, TEnumAsByte<ETraceTypeQuery> TraceChannel, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHit, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SphereTraceMultiForObjects_Internal(nint WorldContextObject, FVector Start, FVector End, float Radius, nint ObjectTypes, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHits, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SphereTraceMultiByProfile_Internal(nint WorldContextObject, FVector Start, FVector End, float Radius, FName ProfileName, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHits, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SphereTraceMulti_Internal(nint WorldContextObject, FVector Start, FVector End, float Radius, TEnumAsByte<ETraceTypeQuery> TraceChannel, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHits, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SphereOverlapComponents_Internal(nint WorldContextObject, FVector SpherePos, float SphereRadius, nint ObjectTypes, nint ComponentClassFilter, nint ActorsToIgnore, nint OutComponents);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SphereOverlapActors_Internal(nint WorldContextObject, FVector SpherePos, float SphereRadius, nint ObjectTypes, nint ActorClassFilter, nint ActorsToIgnore, nint OutActors);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SnapshotObject_Internal(nint Object);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ShowPlatformSpecificLeaderboardScreen_Internal(in FString CategoryName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ShowPlatformSpecificAchievementsScreen_Internal(nint SpecificPlayer);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetWindowTitle_Internal(nint Title);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVectorPropertyByName_Internal(nint Object, FName PropertyName, in FVector Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVectorDoublePropertyByName_Internal(nint Object, FName PropertyName, in FVectorDouble Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTransformPropertyByName_Internal(nint Object, FName PropertyName, in FTransform Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTransformDoublePropertyByName_Internal(nint Object, FName PropertyName, in FTransformDouble Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTextPropertyByName_Internal(nint Object, FName PropertyName, nint Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSuppressViewportTransitionMessage_Internal(nint WorldContextObject, bool bState);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetStringPropertyByName_Internal(nint Object, FName PropertyName, in FString Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSoftObjectPropertyByName_Internal(nint Object, FName PropertyName, nint Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSoftClassPropertyByName_Internal(nint Object, FName PropertyName, nint Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRotatorPropertyByName_Internal(nint Object, FName PropertyName, in FRotator Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetObjectPropertyByName_Internal(nint Object, FName PropertyName, nint Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNamePropertyByName_Internal(nint Object, FName PropertyName, in FName Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLinearColorPropertyByName_Internal(nint Object, FName PropertyName, in FLinearColor Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIntPropertyByName_Internal(nint Object, FName PropertyName, int Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetInterfacePropertyByName_Internal(nint Object, FName PropertyName, in FScriptInterface Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetInt64PropertyByName_Internal(nint Object, FName PropertyName, long Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFloatPropertyByName_Internal(nint Object, FName PropertyName, float Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDoublePropertyByName_Internal(nint Object, FName PropertyName, double Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetColorPropertyByName_Internal(nint Object, FName PropertyName, in FColor Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetClassPropertyByName_Internal(nint Object, FName PropertyName, nint Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBytePropertyByName_Internal(nint Object, FName PropertyName, byte Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBoolPropertyByName_Internal(nint Object, FName PropertyName, bool Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetAllChannels_Internal(nint ResponseToChannels, TEnumAsByte<ECollisionResponse> NewResponse);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __RHIName_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __QuitGame_Internal(nint WorldContextObject, nint SpecificPlayer, TEnumAsByte<EQuitPreference> QuitPreference, bool bIgnorePlatformRestrictions);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PrintWarning_Internal(in FString InString);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PrintText_Internal(nint WorldContextObject, nint InText, bool bPrintToScreen, bool bPrintToLog, FLinearColor TextColor, float Duration);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PrintString_Internal(nint WorldContextObject, in FString InString, bool bPrintToScreen, bool bPrintToLog, FLinearColor TextColor, float Duration);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ParseParamValue_Internal(in FString InString, in FString InParam, ref FString OutValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ParseParam_Internal(in FString InString, in FString InParam);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ParseCommandLine_Internal(in FString InCmdLine, nint OutTokens, nint OutSwitches, nint OutParams);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __NotEqual_SoftObjectReference_Internal(nint A, nint B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __NotEqual_SoftClassReference_Internal(nint A, nint B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __NotEqual_PrimaryAssetType_Internal(nint A, nint B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __NotEqual_PrimaryAssetId_Internal(nint A, nint B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __NormalizeFilename_Internal(in FString InFilename);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __MakeTopLevelAssetPath_Internal(in FString PackageName, in FString AssetName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __MakeSoftObjectPath_Internal(in FString PathString);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __MakeSoftClassPath_Internal(in FString PathString);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __MakeLiteralText_Internal(nint Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __MakeLiteralString_Internal(in FString Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __LoadClassAsset_Blocking_Internal(nint AssetClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __LoadAsset_Blocking_Internal(nint Asset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __LineTraceSingleForObjects_Internal(nint WorldContextObject, FVector Start, FVector End, nint ObjectTypes, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHit, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __LineTraceSingleByProfile_Internal(nint WorldContextObject, FVector Start, FVector End, FName ProfileName, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHit, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __LineTraceSingle_Internal(nint WorldContextObject, FVector Start, FVector End, TEnumAsByte<ETraceTypeQuery> TraceChannel, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHit, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __LineTraceMultiForObjects_Internal(nint WorldContextObject, FVector Start, FVector End, nint ObjectTypes, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHits, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __LineTraceMultiByProfile_Internal(nint WorldContextObject, FVector Start, FVector End, FName ProfileName, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHits, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __LineTraceMulti_Internal(nint WorldContextObject, FVector Start, FVector End, TEnumAsByte<ETraceTypeQuery> TraceChannel, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHits, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __LaunchURL_Internal(in FString URL);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_UnPauseTimerDelegate_Internal(nint Delegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_UnPauseTimer_Internal(nint Object, in FString FunctionName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_TimerExistsDelegate_Internal(nint Delegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_TimerExists_Internal(nint Object, in FString FunctionName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_PauseTimerDelegate_Internal(nint Delegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_PauseTimer_Internal(nint Object, in FString FunctionName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_IsTimerPausedDelegate_Internal(nint Delegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_IsTimerPaused_Internal(nint Object, in FString FunctionName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_IsTimerActiveDelegate_Internal(nint Delegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_IsTimerActive_Internal(nint Object, in FString FunctionName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __K2_GetTimerRemainingTimeDelegate_Internal(nint Delegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __K2_GetTimerRemainingTime_Internal(nint Object, in FString FunctionName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __K2_GetTimerElapsedTimeDelegate_Internal(nint Delegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __K2_GetTimerElapsedTime_Internal(nint Object, in FString FunctionName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_ClearTimerDelegate_Internal(nint Delegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_ClearTimer_Internal(nint Object, in FString FunctionName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsValidSoftObjectReference_Internal(nint SoftObjectReference);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsValidSoftClassReference_Internal(nint SoftClassReference);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsValidPrimaryAssetType_Internal(nint PrimaryAssetType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsValidPrimaryAssetId_Internal(nint PrimaryAssetId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsStandalone_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsSplitScreen_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsServer_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsLoggedIn_Internal(nint SpecificPlayer);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsDedicatedServer_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetVulkanBlockedModels_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetVulkanAllowedModels_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetUniqueDeviceId_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetSystemPath_Internal(nint Object);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetSupportedFullscreenResolutions_Internal(nint Resolutions);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSoftObjectReferenceFromPrimaryAssetId_Internal(nint PrimaryAssetId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSoftClassReferenceFromPrimaryAssetId_Internal(nint PrimaryAssetId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetProjectSavedDirectory_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetProjectDirectory_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetProjectContentDirectory_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetPrimaryAssetsWithBundleState_Internal(nint RequiredBundles, nint ExcludedBundles, nint ValidTypes, bool bForceCurrentState, nint OutPrimaryAssetIdList);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetPrimaryAssetIdList_Internal(nint PrimaryAssetType, nint OutPrimaryAssetIdList);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetPrimaryAssetIdFromSoftObjectReference_Internal(nint SoftObjectReference);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetPrimaryAssetIdFromSoftClassReference_Internal(nint SoftClassReference);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetPrimaryAssetIdFromObject_Internal(nint Object);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetPrimaryAssetIdFromClass_Internal(nint Class);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetPreferredLanguages_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetPlatformUserName_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetPlatformUserDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetPathName_Internal(nint Object);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetOuterObject_Internal(nint Object);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetObjectName_Internal(nint Object);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetObjectFromPrimaryAssetId_Internal(nint PrimaryAssetId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetLocalCurrencySymbol_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetLocalCurrencyCode_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetGameTimeInSeconds_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetGamepadControllerName_Internal(int ControllerId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetGamepadButtonGlyph_Internal(in FString ButtonKey, int ControllerIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetGameName_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetGameBundleId_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetEngineVersion_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetDisplayName_Internal(nint Object);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetDeviceId_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetDefaultLocale_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetDefaultLanguage_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetCurrentBundleState_Internal(nint PrimaryAssetId, bool bForceCurrentState, nint OutBundles);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetCurrentActiveGamepadName_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetConvenientWindowedResolutions_Internal(nint Resolutions);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetConsoleVariableIntValue_Internal(in FString VariableName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetConsoleVariableFloatValue_Internal(in FString VariableName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetConsoleVariableBoolValue_Internal(in FString VariableName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetComponentBounds_Internal(nint Component, ref FVector Origin, ref FVector BoxExtent, ref float SphereRadius);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetCommandLine_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetClassFromPrimaryAssetId_Internal(nint PrimaryAssetId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetClassDisplayName_Internal(nint Class);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetActorListFromComponentList_Internal(nint ComponentList, nint ActorClassFilter, nint OutActorList);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetActorBounds_Internal(nint Actor, ref FVector Origin, ref FVector BoxExtent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __FlushPersistentDebugLines_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __FlushDebugStrings_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ExecuteConsoleCommandFromUserInput_Internal(nint WorldContextObject, in FString Command, nint SpecificPlayer);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ExecuteConsoleCommand_Internal(nint WorldContextObject, in FString Command, nint SpecificPlayer);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __EqualEqual_SoftObjectReference_Internal(nint A, nint B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __EqualEqual_SoftClassReference_Internal(nint A, nint B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __EqualEqual_PrimaryAssetType_Internal(nint A, nint B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __EqualEqual_PrimaryAssetId_Internal(nint A, nint B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DynamicQueueSubtitles_Internal(nint WorldContextObject, in FString InString, float Duration, int FontSize);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DrawDebugString_Internal(nint WorldContextObject, FVector TextLocation, in FString Text, nint TestBaseActor, FLinearColor TextColor, float Duration);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DrawDebugSphere_Internal(nint WorldContextObject, FVector Center, float Radius, int Segments, FLinearColor LineColor, float Duration, float Thickness);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DrawDebugPoint_Internal(nint WorldContextObject, FVector Position, float Size, FLinearColor PointColor, float Duration);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DrawDebugPlane_Internal(nint WorldContextObject, in FPlane PlaneCoordinates, FVector Location, float Size, FLinearColor PlaneColor, float Duration);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DrawDebugLine_Internal(nint WorldContextObject, FVector LineStart, FVector LineEnd, FLinearColor LineColor, float Duration, float Thickness);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DrawDebugFrustum_Internal(nint WorldContextObject, in FTransform FrustumTransform, FLinearColor FrustumColor, float Duration, float Thickness);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DrawDebugCylinder_Internal(nint WorldContextObject, FVector Start, FVector End, float Radius, int Segments, FLinearColor LineColor, float Duration, float Thickness);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DrawDebugCoordinateSystem_Internal(nint WorldContextObject, FVector AxisLoc, FRotator AxisRot, float Scale, float Duration, float Thickness);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DrawDebugConeInDegrees_Internal(nint WorldContextObject, FVector Origin, FVector Direction, float Length, float AngleWidth, float AngleHeight, int NumSides, FLinearColor LineColor, float Duration, float Thickness);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DrawDebugCone_Internal(nint WorldContextObject, FVector Origin, FVector Direction, float Length, float AngleWidth, float AngleHeight, int NumSides, FLinearColor LineColor, float Duration, float Thickness);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DrawDebugCircle_Internal(nint WorldContextObject, FVector Center, float Radius, int NumSegments, FLinearColor LineColor, float Duration, float Thickness, FVector YAxis, FVector ZAxis, bool bDrawAxis);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DrawDebugCapsule_Internal(nint WorldContextObject, FVector Center, float HalfHeight, float Radius, FRotator Rotation, FLinearColor LineColor, float Duration, float Thickness);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DrawDebugCamera_Internal(nint CameraActor, FLinearColor CameraColor, float Duration);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DrawDebugBox_Internal(nint WorldContextObject, FVector Center, FVector Extent, FLinearColor LineColor, FRotator Rotation, float Duration, float Thickness);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DrawDebugArrow_Internal(nint WorldContextObject, FVector LineStart, FVector LineEnd, float ArrowSize, FLinearColor LineColor, float Duration, float Thickness);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __DoesImplementInterface_Internal(nint TestObject, nint Interface);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_SphereTraceSingleForObjects_Internal(nint WorldContextObject, FVectorDouble Start, FVectorDouble End, float Radius, nint ObjectTypes, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHit, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_SphereTraceSingleByProfile_Internal(nint WorldContextObject, FVectorDouble Start, FVectorDouble End, float Radius, FName ProfileName, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHit, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_SphereTraceSingle_Internal(nint WorldContextObject, FVectorDouble Start, FVectorDouble End, float Radius, TEnumAsByte<ETraceTypeQuery> TraceChannel, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHit, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_SphereTraceMultiForObjects_Internal(nint WorldContextObject, FVectorDouble Start, FVectorDouble End, float Radius, nint ObjectTypes, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHits, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_SphereTraceMultiByProfile_Internal(nint WorldContextObject, FVectorDouble Start, FVectorDouble End, float Radius, FName ProfileName, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHits, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_SphereTraceMulti_Internal(nint WorldContextObject, FVectorDouble Start, FVectorDouble End, float Radius, TEnumAsByte<ETraceTypeQuery> TraceChannel, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHits, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_LineTraceSingleForObjects_Internal(nint WorldContextObject, FVectorDouble Start, FVectorDouble End, nint ObjectTypes, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHit, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_LineTraceSingleByProfile_Internal(nint WorldContextObject, FVectorDouble Start, FVectorDouble End, FName ProfileName, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHit, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_LineTraceSingle_Internal(nint WorldContextObject, FVectorDouble Start, FVectorDouble End, TEnumAsByte<ETraceTypeQuery> TraceChannel, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHit, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_LineTraceMultiForObjects_Internal(nint WorldContextObject, FVectorDouble Start, FVectorDouble End, nint ObjectTypes, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHits, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_LineTraceMultiByProfile_Internal(nint WorldContextObject, FVectorDouble Start, FVectorDouble End, FName ProfileName, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHits, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_LineTraceMulti_Internal(nint WorldContextObject, FVectorDouble Start, FVectorDouble End, TEnumAsByte<ETraceTypeQuery> TraceChannel, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHits, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_DrawDebugString_Internal(nint WorldContextObject, FVectorDouble TextLocation, in FString Text, nint TestBaseActor, FLinearColor TextColor, float Duration);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_DrawDebugSphere_Internal(nint WorldContextObject, FVectorDouble Center, float Radius, int Segments, FLinearColor LineColor, float Duration, float Thickness);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_DrawDebugPoint_Internal(nint WorldContextObject, FVectorDouble Position, float Size, FLinearColor PointColor, float Duration);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_DrawDebugPlane_Internal(nint WorldContextObject, in FPlane PlaneCoordinates, FVectorDouble Location, float Size, FLinearColor PlaneColor, float Duration);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_DrawDebugLine_Internal(nint WorldContextObject, FVectorDouble LineStart, FVectorDouble LineEnd, FLinearColor LineColor, float Duration, float Thickness);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_DrawDebugCylinder_Internal(nint WorldContextObject, FVectorDouble Start, FVectorDouble End, float Radius, int Segments, FLinearColor LineColor, float Duration, float Thickness);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_DrawDebugCoordinateSystem_Internal(nint WorldContextObject, FVectorDouble AxisLoc, FRotator AxisRot, float Scale, float Duration, float Thickness);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_DrawDebugConeInDegrees_Internal(nint WorldContextObject, FVectorDouble Origin, FVectorDouble Direction, float Length, float AngleWidth, float AngleHeight, int NumSides, FLinearColor LineColor, float Duration, float Thickness);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_DrawDebugCone_Internal(nint WorldContextObject, FVectorDouble Origin, FVectorDouble Direction, float Length, float AngleWidth, float AngleHeight, int NumSides, FLinearColor LineColor, float Duration, float Thickness);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_DrawDebugCircle_Internal(nint WorldContextObject, FVectorDouble Center, float Radius, int NumSegments, FLinearColor LineColor, float Duration, float Thickness, FVectorDouble YAxis, FVectorDouble ZAxis, bool bDrawAxis);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_DrawDebugCapsule_Internal(nint WorldContextObject, FVectorDouble Center, float HalfHeight, float Radius, FRotator Rotation, FLinearColor LineColor, float Duration, float Thickness);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_DrawDebugBox_Internal(nint WorldContextObject, FVectorDouble Center, FVectorDouble Extent, FLinearColor LineColor, FRotator Rotation, float Duration, float Thickness);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_DrawDebugArrow_Internal(nint WorldContextObject, FVectorDouble LineStart, FVectorDouble LineEnd, float ArrowSize, FLinearColor LineColor, float Duration, float Thickness);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_CapsuleTraceSingleForObjects_Internal(nint WorldContextObject, FVectorDouble Start, FVectorDouble End, float Radius, float HalfHeight, nint ObjectTypes, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHit, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_CapsuleTraceSingleByProfile_Internal(nint WorldContextObject, FVectorDouble Start, FVectorDouble End, float Radius, float HalfHeight, FName ProfileName, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHit, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_CapsuleTraceSingle_Internal(nint WorldContextObject, FVectorDouble Start, FVectorDouble End, float Radius, float HalfHeight, TEnumAsByte<ETraceTypeQuery> TraceChannel, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHit, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_CapsuleTraceMultiForObjects_Internal(nint WorldContextObject, FVectorDouble Start, FVectorDouble End, float Radius, float HalfHeight, nint ObjectTypes, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHits, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_CapsuleTraceMultiByProfile_Internal(nint WorldContextObject, FVectorDouble Start, FVectorDouble End, float Radius, float HalfHeight, FName ProfileName, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHits, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_CapsuleTraceMulti_Internal(nint WorldContextObject, FVectorDouble Start, FVectorDouble End, float Radius, float HalfHeight, TEnumAsByte<ETraceTypeQuery> TraceChannel, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHits, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_BoxTraceSingleForObjects_Internal(nint WorldContextObject, FVectorDouble Start, FVectorDouble End, FVector HalfSize, FRotator Orientation, nint ObjectTypes, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHit, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_BoxTraceSingleByProfile_Internal(nint WorldContextObject, FVectorDouble Start, FVectorDouble End, FVector HalfSize, FRotator Orientation, FName ProfileName, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHit, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_BoxTraceSingle_Internal(nint WorldContextObject, FVectorDouble Start, FVectorDouble End, FVector HalfSize, FRotator Orientation, TEnumAsByte<ETraceTypeQuery> TraceChannel, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHit, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_BoxTraceMultiForObjects_Internal(nint WorldContextObject, FVectorDouble Start, FVectorDouble End, FVector HalfSize, FRotator Orientation, nint ObjectTypes, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHits, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_BoxTraceMultiByProfile_Internal(nint WorldContextObject, FVectorDouble Start, FVectorDouble End, FVector HalfSize, FRotator Orientation, FName ProfileName, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHits, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_BoxTraceMulti_Internal(nint WorldContextObject, FVectorDouble Start, FVectorDouble End, FVector HalfSize, FRotator Orientation, TEnumAsByte<ETraceTypeQuery> TraceChannel, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHits, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CreateCopyForUndoBuffer_Internal(nint ObjectToModify);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __ConvertToRelativePath_Internal(in FString Filename);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __ConvertToAbsolutePath_Internal(in FString Filename);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __Conv_SoftObjPathToSoftObjRef_Internal(nint SoftObjectPath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Conv_SoftObjectReferenceToString_Internal(nint SoftObjectReference);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __Conv_SoftObjectReferenceToObject_Internal(nint SoftObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Conv_SoftClassReferenceToString_Internal(nint SoftClassReference);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __Conv_SoftClassReferenceToClass_Internal(nint SoftClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __Conv_SoftClassPathToSoftClassRef_Internal(nint SoftClassPath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Conv_PrimaryAssetTypeToString_Internal(nint PrimaryAssetType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Conv_PrimaryAssetIdToString_Internal(nint PrimaryAssetId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __Conv_ObjectToSoftObjectReference_Internal(nint Object);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __Conv_InterfaceToObject_Internal(in FScriptInterface Interface);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __Conv_ClassToSoftClassReference_Internal(in nint Class);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ComponentOverlapComponents_Internal(nint Component, in FTransform ComponentTransform, nint ObjectTypes, nint ComponentClassFilter, nint ActorsToIgnore, nint OutComponents);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ComponentOverlapActors_Internal(nint Component, in FTransform ComponentTransform, nint ObjectTypes, nint ActorClassFilter, nint ActorsToIgnore, nint OutActors);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CapsuleTraceSingleForObjects_Internal(nint WorldContextObject, FVector Start, FVector End, float Radius, float HalfHeight, nint ObjectTypes, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHit, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CapsuleTraceSingleByProfile_Internal(nint WorldContextObject, FVector Start, FVector End, float Radius, float HalfHeight, FName ProfileName, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHit, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CapsuleTraceSingle_Internal(nint WorldContextObject, FVector Start, FVector End, float Radius, float HalfHeight, TEnumAsByte<ETraceTypeQuery> TraceChannel, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHit, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CapsuleTraceMultiForObjects_Internal(nint WorldContextObject, FVector Start, FVector End, float Radius, float HalfHeight, nint ObjectTypes, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHits, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CapsuleTraceMultiByProfile_Internal(nint WorldContextObject, FVector Start, FVector End, float Radius, float HalfHeight, FName ProfileName, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHits, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CapsuleTraceMulti_Internal(nint WorldContextObject, FVector Start, FVector End, float Radius, float HalfHeight, TEnumAsByte<ETraceTypeQuery> TraceChannel, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHits, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CapsuleOverlapComponents_Internal(nint WorldContextObject, FVector CapsulePos, float Radius, float HalfHeight, nint ObjectTypes, nint ComponentClassFilter, nint ActorsToIgnore, nint OutComponents);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CapsuleOverlapActors_Internal(nint WorldContextObject, FVector CapsulePos, float Radius, float HalfHeight, nint ObjectTypes, nint ActorClassFilter, nint ActorsToIgnore, nint OutActors);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CanLaunchURL_Internal(in FString URL);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BreakTopLevelAssetPath_Internal(nint TopLevelAssetPath, ref FString PathString);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BreakSoftObjectPath_Internal(nint InSoftObjectPath, ref FString PathString);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BreakSoftClassPath_Internal(nint InSoftClassPath, ref FString PathString);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __BoxTraceSingleForObjects_Internal(nint WorldContextObject, FVector Start, FVector End, FVector HalfSize, FRotator Orientation, nint ObjectTypes, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHit, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __BoxTraceSingleByProfile_Internal(nint WorldContextObject, FVector Start, FVector End, FVector HalfSize, FRotator Orientation, FName ProfileName, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHit, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __BoxTraceSingle_Internal(nint WorldContextObject, FVector Start, FVector End, FVector HalfSize, FRotator Orientation, TEnumAsByte<ETraceTypeQuery> TraceChannel, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHit, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __BoxTraceMultiForObjects_Internal(nint WorldContextObject, FVector Start, FVector End, FVector HalfSize, FRotator Orientation, nint ObjectTypes, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHits, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __BoxTraceMultiByProfile_Internal(nint WorldContextObject, FVector Start, FVector End, FVector HalfSize, FRotator Orientation, FName ProfileName, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHits, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __BoxTraceMulti_Internal(nint WorldContextObject, FVector Start, FVector End, FVector HalfSize, FRotator Orientation, TEnumAsByte<ETraceTypeQuery> TraceChannel, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, nint OutHits, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __BoxOverlapComponents_Internal(nint WorldContextObject, FVector BoxPos, FVector Extent, nint ObjectTypes, nint ComponentClassFilter, nint ActorsToIgnore, nint OutComponents);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __BoxOverlapActors_Internal(nint WorldContextObject, FVector BoxPos, FVector BoxExtent, nint ObjectTypes, nint ActorClassFilter, nint ActorsToIgnore, nint OutActors);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __BeginTransaction_Internal(in FString Context, nint Description, nint PrimaryObject);

	static UKismetSystemLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.KismetSystemLibrary");
	}

	protected UKismetSystemLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
