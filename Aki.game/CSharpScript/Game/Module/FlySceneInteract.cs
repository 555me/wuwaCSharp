using System;
using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Core.Fight;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using UnrealEngine;

namespace CSharpScript.Game.Module;

public class FlySceneInteract : IStaticVariableResetter
{
	private static Stat? ListenTagStat;

	private bool IsFlying;

	private int HandleId;

	private readonly Vector TmpVector = Vector.Create();

	private EntityHandle? CurrentEntity;

	private BaseActorComponent? ActorComp;

	private readonly List<ITagTask> TagTaskList = new List<ITagTask>();

	public void Init()
	{
		EventSystem.Instance.Add(EEventName.BattleUiCurRoleDataChanged, (Delegate)new Action<int, int>(OnChangeRole));
		BP_SceneBattleInteract_C bP_SceneBattleInteract_C = ResourceSystem.Instance.Load<BP_SceneBattleInteract_C>("/Game/Aki/Data/Fight/DA_FlySceneInteract.DA_FlySceneInteract", "js_undefined");
		if (bP_SceneBattleInteract_C != null)
		{
			SceneBattleInteractEffect sceneBattleInteractEffect = SceneBattleInteractModel.Instance.CreateSceneBattleInteract(bP_SceneBattleInteract_C);
			if (sceneBattleInteractEffect != null)
			{
				HandleId = sceneBattleInteractEffect.Id;
				sceneBattleInteractEffect.SetUpdateLocationFunc(UpdateLocation);
			}
		}
		AddEntityEvents();
	}

	public void Destroy()
	{
		EventSystem.Instance.Remove(EEventName.BattleUiCurRoleDataChanged, (Delegate)new Action<int, int>(OnChangeRole));
		RemoveEntityEvents();
		SceneBattleInteractModel.Instance.DestroySceneBattleInteract(HandleId);
		HandleId = 0;
	}

	private void OnChangeRole(int newEntityId, int oldEntityId)
	{
		RemoveEntityEvents();
		AddEntityEvents();
	}

	private void AddEntityEvents()
	{
		BattleUiRoleData battleUiRoleData = BattleUiModel.Instance?.GetCurRoleData();
		if (battleUiRoleData != null)
		{
			CurrentEntity = battleUiRoleData.EntityHandle;
			EntityHandle? currentEntity = CurrentEntity;
			object actorComp;
			if (currentEntity == null)
			{
				actorComp = null;
			}
			else
			{
				WorldEntity? entity = currentEntity.Entity;
				actorComp = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
			}
			ActorComp = (BaseActorComponent?)actorComp;
			EventSystem.Instance.AddWithTargetUseHoldKey<ERemoveEntityType, EntityHandle>(this, CurrentEntity, EEventName.RemoveEntity, OnRemoveEntity);
			BaseTagComponent gameplayTagComponent = battleUiRoleData.GameplayTagComponent;
			if (gameplayTagComponent != null)
			{
				ListenForTagAddOrRemove(gameplayTagComponent, GameplayTagDefine.EGameplayTagId["行为状态.动作状态.XA"], OnFlyTagChanged, checkExistImmediately: true);
			}
		}
	}

	private void RemoveEntityEvents()
	{
		if (CurrentEntity == null)
		{
			return;
		}
		EventSystem.Instance.RemoveWithTargetUseKey<ERemoveEntityType, EntityHandle>(this, CurrentEntity, EEventName.RemoveEntity, OnRemoveEntity);
		foreach (ITagTask tagTask in TagTaskList)
		{
			tagTask.EndTask();
		}
		TagTaskList.Clear();
		CurrentEntity = null;
		ActorComp = null;
	}

	private void ListenForTagAddOrRemove(BaseTagComponent tagComponent, int tagId, Action<int, bool> callback, bool checkExistImmediately = false)
	{
		if (checkExistImmediately && tagComponent.HasTag(tagId))
		{
			callback(tagId, arg2: true);
		}
		ITagTask tagTask = tagComponent.ListenForTagAddOrRemove(tagId, callback.Invoke, ListenTagStat);
		if (tagTask != null)
		{
			TagTaskList.Add(tagTask);
		}
	}

	private void OnFlyTagChanged(int tagId, bool tagExist)
	{
		Refresh(tagExist);
	}

	private void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle handle)
	{
		if (CurrentEntity == handle)
		{
			RemoveEntityEvents();
		}
	}

	private void Refresh(bool isFlying)
	{
		if (IsFlying == isFlying)
		{
			return;
		}
		IsFlying = isFlying;
		if (HandleId <= 0)
		{
			return;
		}
		SceneBattleInteractEffect sceneBattleInteract = SceneBattleInteractModel.Instance.GetSceneBattleInteract(HandleId);
		if (sceneBattleInteract != null)
		{
			sceneBattleInteract.SetEnable(isFlying);
			if (ActorComp != null)
			{
				sceneBattleInteract.SetDownVector(ActorComp.ActorGravityDirectProxy);
			}
		}
	}

	private void UpdateLocation(Vector @out, Nullable offset)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp != null)
		{
			if (!offset.HasValue)
			{
				@out.FromUeVector(ActorComp.ActorLocationProxy);
				return;
			}
			Vector tmpVector = TmpVector;
			FVectorDouble value = offset.Value;
			tmpVector.FromUeVector(ref value);
			ActorComp.ActorQuatProxy.RotateVector(TmpVector, @out);
			@out.AdditionEqual(ActorComp.ActorLocationProxy);
		}
	}

	static FlySceneInteract()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		ListenTagStat = Stat.Create("[StrengthHandle]ListenTag", "", "");
	}

	public static void ResetStaticDefaultValue()
	{
		ListenTagStat = null;
	}
}
