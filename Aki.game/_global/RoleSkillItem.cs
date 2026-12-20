using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

internal class RoleSkillItem : GridProxyAbstract<int>
{
	private int SkillId;

	private Action<int>? ToggleCallback;

	public Func<int>? RoleIdGetter { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(ToggleClick));
		BtnBindInfo = list2;
	}

	public override void Refresh(int skillId, bool isSelected, int gridIndex)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		SkillId = skillId;
		Nullable skillConfigById = RoleSkillConfig.Instance.GetSkillConfigById(skillId);
		if (skillConfigById.HasValue)
		{
			UUISprite icon = GetSprite(1);
			((UUIItem)icon).SetUIActive(false);
			Skill value = skillConfigById.Value;
			SetSpriteByPath(value.Icon, icon, setSize: false, null, (bool _) =>
			{
				((UUIItem)icon).SetUIActive(true);
			});
			int roleId = WheelTowerModel.Instance.TryGetRealRoleId(RoleIdGetter?.Invoke() ?? 0);
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(WheelTowerModel.Instance.IsEnhanceSkill(roleId, skillId));
			}
			SetSelectedState(isSelected, skipAnim: true);
		}
	}

	public override object GetKey(int data, int gridIndex)
	{
		return data;
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelectedState(selected: false);
	}

	public void SetToggleCallback(Action<int> callback)
	{
		ToggleCallback = callback;
	}

	private void ToggleClick(EToggleState state)
	{
		ToggleCallback?.Invoke(SkillId);
	}

	public void SetSelectedState(bool selected, bool skipAnim = false)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(selected ? 1 : 0), false, false, skipAnim);
		}
	}
}
