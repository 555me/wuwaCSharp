using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Qte;

[UnrealObjectPath("/Game/Aki/Data/Qte/SCommonQte_SelectOption.SCommonQte_SelectOption")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SCommonQte_SelectOption : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Qte/SCommonQte_SelectOption.SCommonQte_SelectOption";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ViewType;

	internal static int __PropertyOffset_UIConfigList;

	private TArray<SCommonQteButton>? _UIConfigList;

	internal static int __PropertyOffset_DefaultOption;

	internal static int __PropertyOffset_IsAttachToActor;

	internal static int __PropertyOffset_AttachConfig;

	public unsafe TEnumAsByte<ECommonQteViewType_SelectOption> ViewType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECommonQteViewType_SelectOption>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ViewType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ViewType), value);
		}
	}

	public TArray<SCommonQteButton> UIConfigList
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _UIConfigList ?? (_UIConfigList = new TArray<SCommonQteButton>(((UnrealObject)this).NativePtr + __PropertyOffset_UIConfigList, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SCommonQteButton>(UIConfigList, value);
		}
	}

	public unsafe int DefaultOption
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultOption);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultOption) = value;
		}
	}

	public unsafe bool IsAttachToActor
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsAttachToActor);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsAttachToActor) = value;
		}
	}

	public unsafe SCommonQte_Attach AttachConfig
	{
		get
		{
			return Unsafe.Read<SCommonQte_Attach>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttachConfig));
		}
		set
		{
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttachConfig), value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Qte/SCommonQte_SelectOption.SCommonQte_SelectOption", ref _ScriptStructPtr));
	}

	public SCommonQte_SelectOption()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SCommonQte_SelectOption(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SCommonQte_SelectOption(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SCommonQte_SelectOption(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SCommonQte_SelectOption(Pointer, MemoryOwner);
	}
}
