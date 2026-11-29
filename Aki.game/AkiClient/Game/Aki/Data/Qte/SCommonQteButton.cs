using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Qte;

[UnrealObjectPath("/Game/Aki/Data/Qte/SCommonQteButton.SCommonQteButton")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SCommonQteButton : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Qte/SCommonQteButton.SCommonQteButton";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ActionType;

	internal static int __PropertyOffset_ActionId;

	internal static int __PropertyOffset_Action;

	internal static int __PropertyOffset_Icon;

	internal static int __PropertyOffset_AnchorHAlign;

	internal static int __PropertyOffset_AnchorVAlign;

	internal static int __PropertyOffset_AnchorOffset;

	internal static int __PropertyOffset_AnchorRotation;

	internal static int __PropertyOffset_TextId;

	public unsafe TEnumAsByte<ECommonQteActionType> ActionType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECommonQteActionType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ActionType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ActionType), value);
		}
	}

	public unsafe int ActionId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ActionId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ActionId) = value;
		}
	}

	public unsafe TEnumAsByte<ECommonQteInputAction> Action
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECommonQteInputAction>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Action));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Action), value);
		}
	}

	public TSoftObjectPtr<ULGUITexturePackerSpriteData> Icon
	{
		get
		{
			return new TSoftObjectPtr<ULGUITexturePackerSpriteData>(((UnrealObject)this).NativePtr + __PropertyOffset_Icon, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_Icon, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe UIAnchorHorizontalAlign AnchorHAlign
	{
		get
		{
			return (UIAnchorHorizontalAlign)(*(byte*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnchorHAlign));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Expected I4, but got Unknown
			*(sbyte*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnchorHAlign) = (sbyte)(int)value;
		}
	}

	public unsafe UIAnchorVerticalAlign AnchorVAlign
	{
		get
		{
			return (UIAnchorVerticalAlign)(*(byte*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnchorVAlign));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Expected I4, but got Unknown
			*(sbyte*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnchorVAlign) = (sbyte)(int)value;
		}
	}

	public unsafe FVector2D AnchorOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnchorOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnchorOffset), value);
		}
	}

	public unsafe FRotator AnchorRotation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnchorRotation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnchorRotation), value);
		}
	}

	public unsafe string TextId
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TextId));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TextId), value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Qte/SCommonQteButton.SCommonQteButton", ref _ScriptStructPtr));
	}

	public SCommonQteButton()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SCommonQteButton(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SCommonQteButton(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SCommonQteButton(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SCommonQteButton(Pointer, MemoryOwner);
	}
}
