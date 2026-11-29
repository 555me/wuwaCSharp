using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Activity;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Mechanics;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.View;

public class MatchThreeMechanicItemView : GridProxyAbstract<MechanicDisplayData>
{
	private enum EComponent
	{
		BtnEnvEffect,
		SprIcon,
		TxtRemainTime,
		TxtGenerateNum,
		PnlRemainTime
	}

	private MechanicDisplayData? Data;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClicked));
		BtnBindInfo = list2;
	}

	public override void Refresh(MechanicDisplayData data, bool isSelected, int gridIndex)
	{
		Data = data;
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(data.ShowRemainTime);
		}
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(data.RemainRounds.ToString(), true);
		}
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(data.ShowRemainTime);
		}
		if (text2 != null)
		{
			text2.SetText(data.GenerateCount.ToString(), true);
		}
		UUISprite sprite = GetSprite(1);
		if (sprite != null)
		{
			string item2 = MatchThreeGameplayDefine.GetPieceRes(data.TargetType).Icon;
			TrySetSpriteByPath((item2 == null) ? null : UiResourceConfig.Instance.GetResourcePath(item2), sprite, setSize: false);
		}
	}

	private void OnClicked()
	{
		if (Data.HasValue && Data.Value.EnvId > 0)
		{
			MatchThreeGameplayContext context = MatchThreeController.Instance.Context;
			if (context != null)
			{
				ActivityMatchThreeController.Instance.OpenPopupInfoByLevel(context.LevelId, context.RoleId, includeTiles: true, 0, Data.Value.EnvId);
			}
		}
	}
}
