using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Gamepad;

public class GamepadLightBarListenTagModule
{
	private Dictionary<int, string>? lightBarListenTagsMap;

	private List<ITagTask>? listenTasks;

	private bool isInitListenTags;

	private bool hadPsGamepadConnected;

	public void Init()
	{
		AddEvents();
		if (PlatformModel.Instance.HasPsGamepadConnected())
		{
			hadPsGamepadConnected = true;
			InitListenTagSettings();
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
	}

	public void Clear()
	{
		RemoveEvents();
		ClearListenTagData();
		hadPsGamepadConnected = false;
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add<bool, int, int>(EEventName.ControllerConnectChange, OnControllerConnectChange);
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove<bool, int, int>(EEventName.ControllerConnectChange, OnControllerConnectChange);
		EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
	}

	private void InitListenTagSettings()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (isInitListenTags)
		{
			return;
		}
		IReadOnlyList<DualSenseLightBar> configList = ConfigDualSenseLightBarAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)286, (ELogAuthor)82, "DualSenseLightBar 全表查询失败, ListenTag 灯带功能暂未生效, 将在后续连接状态跳变时重试", default(ReadOnlySpan<(string, object)>));
			return;
		}
		isInitListenTags = true;
		foreach (DualSenseLightBar item in configList)
		{
			DualSenseLightBar current = item;
			if (!string.IsNullOrEmpty(current.ListenTag) && !string.IsNullOrEmpty(current.Id))
			{
				int tagIdByName = GameplayTagUtils.GetTagIdByName(current.ListenTag);
				if (lightBarListenTagsMap == null)
				{
					lightBarListenTagsMap = new Dictionary<int, string>();
				}
				if (lightBarListenTagsMap.TryGetValue(tagIdByName, out string value) && value != current.Id)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("ListenTag", current.ListenTag);
					buffer[1] = ("Old", value);
					buffer[2] = ("New", current.Id);
					instance.Error((ELogModule)286, (ELogAuthor)82, "DualSenseLightBar 多行配了同一 ListenTag, 后行覆盖前行", (ReadOnlySpan<(string, object)>)buffer);
				}
				lightBarListenTagsMap[tagIdByName] = current.Id;
			}
		}
	}

	private void InitEntityListenTags(Entity? entity)
	{
		if (entity == null || lightBarListenTagsMap == null)
		{
			return;
		}
		BaseTagComponent component = entity.GetComponent<BaseTagComponent>();
		foreach (KeyValuePair<int, string> item in lightBarListenTagsMap)
		{
			ITagTask tagTask = component?.ListenForTagAddOrRemove(item.Key, OnListenTagChanged);
			if (tagTask != null)
			{
				if (listenTasks == null)
				{
					listenTasks = new List<ITagTask>();
				}
				listenTasks.Add(tagTask);
			}
			if (component != null && component.HasTag(item.Key))
			{
				GamepadController.Instance.SetLightBar(item.Value);
			}
		}
	}

	private void OnListenTagChanged(int tagId, bool tagExist)
	{
		if (lightBarListenTagsMap != null && lightBarListenTagsMap.TryGetValue(tagId, out string value))
		{
			if (tagExist)
			{
				GamepadController.Instance.SetLightBar(value);
			}
			else
			{
				GamepadController.Instance.RemoveLightBar(value);
			}
		}
	}

	private void StopListenTasks()
	{
		if (listenTasks == null)
		{
			return;
		}
		foreach (ITagTask listenTask in listenTasks)
		{
			listenTask.EndTask();
		}
		listenTasks.Clear();
	}

	private void ClearListenTagData()
	{
		StopListenTasks();
		if (lightBarListenTagsMap == null)
		{
			return;
		}
		foreach (string value in lightBarListenTagsMap.Values)
		{
			GamepadController.Instance.RemoveLightBar(value);
		}
	}

	private void OnControllerConnectChange(bool bIsConnected, int platformUserId, int controllerId)
	{
		if (!PlatformModel.Instance.HasPsGamepadConnected())
		{
			hadPsGamepadConnected = false;
			StopListenTasks();
		}
		else if (bIsConnected && !hadPsGamepadConnected)
		{
			hadPsGamepadConnected = true;
			InitListenTagSettings();
			ClearListenTagData();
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
	}

	private void OnChangeRole(EntityHandle newEntity, EntityHandle oldEntity)
	{
		ClearListenTagData();
		if (PlatformModel.Instance.HasPsGamepadConnected())
		{
			InitEntityListenTags((Entity?)(object)newEntity.Entity);
		}
	}
}
