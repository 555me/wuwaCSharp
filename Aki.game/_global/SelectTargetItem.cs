using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

internal class SelectTargetItem : GridProxyAbstract<int>
{
	private enum ESelectTargetItem
	{
		NameText,
		Toggle,
		Texture
	}

	private int FetterId;

	public Action<int, UUIExtendToggle>? OnClickToggleCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIExtendToggle)),
			(2, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action<EToggleState>(OnClickToggle)) };
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		FetterId = data;
		int[] fetterGroupMonsterIdArray = PhantomBattleModel.Instance.GetFetterGroupMonsterIdArray(FetterId);
		int monsterFindCountByMonsterIdArrayWithoutCost = PhantomBattleModel.Instance.GetMonsterFindCountByMonsterIdArrayWithoutCost4(fetterGroupMonsterIdArray);
		bool flag = FetterId == CalabashModel.Instance.DirectionalFusionTargetFetterGroup;
		if (monsterFindCountByMonsterIdArrayWithoutCost <= 0)
		{
			GetExtendToggle(1).SetToggleState((EToggleState)2, false, false, false);
		}
		else
		{
			GetExtendToggle(1).SetToggleState((EToggleState)(flag ? 1 : 0), true, false, false);
		}
		PhantomFetterGroup fetterGroupById = PhantomBattleConfig.Instance.GetFetterGroupById(FetterId);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), fetterGroupById.FetterGroupName);
		SetTextureByPath(fetterGroupById.FetterElementPath, GetTexture(2));
	}

	private void OnClickToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			OnClickToggleCallBack?.Invoke(FetterId, GetExtendToggle(1));
		}
		else
		{
			OnClickToggleCallBack?.Invoke(0, GetExtendToggle(1));
		}
	}
}
