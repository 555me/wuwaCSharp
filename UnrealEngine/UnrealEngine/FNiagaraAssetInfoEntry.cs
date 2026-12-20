using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Niagara.NiagaraAssetInfoEntry")]
[UnrealStructLayout(56, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 56)]
public class FNiagaraAssetInfoEntry : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Niagara.NiagaraAssetInfoEntry";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_AssetName;

	internal static int __PropertyOffset_AssetPath;

	internal static int __PropertyOffset_Particles;

	internal static int __PropertyOffset_Emitters;

	internal static int __PropertyOffset_ActiveInstances;

	internal static int __PropertyOffset_ScalabilityInstances;

	internal static int __PropertyOffset_TotalInstances;

	public unsafe string AssetName
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_AssetName));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_AssetName), value);
		}
	}

	public unsafe string AssetPath
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_AssetPath));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_AssetPath), value);
		}
	}

	public unsafe int Particles
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Particles);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Particles) = value;
		}
	}

	public unsafe int Emitters
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Emitters);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Emitters) = value;
		}
	}

	public unsafe int ActiveInstances
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ActiveInstances);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ActiveInstances) = value;
		}
	}

	public unsafe int ScalabilityInstances
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ScalabilityInstances);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ScalabilityInstances) = value;
		}
	}

	public unsafe int TotalInstances
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_TotalInstances);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_TotalInstances) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Niagara.NiagaraAssetInfoEntry", ref _ScriptStructPtr);
	}

	public FNiagaraAssetInfoEntry()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FNiagaraAssetInfoEntry(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FNiagaraAssetInfoEntry(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FNiagaraAssetInfoEntry(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FNiagaraAssetInfoEntry(Pointer, MemoryOwner);
	}
}
