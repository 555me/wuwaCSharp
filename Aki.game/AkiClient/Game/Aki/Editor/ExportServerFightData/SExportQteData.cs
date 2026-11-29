using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Editor.ExportServerFightData;

[UnrealObjectPath("/Game/Aki/Editor/ExportServerFightData/SExportQteData.SExportQteData")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SExportQteData : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Editor/ExportServerFightData/SExportQteData.SExportQteData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Buffs;

	private TArray<long>? _Buffs;

	internal static int __PropertyOffset_Bullets;

	private TArray<long>? _Bullets;

	public TArray<long> Buffs
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Buffs ?? (_Buffs = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_Buffs, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(Buffs, value);
		}
	}

	public TArray<long> Bullets
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Bullets ?? (_Bullets = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_Bullets, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(Bullets, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Editor/ExportServerFightData/SExportQteData.SExportQteData", ref _ScriptStructPtr));
	}

	public SExportQteData()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SExportQteData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SExportQteData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SExportQteData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SExportQteData(Pointer, MemoryOwner);
	}
}
