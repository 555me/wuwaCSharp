using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.RoleUi;
using UnrealEngine;

public class MediumItemGridTrialRoleRightBottomTag : MediumItemGridComponent
{
	private class EChildType
	{
		public const int IconImg = 0;
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override string GetResourceId()
	{
		return "UiItem_TagRoleTrial";
	}

	protected override void OnRefresh(object? obj)
	{
		if (!(obj is MediumTrialRoleRightBottomTag mediumTrialRoleRightBottomTag))
		{
			return;
		}
		if (mediumTrialRoleRightBottomTag.IsTrialRole)
		{
			_ = mediumTrialRoleRightBottomTag.TrialRoleId;
			string trailRoleLabelIconById = RoleUtils.GetTrailRoleLabelIconById(mediumTrialRoleRightBottomTag.TrialRoleId);
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(trailRoleLabelIconById);
			UUISprite icon = GetSprite(0);
			((UUIItem)icon).SetUIActive(false);
			SetSpriteByPath(resourcePath, icon, setSize: false, null, (bool isSuccess) =>
			{
				((UUIItem)icon).SetUIActive(true);
			});
			SetActive(visibility: true);
		}
		else
		{
			SetActive(visibility: false);
		}
	}
}
