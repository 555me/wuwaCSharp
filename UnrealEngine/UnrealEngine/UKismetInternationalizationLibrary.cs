using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.KismetInternationalizationLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKismetInternationalizationLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.KismetInternationalizationLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKismetInternationalizationLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKismetInternationalizationLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static bool SetCurrentLocale(string Culture, bool SaveToConfig = false)
	{
		FString Culture2 = FString.AllocTemp(Culture);
		bool result = __SetCurrentLocale_Internal(in Culture2, SaveToConfig);
		FString.NativeDestruct(&Culture2);
		return result;
	}

	public unsafe static bool SetCurrentLanguageAndLocale(string Culture, bool SaveToConfig = false)
	{
		FString Culture2 = FString.AllocTemp(Culture);
		bool result = __SetCurrentLanguageAndLocale_Internal(in Culture2, SaveToConfig);
		FString.NativeDestruct(&Culture2);
		return result;
	}

	public unsafe static bool SetCurrentLanguage(string Culture, bool SaveToConfig = false)
	{
		FString Culture2 = FString.AllocTemp(Culture);
		bool result = __SetCurrentLanguage_Internal(in Culture2, SaveToConfig);
		FString.NativeDestruct(&Culture2);
		return result;
	}

	public unsafe static bool SetCurrentCulture(string Culture, bool SaveToConfig = false)
	{
		FString Culture2 = FString.AllocTemp(Culture);
		bool result = __SetCurrentCulture_Internal(in Culture2, SaveToConfig);
		FString.NativeDestruct(&Culture2);
		return result;
	}

	public unsafe static bool SetCurrentAssetGroupCulture(FName AssetGroup, string Culture, bool SaveToConfig = false)
	{
		FString Culture2 = FString.AllocTemp(Culture);
		bool result = __SetCurrentAssetGroupCulture_Internal(AssetGroup, in Culture2, SaveToConfig);
		FString.NativeDestruct(&Culture2);
		return result;
	}

	public unsafe static string GetSuitableCulture(in TArray<string>? AvailableCultures, string CultureToMatch, string FallbackCulture = "en")
	{
		FString CultureToMatch2 = FString.AllocTemp(CultureToMatch);
		FString FallbackCulture2 = FString.AllocTemp(FallbackCulture);
		string result = FString.ToStringAndDeleteNativePtr(__GetSuitableCulture_Internal((AvailableCultures ?? new TArray<string>()).NativePtr, in CultureToMatch2, in FallbackCulture2));
		FString.NativeDestruct(&CultureToMatch2);
		FString.NativeDestruct(&FallbackCulture2);
		return result;
	}

	public unsafe static string GetNativeCulture(ELocalizedTextSourceCategory TextCategory)
	{
		return FString.ToStringAndDeleteNativePtr(__GetNativeCulture_Internal(TextCategory));
	}

	public static TArray<string> GetLocalizedCultures(bool IncludeGame = true, bool IncludeEngine = false, bool IncludeEditor = false, bool IncludeAdditional = false)
	{
		return new TArray<string>(__GetLocalizedCultures_Internal(IncludeGame, IncludeEngine, IncludeEditor, IncludeAdditional), null);
	}

	public unsafe static string GetCurrentLocale()
	{
		return FString.ToStringAndDeleteNativePtr(__GetCurrentLocale_Internal());
	}

	public unsafe static string GetCurrentLanguage()
	{
		return FString.ToStringAndDeleteNativePtr(__GetCurrentLanguage_Internal());
	}

	public unsafe static string GetCurrentCulture()
	{
		return FString.ToStringAndDeleteNativePtr(__GetCurrentCulture_Internal());
	}

	public unsafe static string GetCurrentAssetGroupCulture(FName AssetGroup)
	{
		return FString.ToStringAndDeleteNativePtr(__GetCurrentAssetGroupCulture_Internal(AssetGroup));
	}

	public unsafe static string GetCultureDisplayName(string Culture, bool Localized = true)
	{
		FString Culture2 = FString.AllocTemp(Culture);
		string result = FString.ToStringAndDeleteNativePtr(__GetCultureDisplayName_Internal(in Culture2, Localized));
		FString.NativeDestruct(&Culture2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ClearCurrentAssetGroupCulture(FName AssetGroup, bool SaveToConfig = false);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetCurrentLocale_Internal(in FString Culture, bool SaveToConfig);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetCurrentLanguageAndLocale_Internal(in FString Culture, bool SaveToConfig);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetCurrentLanguage_Internal(in FString Culture, bool SaveToConfig);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetCurrentCulture_Internal(in FString Culture, bool SaveToConfig);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetCurrentAssetGroupCulture_Internal(FName AssetGroup, in FString Culture, bool SaveToConfig);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetSuitableCulture_Internal(nint AvailableCultures, in FString CultureToMatch, in FString FallbackCulture);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetNativeCulture_Internal(ELocalizedTextSourceCategory TextCategory);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetLocalizedCultures_Internal(bool IncludeGame, bool IncludeEngine, bool IncludeEditor, bool IncludeAdditional);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetCurrentLocale_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetCurrentLanguage_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetCurrentCulture_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetCurrentAssetGroupCulture_Internal(FName AssetGroup);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetCultureDisplayName_Internal(in FString Culture, bool Localized);

	static UKismetInternationalizationLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.KismetInternationalizationLibrary");
	}

	protected UKismetInternationalizationLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
