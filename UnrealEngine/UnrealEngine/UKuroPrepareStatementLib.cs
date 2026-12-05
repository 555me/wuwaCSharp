using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSqliteBpLib.KuroPrepareStatementLib")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroPrepareStatementLib : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSqliteBpLib.KuroPrepareStatementLib";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroPrepareStatementLib()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroPrepareStatementLib(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int Step(int InId);

	public unsafe static bool SetBindingValueString(int InId, int InBindingIndex, string InValue)
	{
		FString InValue2 = FString.AllocTemp(InValue);
		bool result = __SetBindingValueString_Internal(InId, InBindingIndex, in InValue2);
		FString.NativeDestruct(&InValue2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool SetBindingValueInt(int InId, int InBindingIndex, int InValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool SetBindingValueFloat64(int InId, int InBindingIndex, double InValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool SetBindingValueFloat(int InId, int InBindingIndex, float InValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool SetBindingValueBool(int InId, int InBindingIndex, bool InValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool SetBindingValueBigInt(int InId, int InBindingIndex, long InValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool Reset(int InId);

	public unsafe static int GetOrCreateStatement(in FName InDbPath, string InCommand)
	{
		FString InCommand2 = FString.AllocTemp(InCommand);
		fixed (FName* ptr = &InDbPath)
		{
			void* ptr2 = ptr;
			int result = __GetOrCreateStatement_Internal(in InDbPath, in InCommand2);
			FString.NativeDestruct(&InCommand2);
			return result;
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool GetColumnValueInt32(int InId, int InColumnIndex, ref int OutValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool GetColumnValueBytes(int InId, int InColumnIndex, ref FArrayBuffer OutValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void DestroyStatement(int InId);

	public unsafe static int CreateStatement(in FName InDbPath, string InCommand)
	{
		FString InCommand2 = FString.AllocTemp(InCommand);
		fixed (FName* ptr = &InDbPath)
		{
			void* ptr2 = ptr;
			int result = __CreateStatement_Internal(in InDbPath, in InCommand2);
			FString.NativeDestruct(&InCommand2);
			return result;
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void CloseConnection(int InId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void CloseAllConnection();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool ClearBindings(int InId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetBindingValueString_Internal(int InId, int InBindingIndex, in FString InValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetOrCreateStatement_Internal(in FName InDbPath, in FString InCommand);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __CreateStatement_Internal(in FName InDbPath, in FString InCommand);

	static UKuroPrepareStatementLib()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSqliteBpLib.KuroPrepareStatementLib");
	}

	protected UKuroPrepareStatementLib(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
