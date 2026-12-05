using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Dango.DangoLogic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RacingBetsDangoOrderItem : GridProxyAbstract<DangoIdToDiceNum>
{
	private enum EComponent
	{
		DangoIcon,
		DiceIcon
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUITexture))
		};
	}

	public override void Refresh(DangoIdToDiceNum diceInfo, bool isSelected, int gridIndex)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		DangoData dangoData = DangoManager.Instance.GetDangoData(diceInfo.DangoId);
		SetTextureShowUntilLoaded(dangoData.Icon, GetTexture(0));
		Nullable val = DangoConfig.Instance?.GetDiceById(diceInfo.DiceId);
		if (val.HasValue)
		{
			Dice value = val.Value;
			SetTextureShowUntilLoaded(value.RollDiceBackgroundIcon, GetTexture(1));
		}
	}
}
