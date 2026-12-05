using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.PerformanceStatisticsLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UPerformanceStatisticsLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ReadSectionFromFile_FunctionParams
	{
		[FieldOffset(0)]
		public FString FilePath;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __AddStatistics_FunctionParams
	{
		[FieldOffset(0)]
		public FName SectionName;

		[FieldOffset(12)]
		public int FrameCount;

		[FieldOffset(16)]
		public FString Tag;

		[FieldOffset(32)]
		public int MeasureMode;

		[FieldOffset(36)]
		public float Time;

		[FieldOffset(40)]
		public FString UserDefineMessage;
	}

	public new const string __ObjectPath = "/Script/KuroGameplay.PerformanceStatisticsLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __StatisticsFromRawDataFiles_NativeFunctionPtr;

	private static nint __ReadSectionFromFile_NativeFunctionPtr;

	private static nint __ReadAllSectionsFromDirectory_NativeFunctionPtr;

	private static nint __Export_NativeFunctionPtr;

	private static nint __Clear_NativeFunctionPtr;

	private static nint __AddStatistics_NativeFunctionPtr;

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

	[SkipLocalsInit]
	public unsafe static void StatisticsFromRawDataFiles()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __StatisticsFromRawDataFiles_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void ReadSectionFromFile(ref string FilePath)
	{
		__ReadSectionFromFile_FunctionParams* ptr = (__ReadSectionFromFile_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ReadSectionFromFile_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->FilePath, FilePath);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ReadSectionFromFile_NativeFunctionPtr, ptr);
		FilePath = FString.ToString(&ptr->FilePath);
		UnrealReflectionUtils.DestroyStruct(__ReadSectionFromFile_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void ReadAllSectionsFromDirectory()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ReadAllSectionsFromDirectory_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void Export()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __Export_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void Clear()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __Clear_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void AddStatistics(FName SectionName, int FrameCount, string Tag, int MeasureMode, float Time, string UserDefineMessage = "")
	{
		__AddStatistics_FunctionParams* ptr = (__AddStatistics_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__AddStatistics_NativeFunctionPtr, ptr);
		ptr->SectionName = SectionName;
		ptr->FrameCount = FrameCount;
		FString.CopyFrom(&ptr->Tag, Tag);
		ptr->MeasureMode = MeasureMode;
		ptr->Time = Time;
		FString.CopyFrom(&ptr->UserDefineMessage, UserDefineMessage);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __AddStatistics_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__AddStatistics_NativeFunctionPtr, ptr);
	}

	static UPerformanceStatisticsLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.PerformanceStatisticsLibrary");
	}

	protected UPerformanceStatisticsLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
