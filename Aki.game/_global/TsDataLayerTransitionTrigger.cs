using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.DataLayerSwitch;
using CSharpScript.Game.Module.Teleport;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/NewWorld/TriggerItems/TsDataLayerTransitionTrigger.TsDataLayerTransitionTrigger_C")]
public class TsDataLayerTransitionTrigger : AActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetMatForActivatingDataLayers_FunctionParams
	{
		[FieldOffset(0)]
		public nint asset;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __WasMatForActivatingDataLayersSet_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetMatForDeactivatingDataLayers_FunctionParams
	{
		[FieldOffset(0)]
		public nint asset;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __WasMatForDeactivatingDataLayersSet_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SetSeqForSourceIn_FunctionParams
	{
		[FieldOffset(0)]
		public nint asset;

		[FieldOffset(8)]
		public FString beforeModifyMatMark;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __WasSeqForSourceInSet_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SetSeqForSourceOut_FunctionParams
	{
		[FieldOffset(0)]
		public nint asset;

		[FieldOffset(8)]
		public FString beforeModifyMatMark;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __WasSeqForSourceOutSet_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	private string? MatPathForActivatingDataLayers;

	private int MatForActivatingDataLayersLoadingHandle = -1;

	private string? MatPathForDeactivatingDataLayers;

	private int MatForDeactivatingDataLayersLoadingHandle = -1;

	private string? SeqPathForSourceIn;

	private int SeqForSourceInLoadingHandle = -1;

	private string? SeqPathForSourceOut;

	private int SeqForSourceOutLoadingHandle = -1;

	private readonly Queue<DataLayersTransitionTask> TransitionTaskQueue = new Queue<DataLayersTransitionTask>(4);

	private readonly HashSet<DataLayersTransitionTask> ExecutingTransitionTasks = new HashSet<DataLayersTransitionTask>();

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/NewWorld/TriggerItems/TsDataLayerTransitionTrigger.TsDataLayerTransitionTrigger_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_DefaultSceneRoot;

	private static int __PropertyOffset_FunctionEnable;

	private static int __PropertyOffset_TriggerState;

	private static int __PropertyOffset_UseTransitionWhenTeleport;

	private static int __PropertyOffset_Volume;

	private static int __PropertyOffset_DatalayerStateMap;

	private TMap<FName, bool>? _DatalayerStateMap;

	private static int __PropertyOffset_MatForActivatingDataLayers;

	private static int __PropertyOffset_MatForDeactivatingDataLayers;

	private static int __PropertyOffset_SeqForSourceIn;

	private static int __PropertyOffset_SeqMarkBeforeModifyMatForSourceIn;

	private static int __PropertyOffset_SeqForSourceOut;

	private static int __PropertyOffset_SeqMarkBeforeModifyMatForSourceOut;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool FunctionEnable
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FunctionEnable);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FunctionEnable) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	private unsafe bool TriggerState
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_TriggerState);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_TriggerState) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	protected unsafe bool UseTransitionWhenTeleport
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseTransitionWhenTeleport);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseTransitionWhenTeleport) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	protected unsafe AVolume? Volume
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AVolume>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Volume));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Volume), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	protected TMap<FName, bool> DatalayerStateMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DatalayerStateMap ?? (_DatalayerStateMap = new TMap<FName, bool>(((UnrealObject)this).NativePtr + __PropertyOffset_DatalayerStateMap, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	protected unsafe UKuroSceneMatModifyDataAsset? MatForActivatingDataLayers
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroSceneMatModifyDataAsset>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MatForActivatingDataLayers));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MatForActivatingDataLayers), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	protected unsafe UKuroSceneMatModifyDataAsset? MatForDeactivatingDataLayers
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroSceneMatModifyDataAsset>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MatForDeactivatingDataLayers));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MatForDeactivatingDataLayers), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	protected unsafe ULevelSequence? SeqForSourceIn
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULevelSequence>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SeqForSourceIn));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SeqForSourceIn), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	protected unsafe string SeqMarkBeforeModifyMatForSourceIn
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SeqMarkBeforeModifyMatForSourceIn));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SeqMarkBeforeModifyMatForSourceIn), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	protected unsafe ULevelSequence? SeqForSourceOut
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULevelSequence>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SeqForSourceOut));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SeqForSourceOut), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	protected unsafe string SeqMarkBeforeModifyMatForSourceOut
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SeqMarkBeforeModifyMatForSourceOut));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SeqMarkBeforeModifyMatForSourceOut), value);
		}
	}

	public unsafe USceneComponent? DefaultSceneRoot => BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot));

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetMatForActivatingDataLayers(UKuroSceneMatModifyDataAsset? asset)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsDataLayerTransitionTrigger) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetMatForActivatingDataLayers"), StaticClass(), ref num, ref num2))
		{
			SetMatForActivatingDataLayers_Implementation(asset);
			return;
		}
		__SetMatForActivatingDataLayers_FunctionParams* ptr = (__SetMatForActivatingDataLayers_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->asset = ((asset != null) ? ((UnrealObject)asset).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetMatForActivatingDataLayers_Implementation(UKuroSceneMatModifyDataAsset? asset)
	{
		MatForActivatingDataLayers = asset;
		MatPathForActivatingDataLayers = null;
		if (MatForActivatingDataLayersLoadingHandle != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(MatForActivatingDataLayersLoadingHandle);
			MatForActivatingDataLayersLoadingHandle = -1;
		}
	}

	public void SetMatForActivatingDataLayersByPath(string? path)
	{
		MatForActivatingDataLayers = null;
		MatPathForActivatingDataLayers = path;
		if (MatForActivatingDataLayersLoadingHandle != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(MatForActivatingDataLayersLoadingHandle);
			MatForActivatingDataLayersLoadingHandle = -1;
		}
		if (path != null)
		{
			bool loadCallbackCalled = false;
			int matForActivatingDataLayersLoadingHandle = ResourceSystem.Instance.LoadAsync<UKuroSceneMatModifyDataAsset>(path, (Action<UKuroSceneMatModifyDataAsset, string>)((UKuroSceneMatModifyDataAsset? asset, string _) =>
			{
				loadCallbackCalled = true;
				MatForActivatingDataLayersLoadingHandle = -1;
				SetMatForActivatingDataLayers(asset);
			}), 100, "js_undefined");
			if (!loadCallbackCalled)
			{
				MatForActivatingDataLayersLoadingHandle = matForActivatingDataLayersLoadingHandle;
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual bool WasMatForActivatingDataLayersSet()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsDataLayerTransitionTrigger) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("WasMatForActivatingDataLayersSet"), StaticClass(), ref num, ref num2))
		{
			return WasMatForActivatingDataLayersSet_Implementation();
		}
		__WasMatForActivatingDataLayersSet_FunctionParams* ptr = (__WasMatForActivatingDataLayersSet_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected bool WasMatForActivatingDataLayersSet_Implementation()
	{
		if (MatForActivatingDataLayersLoadingHandle != -1)
		{
			string? matPathForActivatingDataLayers = MatPathForActivatingDataLayers;
			if (matPathForActivatingDataLayers == null)
			{
				return false;
			}
			return matPathForActivatingDataLayers.Length > 0;
		}
		UKuroSceneMatModifyDataAsset? matForActivatingDataLayers = MatForActivatingDataLayers;
		if (matForActivatingDataLayers == null)
		{
			return false;
		}
		return ((UnrealObject)matForActivatingDataLayers).IsValid();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetMatForDeactivatingDataLayers(UKuroSceneMatModifyDataAsset? asset)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsDataLayerTransitionTrigger) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetMatForDeactivatingDataLayers"), StaticClass(), ref num, ref num2))
		{
			SetMatForDeactivatingDataLayers_Implementation(asset);
			return;
		}
		__SetMatForDeactivatingDataLayers_FunctionParams* ptr = (__SetMatForDeactivatingDataLayers_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->asset = ((asset != null) ? ((UnrealObject)asset).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetMatForDeactivatingDataLayers_Implementation(UKuroSceneMatModifyDataAsset? asset)
	{
		MatForDeactivatingDataLayers = asset;
		MatPathForDeactivatingDataLayers = null;
		if (MatForDeactivatingDataLayersLoadingHandle != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(MatForDeactivatingDataLayersLoadingHandle);
			MatForDeactivatingDataLayersLoadingHandle = -1;
		}
	}

	public void SetMatForDeactivatingDataLayersByPath(string? path)
	{
		MatForDeactivatingDataLayers = null;
		MatPathForDeactivatingDataLayers = path;
		if (MatForDeactivatingDataLayersLoadingHandle != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(MatForDeactivatingDataLayersLoadingHandle);
			MatForDeactivatingDataLayersLoadingHandle = -1;
		}
		if (path != null)
		{
			bool loadCallbackCalled = false;
			int matForDeactivatingDataLayersLoadingHandle = ResourceSystem.Instance.LoadAsync<UKuroSceneMatModifyDataAsset>(path, (Action<UKuroSceneMatModifyDataAsset, string>)((UKuroSceneMatModifyDataAsset? asset, string _) =>
			{
				loadCallbackCalled = true;
				MatForDeactivatingDataLayersLoadingHandle = -1;
				SetMatForDeactivatingDataLayers(asset);
			}), 100, "js_undefined");
			if (!loadCallbackCalled)
			{
				MatForDeactivatingDataLayersLoadingHandle = matForDeactivatingDataLayersLoadingHandle;
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual bool WasMatForDeactivatingDataLayersSet()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsDataLayerTransitionTrigger) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("WasMatForDeactivatingDataLayersSet"), StaticClass(), ref num, ref num2))
		{
			return WasMatForDeactivatingDataLayersSet_Implementation();
		}
		__WasMatForDeactivatingDataLayersSet_FunctionParams* ptr = (__WasMatForDeactivatingDataLayersSet_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected bool WasMatForDeactivatingDataLayersSet_Implementation()
	{
		if (MatForDeactivatingDataLayersLoadingHandle != -1)
		{
			string? matPathForDeactivatingDataLayers = MatPathForDeactivatingDataLayers;
			if (matPathForDeactivatingDataLayers == null)
			{
				return false;
			}
			return matPathForDeactivatingDataLayers.Length > 0;
		}
		UKuroSceneMatModifyDataAsset? matForDeactivatingDataLayers = MatForDeactivatingDataLayers;
		if (matForDeactivatingDataLayers == null)
		{
			return false;
		}
		return ((UnrealObject)matForDeactivatingDataLayers).IsValid();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetSeqForSourceIn(ULevelSequence? asset, string beforeModifyMatMark)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsDataLayerTransitionTrigger) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetSeqForSourceIn"), StaticClass(), ref num, ref num2))
		{
			SetSeqForSourceIn_Implementation(asset, beforeModifyMatMark);
			return;
		}
		__SetSeqForSourceIn_FunctionParams* ptr = (__SetSeqForSourceIn_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->asset = ((asset != null) ? ((UnrealObject)asset).NativePtr : 0);
		FString.CopyFrom((void*)(&ptr->beforeModifyMatMark), beforeModifyMatMark);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetSeqForSourceIn_Implementation(ULevelSequence? asset, string beforeModifyMatMark)
	{
		SeqForSourceIn = asset;
		SeqPathForSourceIn = null;
		SeqMarkBeforeModifyMatForSourceIn = beforeModifyMatMark;
		if (SeqForSourceInLoadingHandle != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(SeqForSourceInLoadingHandle);
			SeqForSourceInLoadingHandle = -1;
		}
	}

	public void SetSeqForSourceInByPath(string? path, string beforeModifyMatMark = "")
	{
		SeqForSourceIn = null;
		SeqPathForSourceIn = path;
		SeqMarkBeforeModifyMatForSourceIn = beforeModifyMatMark;
		if (SeqForSourceInLoadingHandle != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(SeqForSourceInLoadingHandle);
			SeqForSourceInLoadingHandle = -1;
		}
		if (path != null)
		{
			bool loadCallbackCalled = false;
			int seqForSourceInLoadingHandle = ResourceSystem.Instance.LoadAsync<ULevelSequence>(path, (Action<ULevelSequence, string>)((ULevelSequence? asset, string _) =>
			{
				loadCallbackCalled = true;
				SeqForSourceInLoadingHandle = -1;
				SetSeqForSourceIn(asset, beforeModifyMatMark);
			}), 100, "js_undefined");
			if (!loadCallbackCalled)
			{
				SeqForSourceInLoadingHandle = seqForSourceInLoadingHandle;
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual bool WasSeqForSourceInSet()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsDataLayerTransitionTrigger) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("WasSeqForSourceInSet"), StaticClass(), ref num, ref num2))
		{
			return WasSeqForSourceInSet_Implementation();
		}
		__WasSeqForSourceInSet_FunctionParams* ptr = (__WasSeqForSourceInSet_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected bool WasSeqForSourceInSet_Implementation()
	{
		if (SeqForSourceInLoadingHandle != -1)
		{
			string? seqPathForSourceIn = SeqPathForSourceIn;
			if (seqPathForSourceIn == null)
			{
				return false;
			}
			return seqPathForSourceIn.Length > 0;
		}
		ULevelSequence? seqForSourceIn = SeqForSourceIn;
		if (seqForSourceIn == null)
		{
			return false;
		}
		return ((UnrealObject)seqForSourceIn).IsValid();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetSeqForSourceOut(ULevelSequence? asset, string beforeModifyMatMark)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsDataLayerTransitionTrigger) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetSeqForSourceOut"), StaticClass(), ref num, ref num2))
		{
			SetSeqForSourceOut_Implementation(asset, beforeModifyMatMark);
			return;
		}
		__SetSeqForSourceOut_FunctionParams* ptr = (__SetSeqForSourceOut_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->asset = ((asset != null) ? ((UnrealObject)asset).NativePtr : 0);
		FString.CopyFrom((void*)(&ptr->beforeModifyMatMark), beforeModifyMatMark);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetSeqForSourceOut_Implementation(ULevelSequence? asset, string beforeModifyMatMark)
	{
		SeqForSourceOut = asset;
		SeqPathForSourceOut = null;
		SeqMarkBeforeModifyMatForSourceOut = beforeModifyMatMark;
		if (SeqForSourceOutLoadingHandle != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(SeqForSourceOutLoadingHandle);
			SeqForSourceOutLoadingHandle = -1;
		}
	}

	public void SetSeqForSourceOutByPath(string? path, string beforeModifyMatMark = "")
	{
		SeqForSourceOut = null;
		SeqPathForSourceOut = path;
		SeqMarkBeforeModifyMatForSourceOut = beforeModifyMatMark;
		if (SeqForSourceOutLoadingHandle != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(SeqForSourceOutLoadingHandle);
			SeqForSourceOutLoadingHandle = -1;
		}
		if (path != null)
		{
			bool loadCallbackCalled = false;
			int seqForSourceOutLoadingHandle = ResourceSystem.Instance.LoadAsync<ULevelSequence>(path, (Action<ULevelSequence, string>)((ULevelSequence? asset, string _) =>
			{
				loadCallbackCalled = true;
				SeqForSourceOutLoadingHandle = -1;
				SetSeqForSourceOut(asset, beforeModifyMatMark);
			}), 100, "js_undefined");
			if (!loadCallbackCalled)
			{
				SeqForSourceOutLoadingHandle = seqForSourceOutLoadingHandle;
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual bool WasSeqForSourceOutSet()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsDataLayerTransitionTrigger) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("WasSeqForSourceOutSet"), StaticClass(), ref num, ref num2))
		{
			return WasSeqForSourceOutSet_Implementation();
		}
		__WasSeqForSourceOutSet_FunctionParams* ptr = (__WasSeqForSourceOutSet_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected bool WasSeqForSourceOutSet_Implementation()
	{
		if (SeqForSourceOutLoadingHandle != -1)
		{
			string? seqPathForSourceOut = SeqPathForSourceOut;
			if (seqPathForSourceOut == null)
			{
				return false;
			}
			return seqPathForSourceOut.Length > 0;
		}
		ULevelSequence? seqForSourceOut = SeqForSourceOut;
		if (seqForSourceOut == null)
		{
			return false;
		}
		return ((UnrealObject)seqForSourceOut).IsValid();
	}

	public override void ReceiveBeginPlay()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		BP_EWorldType worldType = UKuroRenderingRuntimeBPPluginBPLibrary.GetWorldType((UObject)(object)this);
		if ((int)worldType == 1 || (int)worldType == 3)
		{
			InitVolume();
		}
	}

	private void InitVolume()
	{
		if (Volume != null)
		{
			AVolume? volume = Volume;
			if (volume != null)
			{
				((AActor)volume).OnActorBeginOverlap.Add((Action<AActor, AActor>)OnVolumeActorBeginOverlapHandle);
			}
			AVolume? volume2 = Volume;
			if (volume2 != null)
			{
				((AActor)volume2).OnActorEndOverlap.Add((Action<AActor, AActor>)OnVolumeActorEndOverlapHandle);
			}
			AVolume? volume3 = Volume;
			if (volume3 != null)
			{
				((AActor)volume3).OnEndPlay.Add((Action<AActor, TEnumAsByte<EEndPlayReason>>)OnVolumeEndPlayHandle);
			}
			AVolume? volume4 = Volume;
			if (volume4 != null && ((AActor)volume4).IsOverlappingActor(RoleTriggerController.Instance.GetMyRoleTriggerOrUndefined()))
			{
				TriggerState = true;
				OnTriggerStateChanged();
			}
		}
	}

	private void OnVolumeEndPlayHandle(AActor? actor, TEnumAsByte<EEndPlayReason> endPlayReason)
	{
		AVolume? volume = Volume;
		if (volume != null)
		{
			((AActor)volume).OnActorBeginOverlap.Remove((Action<AActor, AActor>)OnVolumeActorBeginOverlapHandle);
		}
		AVolume? volume2 = Volume;
		if (volume2 != null)
		{
			((AActor)volume2).OnActorEndOverlap.Remove((Action<AActor, AActor>)OnVolumeActorEndOverlapHandle);
		}
	}

	private void OnVolumeActorBeginOverlapHandle(AActor? overlappedActor, AActor? otherActor)
	{
		if (otherActor == RoleTriggerController.Instance.GetMyRoleTriggerOrUndefined())
		{
			TriggerState = true;
			OnTriggerStateChanged();
		}
	}

	private void OnVolumeActorEndOverlapHandle(AActor? overlappedActor, AActor? otherActor)
	{
		if (otherActor == RoleTriggerController.Instance.GetMyRoleTriggerOrUndefined())
		{
			TriggerState = false;
			OnTriggerStateChanged();
		}
	}

	public void OnTriggerStateChanged()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (!FunctionEnable)
		{
			return;
		}
		HashSet<FName> hashSet = new HashSet<FName>();
		HashSet<FName> hashSet2 = new HashSet<FName>();
		Enumerator<FName, bool> enumerator = DatalayerStateMap.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				var (item, flag2) = enumerator.Current;
				if (TriggerState ? flag2 : (!flag2))
				{
					hashSet.Add(item);
				}
				else
				{
					hashSet2.Add(item);
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		if (hashSet.Count > 0 && hashSet2.Count > 0 && WasMatForActivatingDataLayersSet() && WasMatForDeactivatingDataLayersSet() && (TriggerState ? WasSeqForSourceInSet() : WasSeqForSourceOutSet()))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Volume", UKismetSystemLibrary.GetPathName((UObject)(object)Volume));
			buffer[1] = ("TriggerState", TriggerState);
			instance.Error((ELogModule)101, (ELogAuthor)40, "[TsDataLayerTransitionTrigger] 暂时不支持同时控制DataLayer显示的过渡和DataLayer隐藏的过渡, 可能存在表现问题, 请检查配置", (ReadOnlySpan<(string, object)>)buffer);
		}
		if (((hashSet.Count > 0 && WasMatForActivatingDataLayersSet()) || (hashSet2.Count > 0 && WasMatForDeactivatingDataLayersSet())) && !(TriggerState ? WasSeqForSourceInSet() : WasSeqForSourceOutSet()))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("Volume", UKismetSystemLibrary.GetPathName((UObject)(object)Volume));
			buffer2[1] = ("TriggerState", TriggerState);
			instance2.Warn((ELogModule)101, (ELogAuthor)40, "[TsDataLayerTransitionTrigger] 设置了过渡DA和DataLayer, 但是没有设置过渡Seq, 可能存在表现问题, 请检查配置", (ReadOnlySpan<(string, object)>)buffer2);
		}
		DataLayersTransitionTask dataLayersTransitionTask = new DataLayersTransitionTask();
		dataLayersTransitionTask.ToActivateDataLayerNames = hashSet;
		dataLayersTransitionTask.ToDeactivateDataLayerNames = hashSet2;
		if (UseTransitionWhenTeleport || (!TeleportModel.Instance.IsTeleport && !GameModeModel.Instance.Loading))
		{
			dataLayersTransitionTask.MatDataForActivating = MatForActivatingDataLayers;
			dataLayersTransitionTask.MatPathForActivating = MatPathForActivatingDataLayers;
			dataLayersTransitionTask.MatDataForActivatingLoaded = MatForActivatingDataLayersLoadingHandle == -1;
			dataLayersTransitionTask.MatDataForDeactivating = MatForDeactivatingDataLayers;
			dataLayersTransitionTask.MatPathForDeactivating = MatPathForDeactivatingDataLayers;
			dataLayersTransitionTask.MatDataForDeactivatingLoaded = MatForDeactivatingDataLayersLoadingHandle == -1;
			if (TriggerState)
			{
				dataLayersTransitionTask.SeqData = SeqForSourceIn;
				dataLayersTransitionTask.SeqPath = SeqPathForSourceIn;
				dataLayersTransitionTask.SeqDataLoaded = SeqForSourceInLoadingHandle == -1;
				dataLayersTransitionTask.SeqMarkBeforeModifyMat = SeqMarkBeforeModifyMatForSourceIn;
			}
			else
			{
				dataLayersTransitionTask.SeqData = SeqForSourceOut;
				dataLayersTransitionTask.SeqPath = SeqPathForSourceOut;
				dataLayersTransitionTask.SeqDataLoaded = SeqForSourceOutLoadingHandle == -1;
				dataLayersTransitionTask.SeqMarkBeforeModifyMat = SeqMarkBeforeModifyMatForSourceOut;
			}
		}
		dataLayersTransitionTask.ShouldWaitDataLayersActivateFinish = true;
		dataLayersTransitionTask.TaskFinishCallback = OnTransitionTaskFinish;
		Log instance3 = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer3 = default;
		buffer3[0] = ("Volume", UKismetSystemLibrary.GetPathName((UObject)(object)Volume));
		buffer3[1] = ("TriggerState", TriggerState);
		buffer3[2] = ("DataLayersToActivate", dataLayersTransitionTask.ToActivateDataLayerNames);
		buffer3[3] = ("DataLayersToDeactivate", dataLayersTransitionTask.ToDeactivateDataLayerNames);
		instance3.Info((ELogModule)101, (ELogAuthor)40, "[TsDataLayerTransitionTrigger] 添加DataLayer过渡切换Task", (ReadOnlySpan<(string, object)>)buffer3);
		TransitionTaskQueue.Push(dataLayersTransitionTask);
		TryStartNextTask();
	}

	private void TryStartNextTask()
	{
		if (ExecutingTransitionTasks.Count <= 0)
		{
			DataLayersTransitionTask dataLayersTransitionTask = null;
			while (!TransitionTaskQueue.Empty && dataLayersTransitionTask == null)
			{
				dataLayersTransitionTask = TransitionTaskQueue.Pop();
			}
			if (dataLayersTransitionTask != null)
			{
				ExecutingTransitionTasks.Add(dataLayersTransitionTask);
				dataLayersTransitionTask.StartTask();
			}
		}
	}

	private void OnTransitionTaskFinish(DataLayersTransitionTask task, bool success)
	{
		ExecutingTransitionTasks.Remove(task);
		TryStartNextTask();
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/NewWorld/TriggerItems/TsDataLayerTransitionTrigger.TsDataLayerTransitionTrigger_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsDataLayerTransitionTrigger()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsDataLayerTransitionTrigger(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsDataLayerTransitionTrigger(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_SetMatForActivatingDataLayers_Implementation(__SetMatForActivatingDataLayers_FunctionParams* __Params)
	{
		UKuroSceneMatModifyDataAsset orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroSceneMatModifyDataAsset>(__Params->asset);
		SetMatForActivatingDataLayers_Implementation(orCreateUObjectByNativePointer);
	}

	protected unsafe virtual void __CPPCALL_WasMatForActivatingDataLayersSet_Implementation(__WasMatForActivatingDataLayersSet_FunctionParams* __Params)
	{
		__Params->__Result = WasMatForActivatingDataLayersSet_Implementation();
	}

	protected unsafe virtual void __CPPCALL_SetMatForDeactivatingDataLayers_Implementation(__SetMatForDeactivatingDataLayers_FunctionParams* __Params)
	{
		UKuroSceneMatModifyDataAsset orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroSceneMatModifyDataAsset>(__Params->asset);
		SetMatForDeactivatingDataLayers_Implementation(orCreateUObjectByNativePointer);
	}

	protected unsafe virtual void __CPPCALL_WasMatForDeactivatingDataLayersSet_Implementation(__WasMatForDeactivatingDataLayersSet_FunctionParams* __Params)
	{
		__Params->__Result = WasMatForDeactivatingDataLayersSet_Implementation();
	}

	protected unsafe virtual void __CPPCALL_SetSeqForSourceIn_Implementation(__SetSeqForSourceIn_FunctionParams* __Params)
	{
		ULevelSequence orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<ULevelSequence>(__Params->asset);
		string beforeModifyMatMark = FString.ToString((void*)(&__Params->beforeModifyMatMark));
		SetSeqForSourceIn_Implementation(orCreateUObjectByNativePointer, beforeModifyMatMark);
	}

	protected unsafe virtual void __CPPCALL_WasSeqForSourceInSet_Implementation(__WasSeqForSourceInSet_FunctionParams* __Params)
	{
		__Params->__Result = WasSeqForSourceInSet_Implementation();
	}

	protected unsafe virtual void __CPPCALL_SetSeqForSourceOut_Implementation(__SetSeqForSourceOut_FunctionParams* __Params)
	{
		ULevelSequence orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<ULevelSequence>(__Params->asset);
		string beforeModifyMatMark = FString.ToString((void*)(&__Params->beforeModifyMatMark));
		SetSeqForSourceOut_Implementation(orCreateUObjectByNativePointer, beforeModifyMatMark);
	}

	protected unsafe virtual void __CPPCALL_WasSeqForSourceOutSet_Implementation(__WasSeqForSourceOutSet_FunctionParams* __Params)
	{
		__Params->__Result = WasSeqForSourceOutSet_Implementation();
	}
}
