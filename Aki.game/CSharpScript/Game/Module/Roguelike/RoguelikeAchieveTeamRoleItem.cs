using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeAchieveTeamRoleItem : UiPanelBase
{
	private class ERoguelikeAchieveTeamRoleItemComponents
	{
		public const int BtnItem = 0;

		public const int PnlEmpty = 1;

		public const int TexRoleAvatar = 2;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		SetEmptyState(isEmpty: true);
	}

	public void Refresh(RogueArchiveInfoData? archiveInfoData, int roleIndex)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (roleIndex < 0)
		{
			SetEmptyState(isEmpty: true);
			return;
		}
		int num = ((archiveInfoData != null && roleIndex >= 0 && roleIndex < archiveInfoData.RoleIds.Count) ? archiveInfoData.RoleIds[roleIndex] : 0);
		if (num <= 0)
		{
			SetEmptyState(isEmpty: true);
			return;
		}
		RoleDataBase roguelikeRoleData = RoguelikeModel.Instance.GetRoguelikeRoleData(num);
		Nullable val = roguelikeRoleData?.GetRoleConfig();
		object obj;
		if (!val.HasValue)
		{
			obj = null;
		}
		else
		{
			RoleInfo valueOrDefault = val.GetValueOrDefault();
			obj = valueOrDefault.RoleHeadIconCircle;
		}
		string text = (string)obj;
		if (roguelikeRoleData == null || !val.HasValue || string.IsNullOrEmpty(text))
		{
			SetEmptyState(isEmpty: true);
			return;
		}
		int roleSkinId = roguelikeRoleData.GetRoleSkinId();
		SetRoleSkinIcon(text, GetTexture(2), roleSkinId);
		SetEmptyState(isEmpty: false);
	}

	private void SetEmptyState(bool isEmpty)
	{
		GetItem(1).SetUIActive(isEmpty);
		((UUIItem)GetTexture(2)).SetUIActive(!isEmpty);
	}
}
