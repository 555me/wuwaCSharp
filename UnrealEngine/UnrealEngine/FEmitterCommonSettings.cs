#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroBulletCore.EmitterCommonSettings")]
[UnrealStructLayout(240, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 240)]
public class FEmitterCommonSettings : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroBulletCore.EmitterCommonSettings";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_BasicSettings;

	private FEmitterBasicSettings? _BasicSettings;

	public FEmitterBasicSettings BasicSettings
	{
		get
		{
			FastCheckIsValid();
			return _BasicSettings ?? (_BasicSettings = new FEmitterBasicSettings(NativePtr + __PropertyOffset_BasicSettings, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FEmitterBasicSettings.StaticStruct(), NativePtr + __PropertyOffset_BasicSettings, value.NativePtr);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroBulletCore.EmitterCommonSettings", ref _ScriptStructPtr);
	}

	public FEmitterCommonSettings()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FEmitterCommonSettings(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FEmitterCommonSettings(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FEmitterCommonSettings(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FEmitterCommonSettings(Pointer, MemoryOwner);
	}
}
