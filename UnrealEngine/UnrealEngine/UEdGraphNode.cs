using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.EdGraphNode")]
[UnrealStructLayout(200, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 200)]
public class UEdGraphNode : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.EdGraphNode";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_NodePosX;

	internal static int __PropertyOffset_NodePosY;

	internal static int __PropertyOffset_NodeWidth;

	internal static int __PropertyOffset_NodeHeight;

	internal static int __PropertyOffset_bDisplayAsDisabled;

	internal static byte __PropertyMask_bDisplayAsDisabled;

	internal static int __PropertyOffset_bUserSetEnabledState;

	internal static byte __PropertyMask_bUserSetEnabledState;

	internal static int __PropertyOffset_bIsNodeEnabled_DEPRECATED;

	internal static byte __PropertyMask_bIsNodeEnabled_DEPRECATED;

	internal static int __PropertyOffset_bHasCompilerMessage;

	internal static byte __PropertyMask_bHasCompilerMessage;

	internal static int __PropertyOffset_NodeComment;

	internal static int __PropertyOffset_ErrorType;

	internal static int __PropertyOffset_ErrorMsg;

	internal static int __PropertyOffset_NodeGuid;

	public unsafe int NodePosX
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_NodePosX);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_NodePosX) = value;
		}
	}

	public unsafe int NodePosY
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_NodePosY);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_NodePosY) = value;
		}
	}

	public unsafe int NodeWidth
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_NodeWidth);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_NodeWidth) = value;
		}
	}

	public unsafe int NodeHeight
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_NodeHeight);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_NodeHeight) = value;
		}
	}

	public unsafe bool bDisplayAsDisabled
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDisplayAsDisabled) & __PropertyMask_bDisplayAsDisabled) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDisplayAsDisabled) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDisplayAsDisabled) & ~__PropertyMask_bDisplayAsDisabled) | (value ? __PropertyMask_bDisplayAsDisabled : 0));
		}
	}

	public unsafe bool bUserSetEnabledState
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUserSetEnabledState) & __PropertyMask_bUserSetEnabledState) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUserSetEnabledState) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUserSetEnabledState) & ~__PropertyMask_bUserSetEnabledState) | (value ? __PropertyMask_bUserSetEnabledState : 0));
		}
	}

	public unsafe bool bIsNodeEnabled_DEPRECATED
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsNodeEnabled_DEPRECATED) & __PropertyMask_bIsNodeEnabled_DEPRECATED) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsNodeEnabled_DEPRECATED) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsNodeEnabled_DEPRECATED) & ~__PropertyMask_bIsNodeEnabled_DEPRECATED) | (value ? __PropertyMask_bIsNodeEnabled_DEPRECATED : 0));
		}
	}

	public unsafe bool bHasCompilerMessage
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bHasCompilerMessage) & __PropertyMask_bHasCompilerMessage) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bHasCompilerMessage) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bHasCompilerMessage) & ~__PropertyMask_bHasCompilerMessage) | (value ? __PropertyMask_bHasCompilerMessage : 0));
		}
	}

	public unsafe string NodeComment
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_NodeComment));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_NodeComment), value);
		}
	}

	public unsafe int ErrorType
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ErrorType);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ErrorType) = value;
		}
	}

	public unsafe string ErrorMsg
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_ErrorMsg));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_ErrorMsg), value);
		}
	}

	public unsafe FGuid NodeGuid
	{
		get
		{
			return *(FGuid*)(NativePtr + __PropertyOffset_NodeGuid);
		}
		set
		{
			*(FGuid*)(NativePtr + __PropertyOffset_NodeGuid) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UEdGraphNode()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UEdGraphNode(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UEdGraphNode()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.EdGraphNode");
	}

	protected UEdGraphNode(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
