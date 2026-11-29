using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAI.KuroAILibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroAILibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroAI.KuroAILibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroAILibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroAILibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static void SetBtNodePropertyFromString(UBTNode? TaskNode, FName PropertyName, string NewValue)
	{
		FString NewValue2 = FString.AllocTemp(NewValue);
		__SetBtNodePropertyFromString_Internal(TaskNode?.NativePtr ?? IntPtr.Zero, PropertyName, in NewValue2);
		FString.NativeDestruct(&NewValue2);
	}

	public static bool SaveBehaviorTreeNodeInfoWithSubtree(UBehaviorTreeComponent? BTComp, ref FBtSaveLoadRecord? OutRecord)
	{
		return __SaveBehaviorTreeNodeInfoWithSubtree_Internal(BTComp?.NativePtr ?? IntPtr.Zero, (OutRecord ?? new FBtSaveLoadRecord()).NativePtr);
	}

	public static bool SaveBehaviorTreeNodeInfo(UBehaviorTreeComponent? BTComp, ref TMap<int, int>? OutSavedInfoMap, int MaxNodeNum = 10000)
	{
		return __SaveBehaviorTreeNodeInfo_Internal(BTComp?.NativePtr ?? IntPtr.Zero, (OutSavedInfoMap ?? new TMap<int, int>()).NativeMapPtr, MaxNodeNum);
	}

	public static void ResetRandomNode(UBehaviorTreeComponent? BTComp, UBTNode? Node, TArray<int>? WeightsOverride)
	{
		__ResetRandomNode_Internal(BTComp?.NativePtr ?? IntPtr.Zero, Node?.NativePtr ?? IntPtr.Zero, (WeightsOverride ?? new TArray<int>()).NativePtr);
	}

	public static bool LoadBehaviorTreeNodeInfoFromRecordItem(UBehaviorTreeComponent? BTComp, in FBtSaveLoadRecordItem? InItem)
	{
		return __LoadBehaviorTreeNodeInfoFromRecordItem_Internal(BTComp?.NativePtr ?? IntPtr.Zero, (InItem ?? new FBtSaveLoadRecordItem()).NativePtr);
	}

	public static bool LoadBehaviorTreeNodeInfo(UBehaviorTreeComponent? BTComp, in TMap<int, int>? InSavedInfoMap, int MaxNodeNum = 10000)
	{
		return __LoadBehaviorTreeNodeInfo_Internal(BTComp?.NativePtr ?? IntPtr.Zero, (InSavedInfoMap ?? new TMap<int, int>()).NativeMapPtr, MaxNodeNum);
	}

	public static UBTNode? GetNodeFromSubtree(UBehaviorTreeComponent? BTComp, int SubTreeNodeId, int NodeId)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UBTNode>(__GetNodeFromSubtree_Internal(BTComp?.NativePtr ?? IntPtr.Zero, SubTreeNodeId, NodeId));
	}

	public static UBTNode? GetNodeFromBehaviorTree(UBehaviorTreeComponent? BTComp, int NodeId)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UBTNode>(__GetNodeFromBehaviorTree_Internal(BTComp?.NativePtr ?? IntPtr.Zero, NodeId));
	}

	public static UBTNode? GetCurrentRootNode(UBehaviorTreeComponent? BTComp)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UBTNode>(__GetCurrentRootNode_Internal(BTComp?.NativePtr ?? IntPtr.Zero));
	}

	public static void DumpBtNodeAllProperties(UBTNode? TaskNode)
	{
		__DumpBtNodeAllProperties_Internal(TaskNode?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBtNodePropertyFromString_Internal(nint TaskNode, FName PropertyName, in FString NewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SaveBehaviorTreeNodeInfoWithSubtree_Internal(nint BTComp, nint OutRecord);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SaveBehaviorTreeNodeInfo_Internal(nint BTComp, nint OutSavedInfoMap, int MaxNodeNum);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetRandomNode_Internal(nint BTComp, nint Node, nint WeightsOverride);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __LoadBehaviorTreeNodeInfoFromRecordItem_Internal(nint BTComp, nint InItem);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __LoadBehaviorTreeNodeInfo_Internal(nint BTComp, nint InSavedInfoMap, int MaxNodeNum);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetNodeFromSubtree_Internal(nint BTComp, int SubTreeNodeId, int NodeId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetNodeFromBehaviorTree_Internal(nint BTComp, int NodeId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetCurrentRootNode_Internal(nint BTComp);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DumpBtNodeAllProperties_Internal(nint TaskNode);

	static UKuroAILibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroAI.KuroAILibrary");
	}

	protected UKuroAILibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
