using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroCollision.KuroBodySetupLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroBodySetupLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __RemoveClearWpBodySetupBlackList_FunctionParams
	{
		[FieldOffset(0)]
		public FName StaticMeshName;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __InitClearWpBodySetupBlackList_FunctionParams
	{
		[FieldOffset(0)]
		public byte InClearWpBodySetupBlackList;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __AddClearWpBodySetupBlackList_FunctionParams
	{
		[FieldOffset(0)]
		public FName StaticMeshName;
	}

	public new const string __ObjectPath = "/Script/KuroCollision.KuroBodySetupLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __RemoveClearWpBodySetupBlackList_NativeFunctionPtr;

	private static nint __LoadClearWpBodySetupBlackList_NativeFunctionPtr;

	private static nint __InitClearWpBodySetupBlackList_NativeFunctionPtr;

	private static nint __EmptyClearWpBodySetupBlackList_NativeFunctionPtr;

	private static nint __AddClearWpBodySetupBlackList_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroBodySetupLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroBodySetupLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe static void RemoveClearWpBodySetupBlackList(in FName StaticMeshName)
	{
		__RemoveClearWpBodySetupBlackList_FunctionParams* ptr = (__RemoveClearWpBodySetupBlackList_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__RemoveClearWpBodySetupBlackList_NativeFunctionPtr, ptr);
		ptr->StaticMeshName = StaticMeshName;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __RemoveClearWpBodySetupBlackList_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void LoadClearWpBodySetupBlackList()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __LoadClearWpBodySetupBlackList_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void InitClearWpBodySetupBlackList(in TSet<FName>? InClearWpBodySetupBlackList)
	{
		__InitClearWpBodySetupBlackList_FunctionParams* ptr = (__InitClearWpBodySetupBlackList_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InitClearWpBodySetupBlackList_NativeFunctionPtr, ptr);
		TSet<FName>? obj = InClearWpBodySetupBlackList;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InClearWpBodySetupBlackList));
		}
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __InitClearWpBodySetupBlackList_NativeFunctionPtr, ptr);
		InClearWpBodySetupBlackList?.MoveAssign((nint)(&ptr->InClearWpBodySetupBlackList));
		UnrealReflectionUtils.DestroyStruct(__InitClearWpBodySetupBlackList_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void EmptyClearWpBodySetupBlackList()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __EmptyClearWpBodySetupBlackList_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void AddClearWpBodySetupBlackList(in FName StaticMeshName)
	{
		__AddClearWpBodySetupBlackList_FunctionParams* ptr = (__AddClearWpBodySetupBlackList_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__AddClearWpBodySetupBlackList_NativeFunctionPtr, ptr);
		ptr->StaticMeshName = StaticMeshName;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __AddClearWpBodySetupBlackList_NativeFunctionPtr, ptr);
	}

	static UKuroBodySetupLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroCollision.KuroBodySetupLibrary");
	}

	protected UKuroBodySetupLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
