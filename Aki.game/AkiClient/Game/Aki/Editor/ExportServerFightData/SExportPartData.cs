using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Editor.ExportServerFightData;

[UnrealObjectPath("/Game/Aki/Editor/ExportServerFightData/SExportPartData.SExportPartData")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SExportPartData : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Editor/ExportServerFightData/SExportPartData.SExportPartData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_TemplateId;

	internal static int __PropertyOffset_PartId;

	internal static int __PropertyOffset_PartName;

	internal static int __PropertyOffset_IsActivateAtBirth;

	internal static int __PropertyOffset_PartTag;

	internal static int __PropertyOffset_PartTagActivate;

	internal static int __PropertyOffset_HpInheritRatio;

	internal static int __PropertyOffset_IsWeakness;

	internal static int __PropertyOffset_WeaknessBulletType;

	private TArray<int>? _WeaknessBulletType;

	internal static int __PropertyOffset_IsShield;

	internal static int __PropertyOffset_IsDamageTransmit_;

	internal static int __PropertyOffset_BuffsAttrSnapshot;

	private TArray<long>? _BuffsAttrSnapshot;

	internal static int __PropertyOffset_AssetPath;

	internal static int __PropertyOffset_IsLimitBodyDamageByPartLifeMax;

	public unsafe int TemplateId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_TemplateId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_TemplateId) = value;
		}
	}

	public unsafe int PartId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_PartId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_PartId) = value;
		}
	}

	public unsafe string PartName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PartName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PartName), value);
		}
	}

	public unsafe bool IsActivateAtBirth
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsActivateAtBirth);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsActivateAtBirth) = value;
		}
	}

	public unsafe string PartTag
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PartTag));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PartTag), value);
		}
	}

	public unsafe string PartTagActivate
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PartTagActivate));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PartTagActivate), value);
		}
	}

	public unsafe float HpInheritRatio
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_HpInheritRatio);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_HpInheritRatio) = value;
		}
	}

	public unsafe bool IsWeakness
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsWeakness);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsWeakness) = value;
		}
	}

	public TArray<int> WeaknessBulletType
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _WeaknessBulletType ?? (_WeaknessBulletType = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_WeaknessBulletType, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<int>(WeaknessBulletType, value);
		}
	}

	public unsafe bool IsShield
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsShield);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsShield) = value;
		}
	}

	public unsafe bool IsDamageTransmit_
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsDamageTransmit_);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsDamageTransmit_) = value;
		}
	}

	public TArray<long> BuffsAttrSnapshot
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BuffsAttrSnapshot ?? (_BuffsAttrSnapshot = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_BuffsAttrSnapshot, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(BuffsAttrSnapshot, value);
		}
	}

	public unsafe FName AssetPath
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AssetPath));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AssetPath), value);
		}
	}

	public unsafe bool IsLimitBodyDamageByPartLifeMax
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsLimitBodyDamageByPartLifeMax);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsLimitBodyDamageByPartLifeMax) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Editor/ExportServerFightData/SExportPartData.SExportPartData", ref _ScriptStructPtr));
	}

	public SExportPartData()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SExportPartData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SExportPartData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SExportPartData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SExportPartData(Pointer, MemoryOwner);
	}
}
