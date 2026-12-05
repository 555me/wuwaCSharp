using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroPerfSightHelperLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroPerfSightHelperLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroUtility.KuroPerfSightHelperLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroPerfSightHelperLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroPerfSightHelperLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void UnRegisterTickGroupEvent();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void UnRegisterOnFrameBegin();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetStrategyById(int StrategyId, int StrategyValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetFlameGraphStrMapSize(int InSize);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetFlameGraphQueueSize(int Length);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetFlameGraphDropThresholds(int Threshold);

	public unsafe static void SafePushCall(string CallGraphName)
	{
		FString CallGraphName2 = FString.AllocTemp(CallGraphName);
		__SafePushCall_Internal(in CallGraphName2);
		FString.NativeDestruct(&CallGraphName2);
	}

	public unsafe static void SafePopCall(string CallGraphName)
	{
		FString CallGraphName2 = FString.AllocTemp(CallGraphName);
		__SafePopCall_Internal(in CallGraphName2);
		FString.NativeDestruct(&CallGraphName2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void RegisterTickGroupEvent();

	public unsafe static void RegisterOnFrameBegin(string CallGraphName)
	{
		FString CallGraphName2 = FString.AllocTemp(CallGraphName);
		__RegisterOnFrameBegin_Internal(in CallGraphName2);
		FString.NativeDestruct(&CallGraphName2);
	}

	public unsafe static void PostValueString(string Category, string Key, string Value)
	{
		FString Category2 = FString.AllocTemp(Category);
		FString Key2 = FString.AllocTemp(Key);
		FString Value2 = FString.AllocTemp(Value);
		__PostValueString_Internal(in Category2, in Key2, in Value2);
		FString.NativeDestruct(&Category2);
		FString.NativeDestruct(&Key2);
		FString.NativeDestruct(&Value2);
	}

	public unsafe static void PostValueInteger3(string Category, string Key, int ValueA, int ValueB, int ValueC)
	{
		FString Category2 = FString.AllocTemp(Category);
		FString Key2 = FString.AllocTemp(Key);
		__PostValueInteger3_Internal(in Category2, in Key2, ValueA, ValueB, ValueC);
		FString.NativeDestruct(&Category2);
		FString.NativeDestruct(&Key2);
	}

	public unsafe static void PostValueInteger2(string Category, string Key, int ValueA, int ValueB)
	{
		FString Category2 = FString.AllocTemp(Category);
		FString Key2 = FString.AllocTemp(Key);
		__PostValueInteger2_Internal(in Category2, in Key2, ValueA, ValueB);
		FString.NativeDestruct(&Category2);
		FString.NativeDestruct(&Key2);
	}

	public unsafe static void PostValueInteger1(string Category, string Key, int ValueA)
	{
		FString Category2 = FString.AllocTemp(Category);
		FString Key2 = FString.AllocTemp(Key);
		__PostValueInteger1_Internal(in Category2, in Key2, ValueA);
		FString.NativeDestruct(&Category2);
		FString.NativeDestruct(&Key2);
	}

	public unsafe static void PostValueFloat3(string Category, string Key, float ValueA, float ValueB, float ValueC)
	{
		FString Category2 = FString.AllocTemp(Category);
		FString Key2 = FString.AllocTemp(Key);
		__PostValueFloat3_Internal(in Category2, in Key2, ValueA, ValueB, ValueC);
		FString.NativeDestruct(&Category2);
		FString.NativeDestruct(&Key2);
	}

	public unsafe static void PostValueFloat2(string Category, string Key, float ValueA, float ValueB)
	{
		FString Category2 = FString.AllocTemp(Category);
		FString Key2 = FString.AllocTemp(Key);
		__PostValueFloat2_Internal(in Category2, in Key2, ValueA, ValueB);
		FString.NativeDestruct(&Category2);
		FString.NativeDestruct(&Key2);
	}

	public unsafe static void PostValueFloat1(string Category, string Key, float ValueA)
	{
		FString Category2 = FString.AllocTemp(Category);
		FString Key2 = FString.AllocTemp(Key);
		__PostValueFloat1_Internal(in Category2, in Key2, ValueA);
		FString.NativeDestruct(&Category2);
		FString.NativeDestruct(&Key2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void PostFrame(float DeltaTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void MarkStartUpFinish();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsOnFrameBeginRegistered();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsBeginCallGraphCalled();

	public unsafe static void EndExtTag(string TagName)
	{
		FString TagName2 = FString.AllocTemp(TagName);
		__EndExtTag_Internal(in TagName2);
		FString.NativeDestruct(&TagName2);
	}

	public unsafe static void EndCallGraph(string Name)
	{
		FString Name2 = FString.AllocTemp(Name);
		__EndCallGraph_Internal(in Name2);
		FString.NativeDestruct(&Name2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void EnableTimedReport();

	public unsafe static void BeginExtTag(string TagName)
	{
		FString TagName2 = FString.AllocTemp(TagName);
		__BeginExtTag_Internal(in TagName2);
		FString.NativeDestruct(&TagName2);
	}

	public unsafe static void BeginCallGraph(string Name)
	{
		FString Name2 = FString.AllocTemp(Name);
		__BeginCallGraph_Internal(in Name2);
		FString.NativeDestruct(&Name2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SafePushCall_Internal(in FString CallGraphName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SafePopCall_Internal(in FString CallGraphName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterOnFrameBegin_Internal(in FString CallGraphName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PostValueString_Internal(in FString Category, in FString Key, in FString Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PostValueInteger3_Internal(in FString Category, in FString Key, int ValueA, int ValueB, int ValueC);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PostValueInteger2_Internal(in FString Category, in FString Key, int ValueA, int ValueB);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PostValueInteger1_Internal(in FString Category, in FString Key, int ValueA);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PostValueFloat3_Internal(in FString Category, in FString Key, float ValueA, float ValueB, float ValueC);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PostValueFloat2_Internal(in FString Category, in FString Key, float ValueA, float ValueB);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PostValueFloat1_Internal(in FString Category, in FString Key, float ValueA);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EndExtTag_Internal(in FString TagName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EndCallGraph_Internal(in FString Name);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BeginExtTag_Internal(in FString TagName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BeginCallGraph_Internal(in FString Name);

	static UKuroPerfSightHelperLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.KuroPerfSightHelperLibrary");
	}

	protected UKuroPerfSightHelperLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
