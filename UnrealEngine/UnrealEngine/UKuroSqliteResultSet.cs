#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSqliteBpLib.KuroSqliteResultSet")]
[UnrealStructLayout(120, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 120)]
public class UKuroSqliteResultSet : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSqliteBpLib.KuroSqliteResultSet";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_QueriedCallback;

	private FQueriedCallback? _QueriedCallback;

	public FQueriedCallback QueriedCallback
	{
		get
		{
			FastCheckIsValid();
			return _QueriedCallback ?? (_QueriedCallback = new FQueriedCallback(NativePtr + __PropertyOffset_QueriedCallback, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_QueriedCallback, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroSqliteResultSet()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroSqliteResultSet(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void Release()
	{
		__Release_Internal(NativePtr);
	}

	public bool MoveToNext()
	{
		return __MoveToNext_Internal(NativePtr);
	}

	public bool HasValue()
	{
		return __HasValue_Internal(NativePtr);
	}

	public unsafe bool GetString(string Column, ref string Value)
	{
		FString Column2 = FString.AllocTemp(Column);
		FString Value2 = FString.AllocTemp(Value);
		bool result = __GetString_Internal(NativePtr, in Column2, ref Value2);
		FString.NativeDestruct(&Column2);
		Value = FString.ToString(in Value2);
		FString.NativeDestruct(&Value2);
		return result;
	}

	public unsafe bool GetInt(string Column, ref int Value)
	{
		FString Column2 = FString.AllocTemp(Column);
		fixed (int* ptr = &Value)
		{
			void* ptr2 = ptr;
			bool result = __GetInt_Internal(NativePtr, in Column2, ref Value);
			FString.NativeDestruct(&Column2);
			return result;
		}
	}

	public unsafe bool GetFloat(string Column, ref float Value)
	{
		FString Column2 = FString.AllocTemp(Column);
		fixed (float* ptr = &Value)
		{
			void* ptr2 = ptr;
			bool result = __GetFloat_Internal(NativePtr, in Column2, ref Value);
			FString.NativeDestruct(&Column2);
			return result;
		}
	}

	public unsafe bool GetBytes(string Column, ref FArrayBuffer Value)
	{
		FString Column2 = FString.AllocTemp(Column);
		fixed (FArrayBuffer* ptr = &Value)
		{
			void* ptr2 = ptr;
			bool result = __GetBytes_Internal(NativePtr, in Column2, ref Value);
			FString.NativeDestruct(&Column2);
			return result;
		}
	}

	public unsafe bool GetBool(string Column, ref bool Value)
	{
		FString Column2 = FString.AllocTemp(Column);
		fixed (bool* ptr = &Value)
		{
			void* ptr2 = ptr;
			bool result = __GetBool_Internal(NativePtr, in Column2, ref Value);
			FString.NativeDestruct(&Column2);
			return result;
		}
	}

	public unsafe bool GetBigInt(string Column, ref long Value)
	{
		FString Column2 = FString.AllocTemp(Column);
		fixed (long* ptr = &Value)
		{
			void* ptr2 = ptr;
			bool result = __GetBigInt_Internal(NativePtr, in Column2, ref Value);
			FString.NativeDestruct(&Column2);
			return result;
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Release_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __MoveToNext_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasValue_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetString_Internal(nint @this, in FString Column, ref FString Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetInt_Internal(nint @this, in FString Column, ref int Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetFloat_Internal(nint @this, in FString Column, ref float Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetBytes_Internal(nint @this, in FString Column, ref FArrayBuffer Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetBool_Internal(nint @this, in FString Column, ref bool Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetBigInt_Internal(nint @this, in FString Column, ref long Value);

	static UKuroSqliteResultSet()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSqliteBpLib.KuroSqliteResultSet");
	}

	protected UKuroSqliteResultSet(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
