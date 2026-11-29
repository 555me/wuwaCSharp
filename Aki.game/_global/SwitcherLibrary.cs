using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Manager;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Utils/SwitcherLibrary.SwitcherLibrary_C")]
public class SwitcherLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetAllSwitcher_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SetSwitcher_FunctionParams
	{
		[FieldOffset(0)]
		public FString switcherName;

		[FieldOffset(16)]
		public bool value;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetSwitcher_FunctionParams
	{
		[FieldOffset(0)]
		public FString switcherName;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public bool __Result;
	}

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Utils/SwitcherLibrary.SwitcherLibrary_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static TArray<string> GetAllSwitcher()
	{
		Dictionary<string, (Func<bool> GetValue, Action<bool> SetValue)> allSwitcher = SwitcherManager.Instance.AllSwitcher;
		TArray<string> val = new TArray<string>();
		foreach (KeyValuePair<string, (Func<bool>, Action<bool>)> item in allSwitcher)
		{
			val.Add(item.Key);
		}
		return val;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetSwitcher(string switcherName, bool value)
	{
		if (SwitcherManager.Instance.AllSwitcher.TryGetValue(switcherName, out (Func<bool>, Action<bool>) value2))
		{
			value2.Item2(value);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool GetSwitcher(string switcherName)
	{
		if (SwitcherManager.Instance.AllSwitcher.TryGetValue(switcherName, out (Func<bool>, Action<bool>) value))
		{
			return value.Item1();
		}
		return false;
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Utils/SwitcherLibrary.SwitcherLibrary_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public SwitcherLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public SwitcherLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected SwitcherLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe static void __CPPCALL_GetAllSwitcher_Implementation(__GetAllSwitcher_FunctionParams* __Params)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		TArray<string> allSwitcher = GetAllSwitcher();
		if (allSwitcher != null)
		{
			((UnrealProxyObject)allSwitcher).CopyTo((nint)(&__Params->__Result), default(UScriptStructStackOnlyPtr));
		}
	}

	protected unsafe static void __CPPCALL_SetSwitcher_Implementation(__SetSwitcher_FunctionParams* __Params)
	{
		SetSwitcher(FString.ToString((void*)(&__Params->switcherName)), __Params->value);
	}

	protected unsafe static void __CPPCALL_GetSwitcher_Implementation(__GetSwitcher_FunctionParams* __Params)
	{
		string switcherName = FString.ToString((void*)(&__Params->switcherName));
		__Params->__Result = GetSwitcher(switcherName);
	}
}
