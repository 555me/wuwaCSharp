using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.BossPiling.View.Item;

public class BossPilingLevelDescItem : GridProxyAbstract<BossPilingLevelDescInfo>
{
	private enum EDefine
	{
		TxtTitle,
		BtnView,
		TxtLevelMechanism,
		TxtBossTitle,
		TxtLevelTitle,
		TxtBoss,
		TxtLevel
	}

	public Action<bool>? OnClickedCb;

	public bool IsFirstLevel = true;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickedBtn));
		BtnBindInfo = list2;
	}

	public override void Refresh(BossPilingLevelDescInfo data, bool isSelected, int gridIndex)
	{
		IsFirstLevel = data.IsFirstLevel;
		string text = (data.IsFirstLevel ? "BossPilingActivity_DungeonDetail05" : "BossPilingActivity_DungeonDetail07");
		UUIText? text2 = GetText(0);
		if (text2 != null)
		{
			text2.ShowTextNew(text);
		}
		UUIText? text3 = GetText(2);
		if (text3 != null)
		{
			text3.ShowTextNew(data.LevelMechanism);
		}
		string configTextByKey = PublicUtil.Instance.GetConfigTextByKey("BossPilingActivity_DungeonDetail17");
		if (StringUtils.IsBlank(data.MonsterDesc))
		{
			UUIText? text4 = GetText(5);
			if (text4 != null)
			{
				((UUIItem)text4).SetUIActive(false);
			}
			string configTextByKey2 = PublicUtil.Instance.GetConfigTextByKey("BossPilingActivity_DungeonDetail09");
			UUIText? text5 = GetText(3);
			if (text5 != null)
			{
				text5.SetText(configTextByKey2 + ": " + configTextByKey, true);
			}
		}
		else
		{
			UUIText? text6 = GetText(5);
			if (text6 != null)
			{
				((UUIItem)text6).SetUIActive(true);
			}
			UUIText? text7 = GetText(5);
			if (text7 != null)
			{
				text7.ShowTextNew(data.MonsterDesc);
			}
			UUIText? text8 = GetText(3);
			if (text8 != null)
			{
				text8.ShowTextNew("BossPilingActivity_DungeonDetail09");
			}
		}
		if (StringUtils.IsBlank(data.LevelDesc))
		{
			UUIText? text9 = GetText(6);
			if (text9 != null)
			{
				((UUIItem)text9).SetUIActive(false);
			}
			string configTextByKey3 = PublicUtil.Instance.GetConfigTextByKey("BossPilingActivity_DungeonDetail10");
			UUIText? text10 = GetText(4);
			if (text10 != null)
			{
				text10.SetText(configTextByKey3 + configTextByKey, true);
			}
			return;
		}
		UUIText? text11 = GetText(6);
		if (text11 != null)
		{
			((UUIItem)text11).SetUIActive(true);
		}
		UUIText? text12 = GetText(6);
		if (text12 != null)
		{
			text12.ShowTextNew(data.LevelDesc);
		}
		UUIText? text13 = GetText(4);
		if (text13 != null)
		{
			text13.ShowTextNew("BossPilingActivity_DungeonDetail10");
		}
	}

	private void OnClickedBtn()
	{
		OnClickedCb?.Invoke(IsFirstLevel);
	}
}
