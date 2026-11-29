using System;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game;

public class Global : IStaticVariableResetter
{
	private static TsBaseCharacter? _myBaseCharacter;

	private static TsCharacterController? _myCharacterControllerInternal;

	private static APlayerController? _playerControllerInternal;

	private static APlayerCameraManager? _myCharacterCameraManager;

	private static APawn? _myPawnOrSpectator;

	public static TsBaseCharacter? BaseCharacter
	{
		get
		{
			if ((_myBaseCharacter == null || !((UnrealObject)_myBaseCharacter).IsValid()) && GlobalData.GameInstance != null)
			{
				_myBaseCharacter = UGameplayStatics.GetPlayerCharacter((UObject)(object)GlobalData.World, 0) as TsBaseCharacter;
			}
			return _myBaseCharacter;
		}
		set
		{
			_myBaseCharacter = value;
		}
	}

	[Obsolete("慎用,可以暂时用PlayerController替代")]
	public static TsCharacterController? CharacterController
	{
		get
		{
			if ((_myCharacterControllerInternal == null || !((UnrealObject)_myCharacterControllerInternal).IsValid()) && GlobalData.GameInstance != null)
			{
				_myCharacterControllerInternal = UGameplayStatics.GetPlayerController((UObject)(object)GlobalData.World, 0) as TsCharacterController;
				_playerControllerInternal = (APlayerController?)(object)_myCharacterControllerInternal;
			}
			return _myCharacterControllerInternal;
		}
		set
		{
			if (_myCharacterControllerInternal != value)
			{
				_myCharacterControllerInternal = value;
				_playerControllerInternal = (APlayerController?)(object)value;
				if (value != null)
				{
					TickSystem.Instance.AddTickPrerequisiteActor((ETickingGroup)0, (AActor)(object)value, 2);
				}
			}
		}
	}

	public static APlayerController? PlayerController
	{
		get
		{
			if ((_playerControllerInternal == null || !((UnrealObject)_playerControllerInternal).IsValid()) && GlobalData.GameInstance != null)
			{
				_playerControllerInternal = UGameplayStatics.GetPlayerController((UObject)(object)GlobalData.World, 0);
			}
			return _playerControllerInternal;
		}
	}

	public static APlayerCameraManager CharacterCameraManager
	{
		get
		{
			if ((_myCharacterCameraManager == null || !((UnrealObject)_myCharacterCameraManager).IsValid()) && GlobalData.GameInstance != null)
			{
				_myCharacterCameraManager = UGameplayStatics.GetPlayerCameraManager((UObject)(object)GlobalData.World, 0);
			}
			return _myCharacterCameraManager;
		}
	}

	public static APawn? PawnOrSpectator
	{
		get
		{
			if ((_myPawnOrSpectator == null || !((UnrealObject)_myPawnOrSpectator).IsValid()) && GlobalData.GameInstance != null)
			{
				_myPawnOrSpectator = UGameplayStatics.GetPlayerPawn((UObject)(object)GlobalData.World, 0);
			}
			return _myPawnOrSpectator;
		}
	}

	static Global()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		BaseCharacter = null;
		_myBaseCharacter = null;
		CharacterController = null;
		_myCharacterControllerInternal = null;
		_playerControllerInternal = null;
		_myCharacterCameraManager = null;
		_myPawnOrSpectator = null;
	}

	private static void OnChangeRole(EntityHandle newEntityHandle, EntityHandle? oldEntityHandle)
	{
		if (GlobalData.GameInstance != null)
		{
			CharacterController = UGameplayStatics.GetPlayerController((UObject)(object)GlobalData.World, 0) as TsCharacterController;
			BaseCharacter = UGameplayStatics.GetPlayerCharacter((UObject)(object)GlobalData.World, 0) as TsBaseCharacter;
			_myCharacterCameraManager = UGameplayStatics.GetPlayerCameraManager((UObject)(object)GlobalData.World, 0);
			_myPawnOrSpectator = UGameplayStatics.GetPlayerPawn((UObject)(object)GlobalData.World, 0);
		}
	}

	public static bool IsControlledCharacter(AActor inActor)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (!(inActor is TsBaseCharacter))
		{
			return false;
		}
		return (object)((APawn)(ACharacter)inActor).GetController() == CharacterController;
	}

	private static void BeforeLoadMap()
	{
		CharacterController = null;
		BaseCharacter = null;
		_myCharacterCameraManager = null;
		_myPawnOrSpectator = null;
	}

	private static void AfterLoadMap()
	{
		CharacterController = UGameplayStatics.GetPlayerController((UObject)(object)GlobalData.World, 0) as TsCharacterController;
		_myCharacterCameraManager = UGameplayStatics.GetPlayerCameraManager((UObject)(object)GlobalData.World, 0);
		_myPawnOrSpectator = UGameplayStatics.GetPlayerPawn((UObject)(object)GlobalData.World, 0);
	}

	public static void InitEvent()
	{
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		EventSystem.Instance.Add(EEventName.BeforeLoadMap, (Action)BeforeLoadMap);
		EventSystem.Instance.Add(EEventName.AfterLoadMap, (Action)AfterLoadMap);
	}
}
