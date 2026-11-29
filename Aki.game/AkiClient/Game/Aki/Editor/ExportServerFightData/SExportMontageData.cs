using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Editor.ExportServerFightData;

[UnrealObjectPath("/Game/Aki/Editor/ExportServerFightData/SExportMontageData.SExportMontageData")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SExportMontageData : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Editor/ExportServerFightData/SExportMontageData.SExportMontageData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ID;

	internal static int __PropertyOffset_AN;

	private TArray<SExportMontageNotifyData>? _AN;

	internal static int __PropertyOffset_AssetPath;

	internal static int __PropertyOffset_SectionInfoList;

	private TArray<SExportMontageSection>? _SectionInfoList;

	internal static int __PropertyOffset_AssetPathHash;

	internal static int __PropertyOffset_GameplayType;

	public unsafe int ID
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ID);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ID) = value;
		}
	}

	public TArray<SExportMontageNotifyData> AN
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AN ?? (_AN = new TArray<SExportMontageNotifyData>(((UnrealObject)this).NativePtr + __PropertyOffset_AN, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SExportMontageNotifyData>(AN, value);
		}
	}

	public unsafe string AssetPath
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AssetPath));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AssetPath), value);
		}
	}

	public TArray<SExportMontageSection> SectionInfoList
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SectionInfoList ?? (_SectionInfoList = new TArray<SExportMontageSection>(((UnrealObject)this).NativePtr + __PropertyOffset_SectionInfoList, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SExportMontageSection>(SectionInfoList, value);
		}
	}

	public unsafe int AssetPathHash
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AssetPathHash);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AssetPathHash) = value;
		}
	}

	public unsafe TEnumAsByte<EExportGameplayType> GameplayType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EExportGameplayType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_GameplayType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_GameplayType), value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Editor/ExportServerFightData/SExportMontageData.SExportMontageData", ref _ScriptStructPtr));
	}

	public SExportMontageData()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SExportMontageData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SExportMontageData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SExportMontageData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SExportMontageData(Pointer, MemoryOwner);
	}
}
