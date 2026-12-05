using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/NewWorld/SceneItem/Util/SceneItemLibrary.SceneItemLibrary_C")]
public class SceneItemLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __FindInteractItemByTypeId_FunctionParams
	{
		[FieldOffset(0)]
		public int typeId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public byte __Result;
	}

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/NewWorld/SceneItem/Util/SceneItemLibrary.SceneItemLibrary_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static TArray<TsSimpleInteractBase> FindInteractItemByTypeId(int typeId)
	{
		HashSet<TsSimpleInteractBase> tsSimpleInteractItemById = WorldModel.Instance.GetTsSimpleInteractItemById(typeId);
		TArray<TsSimpleInteractBase> val = new TArray<TsSimpleInteractBase>();
		if (tsSimpleInteractItemById == null)
		{
			return val;
		}
		foreach (TsSimpleInteractBase item in tsSimpleInteractItemById)
		{
			val.Add(item);
		}
		return val;
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/NewWorld/SceneItem/Util/SceneItemLibrary.SceneItemLibrary_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public SceneItemLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public SceneItemLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected SceneItemLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe static void __CPPCALL_FindInteractItemByTypeId_Implementation(__FindInteractItemByTypeId_FunctionParams* __Params)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		TArray<TsSimpleInteractBase> val = FindInteractItemByTypeId(__Params->typeId);
		if (val != null)
		{
			((UnrealProxyObject)val).CopyTo((nint)(&__Params->__Result), default(UScriptStructStackOnlyPtr));
		}
	}
}
