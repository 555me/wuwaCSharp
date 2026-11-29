using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSqliteBpLib.KuroSqliteLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroSqliteLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSqliteBpLib.KuroSqliteLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroSqliteLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroSqliteLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int SqliteStatusGetHighWater(int StatusOp, bool ResetHighWater = false);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int SqliteStatusGetCurrent(int StatusOp);

	public unsafe static void SetDBKey(string DBKey)
	{
		FString DBKey2 = FString.AllocTemp(DBKey);
		__SetDBKey_Internal(in DBKey2);
		FString.NativeDestruct(&DBKey2);
	}

	public unsafe static int QueryValue(string DbPath, string Sql, ref string OutValue)
	{
		FString DbPath2 = FString.AllocTemp(DbPath);
		FString Sql2 = FString.AllocTemp(Sql);
		FString OutValue2 = FString.AllocTemp(OutValue);
		int result = __QueryValue_Internal(in DbPath2, in Sql2, ref OutValue2);
		FString.NativeDestruct(&DbPath2);
		FString.NativeDestruct(&Sql2);
		OutValue = FString.ToString(in OutValue2);
		FString.NativeDestruct(&OutValue2);
		return result;
	}

	public unsafe static bool Query(string DbPath, string Sql, UKuroSqliteResultSet? ResultSet)
	{
		FString DbPath2 = FString.AllocTemp(DbPath);
		FString Sql2 = FString.AllocTemp(Sql);
		bool result = __Query_Internal(in DbPath2, in Sql2, ResultSet?.NativePtr ?? IntPtr.Zero);
		FString.NativeDestruct(&DbPath2);
		FString.NativeDestruct(&Sql2);
		return result;
	}

	public unsafe static bool OpenCreateDB(string DbPath, bool bUseThread = false)
	{
		FString DbPath2 = FString.AllocTemp(DbPath);
		bool result = __OpenCreateDB_Internal(in DbPath2, bUseThread);
		FString.NativeDestruct(&DbPath2);
		return result;
	}

	public unsafe static void ExecuteAsync(string DbPath, string Sql)
	{
		FString DbPath2 = FString.AllocTemp(DbPath);
		FString Sql2 = FString.AllocTemp(Sql);
		__ExecuteAsync_Internal(in DbPath2, in Sql2);
		FString.NativeDestruct(&DbPath2);
		FString.NativeDestruct(&Sql2);
	}

	public unsafe static bool Execute(string DbPath, string Sql)
	{
		FString DbPath2 = FString.AllocTemp(DbPath);
		FString Sql2 = FString.AllocTemp(Sql);
		bool result = __Execute_Internal(in DbPath2, in Sql2);
		FString.NativeDestruct(&DbPath2);
		FString.NativeDestruct(&Sql2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void CloseAllConnections();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDBKey_Internal(in FString DBKey);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __QueryValue_Internal(in FString DbPath, in FString Sql, ref FString OutValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Query_Internal(in FString DbPath, in FString Sql, nint ResultSet);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __OpenCreateDB_Internal(in FString DbPath, bool bUseThread);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ExecuteAsync_Internal(in FString DbPath, in FString Sql);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Execute_Internal(in FString DbPath, in FString Sql);

	static UKuroSqliteLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSqliteBpLib.KuroSqliteLibrary");
	}

	protected UKuroSqliteLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
