using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Sharphereal.ConsoleCommandBPL")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UConsoleCommandBPL : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Sharphereal.ConsoleCommandBPL";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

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

	public unsafe static void UnregisterConsoleObject(string Name)
	{
		FString Name2 = FString.AllocTemp(Name);
		__UnregisterConsoleObject_Internal(in Name2);
		FString.NativeDestruct(&Name2);
	}

	public unsafe static bool SetConsoleStringVariable(string Name, string Value, uint Flags)
	{
		FString Name2 = FString.AllocTemp(Name);
		FString Value2 = FString.AllocTemp(Value);
		bool result = __SetConsoleStringVariable_Internal(in Name2, in Value2, Flags);
		FString.NativeDestruct(&Name2);
		FString.NativeDestruct(&Value2);
		return result;
	}

	public unsafe static bool SetConsoleIntVariable(string Name, int Value, uint Flags)
	{
		FString Name2 = FString.AllocTemp(Name);
		bool result = __SetConsoleIntVariable_Internal(in Name2, Value, Flags);
		FString.NativeDestruct(&Name2);
		return result;
	}

	public unsafe static bool SetConsoleFloatVariable(string Name, float Value, uint Flags)
	{
		FString Name2 = FString.AllocTemp(Name);
		bool result = __SetConsoleFloatVariable_Internal(in Name2, Value, Flags);
		FString.NativeDestruct(&Name2);
		return result;
	}

	public unsafe static bool SetConsoleBoolVariable(string Name, bool Value, uint Flags)
	{
		FString Name2 = FString.AllocTemp(Name);
		bool result = __SetConsoleBoolVariable_Internal(in Name2, Value, Flags);
		FString.NativeDestruct(&Name2);
		return result;
	}

	public unsafe static void RegisterConsoleStringVariable(string Name, string DefaultValue, string Help, uint Flags)
	{
		FString Name2 = FString.AllocTemp(Name);
		FString DefaultValue2 = FString.AllocTemp(DefaultValue);
		FString Help2 = FString.AllocTemp(Help);
		__RegisterConsoleStringVariable_Internal(in Name2, in DefaultValue2, in Help2, Flags);
		FString.NativeDestruct(&Name2);
		FString.NativeDestruct(&DefaultValue2);
		FString.NativeDestruct(&Help2);
	}

	public unsafe static void RegisterConsoleIntVariable(string Name, int DefaultValue, string Help, uint Flags)
	{
		FString Name2 = FString.AllocTemp(Name);
		FString Help2 = FString.AllocTemp(Help);
		__RegisterConsoleIntVariable_Internal(in Name2, DefaultValue, in Help2, Flags);
		FString.NativeDestruct(&Name2);
		FString.NativeDestruct(&Help2);
	}

	public unsafe static void RegisterConsoleFloatVariable(string Name, float DefaultValue, string Help, uint Flags)
	{
		FString Name2 = FString.AllocTemp(Name);
		FString Help2 = FString.AllocTemp(Help);
		__RegisterConsoleFloatVariable_Internal(in Name2, DefaultValue, in Help2, Flags);
		FString.NativeDestruct(&Name2);
		FString.NativeDestruct(&Help2);
	}

	public unsafe static void RegisterConsoleCommandWithWorldAndArgs(string Name, string Help, in FSharpherealConsoleCommandWithWorldAndArgsDelegate? Command, uint Flags)
	{
		FString Name2 = FString.AllocTemp(Name);
		FString Help2 = FString.AllocTemp(Help);
		__RegisterConsoleCommandWithWorldAndArgs_Internal(in Name2, in Help2, Command?.NativePtr ?? 0, Flags);
		FString.NativeDestruct(&Name2);
		FString.NativeDestruct(&Help2);
	}

	public unsafe static void RegisterConsoleCommandWithWorld(string Name, string Help, in FSharpherealConsoleCommandWithWorldDelegate? Command, uint Flags)
	{
		FString Name2 = FString.AllocTemp(Name);
		FString Help2 = FString.AllocTemp(Help);
		__RegisterConsoleCommandWithWorld_Internal(in Name2, in Help2, Command?.NativePtr ?? 0, Flags);
		FString.NativeDestruct(&Name2);
		FString.NativeDestruct(&Help2);
	}

	public unsafe static void RegisterConsoleCommandWithArgs(string Name, string Help, in FSharpherealConsoleCommandWithArgsDelegate? Command, uint Flags)
	{
		FString Name2 = FString.AllocTemp(Name);
		FString Help2 = FString.AllocTemp(Help);
		__RegisterConsoleCommandWithArgs_Internal(in Name2, in Help2, Command?.NativePtr ?? 0, Flags);
		FString.NativeDestruct(&Name2);
		FString.NativeDestruct(&Help2);
	}

	public unsafe static void RegisterConsoleCommand(string Name, string Help, in FSharpherealConsoleCommandDelegate? Command, uint Flags)
	{
		FString Name2 = FString.AllocTemp(Name);
		FString Help2 = FString.AllocTemp(Help);
		__RegisterConsoleCommand_Internal(in Name2, in Help2, Command?.NativePtr ?? 0, Flags);
		FString.NativeDestruct(&Name2);
		FString.NativeDestruct(&Help2);
	}

	public unsafe static void RegisterConsoleBoolVariable(string Name, bool DefaultValue, string Help, uint Flags)
	{
		FString Name2 = FString.AllocTemp(Name);
		FString Help2 = FString.AllocTemp(Help);
		__RegisterConsoleBoolVariable_Internal(in Name2, DefaultValue, in Help2, Flags);
		FString.NativeDestruct(&Name2);
		FString.NativeDestruct(&Help2);
	}

	public unsafe static bool GetConsoleStringVariable(string Name, ref string Result)
	{
		FString Name2 = FString.AllocTemp(Name);
		FString Result2 = FString.AllocTemp(Result);
		bool result = __GetConsoleStringVariable_Internal(in Name2, ref Result2);
		FString.NativeDestruct(&Name2);
		Result = FString.ToString(in Result2);
		FString.NativeDestruct(&Result2);
		return result;
	}

	public unsafe static bool GetConsoleIntVariable(string Name, ref int Result)
	{
		FString Name2 = FString.AllocTemp(Name);
		fixed (int* ptr = &Result)
		{
			void* ptr2 = ptr;
			bool result = __GetConsoleIntVariable_Internal(in Name2, ref Result);
			FString.NativeDestruct(&Name2);
			return result;
		}
	}

	public unsafe static bool GetConsoleFloatVariable(string Name, ref float Result)
	{
		FString Name2 = FString.AllocTemp(Name);
		fixed (float* ptr = &Result)
		{
			void* ptr2 = ptr;
			bool result = __GetConsoleFloatVariable_Internal(in Name2, ref Result);
			FString.NativeDestruct(&Name2);
			return result;
		}
	}

	public unsafe static bool GetConsoleBoolVariable(string Name, ref bool Result)
	{
		FString Name2 = FString.AllocTemp(Name);
		fixed (bool* ptr = &Result)
		{
			void* ptr2 = ptr;
			bool result = __GetConsoleBoolVariable_Internal(in Name2, ref Result);
			FString.NativeDestruct(&Name2);
			return result;
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnregisterConsoleObject_Internal(in FString Name);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetConsoleStringVariable_Internal(in FString Name, in FString Value, uint Flags);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetConsoleIntVariable_Internal(in FString Name, int Value, uint Flags);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetConsoleFloatVariable_Internal(in FString Name, float Value, uint Flags);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetConsoleBoolVariable_Internal(in FString Name, bool Value, uint Flags);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterConsoleStringVariable_Internal(in FString Name, in FString DefaultValue, in FString Help, uint Flags);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterConsoleIntVariable_Internal(in FString Name, int DefaultValue, in FString Help, uint Flags);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterConsoleFloatVariable_Internal(in FString Name, float DefaultValue, in FString Help, uint Flags);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterConsoleCommandWithWorldAndArgs_Internal(in FString Name, in FString Help, nint Command, uint Flags);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterConsoleCommandWithWorld_Internal(in FString Name, in FString Help, nint Command, uint Flags);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterConsoleCommandWithArgs_Internal(in FString Name, in FString Help, nint Command, uint Flags);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterConsoleCommand_Internal(in FString Name, in FString Help, nint Command, uint Flags);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterConsoleBoolVariable_Internal(in FString Name, bool DefaultValue, in FString Help, uint Flags);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetConsoleStringVariable_Internal(in FString Name, ref FString Result);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetConsoleIntVariable_Internal(in FString Name, ref int Result);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetConsoleFloatVariable_Internal(in FString Name, ref float Result);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetConsoleBoolVariable_Internal(in FString Name, ref bool Result);

	static UConsoleCommandBPL()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Sharphereal.ConsoleCommandBPL");
	}

	protected UConsoleCommandBPL(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
