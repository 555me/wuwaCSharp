using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;

namespace CSharpScript.Game.Module.SkillButtonUi;

public class GamepadCustomButtonEntityData
{
	public SkillButtonEntityData? Source;

	public EntityHandle? EntityHandle;

	public BaseTagComponent? GameplayTagComponent;

	public Dictionary<int, GamepadCustomButtonData> GamepadCustomButtonDataMap = new Dictionary<int, GamepadCustomButtonData>();

	public GamepadCustomButtonMapping<int> DisableTagGamepadCustomButtonMapping = new GamepadCustomButtonMapping<int>();

	public GamepadCustomButtonMapping<int> EnableTagGamepadCustomButtonMapping = new GamepadCustomButtonMapping<int>();

	public GamepadCustomButtonMapping<int> VisibleTagGamepadCustomButtonMapping = new GamepadCustomButtonMapping<int>();

	public GamepadCustomButtonMapping<int> HiddenTagGamepadCustomButtonMapping = new GamepadCustomButtonMapping<int>();

	protected HashSet<ITagTask>? TagSignificantChangedWithTagTasks = new HashSet<ITagTask>();

	protected readonly Dictionary<int, HashSet<Action<int, bool>>> TagCallbackMap = new Dictionary<int, HashSet<Action<int, bool>>>();

	private readonly HashSet<GamepadCustomButtonData> EnableChanged = new HashSet<GamepadCustomButtonData>();

	private readonly HashSet<GamepadCustomButtonData> VisibleChanged = new HashSet<GamepadCustomButtonData>();

	public void Init(SkillButtonEntityData source)
	{
		Source = source;
		EntityHandle = source.EntityHandle;
		GameplayTagComponent = source.GameplayTagComponent;
		_ = SkillButtonConfig.Instance;
		NewAllButtonData();
		AddEntityEvents();
	}

	public void Clear()
	{
		ClearAllEvent();
		GamepadCustomButtonDataMap.Clear();
		DisableTagGamepadCustomButtonMapping.Clear();
		EnableTagGamepadCustomButtonMapping.Clear();
		VisibleTagGamepadCustomButtonMapping.Clear();
		HiddenTagGamepadCustomButtonMapping.Clear();
		EntityHandle = null;
		GameplayTagComponent = null;
	}

	private void NewAllButtonData()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		foreach (GamepadCustomButton item in SkillButtonConfig.Instance.GetAllGamepadCustomButtonConfig())
		{
			GamepadCustomButton current = item;
			if (current.ButtonType != 0)
			{
				GamepadCustomButtonData gamepadCustomButtonData = new GamepadCustomButtonData();
				gamepadCustomButtonData.Refresh(EntityHandle, current);
				GamepadCustomButtonDataMap[gamepadCustomButtonData.ButtonType] = gamepadCustomButtonData;
				DisableTagGamepadCustomButtonMapping.Add(gamepadCustomButtonData.DisableTagIds, gamepadCustomButtonData);
				EnableTagGamepadCustomButtonMapping.Add(gamepadCustomButtonData.EnableTagIds, gamepadCustomButtonData);
				VisibleTagGamepadCustomButtonMapping.Add(gamepadCustomButtonData.VisibleTagIds, gamepadCustomButtonData);
				HiddenTagGamepadCustomButtonMapping.Add(gamepadCustomButtonData.HiddenTagIds, gamepadCustomButtonData);
			}
		}
	}

	private void AddEntityEvents()
	{
		ListenEntityTag();
	}

	private void ListenEntityTag()
	{
		foreach (GamepadCustomButtonData value in GamepadCustomButtonDataMap.Values)
		{
			if (value.EntityHandle == null)
			{
				continue;
			}
			foreach (int disableTagId in value.DisableTagIds)
			{
				ListenForTagSignificantChangedWithTag(disableTagId, OnBehaviorDisableTagChanged);
			}
			foreach (int enableTagId in value.EnableTagIds)
			{
				ListenForTagSignificantChangedWithTag(enableTagId, OnBehaviorEnableTagChanged);
			}
			foreach (int visibleTagId in value.VisibleTagIds)
			{
				ListenForTagSignificantChangedWithTag(visibleTagId, OnBehaviorVisibleTagChanged);
			}
			foreach (int hiddenTagId in value.HiddenTagIds)
			{
				ListenForTagSignificantChangedWithTag(hiddenTagId, OnBehaviorHiddenTagChanged);
			}
		}
	}

	protected void ListenForTagSignificantChangedWithTag(int tag, Action<int, bool> callback)
	{
		if (tag == 0)
		{
			return;
		}
		if (!TagCallbackMap.TryGetValue(tag, out HashSet<Action<int, bool>> value))
		{
			value = new HashSet<Action<int, bool>>();
			value.Add(callback);
			TagCallbackMap[tag] = value;
		}
		else
		{
			if (value.Contains(callback))
			{
				return;
			}
			value.Add(callback);
		}
		ITagTask tagTask = GameplayTagComponent.ListenForTagAddOrRemove(tag, callback.Invoke);
		if (tagTask != null)
		{
			TagSignificantChangedWithTagTasks.Add(tagTask);
		}
	}

	private bool TryEnableNextTick()
	{
		return Source.TryEnableNextTick();
	}

	private void ClearNextTick()
	{
		EnableChanged.Clear();
		VisibleChanged.Clear();
	}

	public void NextTick(float _)
	{
		foreach (GamepadCustomButtonData item in EnableChanged)
		{
			EventSystem.Instance.Emit(EEventName.OnGamepadCustomButtonEnableRefresh, (EGamepadCustomButtonType)item.ButtonType);
		}
		EnableChanged.Clear();
		foreach (GamepadCustomButtonData item2 in VisibleChanged)
		{
			EventSystem.Instance.Emit(EEventName.OnGamepadCustomButtonVisibleRefresh, (EGamepadCustomButtonType)item2.ButtonType);
		}
		VisibleChanged.Clear();
	}

	private void OnBehaviorDisableTagChanged(int tagId, bool tagExist)
	{
		HashSet<GamepadCustomButtonData> hashSet = DisableTagGamepadCustomButtonMapping.Get(tagId);
		if (hashSet == null)
		{
			return;
		}
		foreach (GamepadCustomButtonData item in hashSet)
		{
			bool flag = item.IsEnable();
			item.RefreshIsEnable();
			if (item.IsEnable() != flag && TryEnableNextTick())
			{
				EnableChanged.Add(item);
			}
		}
	}

	private void OnBehaviorVisibleTagChanged(int tagId, bool tagExist)
	{
		HashSet<GamepadCustomButtonData> hashSet = VisibleTagGamepadCustomButtonMapping.Get(tagId);
		if (hashSet == null)
		{
			return;
		}
		foreach (GamepadCustomButtonData item in hashSet)
		{
			bool flag = item.IsVisible();
			item.RefreshIsVisible();
			if (item.IsVisible() != flag && TryEnableNextTick())
			{
				VisibleChanged.Add(item);
			}
		}
	}

	private void OnBehaviorHiddenTagChanged(int tagId, bool tagExist)
	{
		HashSet<GamepadCustomButtonData> hashSet = HiddenTagGamepadCustomButtonMapping.Get(tagId);
		if (hashSet == null)
		{
			return;
		}
		foreach (GamepadCustomButtonData item in hashSet)
		{
			bool flag = item.IsVisible();
			item.RefreshIsVisible();
			if (item.IsVisible() != flag && TryEnableNextTick())
			{
				VisibleChanged.Add(item);
			}
		}
	}

	private void OnBehaviorEnableTagChanged(int tagId, bool tagExist)
	{
		HashSet<GamepadCustomButtonData> hashSet = EnableTagGamepadCustomButtonMapping.Get(tagId);
		if (hashSet == null)
		{
			return;
		}
		foreach (GamepadCustomButtonData item in hashSet)
		{
			bool flag = item.IsEnable();
			item.RefreshIsEnable();
			if (item.IsEnable() != flag && TryEnableNextTick())
			{
				EnableChanged.Add(item);
			}
		}
	}

	private void ClearAllEvent()
	{
		ClearAllTagSignificantChangedWithTagTasks();
		ClearNextTick();
	}

	protected void ClearAllTagSignificantChangedWithTagTasks()
	{
		foreach (ITagTask tagSignificantChangedWithTagTask in TagSignificantChangedWithTagTasks)
		{
			tagSignificantChangedWithTagTask?.EndTask();
		}
		TagSignificantChangedWithTagTasks.Clear();
		TagCallbackMap.Clear();
	}

	public GamepadCustomButtonData? GetGamepadCustomButtonDataByButton(EGamepadCustomButtonType buttonType)
	{
		if (!GamepadCustomButtonDataMap.TryGetValue((int)buttonType, out GamepadCustomButtonData value))
		{
			return null;
		}
		return value;
	}
}
