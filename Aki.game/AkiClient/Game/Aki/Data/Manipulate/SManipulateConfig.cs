using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Manipulate;

[UnrealObjectPath("/Game/Aki/Data/Manipulate/SManipulateConfig.SManipulateConfig")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SManipulateConfig : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Manipulate/SManipulateConfig.SManipulateConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ConfigName;

	internal static int __PropertyOffset_ManipulatePoints;

	private TArray<SManipulatePointInfo>? _ManipulatePoints;

	internal static int __PropertyOffset_Duration;

	public unsafe FName ConfigName
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ConfigName));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ConfigName), value);
		}
	}

	public TArray<SManipulatePointInfo> ManipulatePoints
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ManipulatePoints ?? (_ManipulatePoints = new TArray<SManipulatePointInfo>(((UnrealObject)this).NativePtr + __PropertyOffset_ManipulatePoints, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SManipulatePointInfo>(ManipulatePoints, value);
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

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Manipulate/SManipulateConfig.SManipulateConfig", ref _ScriptStructPtr));
	}

	public SManipulateConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SManipulateConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SManipulateConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SManipulateConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SManipulateConfig(Pointer, MemoryOwner);
	}
}
