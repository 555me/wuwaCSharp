using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Character.Vision;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Editor.ExportServerFightData;

[UnrealObjectPath("/Game/Aki/Editor/ExportServerFightData/SExportVisionData.SExportVisionData")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SExportVisionData : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Editor/ExportServerFightData/SExportVisionData.SExportVisionData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Id;

	internal static int __PropertyOffset_SkillID;

	internal static int __PropertyOffset_GourdBullet;

	private TArray<long>? _GourdBullet;

	internal static int __PropertyOffset_TemplateId;

	internal static int __PropertyOffset_Type;

	public unsafe int Id
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Id);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Id) = value;
		}
	}

	public unsafe int SkillID
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillID);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillID) = value;
		}
	}

	public TArray<long> GourdBullet
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _GourdBullet ?? (_GourdBullet = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_GourdBullet, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(GourdBullet, value);
		}
	}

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

	public unsafe TEnumAsByte<EVisionType> Type
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EVisionType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Type));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Type), value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Editor/ExportServerFightData/SExportVisionData.SExportVisionData", ref _ScriptStructPtr));
	}

	public SExportVisionData()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SExportVisionData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SExportVisionData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SExportVisionData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SExportVisionData(Pointer, MemoryOwner);
	}
}
