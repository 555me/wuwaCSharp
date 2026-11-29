using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Menu;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Gamepad;

public class GamepadPsFeedbackListenTagModule
{
	private class PsFeedbackTagData
	{
		public string FeedbackId { get; set; }

		public int Priority { get; set; }

		public PsFeedbackTagData(string feedbackId, int priority)
		{
			FeedbackId = feedbackId;
			Priority = priority;
		}
	}

	private Dictionary<int, PsFeedbackTagData>? GamepadPsFeedbackListenTagsMap;

	private List<PsFeedbackTagData>? GamepadPsFeedbackTagDataQueue;

	private List<ITagTask>? GamepadPsFeedbackListenTasks;

	private bool IsInitListenTags;

	private string CurrentTagDataFeedbackId = "";

	private string CurrentFeedbackId = "";

	private bool IsInCombinationKey;

	public void Init()
	{
		AddEvents();
		if (Info.Instance.IsInGamepad())
		{
			InitPsFeedbackTagSettings();
		}
	}

	public void Clear()
	{
		RemoveEvents();
		ClearListenTagData();
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		EventSystem.Instance.Add<IReadOnlyList<InputDistributeTag>>(EEventName.OnInputDistributeTagChanged, OnInputDistributeTagChanged);
		EventSystem.Instance.Add<KeySettingRowData, EInputControllerType>(EEventName.OnCommonKeySettingKeyChange, OnCommonKeySettingKeyChange);
		InputDistributeController.Instance.BindAction("组合主键", OnInputCombineButton);
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
		EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		EventSystem.Instance.Remove<IReadOnlyList<InputDistributeTag>>(EEventName.OnInputDistributeTagChanged, OnInputDistributeTagChanged);
		EventSystem.Instance.Remove<KeySettingRowData, EInputControllerType>(EEventName.OnCommonKeySettingKeyChange, OnCommonKeySettingKeyChange);
		InputDistributeController.Instance.UnBindAction("组合主键", OnInputCombineButton);
	}

	private void InitPsFeedbackTagSettings()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (IsInitListenTags)
		{
			return;
		}
		IsInitListenTags = true;
		IReadOnlyList<PsFeedback> allPsFeedbackConfig = GamepadConfig.Instance.GetAllPsFeedbackConfig();
		if (allPsFeedbackConfig == null)
		{
			return;
		}
		foreach (PsFeedback item in allPsFeedbackConfig)
		{
			PsFeedback current = item;
			if (GamepadPsFeedbackListenTagsMap == null)
			{
				GamepadPsFeedbackListenTagsMap = new Dictionary<int, PsFeedbackTagData>();
			}
			if (!string.IsNullOrEmpty(current.ListenTag))
			{
				int tagIdByName = GameplayTagUtils.GetTagIdByName(current.ListenTag);
				GamepadPsFeedbackListenTagsMap[tagIdByName] = new PsFeedbackTagData(current.Id, current.Priority);
			}
		}
	}

	private void InitEntityListenTags(Entity? entity)
	{
		if (entity == null || GamepadPsFeedbackListenTagsMap == null)
		{
			return;
		}
		BaseTagComponent component = entity.GetComponent<BaseTagComponent>();
		int count = GamepadPsFeedbackListenTagsMap.Count;
		int num = 0;
		foreach (KeyValuePair<int, PsFeedbackTagData> item in GamepadPsFeedbackListenTagsMap)
		{
			int key = item.Key;
			PsFeedbackTagData value = item.Value;
			ITagTask tagTask = component?.ListenForTagAddOrRemove(key, OnPsFeedbackListenTagChanged);
			if (tagTask != null)
			{
				if (GamepadPsFeedbackListenTasks == null)
				{
					GamepadPsFeedbackListenTasks = new List<ITagTask>();
				}
				GamepadPsFeedbackListenTasks.Add(tagTask);
			}
			if (component != null && component.HasTag(key))
			{
				AddFeedbackTagData(value, needSort: false);
			}
			num++;
			if (num == count)
			{
				GamepadPsFeedbackTagDataQueue?.Sort((PsFeedbackTagData a, PsFeedbackTagData b) => b.Priority - a.Priority);
				ApplyFeedbackTagData();
			}
		}
	}

	private bool AddFeedbackTagData(PsFeedbackTagData tagData, bool needSort = true)
	{
		List<PsFeedbackTagData> list = GamepadPsFeedbackTagDataQueue;
		if (list == null)
		{
			list = (GamepadPsFeedbackTagDataQueue = new List<PsFeedbackTagData>());
		}
		if (!list.Contains(tagData))
		{
			PsFeedbackTagData psFeedbackTagData = ((list.Count > 0) ? list[0] : null);
			list.Add(tagData);
			if (needSort)
			{
				list.Sort((PsFeedbackTagData a, PsFeedbackTagData b) => b.Priority - a.Priority);
			}
			if (psFeedbackTagData == null)
			{
				return true;
			}
			return psFeedbackTagData.FeedbackId != list[0].FeedbackId;
		}
		return false;
	}

	private bool RemoveFeedbackTagData(PsFeedbackTagData tagData, bool needSort = true)
	{
		List<PsFeedbackTagData> gamepadPsFeedbackTagDataQueue = GamepadPsFeedbackTagDataQueue;
		if (gamepadPsFeedbackTagDataQueue != null && gamepadPsFeedbackTagDataQueue.Contains(tagData))
		{
			int num = gamepadPsFeedbackTagDataQueue.IndexOf(tagData);
			gamepadPsFeedbackTagDataQueue.RemoveAt(num);
			if (needSort)
			{
				gamepadPsFeedbackTagDataQueue.Sort((PsFeedbackTagData a, PsFeedbackTagData b) => b.Priority - a.Priority);
			}
			return num == 0;
		}
		return false;
	}

	private void ApplyFeedbackTagData()
	{
		List<PsFeedbackTagData> gamepadPsFeedbackTagDataQueue = GamepadPsFeedbackTagDataQueue;
		if (gamepadPsFeedbackTagDataQueue == null)
		{
			return;
		}
		if (gamepadPsFeedbackTagDataQueue.Count > 0)
		{
			PsFeedbackTagData psFeedbackTagData = gamepadPsFeedbackTagDataQueue[0];
			if (CurrentTagDataFeedbackId != psFeedbackTagData.FeedbackId)
			{
				CurrentTagDataFeedbackId = psFeedbackTagData.FeedbackId;
				TryRefreshFeedback();
			}
		}
		else
		{
			CurrentTagDataFeedbackId = "";
			StopFeedback();
		}
	}

	private void ClearListenTagData()
	{
		if (GamepadPsFeedbackListenTasks != null)
		{
			foreach (ITagTask gamepadPsFeedbackListenTask in GamepadPsFeedbackListenTasks)
			{
				gamepadPsFeedbackListenTask.EndTask();
			}
			GamepadPsFeedbackListenTasks.Clear();
		}
		if (GamepadPsFeedbackTagDataQueue != null)
		{
			GamepadPsFeedbackTagDataQueue.Clear();
		}
		CurrentTagDataFeedbackId = "";
	}

	private void OnPsFeedbackListenTagChanged(int tagId, bool tagExist)
	{
		if (GamepadPsFeedbackListenTagsMap != null && GamepadPsFeedbackListenTagsMap.TryGetValue(tagId, out PsFeedbackTagData value) && (tagExist ? AddFeedbackTagData(value) : RemoveFeedbackTagData(value)))
		{
			ApplyFeedbackTagData();
		}
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		if (Info.Instance.IsInGamepad())
		{
			InitPsFeedbackTagSettings();
			TsBaseCharacter? baseCharacter = Global.BaseCharacter;
			object entity;
			if (baseCharacter == null)
			{
				entity = null;
			}
			else
			{
				CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
				entity = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
			}
			InitEntityListenTags((Entity?)entity);
		}
		else
		{
			ClearListenTagData();
		}
	}

	private void OnChangeRole(EntityHandle newEntity, EntityHandle oldEntity)
	{
		ClearListenTagData();
		if (Info.Instance.IsInGamepad())
		{
			StopFeedback();
			InitEntityListenTags((Entity?)(object)newEntity.Entity);
		}
	}

	private void OnInputDistributeTagChanged(IReadOnlyList<InputDistributeTag> tagList)
	{
		if (Info.Instance.IsInGamepad())
		{
			TryRefreshFeedback();
		}
	}

	private void OnCommonKeySettingKeyChange(KeySettingRowData keyData, EInputControllerType inputControllerType)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (inputControllerType == EInputControllerType.Gamepad && !string.IsNullOrEmpty(CurrentFeedbackId))
		{
			Nullable psFeedbackReason = GamepadConfig.Instance.GetPsFeedbackReason(CurrentFeedbackId);
			string actionOrAxisName = keyData.GetActionOrAxisName();
			object obj;
			if (!psFeedbackReason.HasValue)
			{
				obj = null;
			}
			else
			{
				PsFeedback valueOrDefault = psFeedbackReason.GetValueOrDefault();
				obj = valueOrDefault.ActionName;
			}
			if (actionOrAxisName == (string?)obj)
			{
				TryRefreshFeedback();
			}
		}
	}

	private void OnInputCombineButton(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification identification)
	{
		IsInCombinationKey = actionType == InputDistributeDefine.EActionType.Press;
		TryRefreshFeedback();
	}

	private void TryRefreshFeedback()
	{
		if (!CheckFeedbackCondition())
		{
			StopFeedback();
		}
		else
		{
			RefreshFeedback();
		}
	}

	private bool CheckFeedbackCondition()
	{
		if (!CheckInputDistribute())
		{
			return false;
		}
		if (IsInCombinationKey)
		{
			return false;
		}
		return true;
	}

	private bool CheckInputDistribute()
	{
		return InputDistributeModel.Instance.IsTagMatchAnyCurrentInputTag("FightInputRoot");
	}

	private void RefreshFeedback()
	{
		string currentTagDataFeedbackId = CurrentTagDataFeedbackId;
		if (string.IsNullOrEmpty(currentTagDataFeedbackId))
		{
			StopFeedback();
		}
		else if (!(CurrentFeedbackId == currentTagDataFeedbackId))
		{
			CurrentFeedbackId = currentTagDataFeedbackId;
			GamepadController.Instance.TryAddFeedbackReason(EGamepadPsFeedbackReason.ListenTag, currentTagDataFeedbackId);
		}
	}

	private void StopFeedback()
	{
		if (!string.IsNullOrEmpty(CurrentFeedbackId))
		{
			CurrentFeedbackId = "";
			GamepadController.Instance.RemoveFeedbackReason(EGamepadPsFeedbackReason.ListenTag);
		}
	}
}
