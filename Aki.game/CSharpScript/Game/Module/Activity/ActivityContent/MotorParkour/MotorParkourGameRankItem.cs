using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorParkour;

public class MotorParkourGameRankItem : GridProxyAbstract<MotorParkourRankData>
{
	private class EComponents
	{
		public const int SpriteRankNum = 0;

		public const int TextName = 1;

		public const int TextTime = 2;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(MotorParkourRankData data, bool isSelected, int gridIndex)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		int id = gridIndex + 1;
		Nullable motorParkourRankById = MotorParkourConfig.Instance.GetMotorParkourRankById(id);
		MotorParkourRank value = motorParkourRankById.Value;
		SetSpriteByPath(value.SpriteNum, GetSprite(0), setSize: false);
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(data.ShowTimeString, true);
		}
		if (data.IsOwn)
		{
			string playerName = FunctionModel.Instance.GetPlayerName();
			UUIText? text2 = GetText(1);
			if (text2 != null)
			{
				text2.SetText(playerName, true);
			}
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), data.Name);
		}
	}
}
