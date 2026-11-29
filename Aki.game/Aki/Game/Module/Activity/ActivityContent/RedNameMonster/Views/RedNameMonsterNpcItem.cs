using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.RedNameMonster.Views;

public class RedNameMonsterNpcItem : UiPanelBase
{
	private enum EComponents
	{
		TogSelf,
		TexIcon,
		ArtDoneTextNum,
		PnlDone,
		PnlRecomended,
		PnlInCd,
		PnlDefault,
		ArtDefaultTextNum
	}

	private int MonsterId;

	private Action<int, bool>? OnSelect;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIArtText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIArtText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickTogSelf));
		BtnBindInfo = list2;
	}

	public void DataInit(int monsterId, bool isRecommended, Action<int, bool> onSelect)
	{
		MonsterId = monsterId;
		OnSelect = onSelect;
		RefreshView(isRecommended);
	}

	private void RefreshView(bool isRecommended)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		Nullable redNameMonsterConfig = RedNameMonsterConfig.Instance.GetRedNameMonsterConfig(MonsterId);
		if (redNameMonsterConfig.HasValue)
		{
			RedNameMonster value = redNameMonsterConfig.Value;
			int monsterAreaOrder = RedNameMonsterUtil.GetMonsterAreaOrder(value.AreaId, MonsterId);
			UUIArtText? artText = GetArtText(2);
			if (artText != null)
			{
				artText.SetText(monsterAreaOrder.ToString());
			}
			UUIArtText? artText2 = GetArtText(7);
			if (artText2 != null)
			{
				artText2.SetText(monsterAreaOrder.ToString());
			}
			value = redNameMonsterConfig.Value;
			string iconPath = value.IconPath;
			if (!string.IsNullOrEmpty(iconPath))
			{
				TrySetTextureByPath(iconPath, GetTexture(1));
			}
			ERedNameMonsterViewState monsterViewState = RedNameMonsterUtil.GetMonsterViewState(MonsterId);
			bool flag = (monsterViewState & ERedNameMonsterViewState.Checked) != 0;
			bool flag2 = (monsterViewState & ERedNameMonsterViewState.InCd) != 0;
			UUIItem? item = GetItem(5);
			if (item != null)
			{
				item.SetUIActive(flag2);
			}
			UUIItem? item2 = GetItem(4);
			if (item2 != null)
			{
				item2.SetUIActive(isRecommended && !flag && !flag2);
			}
			UUIItem? item3 = GetItem(3);
			if (item3 != null)
			{
				item3.SetUIActive(flag);
			}
			UUIArtText? artText3 = GetArtText(2);
			if (artText3 != null)
			{
				((UUIItem)artText3).SetUIActive(flag);
			}
			UUIItem? item4 = GetItem(6);
			if (item4 != null)
			{
				item4.SetUIActive(!flag);
			}
			UUIArtText? artText4 = GetArtText(7);
			if (artText4 != null)
			{
				((UUIItem)artText4).SetUIActive(!flag);
			}
		}
	}

	public int GetMonsterId()
	{
		return MonsterId;
	}

	public void SetChecked(bool isChecked)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(isChecked ? 1 : 0), false, false, false);
		}
	}

	private void OnClickTogSelf(EToggleState state)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		OnSelect?.Invoke(MonsterId, (int)state == 1);
	}
}
