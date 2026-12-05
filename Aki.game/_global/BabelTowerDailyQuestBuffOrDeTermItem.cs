using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class BabelTowerDailyQuestBuffOrDeTermItem : GridProxyAbstract<IBabelTowerDailyQuestItem>
{
	private class EComponentDefine
	{
		public const int Texture = 0;

		public const int Btn = 3;
	}

	private int ConfigId;

	private bool IsDeTerm;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickBtn));
		BtnBindInfo = list2;
	}

	public override void Refresh(IBabelTowerDailyQuestItem data, bool isSelected, int gridIndex)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		ConfigId = data.ConfigId;
		IsDeTerm = data.IsDeTerm;
		if (data.IsDeTerm)
		{
			BabelTowerDeTerm value = ConfigBabelTowerDeTermById.GetConfig(ConfigId, true).Value;
			SetTextureByPath(value.Texture, GetTexture(0));
		}
		else
		{
			BabelTowerBuff value2 = ConfigBabelTowerBuffById.GetConfig(ConfigId, true).Value;
			SetTextureByPath(value2.Texture, GetTexture(0));
		}
	}

	private void OnClickBtn()
	{
		bool flag = false;
		flag = ((!IsDeTerm) ? BabelTowerController.Instance.GetBabelTowerData().GetBuffIsLock(ConfigId) : BabelTowerController.Instance.GetBabelTowerData().GetDeTermIsLock(ConfigId));
		BabelTowerItemInfoViewInfo param = new BabelTowerItemInfoViewInfo
		{
			IsDeTerm = IsDeTerm,
			ConfigId = ConfigId,
			ShowWays = flag
		};
		UiManager.Instance.OpenView(EUiViewName.BabelTowerItemInfoView, param);
	}
}
