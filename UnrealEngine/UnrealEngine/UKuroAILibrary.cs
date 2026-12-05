using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAI.KuroAILibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroAILibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __SetBtNodePropertyFromString_FunctionParams
	{
		[FieldOffset(0)]
		public nint TaskNode;

		[FieldOffset(8)]
		public FName PropertyName;

		[FieldOffset(24)]
		public FString NewValue;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SaveBehaviorTreeNodeInfoWithSubtree_FunctionParams
	{
		[FieldOffset(0)]
		public nint BTComp;

		[FieldOffset(8)]
		public byte OutRecord;

		[FieldOffset(24)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 96)]
	protected ref struct __SaveBehaviorTreeNodeInfo_FunctionParams
	{
		[FieldOffset(0)]
		public nint BTComp;

		[FieldOffset(8)]
		public byte OutSavedInfoMap;

		[FieldOffset(88)]
		public int MaxNodeNum;

		[FieldOffset(92)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __ResetRandomNode_FunctionParams
	{
		[FieldOffset(0)]
		public nint BTComp;

		[FieldOffset(8)]
		public nint Node;

		[FieldOffset(16)]
		public byte WeightsOverride;
	}

	[StructLayout(LayoutKind.Explicit, Size = 104)]
	protected ref struct __LoadBehaviorTreeNodeInfoFromRecordItem_FunctionParams
	{
		[FieldOffset(0)]
		public nint BTComp;

		[FieldOffset(8)]
		public byte InItem;

		[FieldOffset(96)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 96)]
	protected ref struct __LoadBehaviorTreeNodeInfo_FunctionParams
	{
		[FieldOffset(0)]
		public nint BTComp;

		[FieldOffset(8)]
		public byte InSavedInfoMap;

		[FieldOffset(88)]
		public int MaxNodeNum;

		[FieldOffset(92)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetNodeFromSubtree_FunctionParams
	{
		[FieldOffset(0)]
		public nint BTComp;

		[FieldOffset(8)]
		public int SubTreeNodeId;

		[FieldOffset(12)]
		public int NodeId;

		[FieldOffset(16)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetNodeFromBehaviorTree_FunctionParams
	{
		[FieldOffset(0)]
		public nint BTComp;

		[FieldOffset(8)]
		public int NodeId;

		[FieldOffset(16)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetCurrentRootNode_FunctionParams
	{
		[FieldOffset(0)]
		public nint BTComp;

		[FieldOffset(8)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __DumpBtNodeAllProperties_FunctionParams
	{
		[FieldOffset(0)]
		public nint TaskNode;
	}

	public new const string __ObjectPath = "/Script/KuroAI.KuroAILibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __SetBtNodePropertyFromString_NativeFunctionPtr;

	private static nint __SaveBehaviorTreeNodeInfoWithSubtree_NativeFunctionPtr;

	private static nint __SaveBehaviorTreeNodeInfo_NativeFunctionPtr;

	private static nint __ResetRandomNode_NativeFunctionPtr;

	private static nint __LoadBehaviorTreeNodeInfoFromRecordItem_NativeFunctionPtr;

	private static nint __LoadBehaviorTreeNodeInfo_NativeFunctionPtr;

	private static nint __GetNodeFromSubtree_NativeFunctionPtr;

	private static nint __GetNodeFromBehaviorTree_NativeFunctionPtr;

	private static nint __GetCurrentRootNode_NativeFunctionPtr;

	private static nint __DumpBtNodeAllProperties_NativeFunctionPtr;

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

	[SkipLocalsInit]
	public unsafe static void SetBtNodePropertyFromString(UBTNode? TaskNode, FName PropertyName, string NewValue)
	{
		__SetBtNodePropertyFromString_FunctionParams* ptr = (__SetBtNodePropertyFromString_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetBtNodePropertyFromString_NativeFunctionPtr, ptr);
		ptr->TaskNode = TaskNode?.NativePtr ?? IntPtr.Zero;
		ptr->PropertyName = PropertyName;
		FString.CopyFrom(&ptr->NewValue, NewValue);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetBtNodePropertyFromString_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetBtNodePropertyFromString_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static bool SaveBehaviorTreeNodeInfoWithSubtree(UBehaviorTreeComponent? BTComp, ref FBtSaveLoadRecord? OutRecord)
	{
		__SaveBehaviorTreeNodeInfoWithSubtree_FunctionParams* ptr = (__SaveBehaviorTreeNodeInfoWithSubtree_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SaveBehaviorTreeNodeInfoWithSubtree_NativeFunctionPtr, ptr);
		ptr->BTComp = BTComp?.NativePtr ?? IntPtr.Zero;
		if (OutRecord != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FBtSaveLoadRecord.StaticStruct(), (nint)(&ptr->OutRecord), OutRecord.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SaveBehaviorTreeNodeInfoWithSubtree_NativeFunctionPtr, ptr);
		if (OutRecord != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FBtSaveLoadRecord.StaticStruct(), OutRecord.NativePtr, (nint)(&ptr->OutRecord));
		}
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__SaveBehaviorTreeNodeInfoWithSubtree_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static bool SaveBehaviorTreeNodeInfo(UBehaviorTreeComponent? BTComp, ref TMap<int, int>? OutSavedInfoMap, int MaxNodeNum = 10000)
	{
		__SaveBehaviorTreeNodeInfo_FunctionParams* ptr = (__SaveBehaviorTreeNodeInfo_FunctionParams*)(((long)stackalloc byte[111] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SaveBehaviorTreeNodeInfo_NativeFunctionPtr, ptr);
		ptr->BTComp = BTComp?.NativePtr ?? IntPtr.Zero;
		TMap<int, int>? obj = OutSavedInfoMap;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutSavedInfoMap));
		}
		ptr->MaxNodeNum = MaxNodeNum;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SaveBehaviorTreeNodeInfo_NativeFunctionPtr, ptr);
		OutSavedInfoMap?.MoveAssign((nint)(&ptr->OutSavedInfoMap));
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__SaveBehaviorTreeNodeInfo_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static void ResetRandomNode(UBehaviorTreeComponent? BTComp, UBTNode? Node, TArray<int>? WeightsOverride)
	{
		__ResetRandomNode_FunctionParams* ptr = (__ResetRandomNode_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ResetRandomNode_NativeFunctionPtr, ptr);
		ptr->BTComp = BTComp?.NativePtr ?? IntPtr.Zero;
		ptr->Node = Node?.NativePtr ?? IntPtr.Zero;
		WeightsOverride?.CopyTo((nint)(&ptr->WeightsOverride));
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ResetRandomNode_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__ResetRandomNode_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static bool LoadBehaviorTreeNodeInfoFromRecordItem(UBehaviorTreeComponent? BTComp, in FBtSaveLoadRecordItem? InItem)
	{
		__LoadBehaviorTreeNodeInfoFromRecordItem_FunctionParams* ptr = (__LoadBehaviorTreeNodeInfoFromRecordItem_FunctionParams*)(((long)stackalloc byte[119] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__LoadBehaviorTreeNodeInfoFromRecordItem_NativeFunctionPtr, ptr);
		ptr->BTComp = BTComp?.NativePtr ?? IntPtr.Zero;
		if (InItem != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FBtSaveLoadRecordItem.StaticStruct(), (nint)(&ptr->InItem), InItem.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __LoadBehaviorTreeNodeInfoFromRecordItem_NativeFunctionPtr, ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__LoadBehaviorTreeNodeInfoFromRecordItem_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static bool LoadBehaviorTreeNodeInfo(UBehaviorTreeComponent? BTComp, in TMap<int, int>? InSavedInfoMap, int MaxNodeNum = 10000)
	{
		__LoadBehaviorTreeNodeInfo_FunctionParams* ptr = (__LoadBehaviorTreeNodeInfo_FunctionParams*)(((long)stackalloc byte[111] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__LoadBehaviorTreeNodeInfo_NativeFunctionPtr, ptr);
		ptr->BTComp = BTComp?.NativePtr ?? IntPtr.Zero;
		TMap<int, int>? obj = InSavedInfoMap;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InSavedInfoMap));
		}
		ptr->MaxNodeNum = MaxNodeNum;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __LoadBehaviorTreeNodeInfo_NativeFunctionPtr, ptr);
		InSavedInfoMap?.MoveAssign((nint)(&ptr->InSavedInfoMap));
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__LoadBehaviorTreeNodeInfo_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static UBTNode? GetNodeFromSubtree(UBehaviorTreeComponent? BTComp, int SubTreeNodeId, int NodeId)
	{
		__GetNodeFromSubtree_FunctionParams* ptr = (__GetNodeFromSubtree_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetNodeFromSubtree_NativeFunctionPtr, ptr);
		ptr->BTComp = BTComp?.NativePtr ?? IntPtr.Zero;
		ptr->SubTreeNodeId = SubTreeNodeId;
		ptr->NodeId = NodeId;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetNodeFromSubtree_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UBTNode>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe static UBTNode? GetNodeFromBehaviorTree(UBehaviorTreeComponent? BTComp, int NodeId)
	{
		__GetNodeFromBehaviorTree_FunctionParams* ptr = (__GetNodeFromBehaviorTree_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetNodeFromBehaviorTree_NativeFunctionPtr, ptr);
		ptr->BTComp = BTComp?.NativePtr ?? IntPtr.Zero;
		ptr->NodeId = NodeId;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetNodeFromBehaviorTree_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UBTNode>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe static UBTNode? GetCurrentRootNode(UBehaviorTreeComponent? BTComp)
	{
		__GetCurrentRootNode_FunctionParams* ptr = (__GetCurrentRootNode_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetCurrentRootNode_NativeFunctionPtr, ptr);
		ptr->BTComp = BTComp?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetCurrentRootNode_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UBTNode>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe static void DumpBtNodeAllProperties(UBTNode? TaskNode)
	{
		__DumpBtNodeAllProperties_FunctionParams* ptr = (__DumpBtNodeAllProperties_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__DumpBtNodeAllProperties_NativeFunctionPtr, ptr);
		ptr->TaskNode = TaskNode?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __DumpBtNodeAllProperties_NativeFunctionPtr, ptr);
	}

	static UKuroAILibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroAI.KuroAILibrary");
	}

	protected UKuroAILibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
