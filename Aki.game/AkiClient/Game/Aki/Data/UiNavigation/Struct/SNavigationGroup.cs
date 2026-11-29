using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.UiNavigation.Struct;

[UnrealObjectPath("/Game/Aki/Data/UiNavigation/Struct/SNavigationGroup.SNavigationGroup")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SNavigationGroup : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/UiNavigation/Struct/SNavigationGroup.SNavigationGroup";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_GroupName;

	internal static int __PropertyOffset_GroupType;

	internal static int __PropertyOffset_PrevGroupName;

	internal static int __PropertyOffset_NextGroupName;

	internal static int __PropertyOffset_InsideGroupName;

	internal static int __PropertyOffset_ExtraInsideGroupNameList;

	private TArray<string>? _ExtraInsideGroupNameList;

	internal static int __PropertyOffset_GroupNameMap;

	private TMap<string, string>? _GroupNameMap;

	internal static int __PropertyOffset_HorizontalWrapMode;

	internal static int __PropertyOffset_HorizontalPriorityMode;

	internal static int __PropertyOffset_VerticalWrapMode;

	internal static int __PropertyOffset_VerticalPriorityMode;

	internal static int __PropertyOffset_SelectableMemory;

	internal static int __PropertyOffset_AllowNavigationInSelfDynamic;

	internal static int __PropertyOffset_RefreshNavigation;

	internal static int __PropertyOffset_SuitableListenerByNoDynamic;

	internal static int __PropertyOffset_SlideToLeftOrTop;

	internal static int __PropertyOffset_SlideToRightOrDown;

	internal static int __PropertyOffset_WaitScrollAnimation;

	public unsafe string GroupName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_GroupName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_GroupName), value);
		}
	}

	public unsafe int GroupType
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_GroupType);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_GroupType) = value;
		}
	}

	public unsafe string PrevGroupName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PrevGroupName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PrevGroupName), value);
		}
	}

	public unsafe string NextGroupName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_NextGroupName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_NextGroupName), value);
		}
	}

	public unsafe string InsideGroupName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InsideGroupName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InsideGroupName), value);
		}
	}

	public TArray<string> ExtraInsideGroupNameList
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ExtraInsideGroupNameList ?? (_ExtraInsideGroupNameList = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_ExtraInsideGroupNameList, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<string>(ExtraInsideGroupNameList, value);
		}
	}

	public TMap<string, string> GroupNameMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _GroupNameMap ?? (_GroupNameMap = new TMap<string, string>(((UnrealObject)this).NativePtr + __PropertyOffset_GroupNameMap, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<string, string>(GroupNameMap, value);
		}
	}

	public unsafe UINavigationWrapMode HorizontalWrapMode
	{
		get
		{
			return (UINavigationWrapMode)(*(byte*)(((UnrealObject)this).NativePtr + __PropertyOffset_HorizontalWrapMode));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Expected I4, but got Unknown
			*(sbyte*)(((UnrealObject)this).NativePtr + __PropertyOffset_HorizontalWrapMode) = (sbyte)(int)value;
		}
	}

	public unsafe UINavigationPriorityMode HorizontalPriorityMode
	{
		get
		{
			return (UINavigationPriorityMode)(*(byte*)(((UnrealObject)this).NativePtr + __PropertyOffset_HorizontalPriorityMode));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Expected I4, but got Unknown
			*(sbyte*)(((UnrealObject)this).NativePtr + __PropertyOffset_HorizontalPriorityMode) = (sbyte)(int)value;
		}
	}

	public unsafe UINavigationWrapMode VerticalWrapMode
	{
		get
		{
			return (UINavigationWrapMode)(*(byte*)(((UnrealObject)this).NativePtr + __PropertyOffset_VerticalWrapMode));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Expected I4, but got Unknown
			*(sbyte*)(((UnrealObject)this).NativePtr + __PropertyOffset_VerticalWrapMode) = (sbyte)(int)value;
		}
	}

	public unsafe UINavigationPriorityMode VerticalPriorityMode
	{
		get
		{
			return (UINavigationPriorityMode)(*(byte*)(((UnrealObject)this).NativePtr + __PropertyOffset_VerticalPriorityMode));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Expected I4, but got Unknown
			*(sbyte*)(((UnrealObject)this).NativePtr + __PropertyOffset_VerticalPriorityMode) = (sbyte)(int)value;
		}
	}

	public unsafe bool SelectableMemory
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SelectableMemory);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SelectableMemory) = value;
		}
	}

	public unsafe bool AllowNavigationInSelfDynamic
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AllowNavigationInSelfDynamic);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AllowNavigationInSelfDynamic) = value;
		}
	}

	public unsafe bool RefreshNavigation
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_RefreshNavigation);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_RefreshNavigation) = value;
		}
	}

	public unsafe bool SuitableListenerByNoDynamic
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SuitableListenerByNoDynamic);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SuitableListenerByNoDynamic) = value;
		}
	}

	public unsafe bool SlideToLeftOrTop
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SlideToLeftOrTop);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SlideToLeftOrTop) = value;
		}
	}

	public unsafe bool SlideToRightOrDown
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SlideToRightOrDown);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SlideToRightOrDown) = value;
		}
	}

	public unsafe bool WaitScrollAnimation
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaitScrollAnimation);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaitScrollAnimation) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/UiNavigation/Struct/SNavigationGroup.SNavigationGroup", ref _ScriptStructPtr));
	}

	public SNavigationGroup()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SNavigationGroup(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SNavigationGroup(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SNavigationGroup(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SNavigationGroup(Pointer, MemoryOwner);
	}
}
