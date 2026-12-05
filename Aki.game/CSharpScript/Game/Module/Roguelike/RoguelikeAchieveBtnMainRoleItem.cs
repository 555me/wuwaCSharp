using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeAchieveBtnMainRoleItem : UiPanelBase
{
	private class EComponents
	{
		public const int BtnMainRole = 0;

		public const int PnlEmpty = 1;

		public const int TexMainRoleAvatar = 2;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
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

	public void Refresh(RogueArchiveInfoData? archiveInfoData)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		int num = ((archiveInfoData != null && archiveInfoData.RoleIds.Count > 0) ? archiveInfoData.RoleIds[0] : 0);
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
