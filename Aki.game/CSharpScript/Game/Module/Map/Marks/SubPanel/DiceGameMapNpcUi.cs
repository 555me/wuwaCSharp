using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.SubPanel;

public class DiceGameMapNpcUi : UiPanelBase
{
	private enum EComponents
	{
		Root,
		NpcTexture,
		LockPanel,
		DonePanel,
		BossBackground
	}

	private int MarkId;

	private EDiceGameMapNpcState? State;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public void SetData(int markId)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		int num = DiceGameMapData.ResolveActivityIdByMarkId(markId);
		DiceGameMapNpcData diceGameMapNpcData = ((num > 0) ? DiceGameModel.Instance.GetMapNpcByMarkId(num, markId) : null);
		if (diceGameMapNpcData == null)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, "骰子地图标记找不到NPC配置", new ReadOnlySpan<(string, object)>(("MarkId", (object)markId)));
		}
		else if (MarkId != markId || State != diceGameMapNpcData.State)
		{
			MarkId = markId;
			State = diceGameMapNpcData.State;
			DiceGameNpc config = diceGameMapNpcData.Config;
			string text;
			if (!string.IsNullOrEmpty(config.MapIcon))
			{
				config = diceGameMapNpcData.Config;
				text = config.MapIcon;
			}
			else
			{
				config = diceGameMapNpcData.Config;
				text = config.NpcHeadIcon;
			}
			string text2 = text;
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				SetTextureShowUntilLoaded(text2, GetTexture(1));
			}
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(diceGameMapNpcData.State == EDiceGameMapNpcState.Locked);
			}
			UUIItem? item2 = GetItem(3);
			if (item2 != null)
			{
				item2.SetUIActive(diceGameMapNpcData.State == EDiceGameMapNpcState.Completed);
			}
			UUISprite sprite = GetSprite(4);
			if (sprite != null)
			{
				config = diceGameMapNpcData.Config;
				((UUIItem)sprite).SetUIActive(config.IsBoss);
			}
			config = diceGameMapNpcData.Config;
			if (config.IsBoss && sprite != null)
			{
				string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_DiceMapNpcHeadBossBg");
				SetSpriteByPath(resourcePath, sprite, setSize: false);
			}
		}
	}

	public void SetSelected(bool selected)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIItemScale(selected ? new FVector(1.15f, 1.15f, 1f) : new FVector(1f, 1f, 1f));
		}
	}
}
