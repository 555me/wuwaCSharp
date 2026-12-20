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
[UnrealObjectPath("/Game/Aki/TypeScript/Game/NewWorld/TriggerItems/TsTransitionWorldPartitionTriggerVolume.TsTransitionWorldPartitionTriggerVolume_C")]
public class TsTransitionWorldPartitionTriggerVolume : AWorldPartitionTriggerVolume, IUnrealUObject, IUnrealObject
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

	private readonly Queue<DataLayersTransitionTask> TransitionTaskQueue = new Queue<DataLayersTransitionTask>(4);

	private readonly HashSet<DataLayersTransitionTask> ExecutingTransitionTasks = new HashSet<DataLayersTransitionTask>();

	private bool IsEndingPlay;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/NewWorld/TriggerItems/TsTransitionWorldPartitionTriggerVolume.TsTransitionWorldPartitionTriggerVolume_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_FunctionEnable;

	private static int __PropertyOffset_UseTransitionWhenTeleport;

	private static int __PropertyOffset_MatForActivatingDataLayers;

	private TSoftObjectPtr<UKuroSceneMatModifyDataAsset>? _MatForActivatingDataLayers;

	private static int __PropertyOffset_MatForDeactivatingDataLayers;

	private TSoftObjectPtr<UKuroSceneMatModifyDataAsset>? _MatForDeactivatingDataLayers;

	private static int __PropertyOffset_SeqForSourceIn;

	private TSoftObjectPtr<ULevelSequence>? _SeqForSourceIn;

	private static int __PropertyOffset_SeqMarkBeforeModifyMatForSourceIn;

	private static int __PropertyOffset_SeqForSourceOut;

	private TSoftObjectPtr<ULevelSequence>? _SeqForSourceOut;

	private static int __PropertyOffset_SeqMarkBeforeModifyMatForSourceOut;

	private static int __PropertyOffset_WaitDataLayerStreamingRadius;

	private static int __PropertyOffset_MaxTimeForWaitDataLayerActivateFinish;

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
	protected TSoftObjectPtr<UKuroSceneMatModifyDataAsset> MatForActivatingDataLayers
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _MatForActivatingDataLayers ?? (_MatForActivatingDataLayers = new TSoftObjectPtr<UKuroSceneMatModifyDataAsset>(((UnrealObject)this).NativePtr + __PropertyOffset_MatForActivatingDataLayers, (UnrealObject)(object)this));
		}
		set
		{
			FSoftObjectPtr.NativeCopy((value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, ((UnrealObject)this).NativePtr + __PropertyOffset_MatForActivatingDataLayers, 1);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	protected TSoftObjectPtr<UKuroSceneMatModifyDataAsset> MatForDeactivatingDataLayers
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _MatForDeactivatingDataLayers ?? (_MatForDeactivatingDataLayers = new TSoftObjectPtr<UKuroSceneMatModifyDataAsset>(((UnrealObject)this).NativePtr + __PropertyOffset_MatForDeactivatingDataLayers, (UnrealObject)(object)this));
		}
		set
		{
			FSoftObjectPtr.NativeCopy((value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, ((UnrealObject)this).NativePtr + __PropertyOffset_MatForDeactivatingDataLayers, 1);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	protected TSoftObjectPtr<ULevelSequence> SeqForSourceIn
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SeqForSourceIn ?? (_SeqForSourceIn = new TSoftObjectPtr<ULevelSequence>(((UnrealObject)this).NativePtr + __PropertyOffset_SeqForSourceIn, (UnrealObject)(object)this));
		}
		set
		{
			FSoftObjectPtr.NativeCopy((value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, ((UnrealObject)this).NativePtr + __PropertyOffset_SeqForSourceIn, 1);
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
	protected TSoftObjectPtr<ULevelSequence> SeqForSourceOut
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SeqForSourceOut ?? (_SeqForSourceOut = new TSoftObjectPtr<ULevelSequence>(((UnrealObject)this).NativePtr + __PropertyOffset_SeqForSourceOut, (UnrealObject)(object)this));
		}
		set
		{
			FSoftObjectPtr.NativeCopy((value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, ((UnrealObject)this).NativePtr + __PropertyOffset_SeqForSourceOut, 1);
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

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float WaitDataLayerStreamingRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaitDataLayerStreamingRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaitDataLayerStreamingRadius) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float MaxTimeForWaitDataLayerActivateFinish
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxTimeForWaitDataLayerActivateFinish);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxTimeForWaitDataLayerActivateFinish) = value;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetMatForActivatingDataLayers(UKuroSceneMatModifyDataAsset? asset)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsTransitionWorldPartitionTriggerVolume) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetMatForActivatingDataLayers"), StaticClass(), ref num, ref num2))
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
		MatForActivatingDataLayers = new TSoftObjectPtr<UKuroSceneMatModifyDataAsset>((UnrealUObject)(object)asset);
	}

	public void SetMatForActivatingDataLayersByPath(string? path)
	{
		MatForActivatingDataLayers = new TSoftObjectPtr<UKuroSceneMatModifyDataAsset>(path ?? "");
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
		if (((object)this).GetType() == typeof(TsTransitionWorldPartitionTriggerVolume) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("WasMatForActivatingDataLayersSet"), StaticClass(), ref num, ref num2))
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
		if (MatForActivatingDataLayers != (TSoftObjectPtr<UKuroSceneMatModifyDataAsset>)null)
		{
			return ObjectUtils.SoftObjectReferenceValid<UKuroSceneMatModifyDataAsset>(MatForActivatingDataLayers);
		}
		return false;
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
		if (((object)this).GetType() == typeof(TsTransitionWorldPartitionTriggerVolume) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetMatForDeactivatingDataLayers"), StaticClass(), ref num, ref num2))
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
		MatForDeactivatingDataLayers = new TSoftObjectPtr<UKuroSceneMatModifyDataAsset>((UnrealUObject)(object)asset);
	}

	public void SetMatForDeactivatingDataLayersByPath(string? path)
	{
		MatForDeactivatingDataLayers = new TSoftObjectPtr<UKuroSceneMatModifyDataAsset>(path ?? "");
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
		if (((object)this).GetType() == typeof(TsTransitionWorldPartitionTriggerVolume) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("WasMatForDeactivatingDataLayersSet"), StaticClass(), ref num, ref num2))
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
		if (MatForDeactivatingDataLayers != (TSoftObjectPtr<UKuroSceneMatModifyDataAsset>)null)
		{
			return ObjectUtils.SoftObjectReferenceValid<UKuroSceneMatModifyDataAsset>(MatForDeactivatingDataLayers);
		}
		return false;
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
		if (((object)this).GetType() == typeof(TsTransitionWorldPartitionTriggerVolume) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetSeqForSourceIn"), StaticClass(), ref num, ref num2))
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
		SeqForSourceIn = new TSoftObjectPtr<ULevelSequence>((UnrealUObject)(object)asset);
		SeqMarkBeforeModifyMatForSourceIn = beforeModifyMatMark;
	}

	public void SetSeqForSourceInByPath(string? path, string beforeModifyMatMark = "")
	{
		SeqForSourceIn = new TSoftObjectPtr<ULevelSequence>(path ?? "");
		SeqMarkBeforeModifyMatForSourceIn = beforeModifyMatMark;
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
		if (((object)this).GetType() == typeof(TsTransitionWorldPartitionTriggerVolume) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("WasSeqForSourceInSet"), StaticClass(), ref num, ref num2))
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
		if (SeqForSourceIn != (TSoftObjectPtr<ULevelSequence>)null)
		{
			return ObjectUtils.SoftObjectReferenceValid<ULevelSequence>(SeqForSourceIn);
		}
		return false;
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
		if (((object)this).GetType() == typeof(TsTransitionWorldPartitionTriggerVolume) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetSeqForSourceOut"), StaticClass(), ref num, ref num2))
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
		SeqForSourceOut = new TSoftObjectPtr<ULevelSequence>((UnrealUObject)(object)asset);
		SeqMarkBeforeModifyMatForSourceOut = beforeModifyMatMark;
	}

	public void SetSeqForSourceOutByPath(string? path, string beforeModifyMatMark = "")
	{
		SeqForSourceOut = new TSoftObjectPtr<ULevelSequence>(path ?? "");
		SeqMarkBeforeModifyMatForSourceOut = beforeModifyMatMark;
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
		if (((object)this).GetType() == typeof(TsTransitionWorldPartitionTriggerVolume) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("WasSeqForSourceOutSet"), StaticClass(), ref num, ref num2))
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
		if (SeqForSourceOut != (TSoftObjectPtr<ULevelSequence>)null)
		{
			return ObjectUtils.SoftObjectReferenceValid<ULevelSequence>(SeqForSourceOut);
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void OnStateChanged()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsTransitionWorldPartitionTriggerVolume) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnStateChanged"), StaticClass(), ref num, ref num2))
		{
			((AWorldPartitionTriggerVolume)this).OnStateChanged_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected override void OnStateChanged_Implementation()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Invalid comparison between Unknown and I4
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Invalid comparison between Unknown and I4
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Invalid comparison between Unknown and I4
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Invalid comparison between Unknown and I4
		if (!FunctionEnable || IsEndingPlay)
		{
			return;
		}
		HashSet<FName> hashSet = new HashSet<FName>();
		HashSet<FName> hashSet2 = new HashSet<FName>();
		Enumerator<FName, bool> enumerator = ((AWorldPartitionTriggerVolume)this).DatalayerStateMap.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				var (item, flag2) = enumerator.Current;
				if (((int)((AWorldPartitionTriggerVolume)this).State == 1) ? flag2 : (!flag2))
				{
					hashSet.Add(item);
				}
				else
				{
					hashSet2.Add(item);
				}
				string text = ((object)item/*cast due to constrained. prefix*/).ToString();
				if (!text.Contains("DLV"))
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("Volume", UKismetSystemLibrary.GetPathName((UObject)(object)this));
					buffer[1] = ("State", ((AWorldPartitionTriggerVolume)this).State);
					buffer[2] = ("DatalayerLabel", text);
					instance.Warn((ELogModule)101, (ELogAuthor)40, "[TsTransitionWorldPartitionTriggerVolume] 使用TsTransitionWorldPartitionTriggerVolume控制非DLV的Datalayer, 可能存在冲突, 请检查配置", (ReadOnlySpan<(string, object)>)buffer);
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		if (hashSet.Count > 0 && hashSet2.Count > 0 && WasMatForActivatingDataLayersSet() && WasMatForDeactivatingDataLayersSet() && (((int)((AWorldPartitionTriggerVolume)this).State == 1) ? WasSeqForSourceInSet() : WasSeqForSourceOutSet()))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("Volume", UKismetSystemLibrary.GetPathName((UObject)(object)this));
			buffer2[1] = ("State", ((AWorldPartitionTriggerVolume)this).State);
			instance2.Error((ELogModule)101, (ELogAuthor)40, "[TsTransitionWorldPartitionTriggerVolume] 暂时不支持同时控制DataLayer显示的过渡和DataLayer隐藏的过渡, 可能存在表现问题, 请检查配置", (ReadOnlySpan<(string, object)>)buffer2);
		}
		if (((hashSet.Count > 0 && WasMatForActivatingDataLayersSet()) || (hashSet2.Count > 0 && WasMatForDeactivatingDataLayersSet())) && !(((int)((AWorldPartitionTriggerVolume)this).State == 1) ? WasSeqForSourceInSet() : WasSeqForSourceOutSet()))
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("Volume", UKismetSystemLibrary.GetPathName((UObject)(object)this));
			buffer3[1] = ("State", ((AWorldPartitionTriggerVolume)this).State);
			instance3.Warn((ELogModule)101, (ELogAuthor)40, "[TsTransitionWorldPartitionTriggerVolume] 设置了过渡DA和DataLayer, 但是没有设置过渡Seq, 可能存在表现问题, 请检查配置", (ReadOnlySpan<(string, object)>)buffer3);
		}
		bool flag3 = true;
		if (TeleportModel.Instance.IsTeleport || GameModeModel.Instance.Loading)
		{
			if (UseTransitionWhenTeleport)
			{
				Log instance4 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
				buffer4[0] = ("Volume", UKismetSystemLibrary.GetPathName((UObject)(object)this));
				buffer4[1] = ("State", ((AWorldPartitionTriggerVolume)this).State);
				instance4.Warn((ELogModule)101, (ELogAuthor)40, "[TsTransitionWorldPartitionTriggerVolume] 正在进行传送或加载, 根据配置仍使用过渡效果, 可能存在表现问题, 请检查配置", (ReadOnlySpan<(string, object)>)buffer4);
				flag3 = true;
			}
			else
			{
				Log instance5 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer5 = default;
				buffer5[0] = ("Volume", UKismetSystemLibrary.GetPathName((UObject)(object)this));
				buffer5[1] = ("State", ((AWorldPartitionTriggerVolume)this).State);
				instance5.Info((ELogModule)101, (ELogAuthor)40, "[TsTransitionWorldPartitionTriggerVolume] 正在进行传送或加载, 根据配置忽略过渡效果", (ReadOnlySpan<(string, object)>)buffer5);
				flag3 = false;
			}
		}
		DataLayersTransitionTask dataLayersTransitionTask = new DataLayersTransitionTask();
		dataLayersTransitionTask.ToActivateDataLayerNames = hashSet;
		dataLayersTransitionTask.ToDeactivateDataLayerNames = hashSet2;
		if (flag3)
		{
			if (hashSet.Count > 0 && WasMatForActivatingDataLayersSet())
			{
				dataLayersTransitionTask.MatPathForActivating = ((FSoftObjectPtr)MatForActivatingDataLayers).ToAssetPathName();
			}
			if (hashSet2.Count > 0 && WasMatForDeactivatingDataLayersSet())
			{
				dataLayersTransitionTask.MatPathForDeactivating = ((FSoftObjectPtr)MatForDeactivatingDataLayers).ToAssetPathName();
			}
			if ((int)((AWorldPartitionTriggerVolume)this).State == 1)
			{
				if (WasSeqForSourceInSet())
				{
					dataLayersTransitionTask.SeqPath = ((FSoftObjectPtr)SeqForSourceIn).ToAssetPathName();
				}
				dataLayersTransitionTask.SeqMarkBeforeModifyMat = SeqMarkBeforeModifyMatForSourceIn;
			}
			else
			{
				if (WasSeqForSourceOutSet())
				{
					dataLayersTransitionTask.SeqPath = ((FSoftObjectPtr)SeqForSourceOut).ToAssetPathName();
				}
				dataLayersTransitionTask.SeqMarkBeforeModifyMat = SeqMarkBeforeModifyMatForSourceOut;
			}
		}
		dataLayersTransitionTask.ShouldWaitDataLayersActivateFinish = WaitDataLayerStreamingRadius > 0f;
		dataLayersTransitionTask.WaitDataLayerStreamingRadius = MathUtils.Instance.Clamp(WaitDataLayerStreamingRadius, 0f, 7000f);
		dataLayersTransitionTask.MaxTimeForWaitDataLayerActivateFinish = MaxTimeForWaitDataLayerActivateFinish;
		dataLayersTransitionTask.ShouldModifyBudgetDuringWaitDataLayerActivateFinish = true;
		dataLayersTransitionTask.TaskFinishCallback = OnTransitionTaskFinish;
		Log instance6 = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer6 = default;
		buffer6[0] = ("Volume", UKismetSystemLibrary.GetPathName((UObject)(object)this));
		buffer6[1] = ("State", ((AWorldPartitionTriggerVolume)this).State);
		buffer6[2] = ("DataLayersToActivate", dataLayersTransitionTask.ToActivateDataLayerNames);
		buffer6[3] = ("DataLayersToDeactivate", dataLayersTransitionTask.ToDeactivateDataLayerNames);
		instance6.Info((ELogModule)101, (ELogAuthor)40, "[TsTransitionWorldPartitionTriggerVolume] 添加DataLayer过渡切换Task", (ReadOnlySpan<(string, object)>)buffer6);
		TransitionTaskQueue.Push(dataLayersTransitionTask);
		TryStartNextTask();
	}

	private void TryStartNextTask()
	{
		if (!IsEndingPlay && ExecutingTransitionTasks.Count <= 0)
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
		task.MatDataForActivating = null;
		task.MatDataForDeactivating = null;
		task.SeqData = null;
		task.TaskFinishCallback = null;
		ExecutingTransitionTasks.Remove(task);
		if (!IsEndingPlay)
		{
			TryStartNextTask();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveEndPlay(EEndPlayReason endPlayReason)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsTransitionWorldPartitionTriggerVolume) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveEndPlay"), StaticClass(), ref num, ref num2))
		{
			ReceiveEndPlay_Implementation(endPlayReason);
			return;
		}
		__ReceiveEndPlay_FunctionParams* ptr = (__ReceiveEndPlay_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__ReceiveEndPlay_FunctionParams)ptr).EndPlayReason = (TEnumAsByte<EEndPlayReason>)(byte)endPlayReason;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void ReceiveEndPlay_Implementation(EEndPlayReason endPlayReason)
	{
		IsEndingPlay = true;
		TransitionTaskQueue.Clear();
		foreach (DataLayersTransitionTask item in new List<DataLayersTransitionTask>(ExecutingTransitionTasks))
		{
			item.AbortTask();
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/NewWorld/TriggerItems/TsTransitionWorldPartitionTriggerVolume.TsTransitionWorldPartitionTriggerVolume_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTransitionWorldPartitionTriggerVolume()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTransitionWorldPartitionTriggerVolume(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTransitionWorldPartitionTriggerVolume(nint NativeObjectPtr)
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

	protected virtual void __CPPCALL_OnStateChanged_Implementation()
	{
		((AWorldPartitionTriggerVolume)this).OnStateChanged_Implementation();
	}

	protected unsafe virtual void __CPPCALL_ReceiveEndPlay_Implementation(__ReceiveEndPlay_FunctionParams* __Params)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		EEndPlayReason endPlayReason = TEnumAsByte<EEndPlayReason>.op_Implicit(((__ReceiveEndPlay_FunctionParams)__Params).EndPlayReason);
		ReceiveEndPlay_Implementation(endPlayReason);
	}
}
