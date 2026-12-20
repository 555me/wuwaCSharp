using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.EngineShowFlagsSetting")]
[UnrealStructLayout(24, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 24)]
public class FEngineShowFlagsSetting : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.EngineShowFlagsSetting";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ShowFlagName;

	internal static int __PropertyOffset_Enabled;

	public unsafe string ShowFlagName
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_ShowFlagName));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_ShowFlagName), value);
		}
	}

	public unsafe bool Enabled
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_Enabled);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_Enabled) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.EngineShowFlagsSetting", ref _ScriptStructPtr);
	}

	public FEngineShowFlagsSetting()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FEngineShowFlagsSetting(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FEngineShowFlagsSetting(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FEngineShowFlagsSetting(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FEngineShowFlagsSetting(Pointer, MemoryOwner);
	}
}
