using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.PerformanceStatisticsLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UPerformanceStatisticsLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.PerformanceStatisticsLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UPerformanceStatisticsLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UPerformanceStatisticsLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void StatisticsFromRawDataFiles();

	public unsafe static void ReadSectionFromFile(ref string FilePath)
	{
		FString FilePath2 = FString.AllocTemp(FilePath);
		__ReadSectionFromFile_Internal(ref FilePath2);
		FilePath = FString.ToString(in FilePath2);
		FString.NativeDestruct(&FilePath2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ReadAllSectionsFromDirectory();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void Export();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void Clear();

	public unsafe static void AddStatistics(FName SectionName, int FrameCount, string Tag, int MeasureMode, float Time, string UserDefineMessage = "")
	{
		FString Tag2 = FString.AllocTemp(Tag);
		FString UserDefineMessage2 = FString.AllocTemp(UserDefineMessage);
		__AddStatistics_Internal(SectionName, FrameCount, in Tag2, MeasureMode, Time, in UserDefineMessage2);
		FString.NativeDestruct(&Tag2);
		FString.NativeDestruct(&UserDefineMessage2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReadSectionFromFile_Internal(ref FString FilePath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddStatistics_Internal(FName SectionName, int FrameCount, in FString Tag, int MeasureMode, float Time, in FString UserDefineMessage);

	static UPerformanceStatisticsLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.PerformanceStatisticsLibrary");
	}

	protected UPerformanceStatisticsLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
