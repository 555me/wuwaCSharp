using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.Activity.ActivityContent.RedNameMonster;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.SubPanel;

public class RedNameMonsterMapNpcUi : UiPanelBase
{
	private enum EComponents
	{
		ItemSelf,
		TexIcon,
		TxtName,
		PnlDelTime,
		PnlDone,
		PnlRecommend,
		SprFrame01,
		SprFrame02
	}

	private int MarkId = -1;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public void SetData(int markId)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		if (MarkId == markId)
		{
			return;
		}
		MarkId = markId;
		Nullable monsterConfigByMarkId = RedNameMonsterConfig.Instance.GetMonsterConfigByMarkId(markId);
		if (!monsterConfigByMarkId.HasValue)
		{
			Log.Instance.Error((ELogModule)358, (ELogAuthor)107, "[RedNameMonsterMapNpcUi] 找不到红名配置", new ReadOnlySpan<(string, object)>(("markId", (object)markId)));
			return;
		}
		RedNameMonster value = monsterConfigByMarkId.Value;
		string npcMapHead = value.NpcMapHead;
		if (!StringUtils.IsEmpty(npcMapHead))
		{
			TrySetTextureByPath(npcMapHead, GetTexture(1));
		}
		value = monsterConfigByMarkId.Value;
		int areaId = value.AreaId;
		value = monsterConfigByMarkId.Value;
		int monsterAreaOrder = RedNameMonsterUtil.GetMonsterAreaOrder(areaId, value.Id);
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(monsterAreaOrder.ToString(), true);
		}
		value = monsterConfigByMarkId.Value;
		ERedNameMonsterViewState monsterViewState = RedNameMonsterUtil.GetMonsterViewState(value.Id);
		bool flag = (monsterViewState & ERedNameMonsterViewState.Checked) != 0;
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUISprite? sprite = GetSprite(6);
		if (sprite != null)
		{
			bool flag2 = flag;
			Nullable val = null;
			((UUIItem)sprite).SetChangeColor(flag2, ref val);
		}
		UUISprite? sprite2 = GetSprite(7);
		if (sprite2 != null)
		{
			bool flag3 = flag;
			Nullable val = null;
			((UUIItem)sprite2).SetChangeColor(flag3, ref val);
		}
		int num;
		if (!flag)
		{
			int recommendedMonsterId = RedNameMonsterUtil.GetRecommendedMonsterId();
			value = monsterConfigByMarkId.Value;
			num = ((recommendedMonsterId == value.Id) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool uIActive = (byte)num != 0;
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(uIActive);
		}
		bool uIActive2 = (monsterViewState & ERedNameMonsterViewState.InCd) != 0;
		UUIItem? item3 = GetItem(3);
		if (item3 != null)
		{
			item3.SetUIActive(uIActive2);
		}
	}
}
