using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.GamePlay.Bubble.Structure;

[UnrealObjectPath("/Game/Aki/GamePlay/Bubble/Structure/SBubbleInfo.SBubbleInfo")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SBubbleInfo : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/GamePlay/Bubble/Structure/SBubbleInfo.SBubbleInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_BubbleMesh;

	internal static int __PropertyOffset_BubbleMeshTransform;

	internal static int __PropertyOffset_MaterialSlots;

	private TMap<FName, UMaterialInterface>? _MaterialSlots;

	public unsafe UStaticMesh? BubbleMesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMesh>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BubbleMesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BubbleMesh), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FTransform BubbleMeshTransform
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FTransform>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BubbleMeshTransform));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BubbleMeshTransform), value);
		}
	}

	public TMap<FName, UMaterialInterface> MaterialSlots
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _MaterialSlots ?? (_MaterialSlots = new TMap<FName, UMaterialInterface>(((UnrealObject)this).NativePtr + __PropertyOffset_MaterialSlots, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<FName, UMaterialInterface>(MaterialSlots, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/GamePlay/Bubble/Structure/SBubbleInfo.SBubbleInfo", ref _ScriptStructPtr));
	}

	public SBubbleInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SBubbleInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SBubbleInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SBubbleInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SBubbleInfo(Pointer, MemoryOwner);
	}
}
