using System;
using System.Runtime.InteropServices;
using CSharpScript.Game.NewWorld.Character.Common.Blueprint.Utils;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/World/Debug/TsEntityDebugInfoManager.TsEntityDebugInfoManager_C")]
public class TsEntityDebugInfoManager : UObject, IStaticVariableResetter, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetDebugEntityNameList_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetSelectedEntityId_FunctionParams
	{
		[FieldOffset(0)]
		public FString label;

		[FieldOffset(16)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetEntityTimeScale_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetEntityTimeScale_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public float timeScale;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetEntityPbDataId_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetInteractionDebugInfos_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetEntityCommonTagDebugString_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetDebugEntityActor_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetDebugBaseInfo_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetDebugEntityName_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString __Result;
	}

	private static TsEntityDebugInfoManager? Instance;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/World/Debug/TsEntityDebugInfoManager.TsEntityDebugInfoManager_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	static TsEntityDebugInfoManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		Instance = null;
	}

	public static void ResetStaticDefaultValue()
	{
		Instance = null;
	}

	public static TsEntityDebugInfoManager GetInstance()
	{
		TsEntityDebugInfoManager? instance = Instance;
		if (instance == null || !((UnrealObject)instance).IsValid())
		{
			Instance = UE.NewObject<TsEntityDebugInfoManager>((UnrealUObject)(object)GlobalData.World, (string)null, (EObjectFlags)0);
		}
		return Instance;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual TArray<string> GetDebugEntityNameList()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsEntityDebugInfoManager) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetDebugEntityNameList"), StaticClass(), ref num, ref num2))
		{
			return GetDebugEntityNameList_Implementation();
		}
		__GetDebugEntityNameList_FunctionParams* ptr = (__GetDebugEntityNameList_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		TArray<string> result = new TArray<string>((nint)(&ptr->__Result), true, true);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return result;
	}

	protected TArray<string> GetDebugEntityNameList_Implementation()
	{
		return EntityDebugUtils.Instance.GetDebugEntityNameList();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual int GetSelectedEntityId(string label)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsEntityDebugInfoManager) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetSelectedEntityId"), StaticClass(), ref num, ref num2))
		{
			return GetSelectedEntityId_Implementation(label);
		}
		__GetSelectedEntityId_FunctionParams* ptr = (__GetSelectedEntityId_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->label), label);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		int _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected int GetSelectedEntityId_Implementation(string label)
	{
		return EntityDebugUtils.Instance.GetSelectedEntityId(label);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual float GetEntityTimeScale(int entityId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsEntityDebugInfoManager) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetEntityTimeScale"), StaticClass(), ref num, ref num2))
		{
			return GetEntityTimeScale_Implementation(entityId);
		}
		__GetEntityTimeScale_FunctionParams* ptr = (__GetEntityTimeScale_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->entityId = entityId;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		float _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected float GetEntityTimeScale_Implementation(int entityId)
	{
		return EntityDebugUtils.Instance.GetEntityTimeScale(entityId);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetEntityTimeScale(int entityId, float timeScale)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsEntityDebugInfoManager) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetEntityTimeScale"), StaticClass(), ref num, ref num2))
		{
			SetEntityTimeScale_Implementation(entityId, timeScale);
			return;
		}
		__SetEntityTimeScale_FunctionParams* ptr = (__SetEntityTimeScale_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->entityId = entityId;
		ptr->timeScale = timeScale;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetEntityTimeScale_Implementation(int entityId, float timeScale)
	{
		EntityDebugUtils.Instance.SetEntityTimeScale(entityId, timeScale);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual int GetEntityPbDataId(int entityId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsEntityDebugInfoManager) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetEntityPbDataId"), StaticClass(), ref num, ref num2))
		{
			return GetEntityPbDataId_Implementation(entityId);
		}
		__GetEntityPbDataId_FunctionParams* ptr = (__GetEntityPbDataId_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->entityId = entityId;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		int _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected int GetEntityPbDataId_Implementation(int entityId)
	{
		return EntityDebugUtils.Instance.GetEntityPbDataId(entityId);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual string GetInteractionDebugInfos(int entityId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsEntityDebugInfoManager) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetInteractionDebugInfos"), StaticClass(), ref num, ref num2))
		{
			return GetInteractionDebugInfos_Implementation(entityId);
		}
		__GetInteractionDebugInfos_FunctionParams* ptr = (__GetInteractionDebugInfos_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->entityId = entityId;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		string result = FString.ToString((void*)(&ptr->__Result));
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return result;
	}

	protected string GetInteractionDebugInfos_Implementation(int entityId)
	{
		return EntityDebugUtils.Instance.GetInteractionDebugInfos(entityId);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual string GetEntityCommonTagDebugString(int entityId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsEntityDebugInfoManager) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetEntityCommonTagDebugString"), StaticClass(), ref num, ref num2))
		{
			return GetEntityCommonTagDebugString_Implementation(entityId);
		}
		__GetEntityCommonTagDebugString_FunctionParams* ptr = (__GetEntityCommonTagDebugString_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->entityId = entityId;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		string result = FString.ToString((void*)(&ptr->__Result));
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return result;
	}

	protected string GetEntityCommonTagDebugString_Implementation(int entityId)
	{
		return EntityDebugUtils.Instance.GetEntityCommonTagDebugString(entityId);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual AActor? GetDebugEntityActor(int entityId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsEntityDebugInfoManager) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetDebugEntityActor"), StaticClass(), ref num, ref num2))
		{
			return GetDebugEntityActor_Implementation(entityId);
		}
		__GetDebugEntityActor_FunctionParams* ptr = (__GetDebugEntityActor_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->entityId = entityId;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return orCreateUObjectByNativePointer;
	}

	protected AActor? GetDebugEntityActor_Implementation(int entityId)
	{
		return EntityDebugUtils.Instance.GetDebugEntityActor(entityId);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual string GetDebugBaseInfo(int entityId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsEntityDebugInfoManager) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetDebugBaseInfo"), StaticClass(), ref num, ref num2))
		{
			return GetDebugBaseInfo_Implementation(entityId);
		}
		__GetDebugBaseInfo_FunctionParams* ptr = (__GetDebugBaseInfo_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->entityId = entityId;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		string result = FString.ToString((void*)(&ptr->__Result));
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return result;
	}

	protected string GetDebugBaseInfo_Implementation(int entityId)
	{
		return EntityDebugUtils.Instance.GetDebugBaseInfo(entityId);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual string? GetDebugEntityName(int entityId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsEntityDebugInfoManager) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetDebugEntityName"), StaticClass(), ref num, ref num2))
		{
			return GetDebugEntityName_Implementation(entityId);
		}
		__GetDebugEntityName_FunctionParams* ptr = (__GetDebugEntityName_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->entityId = entityId;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		string result = FString.ToString((void*)(&ptr->__Result));
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return result;
	}

	protected string? GetDebugEntityName_Implementation(int entityId)
	{
		return EntityDebugUtils.Instance.GetDebugEntityName(entityId);
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/World/Debug/TsEntityDebugInfoManager.TsEntityDebugInfoManager_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsEntityDebugInfoManager()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsEntityDebugInfoManager(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsEntityDebugInfoManager(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_GetDebugEntityNameList_Implementation(__GetDebugEntityNameList_FunctionParams* __Params)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		TArray<string> debugEntityNameList_Implementation = GetDebugEntityNameList_Implementation();
		if (debugEntityNameList_Implementation != null)
		{
			((UnrealProxyObject)debugEntityNameList_Implementation).CopyTo((nint)(&__Params->__Result), default(UScriptStructStackOnlyPtr));
		}
	}

	protected unsafe virtual void __CPPCALL_GetSelectedEntityId_Implementation(__GetSelectedEntityId_FunctionParams* __Params)
	{
		string label = FString.ToString((void*)(&__Params->label));
		__Params->__Result = GetSelectedEntityId_Implementation(label);
	}

	protected unsafe virtual void __CPPCALL_GetEntityTimeScale_Implementation(__GetEntityTimeScale_FunctionParams* __Params)
	{
		__Params->__Result = GetEntityTimeScale_Implementation(__Params->entityId);
	}

	protected unsafe virtual void __CPPCALL_SetEntityTimeScale_Implementation(__SetEntityTimeScale_FunctionParams* __Params)
	{
		SetEntityTimeScale_Implementation(__Params->entityId, __Params->timeScale);
	}

	protected unsafe virtual void __CPPCALL_GetEntityPbDataId_Implementation(__GetEntityPbDataId_FunctionParams* __Params)
	{
		__Params->__Result = GetEntityPbDataId_Implementation(__Params->entityId);
	}

	protected unsafe virtual void __CPPCALL_GetInteractionDebugInfos_Implementation(__GetInteractionDebugInfos_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetInteractionDebugInfos_Implementation(__Params->entityId));
	}

	protected unsafe virtual void __CPPCALL_GetEntityCommonTagDebugString_Implementation(__GetEntityCommonTagDebugString_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetEntityCommonTagDebugString_Implementation(__Params->entityId));
	}

	protected unsafe virtual void __CPPCALL_GetDebugEntityActor_Implementation(__GetDebugEntityActor_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		AActor? debugEntityActor_Implementation = GetDebugEntityActor_Implementation(__Params->entityId);
		*num = ((debugEntityActor_Implementation != null) ? ((UnrealObject)debugEntityActor_Implementation).NativePtr : 0);
	}

	protected unsafe virtual void __CPPCALL_GetDebugBaseInfo_Implementation(__GetDebugBaseInfo_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetDebugBaseInfo_Implementation(__Params->entityId));
	}

	protected unsafe virtual void __CPPCALL_GetDebugEntityName_Implementation(__GetDebugEntityName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetDebugEntityName_Implementation(__Params->entityId));
	}
}
