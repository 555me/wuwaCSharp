using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;

public class UiRoleSpecialCaseComponent : UiModelComponentBase
{
	private UiRoleDataComponent? RoleDataComponent;

	private UiModelTagComponent? TagComponent;

	private RoleSpecialCaseData? LastApplied;

	private List<int> LastSkinTagIds = new List<int>();

	protected override void OnInit()
	{
		RoleDataComponent = Owner.CheckGetComponent<UiRoleDataComponent>();
		TagComponent = Owner.CheckGetComponent<UiModelTagComponent>();
	}

	protected override void OnStart()
	{
		EventSystem.Instance.AddWithTarget(Owner, EEventName.OnUiModelRoleConfigIdChange, OnRoleConfigIdChange);
		Refresh();
	}

	protected override void OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget(Owner, EEventName.OnUiModelRoleConfigIdChange, OnRoleConfigIdChange);
		LastApplied = null;
		LastSkinTagIds = new List<int>();
	}

	private void OnRoleConfigIdChange()
	{
		Refresh();
	}

	private void Refresh()
	{
		int key = RoleDataComponent?.RoleConfigId ?? 0;
		RoleSpecialCaseConfig.RoleSpecialCaseMap.TryGetValue(key, out RoleSpecialCaseData value);
		if (value != LastApplied)
		{
			Revert(LastApplied);
			Apply(value);
			LastApplied = value;
		}
		RefreshSkinTags();
	}

	private void RefreshSkinTags()
	{
		if (TagComponent == null)
		{
			return;
		}
		List<int> list = ResolveSkinTagIds();
		if (IsSameTagIds(list, LastSkinTagIds))
		{
			return;
		}
		foreach (int lastSkinTagId in LastSkinTagIds)
		{
			TagComponent.ReduceTagById(lastSkinTagId);
		}
		foreach (int item in list)
		{
			TagComponent.AddTagById(item);
		}
		LastSkinTagIds = list;
	}

	private static string[] ToTagNames(ICollection<int> tagIds)
	{
		string[] array = new string[tagIds.Count];
		int num = 0;
		foreach (int tagId in tagIds)
		{
			array[num++] = GameplayTagUtils.GetNameByTagId(tagId);
		}
		return array;
	}

	private List<int> ResolveSkinTagIds()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		int num = RoleDataComponent?.RoleSkinId ?? 0;
		if (num <= 0)
		{
			return list;
		}
		RoleSkinData roleSkinData = RoleSkinModel.Instance.GetRoleSkinData(num);
		if (roleSkinData == null)
		{
			return list;
		}
		RoleSkin roleSkinConfig = roleSkinData.GetRoleSkinConfig();
		for (int i = 0; i < roleSkinConfig.UiModelEquipTagsLength; i++)
		{
			int? num2 = ResolveTagId(roleSkinConfig.UiModelEquipTags(i));
			if (num2.HasValue)
			{
				list.Add(num2.Value);
			}
		}
		return list;
	}

	private bool IsSameTagIds(List<int> a, List<int> b)
	{
		if (a.Count != b.Count)
		{
			return false;
		}
		for (int i = 0; i < a.Count; i++)
		{
			if (a[i] != b[i])
			{
				return false;
			}
		}
		return true;
	}

	private void Apply(RoleSpecialCaseData? data)
	{
		if (data == null || TagComponent == null || data.Tags == null)
		{
			return;
		}
		foreach (string tag in data.Tags)
		{
			int? num = ResolveTagId(tag);
			if (num.HasValue)
			{
				TagComponent.AddTagById(num.Value);
			}
		}
	}

	private void Revert(RoleSpecialCaseData? data)
	{
		if (data == null || TagComponent == null || data.Tags == null)
		{
			return;
		}
		foreach (string tag in data.Tags)
		{
			int? num = ResolveTagId(tag);
			if (num.HasValue)
			{
				TagComponent.ReduceTagById(num.Value);
			}
		}
	}

	private int? ResolveTagId(string tagName)
	{
		int tagIdByName = GameplayTagUtils.GetTagIdByName(tagName);
		if (!GameplayTagUtils.GetGameplayTagById(tagIdByName).HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("tagName", tagName);
			buffer[1] = ("roleConfigId", RoleDataComponent?.RoleConfigId);
			instance.Error((ELogModule)71, (ELogAuthor)98, "UiRoleSpecialCaseComponent: GameplayTag 不存在", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		return tagIdByName;
	}
}
