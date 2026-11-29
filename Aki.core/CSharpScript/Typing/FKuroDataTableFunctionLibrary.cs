using System.Runtime.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Typing;

public class FKuroDataTableFunctionLibrary
{
	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern nint GetDataTableAllRowNames(UDataTable Table);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern nint GetDataTableRowFromName(UDataTable Table, string RowName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern nint[] GetDataTableAllRows(UDataTable Table);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void GetDataTableAllRowWithKeys(UDataTable Table, ref nint OutRowNames, ref nint[] OutRows);
}
