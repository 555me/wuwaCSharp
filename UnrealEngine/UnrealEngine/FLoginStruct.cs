using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSDK.LoginStruct")]
[UnrealStructLayout(88, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 88)]
public class FLoginStruct : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroSDK.LoginStruct";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_LoginCode;

	internal static int __PropertyOffset_Uid;

	internal static int __PropertyOffset_UserName;

	internal static int __PropertyOffset_Token;

	internal static int __PropertyOffset_ChannelId;

	internal static int __PropertyOffset_ExParams;

	public unsafe byte LoginCode
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_LoginCode);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_LoginCode) = value;
		}
	}

	public unsafe string Uid
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_Uid));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_Uid), value);
		}
	}

	public unsafe string UserName
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_UserName));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_UserName), value);
		}
	}

	public unsafe string Token
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_Token));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_Token), value);
		}
	}

	public unsafe string ChannelId
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_ChannelId));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_ChannelId), value);
		}
	}

	public unsafe string ExParams
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_ExParams));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_ExParams), value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroSDK.LoginStruct", ref _ScriptStructPtr);
	}

	public FLoginStruct()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FLoginStruct(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FLoginStruct(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FLoginStruct(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FLoginStruct(Pointer, MemoryOwner);
	}
}
