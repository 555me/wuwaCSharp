using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class BabelTowerSettlementDeTermItem : GridProxyAbstract<int>
{
	private class EComponents
	{
		public const int IconTexture = 0;

		public const int BgSprite = 1;

		public const int NameText = 2;

		public const int Btn = 3;
	}

	private int DeTermId;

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

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		DeTermId = data;
		BabelTowerDeTerm value = ConfigBabelTowerDeTermById.GetConfig(data, true).Value;
		SetTextureByPath(value.Texture, GetTexture(0));
	}

	private void OnClickBtn()
	{
		BabelTowerItemInfoViewInfo param = new BabelTowerItemInfoViewInfo
		{
			IsDeTerm = true,
			ConfigId = DeTermId,
			ShowWays = false
		};
		UiManager.Instance.OpenView(EUiViewName.BabelTowerItemInfoView, param);
	}
}
