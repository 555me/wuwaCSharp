using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera.MovieCamera;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/MovieCamera/SMovieCameraConfigItem.SMovieCameraConfigItem")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SMovieCameraConfigItem : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/Camera/MovieCamera/SMovieCameraConfigItem.SMovieCameraConfigItem";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Tip;

	internal static int __PropertyOffset_Type;

	internal static int __PropertyOffset_FightSubCameraSetting;

	private SMovieCameraConfigItem_FightSubCameraSetting? _FightSubCameraSetting;

	internal static int __PropertyOffset_SequenceSetting;

	private SMovieCameraConfigItem_SequenceSetting? _SequenceSetting;

	public unsafe string Tip
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Tip));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Tip), value);
		}
	}

	public unsafe TEnumAsByte<EMovieCameraItemType> Type
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EMovieCameraItemType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Type));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Type), value);
		}
	}

	public SMovieCameraConfigItem_FightSubCameraSetting FightSubCameraSetting
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _FightSubCameraSetting ?? (_FightSubCameraSetting = new SMovieCameraConfigItem_FightSubCameraSetting(((UnrealObject)this).NativePtr + __PropertyOffset_FightSubCameraSetting, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMovieCameraConfigItem_FightSubCameraSetting.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_FightSubCameraSetting, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SMovieCameraConfigItem_SequenceSetting SequenceSetting
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SequenceSetting ?? (_SequenceSetting = new SMovieCameraConfigItem_SequenceSetting(((UnrealObject)this).NativePtr + __PropertyOffset_SequenceSetting, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMovieCameraConfigItem_SequenceSetting.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_SequenceSetting, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/Camera/MovieCamera/SMovieCameraConfigItem.SMovieCameraConfigItem", ref _ScriptStructPtr));
	}

	public SMovieCameraConfigItem()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SMovieCameraConfigItem(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SMovieCameraConfigItem(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SMovieCameraConfigItem(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SMovieCameraConfigItem(Pointer, MemoryOwner);
	}
}
