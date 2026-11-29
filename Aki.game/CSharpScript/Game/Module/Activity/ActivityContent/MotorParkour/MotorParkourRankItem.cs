using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorParkour;

public class MotorParkourRankItem : GridProxyAbstract<MotorParkourRankData>
{
	private class EComponents
	{
		public const int SpriteRankNum = 0;

		public const int SpriteRankBg = 1;

		public const int TextName = 2;

		public const int TextTime = 3;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(MotorParkourRankData data, bool isSelected, int gridIndex)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		int id = gridIndex + 1;
		Nullable motorParkourRankById = MotorParkourConfig.Instance.GetMotorParkourRankById(id);
		MotorParkourRank value = motorParkourRankById.Value;
		SetSpriteByPath(value.SpriteNum, GetSprite(0), setSize: false);
		value = motorParkourRankById.Value;
		SetSpriteByPath(value.SpriteBg, GetSprite(1), setSize: false);
		string remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat5((double)data.Time * TimeUtil.Instance.Millisecond);
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText(remainTimeDataFormat, true);
		}
		if (data.IsOwn)
		{
			string playerName = FunctionModel.Instance.GetPlayerName();
			UUIText? text2 = GetText(2);
			if (text2 != null)
			{
				text2.SetText(playerName, true);
			}
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), data.Name);
		}
	}
}
