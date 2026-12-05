using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Sharphereal.ConsoleCommandBPL")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UConsoleCommandBPL : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __UnregisterConsoleObject_FunctionParams
	{
		[FieldOffset(0)]
		public FString Name;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __SetConsoleStringVariable_FunctionParams
	{
		[FieldOffset(0)]
		public FString Name;

		[FieldOffset(16)]
		public FString Value;

		[FieldOffset(32)]
		public uint Flags;

		[FieldOffset(36)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SetConsoleIntVariable_FunctionParams
	{
		[FieldOffset(0)]
		public FString Name;

		[FieldOffset(16)]
		public int Value;

		[FieldOffset(20)]
		public uint Flags;

		[FieldOffset(24)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SetConsoleFloatVariable_FunctionParams
	{
		[FieldOffset(0)]
		public FString Name;

		[FieldOffset(16)]
		public float Value;

		[FieldOffset(20)]
		public uint Flags;

		[FieldOffset(24)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SetConsoleBoolVariable_FunctionParams
	{
		[FieldOffset(0)]
		public FString Name;

		[FieldOffset(16)]
		public bool Value;

		[FieldOffset(20)]
		public uint Flags;

		[FieldOffset(24)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __RegisterConsoleStringVariable_FunctionParams
	{
		[FieldOffset(0)]
		public FString Name;

		[FieldOffset(16)]
		public FString DefaultValue;

		[FieldOffset(32)]
		public FString Help;

		[FieldOffset(48)]
		public uint Flags;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __RegisterConsoleIntVariable_FunctionParams
	{
		[FieldOffset(0)]
		public FString Name;

		[FieldOffset(16)]
		public int DefaultValue;

		[FieldOffset(24)]
		public FString Help;

		[FieldOffset(40)]
		public uint Flags;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __RegisterConsoleFloatVariable_FunctionParams
	{
		[FieldOffset(0)]
		public FString Name;

		[FieldOffset(16)]
		public float DefaultValue;

		[FieldOffset(24)]
		public FString Help;

		[FieldOffset(40)]
		public uint Flags;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __RegisterConsoleCommandWithWorldAndArgs_FunctionParams
	{
		[FieldOffset(0)]
		public FString Name;

		[FieldOffset(16)]
		public FString Help;

		[FieldOffset(32)]
		public byte Command;

		[FieldOffset(72)]
		public uint Flags;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __RegisterConsoleCommandWithWorld_FunctionParams
	{
		[FieldOffset(0)]
		public FString Name;

		[FieldOffset(16)]
		public FString Help;

		[FieldOffset(32)]
		public byte Command;

		[FieldOffset(72)]
		public uint Flags;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __RegisterConsoleCommandWithArgs_FunctionParams
	{
		[FieldOffset(0)]
		public FString Name;

		[FieldOffset(16)]
		public FString Help;

		[FieldOffset(32)]
		public byte Command;

		[FieldOffset(72)]
		public uint Flags;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __RegisterConsoleCommand_FunctionParams
	{
		[FieldOffset(0)]
		public FString Name;

		[FieldOffset(16)]
		public FString Help;

		[FieldOffset(32)]
		public byte Command;

		[FieldOffset(72)]
		public uint Flags;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __RegisterConsoleBoolVariable_FunctionParams
	{
		[FieldOffset(0)]
		public FString Name;

		[FieldOffset(16)]
		public bool DefaultValue;

		[FieldOffset(24)]
		public FString Help;

		[FieldOffset(40)]
		public uint Flags;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __GetConsoleStringVariable_FunctionParams
	{
		[FieldOffset(0)]
		public FString Name;

		[FieldOffset(16)]
		public FString Result;

		[FieldOffset(32)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetConsoleIntVariable_FunctionParams
	{
		[FieldOffset(0)]
		public FString Name;

		[FieldOffset(16)]
		public int Result;

		[FieldOffset(20)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetConsoleFloatVariable_FunctionParams
	{
		[FieldOffset(0)]
		public FString Name;

		[FieldOffset(16)]
		public float Result;

		[FieldOffset(20)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetConsoleBoolVariable_FunctionParams
	{
		[FieldOffset(0)]
		public FString Name;

		[FieldOffset(16)]
		public bool Result;

		[FieldOffset(17)]
		public bool __Result;
	}

	public new const string __ObjectPath = "/Script/Sharphereal.ConsoleCommandBPL";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __UnregisterConsoleObject_NativeFunctionPtr;

	private static nint __SetConsoleStringVariable_NativeFunctionPtr;

	private static nint __SetConsoleIntVariable_NativeFunctionPtr;

	private static nint __SetConsoleFloatVariable_NativeFunctionPtr;

	private static nint __SetConsoleBoolVariable_NativeFunctionPtr;

	private static nint __RegisterConsoleStringVariable_NativeFunctionPtr;

	private static nint __RegisterConsoleIntVariable_NativeFunctionPtr;

	private static nint __RegisterConsoleFloatVariable_NativeFunctionPtr;

	private static nint __RegisterConsoleCommandWithWorldAndArgs_NativeFunctionPtr;

	private static nint __RegisterConsoleCommandWithWorld_NativeFunctionPtr;

	private static nint __RegisterConsoleCommandWithArgs_NativeFunctionPtr;

	private static nint __RegisterConsoleCommand_NativeFunctionPtr;

	private static nint __RegisterConsoleBoolVariable_NativeFunctionPtr;

	private static nint __GetConsoleStringVariable_NativeFunctionPtr;

	private static nint __GetConsoleIntVariable_NativeFunctionPtr;

	private static nint __GetConsoleFloatVariable_NativeFunctionPtr;

	private static nint __GetConsoleBoolVariable_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UConsoleCommandBPL()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UConsoleCommandBPL(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe static void UnregisterConsoleObject(string Name)
	{
		__UnregisterConsoleObject_FunctionParams* ptr = (__UnregisterConsoleObject_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__UnregisterConsoleObject_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->Name, Name);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __UnregisterConsoleObject_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__UnregisterConsoleObject_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static bool SetConsoleStringVariable(string Name, string Value, uint Flags)
	{
		__SetConsoleStringVariable_FunctionParams* ptr = (__SetConsoleStringVariable_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetConsoleStringVariable_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->Name, Name);
		FString.CopyFrom(&ptr->Value, Value);
		ptr->Flags = Flags;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetConsoleStringVariable_NativeFunctionPtr, ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__SetConsoleStringVariable_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static bool SetConsoleIntVariable(string Name, int Value, uint Flags)
	{
		__SetConsoleIntVariable_FunctionParams* ptr = (__SetConsoleIntVariable_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetConsoleIntVariable_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->Name, Name);
		ptr->Value = Value;
		ptr->Flags = Flags;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetConsoleIntVariable_NativeFunctionPtr, ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__SetConsoleIntVariable_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static bool SetConsoleFloatVariable(string Name, float Value, uint Flags)
	{
		__SetConsoleFloatVariable_FunctionParams* ptr = (__SetConsoleFloatVariable_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetConsoleFloatVariable_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->Name, Name);
		ptr->Value = Value;
		ptr->Flags = Flags;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetConsoleFloatVariable_NativeFunctionPtr, ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__SetConsoleFloatVariable_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static bool SetConsoleBoolVariable(string Name, bool Value, uint Flags)
	{
		__SetConsoleBoolVariable_FunctionParams* ptr = (__SetConsoleBoolVariable_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetConsoleBoolVariable_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->Name, Name);
		ptr->Value = Value;
		ptr->Flags = Flags;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetConsoleBoolVariable_NativeFunctionPtr, ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__SetConsoleBoolVariable_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static void RegisterConsoleStringVariable(string Name, string DefaultValue, string Help, uint Flags)
	{
		__RegisterConsoleStringVariable_FunctionParams* ptr = (__RegisterConsoleStringVariable_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__RegisterConsoleStringVariable_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->Name, Name);
		FString.CopyFrom(&ptr->DefaultValue, DefaultValue);
		FString.CopyFrom(&ptr->Help, Help);
		ptr->Flags = Flags;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __RegisterConsoleStringVariable_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__RegisterConsoleStringVariable_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void RegisterConsoleIntVariable(string Name, int DefaultValue, string Help, uint Flags)
	{
		__RegisterConsoleIntVariable_FunctionParams* ptr = (__RegisterConsoleIntVariable_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__RegisterConsoleIntVariable_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->Name, Name);
		ptr->DefaultValue = DefaultValue;
		FString.CopyFrom(&ptr->Help, Help);
		ptr->Flags = Flags;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __RegisterConsoleIntVariable_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__RegisterConsoleIntVariable_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void RegisterConsoleFloatVariable(string Name, float DefaultValue, string Help, uint Flags)
	{
		__RegisterConsoleFloatVariable_FunctionParams* ptr = (__RegisterConsoleFloatVariable_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__RegisterConsoleFloatVariable_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->Name, Name);
		ptr->DefaultValue = DefaultValue;
		FString.CopyFrom(&ptr->Help, Help);
		ptr->Flags = Flags;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __RegisterConsoleFloatVariable_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__RegisterConsoleFloatVariable_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void RegisterConsoleCommandWithWorldAndArgs(string Name, string Help, in FSharpherealConsoleCommandWithWorldAndArgsDelegate? Command, uint Flags)
	{
		__RegisterConsoleCommandWithWorldAndArgs_FunctionParams* ptr = (__RegisterConsoleCommandWithWorldAndArgs_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__RegisterConsoleCommandWithWorldAndArgs_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->Name, Name);
		FString.CopyFrom(&ptr->Help, Help);
		FScriptDelegate.NativeCopy((nint)(&ptr->Command), Command?.NativePtr ?? 0);
		ptr->Flags = Flags;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __RegisterConsoleCommandWithWorldAndArgs_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__RegisterConsoleCommandWithWorldAndArgs_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void RegisterConsoleCommandWithWorld(string Name, string Help, in FSharpherealConsoleCommandWithWorldDelegate? Command, uint Flags)
	{
		__RegisterConsoleCommandWithWorld_FunctionParams* ptr = (__RegisterConsoleCommandWithWorld_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__RegisterConsoleCommandWithWorld_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->Name, Name);
		FString.CopyFrom(&ptr->Help, Help);
		FScriptDelegate.NativeCopy((nint)(&ptr->Command), Command?.NativePtr ?? 0);
		ptr->Flags = Flags;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __RegisterConsoleCommandWithWorld_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__RegisterConsoleCommandWithWorld_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void RegisterConsoleCommandWithArgs(string Name, string Help, in FSharpherealConsoleCommandWithArgsDelegate? Command, uint Flags)
	{
		__RegisterConsoleCommandWithArgs_FunctionParams* ptr = (__RegisterConsoleCommandWithArgs_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__RegisterConsoleCommandWithArgs_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->Name, Name);
		FString.CopyFrom(&ptr->Help, Help);
		FScriptDelegate.NativeCopy((nint)(&ptr->Command), Command?.NativePtr ?? 0);
		ptr->Flags = Flags;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __RegisterConsoleCommandWithArgs_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__RegisterConsoleCommandWithArgs_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void RegisterConsoleCommand(string Name, string Help, in FSharpherealConsoleCommandDelegate? Command, uint Flags)
	{
		__RegisterConsoleCommand_FunctionParams* ptr = (__RegisterConsoleCommand_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__RegisterConsoleCommand_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->Name, Name);
		FString.CopyFrom(&ptr->Help, Help);
		FScriptDelegate.NativeCopy((nint)(&ptr->Command), Command?.NativePtr ?? 0);
		ptr->Flags = Flags;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __RegisterConsoleCommand_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__RegisterConsoleCommand_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void RegisterConsoleBoolVariable(string Name, bool DefaultValue, string Help, uint Flags)
	{
		__RegisterConsoleBoolVariable_FunctionParams* ptr = (__RegisterConsoleBoolVariable_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__RegisterConsoleBoolVariable_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->Name, Name);
		ptr->DefaultValue = DefaultValue;
		FString.CopyFrom(&ptr->Help, Help);
		ptr->Flags = Flags;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __RegisterConsoleBoolVariable_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__RegisterConsoleBoolVariable_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static bool GetConsoleStringVariable(string Name, ref string Result)
	{
		__GetConsoleStringVariable_FunctionParams* ptr = (__GetConsoleStringVariable_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetConsoleStringVariable_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->Name, Name);
		FString.CopyFrom(&ptr->Result, Result);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetConsoleStringVariable_NativeFunctionPtr, ptr);
		Result = FString.ToString(&ptr->Result);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__GetConsoleStringVariable_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static bool GetConsoleIntVariable(string Name, ref int Result)
	{
		__GetConsoleIntVariable_FunctionParams* ptr = (__GetConsoleIntVariable_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetConsoleIntVariable_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->Name, Name);
		ptr->Result = Result;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetConsoleIntVariable_NativeFunctionPtr, ptr);
		Result = ptr->Result;
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__GetConsoleIntVariable_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static bool GetConsoleFloatVariable(string Name, ref float Result)
	{
		__GetConsoleFloatVariable_FunctionParams* ptr = (__GetConsoleFloatVariable_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetConsoleFloatVariable_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->Name, Name);
		ptr->Result = Result;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetConsoleFloatVariable_NativeFunctionPtr, ptr);
		Result = ptr->Result;
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__GetConsoleFloatVariable_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static bool GetConsoleBoolVariable(string Name, ref bool Result)
	{
		__GetConsoleBoolVariable_FunctionParams* ptr = (__GetConsoleBoolVariable_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetConsoleBoolVariable_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->Name, Name);
		ptr->Result = Result;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetConsoleBoolVariable_NativeFunctionPtr, ptr);
		Result = ptr->Result;
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__GetConsoleBoolVariable_NativeFunctionPtr, ptr);
		return _Result;
	}

	static UConsoleCommandBPL()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Sharphereal.ConsoleCommandBPL");
	}

	protected UConsoleCommandBPL(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
