using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.SkillButtonUi;

public class GamepadCustomButtonData
{
	public EntityHandle? EntityHandle;

	public Nullable Config;

	private BaseTagComponent? GameplayTagComponent;

	public bool IsCurEntity;

	public int ButtonType;

	public string ActionName = "";

	public readonly List<int> EnableTagIds = new List<int>();

	public readonly List<int> DisableTagIds = new List<int>();

	public readonly List<int> VisibleTagIds = new List<int>();

	public readonly List<int> HiddenTagIds = new List<int>();

	private bool IsEnableInternal;

	private bool IsVisibleInternal;

	public void Refresh(EntityHandle entityHandle, GamepadCustomButton config)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle = entityHandle;
		Config = config;
		WorldEntity entity = entityHandle.Entity;
		ButtonType = config.ButtonType;
		ActionName = config.ActionName;
		GameplayTagComponent = ((Entity)entity).GetComponent<BaseTagComponent>();
		RefreshTag();
		RefreshIsEnable();
		RefreshIsVisible();
	}

	private void RefreshTag()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		EnableTagIds.Clear();
		DisableTagIds.Clear();
		VisibleTagIds.Clear();
		HiddenTagIds.Clear();
		GamepadCustomButton value = Config.Value;
		foreach (int item in value.EnableTagIdsIter())
		{
			EnableTagIds.Add(item);
		}
		value = Config.Value;
		foreach (int item2 in value.VisibleTagsIter())
		{
			VisibleTagIds.Add(item2);
		}
		value = Config.Value;
		foreach (int item3 in value.HiddenTagsIter())
		{
			HiddenTagIds.Add(item3);
		}
		value = Config.Value;
		foreach (int item4 in value.DisableTagsIter())
		{
			DisableTagIds.Add(item4);
		}
	}

	public void RefreshIsEnable()
	{
		foreach (int disableTagId in DisableTagIds)
		{
			if (ContainTagId(disableTagId))
			{
				IsEnableInternal = false;
				return;
			}
		}
		if (EnableTagIds.Count > 0)
		{
			bool flag = false;
			foreach (int enableTagId in EnableTagIds)
			{
				if (ContainTagId(enableTagId))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				IsEnableInternal = false;
				return;
			}
		}
		IsEnableInternal = true;
	}

	public void RefreshIsVisible()
	{
		foreach (int hiddenTagId in HiddenTagIds)
		{
			if (ContainTagId(hiddenTagId))
			{
				IsVisibleInternal = false;
				return;
			}
		}
		if (VisibleTagIds.Count > 0)
		{
			bool flag = false;
			foreach (int visibleTagId in VisibleTagIds)
			{
				if (ContainTagId(visibleTagId))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				IsVisibleInternal = false;
				return;
			}
		}
		IsVisibleInternal = true;
	}

	private bool ContainTagId(int tagId)
	{
		if (GameplayTagComponent == null)
		{
			return false;
		}
		return GameplayTagComponent.HasTag(tagId);
	}

	public bool IsEnable()
	{
		return IsEnableInternal;
	}

	public void SetEnable(bool bEnable)
	{
		IsEnableInternal = bEnable;
	}

	public int GetButtonType()
	{
		return ButtonType;
	}

	public bool IsVisible()
	{
		return IsVisibleInternal;
	}

	public string? GetActionName()
	{
		return ActionName;
	}
}
