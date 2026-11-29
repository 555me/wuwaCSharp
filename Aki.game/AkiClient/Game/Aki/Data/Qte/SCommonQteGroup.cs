using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Qte;

[UnrealObjectPath("/Game/Aki/Data/Qte/SCommonQteGroup.SCommonQteGroup")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SCommonQteGroup : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Qte/SCommonQteGroup.SCommonQteGroup";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Desc;

	internal static int __PropertyOffset_CommonQteIdSet;

	private TSet<int>? _CommonQteIdSet;

	internal static int __PropertyOffset_MainQteId;

	internal static int __PropertyOffset_Duration;

	internal static int __PropertyOffset_LeastDuration;

	internal static int __PropertyOffset_TimeDilation;

	internal static int __PropertyOffset_ToleranceTime;

	public unsafe string Desc
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Desc));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Desc), value);
		}
	}

	public TSet<int> CommonQteIdSet
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CommonQteIdSet ?? (_CommonQteIdSet = new TSet<int>(((UnrealObject)this).NativePtr + __PropertyOffset_CommonQteIdSet, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TSetExtensions.CopyAssign<int>(CommonQteIdSet, value);
		}
	}

	public unsafe int MainQteId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MainQteId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MainQteId) = value;
		}
	}

	public unsafe float Duration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Duration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Duration) = value;
		}
	}

	public unsafe float LeastDuration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LeastDuration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LeastDuration) = value;
		}
	}

	public unsafe float TimeDilation
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TimeDilation);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TimeDilation) = value;
		}
	}

	public unsafe float ToleranceTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ToleranceTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ToleranceTime) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Qte/SCommonQteGroup.SCommonQteGroup", ref _ScriptStructPtr));
	}

	public SCommonQteGroup()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SCommonQteGroup(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SCommonQteGroup(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SCommonQteGroup(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SCommonQteGroup(Pointer, MemoryOwner);
	}
}
