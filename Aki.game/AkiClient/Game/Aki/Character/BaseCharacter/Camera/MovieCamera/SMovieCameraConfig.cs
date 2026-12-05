using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera.MovieCamera;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/MovieCamera/SMovieCameraConfig.SMovieCameraConfig")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SMovieCameraConfig : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/Camera/MovieCamera/SMovieCameraConfig.SMovieCameraConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Name;

	internal static int __PropertyOffset_MovieCameraSwitchType;

	internal static int __PropertyOffset_MovieCameraConfigItemList;

	private TArray<SMovieCameraConfigItem>? _MovieCameraConfigItemList;

	public unsafe FName Name
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Name));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Name), value);
		}
	}

	public unsafe TEnumAsByte<EMovieCameraSwitchType> MovieCameraSwitchType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EMovieCameraSwitchType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MovieCameraSwitchType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MovieCameraSwitchType), value);
		}
	}

	public TArray<SMovieCameraConfigItem> MovieCameraConfigItemList
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _MovieCameraConfigItemList ?? (_MovieCameraConfigItemList = new TArray<SMovieCameraConfigItem>(((UnrealObject)this).NativePtr + __PropertyOffset_MovieCameraConfigItemList, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SMovieCameraConfigItem>(MovieCameraConfigItemList, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/Camera/MovieCamera/SMovieCameraConfig.SMovieCameraConfig", ref _ScriptStructPtr));
	}

	public SMovieCameraConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SMovieCameraConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SMovieCameraConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SMovieCameraConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SMovieCameraConfig(Pointer, MemoryOwner);
	}
}
