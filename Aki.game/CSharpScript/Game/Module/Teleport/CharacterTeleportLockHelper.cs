using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Teleport;

public class CharacterTeleportLockHelper : IStaticVariableResetter
{
	private static HashSet<ECharacterTeleportLockReason>? LockReasons;

	private static EntityHandle? FrozenEntityHandle;

	static CharacterTeleportLockHelper()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LockReasons = new HashSet<ECharacterTeleportLockReason>();
		FrozenEntityHandle = null;
	}

	public static void ResetStaticDefaultValue()
	{
		LockReasons = null;
		FrozenEntityHandle = null;
	}

	public static void Lock(ECharacterTeleportLockReason reason)
	{
		if (LockReasons.Count == 0)
		{
			EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
			EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnUpdateSceneTeam);
		}
		LockReasons.Add(reason);
		LockCurrentCharacter();
	}

	public static void Unlock(ECharacterTeleportLockReason reason)
	{
		if (LockReasons.Remove(reason) && LockReasons.Count <= 0)
		{
			EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
			EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnUpdateSceneTeam);
			UnlockCurrentCharacter();
		}
	}

	private static void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		LockCharacter(newEntity);
	}

	private static void OnUpdateSceneTeam()
	{
		LockCurrentCharacter();
	}

	private static void LockCurrentCharacter()
	{
		LockCharacter(SceneTeamModel.Instance?.GetCurrentEntity);
	}

	private static void LockCharacter(EntityHandle? entityHandle)
	{
		EntityHandle? frozenEntityHandle = FrozenEntityHandle;
		if (frozenEntityHandle != null && frozenEntityHandle.Valid && FrozenEntityHandle.Id == entityHandle?.Id)
		{
			return;
		}
		UnlockCurrentCharacter();
		if (entityHandle != null && entityHandle.Valid)
		{
			WorldEntity? entity = entityHandle.Entity;
			UeMovementTickManageComponent ueMovementTickManageComponent = ((entity != null) ? ((Entity)entity).GetComponent<UeMovementTickManageComponent>() : null);
			if (ueMovementTickManageComponent != null)
			{
				ueMovementTickManageComponent.TeleportLock = true;
				FrozenEntityHandle = entityHandle;
			}
		}
	}

	private static void UnlockCurrentCharacter()
	{
		EntityHandle? frozenEntityHandle = FrozenEntityHandle;
		if (frozenEntityHandle != null && frozenEntityHandle.Valid)
		{
			WorldEntity? entity = FrozenEntityHandle.Entity;
			UeMovementTickManageComponent ueMovementTickManageComponent = ((entity != null) ? ((Entity)entity).GetComponent<UeMovementTickManageComponent>() : null);
			if (ueMovementTickManageComponent != null)
			{
				ueMovementTickManageComponent.TeleportLock = false;
			}
		}
		FrozenEntityHandle = null;
	}
}
