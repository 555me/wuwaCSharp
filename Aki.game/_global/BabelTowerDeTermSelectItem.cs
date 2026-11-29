using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class BabelTowerDeTermSelectItem : GridProxyAbstract<IBabelTowerDeTermSelectItemInfo>
{
	private class EComponentDefine
	{
		public const int BgSprite = 0;

		public const int NecessaryItem = 1;

		public const int DeTermScrollView = 2;

		public const int DeTermItem = 3;
	}

	private Action<int>? OnChangeSelectDeTerm;

	private GenericLayout<DeTermItem, int>? DeTermLayout;

	private UUIExtendToggle? CurrentToggle;

	private bool IsNecessary;

	private int CurrentDeTermId;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIGridLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		DeTermLayout = new GenericLayout<DeTermItem, int>((UUILayoutBase)(object)GetGridLayout(2), InitItem);
	}

	public override void Refresh(IBabelTowerDeTermSelectItemInfo data, bool isSelected, int gridIndex)
	{
		IsNecessary = data.IsNecessary;
		GetItem(1).SetUIActive(data.IsNecessary);
		OnChangeSelectDeTerm = data.OnChangeSelectDeTerm;
		DeTermLayout?.RefreshByData(data.AllDeTerm, () =>
		{
			foreach (DeTermItem layoutItem in DeTermLayout.GetLayoutItemList())
			{
				BabelTowerModel.Instance.DeTermSelectInfo.TryGetValue(layoutItem.DeTermId, out IBabelTowerSelectInfo value);
				if (value != null && value.State == EBabelTowerDeTermState.Lock)
				{
					layoutItem.SetToggleState((EToggleState)2);
				}
				if ((value != null && value.State == EBabelTowerDeTermState.Select) || (value != null && value.State == EBabelTowerDeTermState.StaticSelect))
				{
					CurrentDeTermId = layoutItem.DeTermId;
					CurrentToggle = layoutItem.GetDeTermToggle();
					layoutItem.SetToggleState((EToggleState)1);
				}
				if (value != null && value.State == EBabelTowerDeTermState.Normal)
				{
					layoutItem.SetToggleState((EToggleState)0);
				}
				layoutItem.SetDailyQuestItem(layoutItem.DeTermId != 0 && data.DailyDeTerm.Contains(layoutItem.DeTermId));
			}
			if (CurrentToggle != null)
			{
				RefreshItemColor();
			}
		});
	}

	private DeTermItem InitItem()
	{
		return new DeTermItem
		{
			OnClickToggleCallBack = OnClickToggleCallBack,
			CanClickCallBack = CanClickCallBack
		};
	}

	private void OnClickToggleCallBack(int deTerm, UUIExtendToggle? toggle)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? currentToggle = CurrentToggle;
		if (currentToggle != null)
		{
			currentToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		CurrentToggle = toggle;
		if (deTerm == 0)
		{
			BabelTowerSelectInfo value = new BabelTowerSelectInfo
			{
				State = EBabelTowerDeTermState.Normal,
				SelectIndex = BabelTowerModel.Instance.DeTermSelectIndex++
			};
			BabelTowerModel.Instance.DeTermSelectInfo[CurrentDeTermId] = value;
		}
		else
		{
			BabelTowerSelectInfo value2 = new BabelTowerSelectInfo
			{
				State = EBabelTowerDeTermState.Normal,
				SelectIndex = BabelTowerModel.Instance.DeTermSelectIndex++
			};
			BabelTowerModel.Instance.DeTermSelectInfo[CurrentDeTermId] = value2;
			BabelTowerSelectInfo value3 = new BabelTowerSelectInfo
			{
				State = EBabelTowerDeTermState.Select,
				SelectIndex = BabelTowerModel.Instance.DeTermSelectIndex++
			};
			BabelTowerModel.Instance.DeTermSelectInfo[deTerm] = value3;
		}
		RefreshItemColor();
		CurrentDeTermId = deTerm;
		OnChangeSelectDeTerm?.Invoke(deTerm);
	}

	private bool CanClickCallBack()
	{
		bool flag = !IsNecessary;
		if (!flag)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("BabelTowerNecessaryDeTerm");
		}
		return flag;
	}

	public void PlayPositionSequence(int deTerm)
	{
		foreach (DeTermItem layoutItem in DeTermLayout.GetLayoutItemList())
		{
			if (layoutItem.DeTermId == deTerm)
			{
				layoutItem.PlayPositionSequence();
			}
		}
	}

	private void RefreshItemColor()
	{
		foreach (DeTermItem layoutItem in DeTermLayout.GetLayoutItemList())
		{
			BabelTowerModel.Instance.DeTermSelectInfo.TryGetValue(layoutItem.DeTermId, out IBabelTowerSelectInfo value);
			layoutItem.UseChangeColor(value != null && value.State == EBabelTowerDeTermState.Normal && CurrentToggle != null);
		}
	}

	public void ClearSelect()
	{
		CurrentToggle = null;
		CurrentDeTermId = 0;
		RefreshItemColor();
	}
}
