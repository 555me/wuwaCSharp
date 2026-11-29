using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Common.Struct;

[UnrealObjectPath("/Game/Aki/Data/Common/Struct/SCharacterLocationsAndRadius.SCharacterLocationsAndRadius")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SCharacterLocationsAndRadius : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Common/Struct/SCharacterLocationsAndRadius.SCharacterLocationsAndRadius";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Locations;

	private TArray<FVectorDouble>? _Locations;

	internal static int __PropertyOffset_Radius;

	private TArray<float>? _Radius;

	internal static int __PropertyOffset_HalfHeight;

	private TArray<float>? _HalfHeight;

	public TArray<FVectorDouble> Locations
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Locations ?? (_Locations = new TArray<FVectorDouble>(((UnrealObject)this).NativePtr + __PropertyOffset_Locations, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<FVectorDouble>(Locations, value);
		}
	}

	public TArray<float> Radius
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Radius ?? (_Radius = new TArray<float>(((UnrealObject)this).NativePtr + __PropertyOffset_Radius, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<float>(Radius, value);
		}
	}

	public TArray<float> HalfHeight
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _HalfHeight ?? (_HalfHeight = new TArray<float>(((UnrealObject)this).NativePtr + __PropertyOffset_HalfHeight, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<float>(HalfHeight, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Common/Struct/SCharacterLocationsAndRadius.SCharacterLocationsAndRadius", ref _ScriptStructPtr));
	}

	public SCharacterLocationsAndRadius()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SCharacterLocationsAndRadius(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SCharacterLocationsAndRadius(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SCharacterLocationsAndRadius(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SCharacterLocationsAndRadius(Pointer, MemoryOwner);
	}
}
