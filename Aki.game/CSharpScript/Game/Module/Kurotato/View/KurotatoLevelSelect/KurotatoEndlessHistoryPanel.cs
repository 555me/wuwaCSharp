using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Kurotato.Data;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.KurotatoLevelSelect;

public class KurotatoEndlessHistoryPanel : UiPanelBase
{
	private enum EComponent
	{
		TxtKillNum,
		TxtWave,
		TexRole,
		TxtName,
		TexPoint,
		ItemInfoPanel,
		ItemEmptyPanel
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public void Refresh(KurotatoLevelData levelData)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		bool hasHistory = levelData.HasHistory;
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(hasHistory);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(!hasHistory);
		}
		if (!hasHistory)
		{
			return;
		}
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(levelData.HistoryKillNum.ToString(), true);
		}
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(levelData.HistoryWave.ToString(), true);
		}
		KurotatoRoleData kurotatoRoleData = KurotatoActivityController.Instance.GetActivityData().GetKurotatoRoleData(levelData.HistoryRoleId);
		RoleSkin value = SkinConfig.Instance.GetRoleSkinConfig(kurotatoRoleData.RealRoleSkinId).Value;
		SetTextureByPath(value.RoleHeadIconLarge, GetTexture(2));
		LguiUtil.Instance.SetLocalTextNew(GetText(3), kurotatoRoleData.Name);
		foreach (KurotatoWaveLevel waveLevelConfig in KurotatoConfig.Instance.GetWaveLevelConfigList())
		{
			KurotatoWaveLevel current = waveLevelConfig;
			List<int> list = new List<int>(current.WaveRangeIter());
			if (list[0] <= levelData.HistoryWave && levelData.HistoryWave <= list[1])
			{
				SetTextureByPath(current.Icon, GetTexture(4));
				break;
			}
		}
	}
}
