#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SharpherealTest.TestClass_UFunction_Direct_String")]
[UnrealStructLayout(472, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 472)]
public class UTestClass_UFunction_Direct_String : UObject, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetTextArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte InTextArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SetText_FunctionParams
	{
		[FieldOffset(0)]
		public byte InText;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __SetStringSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte InStringSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __SetStringMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte InStringMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetStringArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte InStringArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetString_FunctionParams
	{
		[FieldOffset(0)]
		public FString InString;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __SetNameSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte InNameSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __SetNameMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte InNameMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetNameArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte InNameArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __SetName_FunctionParams
	{
		[FieldOffset(0)]
		public FName InName;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OutTextArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutTextArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __OutText_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutText;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __OutStringSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutStringSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __OutStringMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutStringMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OutStringArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutStringArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OutString_FunctionParams
	{
		[FieldOffset(0)]
		public FString OutString;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __OutNameSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutNameSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __OutNameMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutNameMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OutNameArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutNameArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __OutName_FunctionParams
	{
		[FieldOffset(0)]
		public FName OutName;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InTextArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte InTextArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __InText_FunctionParams
	{
		[FieldOffset(0)]
		public byte InText;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __InStringSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte InStringSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __InStringMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte InStringMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InStringArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte InStringArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InString_FunctionParams
	{
		[FieldOffset(0)]
		public FString InString;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __InNameSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte InNameSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __InNameMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte InNameMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InNameArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte InNameArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __InName_FunctionParams
	{
		[FieldOffset(0)]
		public FName InName;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetTextArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetText_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __GetStringSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __GetStringMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetStringArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetString_FunctionParams
	{
		[FieldOffset(0)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __GetNameSet_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __GetNameMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetNameArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __GetName_FunctionParams
	{
		[FieldOffset(0)]
		public FName __Result;
	}

	public new const string __ObjectPath = "/Script/SharpherealTest.TestClass_UFunction_Direct_String";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_String;

	internal static int __PropertyOffset_StringArray;

	private TArray<string>? _StringArray;

	internal static int __PropertyOffset_StringSet;

	private TSet<string>? _StringSet;

	internal static int __PropertyOffset_StringMap;

	private TMap<string, int>? _StringMap;

	internal static int __PropertyOffset_Name;

	internal static int __PropertyOffset_NameArray;

	private TArray<FName>? _NameArray;

	internal static int __PropertyOffset_NameSet;

	private TSet<FName>? _NameSet;

	internal static int __PropertyOffset_NameMap;

	private TMap<FName, int>? _NameMap;

	internal static int __PropertyOffset_Text;

	private FText? _Text;

	internal static int __PropertyOffset_TextArray;

	private TArray<FText>? _TextArray;

	private static nint __SetTextArray_NativeFunctionPtr;

	private static nint __SetText_NativeFunctionPtr;

	private static nint __SetStringSet_NativeFunctionPtr;

	private static nint __SetStringMap_NativeFunctionPtr;

	private static nint __SetStringArray_NativeFunctionPtr;

	private static nint __SetString_NativeFunctionPtr;

	private static nint __SetNameSet_NativeFunctionPtr;

	private static nint __SetNameMap_NativeFunctionPtr;

	private static nint __SetNameArray_NativeFunctionPtr;

	private static nint __SetName_NativeFunctionPtr;

	private static nint __OutTextArray_NativeFunctionPtr;

	private static nint __OutText_NativeFunctionPtr;

	private static nint __OutStringSet_NativeFunctionPtr;

	private static nint __OutStringMap_NativeFunctionPtr;

	private static nint __OutStringArray_NativeFunctionPtr;

	private static nint __OutString_NativeFunctionPtr;

	private static nint __OutNameSet_NativeFunctionPtr;

	private static nint __OutNameMap_NativeFunctionPtr;

	private static nint __OutNameArray_NativeFunctionPtr;

	private static nint __OutName_NativeFunctionPtr;

	private static nint __InTextArray_NativeFunctionPtr;

	private static nint __InText_NativeFunctionPtr;

	private static nint __InStringSet_NativeFunctionPtr;

	private static nint __InStringMap_NativeFunctionPtr;

	private static nint __InStringArray_NativeFunctionPtr;

	private static nint __InString_NativeFunctionPtr;

	private static nint __InNameSet_NativeFunctionPtr;

	private static nint __InNameMap_NativeFunctionPtr;

	private static nint __InNameArray_NativeFunctionPtr;

	private static nint __InName_NativeFunctionPtr;

	private static nint __GetTextArray_NativeFunctionPtr;

	private static nint __GetText_NativeFunctionPtr;

	private static nint __GetStringSet_NativeFunctionPtr;

	private static nint __GetStringMap_NativeFunctionPtr;

	private static nint __GetStringArray_NativeFunctionPtr;

	private static nint __GetString_NativeFunctionPtr;

	private static nint __GetNameSet_NativeFunctionPtr;

	private static nint __GetNameMap_NativeFunctionPtr;

	private static nint __GetNameArray_NativeFunctionPtr;

	private static nint __GetName_NativeFunctionPtr;

	public unsafe string String
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_String));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_String), value);
		}
	}

	public TArray<string> StringArray
	{
		get
		{
			FastCheckIsValid();
			return _StringArray ?? (_StringArray = new TArray<string>(NativePtr + __PropertyOffset_StringArray, this));
		}
		set
		{
			StringArray.CopyAssign(value);
		}
	}

	public TSet<string> StringSet
	{
		get
		{
			FastCheckIsValid();
			return _StringSet ?? (_StringSet = new TSet<string>(NativePtr + __PropertyOffset_StringSet, this));
		}
		set
		{
			StringSet.CopyAssign(value);
		}
	}

	public TMap<string, int> StringMap
	{
		get
		{
			FastCheckIsValid();
			return _StringMap ?? (_StringMap = new TMap<string, int>(NativePtr + __PropertyOffset_StringMap, this));
		}
		set
		{
			StringMap.CopyAssign(value);
		}
	}

	public unsafe FName Name
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_Name);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_Name) = value;
		}
	}

	public TArray<FName> NameArray
	{
		get
		{
			FastCheckIsValid();
			return _NameArray ?? (_NameArray = new TArray<FName>(NativePtr + __PropertyOffset_NameArray, this));
		}
		set
		{
			NameArray.CopyAssign(value);
		}
	}

	public TSet<FName> NameSet
	{
		get
		{
			FastCheckIsValid();
			return _NameSet ?? (_NameSet = new TSet<FName>(NativePtr + __PropertyOffset_NameSet, this));
		}
		set
		{
			NameSet.CopyAssign(value);
		}
	}

	public TMap<FName, int> NameMap
	{
		get
		{
			FastCheckIsValid();
			return _NameMap ?? (_NameMap = new TMap<FName, int>(NativePtr + __PropertyOffset_NameMap, this));
		}
		set
		{
			NameMap.CopyAssign(value);
		}
	}

	public unsafe FText Text
	{
		get
		{
			FastCheckIsValid();
			return _Text ?? (_Text = new FText(NativePtr + __PropertyOffset_Text, this));
		}
		set
		{
			FText.NativeCopy((void*)(NativePtr + __PropertyOffset_Text), (void*)value.NativePtr);
		}
	}

	public TArray<FText> TextArray
	{
		get
		{
			FastCheckIsValid();
			return _TextArray ?? (_TextArray = new TArray<FText>(NativePtr + __PropertyOffset_TextArray, this));
		}
		set
		{
			TextArray.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UTestClass_UFunction_Direct_String()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UTestClass_UFunction_Direct_String(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe void SetTextArray(TArray<FText>? InTextArray)
	{
		__SetTextArray_FunctionParams* ptr = (__SetTextArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetTextArray_NativeFunctionPtr, ptr);
		InTextArray?.CopyTo((nint)(&ptr->InTextArray));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetTextArray_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetTextArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetText(FText InText)
	{
		__SetText_FunctionParams* ptr = (__SetText_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetText_NativeFunctionPtr, ptr);
		FText.NativeCopy(&ptr->InText, (void*)InText.NativePtr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetText_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetText_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetStringSet(TSet<string>? InStringSet)
	{
		__SetStringSet_FunctionParams* ptr = (__SetStringSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetStringSet_NativeFunctionPtr, ptr);
		InStringSet?.CopyTo((nint)(&ptr->InStringSet));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetStringSet_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetStringSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetStringMap(TMap<string, int>? InStringMap)
	{
		__SetStringMap_FunctionParams* ptr = (__SetStringMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetStringMap_NativeFunctionPtr, ptr);
		InStringMap?.CopyTo((nint)(&ptr->InStringMap));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetStringMap_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetStringMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetStringArray(TArray<string>? InStringArray)
	{
		__SetStringArray_FunctionParams* ptr = (__SetStringArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetStringArray_NativeFunctionPtr, ptr);
		InStringArray?.CopyTo((nint)(&ptr->InStringArray));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetStringArray_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetStringArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetString(string InString)
	{
		__SetString_FunctionParams* ptr = (__SetString_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetString_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->InString, InString);
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetString_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetString_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetNameSet(TSet<FName>? InNameSet)
	{
		__SetNameSet_FunctionParams* ptr = (__SetNameSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetNameSet_NativeFunctionPtr, ptr);
		InNameSet?.CopyTo((nint)(&ptr->InNameSet));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetNameSet_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetNameSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetNameMap(TMap<FName, int>? InNameMap)
	{
		__SetNameMap_FunctionParams* ptr = (__SetNameMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetNameMap_NativeFunctionPtr, ptr);
		InNameMap?.CopyTo((nint)(&ptr->InNameMap));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetNameMap_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetNameMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetNameArray(TArray<FName>? InNameArray)
	{
		__SetNameArray_FunctionParams* ptr = (__SetNameArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetNameArray_NativeFunctionPtr, ptr);
		InNameArray?.CopyTo((nint)(&ptr->InNameArray));
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetNameArray_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetNameArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetName(FName InName)
	{
		__SetName_FunctionParams* ptr = (__SetName_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetName_NativeFunctionPtr, ptr);
		ptr->InName = InName;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetName_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutTextArray(ref TArray<FText>? OutTextArray)
	{
		__OutTextArray_FunctionParams* ptr = (__OutTextArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutTextArray_NativeFunctionPtr, ptr);
		TArray<FText>? obj = OutTextArray;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutTextArray));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutTextArray_NativeFunctionPtr, ptr);
		OutTextArray?.MoveAssign((nint)(&ptr->OutTextArray));
		UnrealReflectionUtils.DestroyStruct(__OutTextArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutText(ref FText OutText)
	{
		__OutText_FunctionParams* ptr = (__OutText_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutText_NativeFunctionPtr, ptr);
		FText.NativeMove(&ptr->OutText, (void*)OutText.NativePtr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutText_NativeFunctionPtr, ptr);
		FText.NativeMove((void*)OutText.NativePtr, &ptr->OutText);
		UnrealReflectionUtils.DestroyStruct(__OutText_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutStringSet(ref TSet<string>? OutStringSet)
	{
		__OutStringSet_FunctionParams* ptr = (__OutStringSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutStringSet_NativeFunctionPtr, ptr);
		TSet<string>? obj = OutStringSet;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutStringSet));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutStringSet_NativeFunctionPtr, ptr);
		OutStringSet?.MoveAssign((nint)(&ptr->OutStringSet));
		UnrealReflectionUtils.DestroyStruct(__OutStringSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutStringMap(ref TMap<string, int>? OutStringMap)
	{
		__OutStringMap_FunctionParams* ptr = (__OutStringMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutStringMap_NativeFunctionPtr, ptr);
		TMap<string, int>? obj = OutStringMap;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutStringMap));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutStringMap_NativeFunctionPtr, ptr);
		OutStringMap?.MoveAssign((nint)(&ptr->OutStringMap));
		UnrealReflectionUtils.DestroyStruct(__OutStringMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutStringArray(ref TArray<string>? OutStringArray)
	{
		__OutStringArray_FunctionParams* ptr = (__OutStringArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutStringArray_NativeFunctionPtr, ptr);
		TArray<string>? obj = OutStringArray;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutStringArray));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutStringArray_NativeFunctionPtr, ptr);
		OutStringArray?.MoveAssign((nint)(&ptr->OutStringArray));
		UnrealReflectionUtils.DestroyStruct(__OutStringArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutString(ref string OutString)
	{
		__OutString_FunctionParams* ptr = (__OutString_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutString_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->OutString, OutString);
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutString_NativeFunctionPtr, ptr);
		OutString = FString.ToString(&ptr->OutString);
		UnrealReflectionUtils.DestroyStruct(__OutString_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutNameSet(ref TSet<FName>? OutNameSet)
	{
		__OutNameSet_FunctionParams* ptr = (__OutNameSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutNameSet_NativeFunctionPtr, ptr);
		TSet<FName>? obj = OutNameSet;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutNameSet));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutNameSet_NativeFunctionPtr, ptr);
		OutNameSet?.MoveAssign((nint)(&ptr->OutNameSet));
		UnrealReflectionUtils.DestroyStruct(__OutNameSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutNameMap(ref TMap<FName, int>? OutNameMap)
	{
		__OutNameMap_FunctionParams* ptr = (__OutNameMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutNameMap_NativeFunctionPtr, ptr);
		TMap<FName, int>? obj = OutNameMap;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutNameMap));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutNameMap_NativeFunctionPtr, ptr);
		OutNameMap?.MoveAssign((nint)(&ptr->OutNameMap));
		UnrealReflectionUtils.DestroyStruct(__OutNameMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutNameArray(ref TArray<FName>? OutNameArray)
	{
		__OutNameArray_FunctionParams* ptr = (__OutNameArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutNameArray_NativeFunctionPtr, ptr);
		TArray<FName>? obj = OutNameArray;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutNameArray));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutNameArray_NativeFunctionPtr, ptr);
		OutNameArray?.MoveAssign((nint)(&ptr->OutNameArray));
		UnrealReflectionUtils.DestroyStruct(__OutNameArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OutName(ref FName OutName)
	{
		__OutName_FunctionParams* ptr = (__OutName_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OutName_NativeFunctionPtr, ptr);
		ptr->OutName = OutName;
		UnrealReflectionUtils.CallUFunction(NativePtr, __OutName_NativeFunctionPtr, ptr);
		OutName = ptr->OutName;
	}

	[SkipLocalsInit]
	public unsafe void InTextArray(in TArray<FText>? InTextArray)
	{
		__InTextArray_FunctionParams* ptr = (__InTextArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InTextArray_NativeFunctionPtr, ptr);
		TArray<FText>? obj = InTextArray;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InTextArray));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InTextArray_NativeFunctionPtr, ptr);
		InTextArray?.MoveAssign((nint)(&ptr->InTextArray));
		UnrealReflectionUtils.DestroyStruct(__InTextArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InText(in FText InText)
	{
		__InText_FunctionParams* ptr = (__InText_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InText_NativeFunctionPtr, ptr);
		FText.NativeMove(&ptr->InText, (void*)InText.NativePtr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __InText_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__InText_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InStringSet(in TSet<string>? InStringSet)
	{
		__InStringSet_FunctionParams* ptr = (__InStringSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InStringSet_NativeFunctionPtr, ptr);
		TSet<string>? obj = InStringSet;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InStringSet));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InStringSet_NativeFunctionPtr, ptr);
		InStringSet?.MoveAssign((nint)(&ptr->InStringSet));
		UnrealReflectionUtils.DestroyStruct(__InStringSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InStringMap(in TMap<string, int>? InStringMap)
	{
		__InStringMap_FunctionParams* ptr = (__InStringMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InStringMap_NativeFunctionPtr, ptr);
		TMap<string, int>? obj = InStringMap;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InStringMap));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InStringMap_NativeFunctionPtr, ptr);
		InStringMap?.MoveAssign((nint)(&ptr->InStringMap));
		UnrealReflectionUtils.DestroyStruct(__InStringMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InStringArray(in TArray<string>? InStringArray)
	{
		__InStringArray_FunctionParams* ptr = (__InStringArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InStringArray_NativeFunctionPtr, ptr);
		TArray<string>? obj = InStringArray;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InStringArray));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InStringArray_NativeFunctionPtr, ptr);
		InStringArray?.MoveAssign((nint)(&ptr->InStringArray));
		UnrealReflectionUtils.DestroyStruct(__InStringArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InString(in string InString)
	{
		__InString_FunctionParams* ptr = (__InString_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InString_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->InString, InString);
		UnrealReflectionUtils.CallUFunction(NativePtr, __InString_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__InString_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InNameSet(in TSet<FName>? InNameSet)
	{
		__InNameSet_FunctionParams* ptr = (__InNameSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InNameSet_NativeFunctionPtr, ptr);
		TSet<FName>? obj = InNameSet;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InNameSet));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InNameSet_NativeFunctionPtr, ptr);
		InNameSet?.MoveAssign((nint)(&ptr->InNameSet));
		UnrealReflectionUtils.DestroyStruct(__InNameSet_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InNameMap(in TMap<FName, int>? InNameMap)
	{
		__InNameMap_FunctionParams* ptr = (__InNameMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InNameMap_NativeFunctionPtr, ptr);
		TMap<FName, int>? obj = InNameMap;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InNameMap));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InNameMap_NativeFunctionPtr, ptr);
		InNameMap?.MoveAssign((nint)(&ptr->InNameMap));
		UnrealReflectionUtils.DestroyStruct(__InNameMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InNameArray(in TArray<FName>? InNameArray)
	{
		__InNameArray_FunctionParams* ptr = (__InNameArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InNameArray_NativeFunctionPtr, ptr);
		TArray<FName>? obj = InNameArray;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InNameArray));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __InNameArray_NativeFunctionPtr, ptr);
		InNameArray?.MoveAssign((nint)(&ptr->InNameArray));
		UnrealReflectionUtils.DestroyStruct(__InNameArray_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void InName(in FName InName)
	{
		__InName_FunctionParams* ptr = (__InName_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InName_NativeFunctionPtr, ptr);
		ptr->InName = InName;
		UnrealReflectionUtils.CallUFunction(NativePtr, __InName_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe TArray<FText> GetTextArray()
	{
		__GetTextArray_FunctionParams* ptr = (__GetTextArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetTextArray_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetTextArray_NativeFunctionPtr, ptr);
		TArray<FText> result = new TArray<FText>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetTextArray_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe FText GetText()
	{
		__GetText_FunctionParams* ptr = (__GetText_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetText_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetText_NativeFunctionPtr, ptr);
		FText result = new FText((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetText_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TSet<string> GetStringSet()
	{
		__GetStringSet_FunctionParams* ptr = (__GetStringSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetStringSet_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetStringSet_NativeFunctionPtr, ptr);
		TSet<string> result = new TSet<string>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetStringSet_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TMap<string, int> GetStringMap()
	{
		__GetStringMap_FunctionParams* ptr = (__GetStringMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetStringMap_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetStringMap_NativeFunctionPtr, ptr);
		TMap<string, int> result = new TMap<string, int>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetStringMap_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TArray<string> GetStringArray()
	{
		__GetStringArray_FunctionParams* ptr = (__GetStringArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetStringArray_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetStringArray_NativeFunctionPtr, ptr);
		TArray<string> result = new TArray<string>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetStringArray_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe string GetString()
	{
		__GetString_FunctionParams* ptr = (__GetString_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetString_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetString_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetString_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TSet<FName> GetNameSet()
	{
		__GetNameSet_FunctionParams* ptr = (__GetNameSet_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetNameSet_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetNameSet_NativeFunctionPtr, ptr);
		TSet<FName> result = new TSet<FName>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetNameSet_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TMap<FName, int> GetNameMap()
	{
		__GetNameMap_FunctionParams* ptr = (__GetNameMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetNameMap_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetNameMap_NativeFunctionPtr, ptr);
		TMap<FName, int> result = new TMap<FName, int>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetNameMap_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TArray<FName> GetNameArray()
	{
		__GetNameArray_FunctionParams* ptr = (__GetNameArray_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetNameArray_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetNameArray_NativeFunctionPtr, ptr);
		TArray<FName> result = new TArray<FName>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetNameArray_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public new unsafe FName GetName()
	{
		__GetName_FunctionParams* ptr = (__GetName_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetName_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetName_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	static UTestClass_UFunction_Direct_String()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/SharpherealTest.TestClass_UFunction_Direct_String");
	}

	protected UTestClass_UFunction_Direct_String(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
