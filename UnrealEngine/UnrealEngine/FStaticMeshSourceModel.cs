#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.StaticMeshSourceModel")]
[UnrealStructLayout(320, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 320)]
public class FStaticMeshSourceModel : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.StaticMeshSourceModel";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_BuildSettings;

	private FMeshBuildSettings? _BuildSettings;

	internal static int __PropertyOffset_LODDistance_DEPRECATED;

	internal static int __PropertyOffset_SourceImportFilename;

	public FMeshBuildSettings BuildSettings
	{
		get
		{
			FastCheckIsValid();
			return _BuildSettings ?? (_BuildSettings = new FMeshBuildSettings(NativePtr + __PropertyOffset_BuildSettings, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMeshBuildSettings.StaticStruct(), NativePtr + __PropertyOffset_BuildSettings, value.NativePtr);
		}
	}

	public unsafe float LODDistance_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LODDistance_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LODDistance_DEPRECATED) = value;
		}
	}

	public unsafe string SourceImportFilename
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_SourceImportFilename));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_SourceImportFilename), value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.StaticMeshSourceModel", ref _ScriptStructPtr);
	}

	public FStaticMeshSourceModel()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FStaticMeshSourceModel(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FStaticMeshSourceModel(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FStaticMeshSourceModel(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FStaticMeshSourceModel(Pointer, MemoryOwner);
	}
}
