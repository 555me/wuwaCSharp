using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.ExploreLevel;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ExploreLevelItem : UiPanelBase, IGridProxy<CountryExploreScoreData>
{
	private enum EChildType
	{
		ScoreItemTexture,
		TitleNameText,
		CurrentProgressText,
		ScoreRewardText,
		SkipToButton,
		ReceiveButton,
		DoneSprite
	}

	private CountryExploreScoreData? CountryExploreScoreData;

	private Action<CountryExploreScoreData>? OnClickedReceiveButtonCallback;

	public IScrollViewDelegate<IGridProxy<CountryExploreScoreData>, CountryExploreScoreData>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickedSkipToButton));
		num++;
		span2[num] = (5, new Action(OnClickedReceiveButton));
		BtnBindInfo = list2;
	}

	public void Clear()
	{
	}

	public void OnSelected(bool fireEvent)
	{
	}

	public void OnDeselected(bool fireEvent)
	{
	}

	protected override void OnBeforeDestroy()
	{
		CountryExploreScoreData = null;
		OnClickedReceiveButtonCallback = null;
	}

	public void Refresh(CountryExploreScoreData data, bool isSelected, int gridIndex)
	{
		CountryExploreScoreData = data;
		GridIndex = gridIndex;
		SetTextureByPath(ExploreLevelModel.Instance.ExploreScoreItemTexturePath, GetTexture(0));
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(data.GetAreaNameTextId(), (string)null);
		int progress = data.Progress;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "AreaExploreProgress", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { localTextNew, progress }));
		ExploreAreaData exploreAreaData = ExploreProgressModel.Instance.GetExploreAreaData(data.AreaId);
		if (exploreAreaData != null)
		{
			int progress2 = exploreAreaData.GetProgress();
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "CurrentAreaExploreProgress", new _003C_003Ez__ReadOnlySingleElementList<object>(progress2));
			GetText(3).SetText(data.Score.ToString(), true);
			bool isReceived = data.GetIsReceived();
			bool flag = data.CanReceive();
			if (isReceived)
			{
				((UUIItem)GetSprite(6)).SetUIActive(true);
				SetButtonUiActive(4, value: false);
				SetButtonUiActive(5, value: false);
			}
			else if (flag)
			{
				((UUIItem)GetSprite(6)).SetUIActive(false);
				SetButtonUiActive(4, value: false);
				SetButtonUiActive(5, value: true);
			}
			else
			{
				((UUIItem)GetSprite(6)).SetUIActive(false);
				SetButtonUiActive(4, value: true);
				SetButtonUiActive(5, value: false);
			}
		}
	}

	public void BindOnClickedReceiveButton(Action<CountryExploreScoreData> onClickedReceiveButton)
	{
		OnClickedReceiveButtonCallback = onClickedReceiveButton;
	}

	private void OnClickedSkipToButton()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = CountryExploreScoreData?.GetAreaConfig();
		if (val.HasValue)
		{
			Area value = val.Value;
			EMarkType deliveryMarkType = (EMarkType)value.DeliveryMarkType;
			value = val.Value;
			int deliveryMarkId = value.DeliveryMarkId;
			if (deliveryMarkType == EMarkType.AreaMark && deliveryMarkId > 0)
			{
				SkipTaskManager.Run(ESkipName.SkipToWorldMapView, deliveryMarkType.ToString(), deliveryMarkId.ToString());
			}
		}
	}

	private void OnClickedReceiveButton()
	{
		OnClickedReceiveButtonCallback?.Invoke(CountryExploreScoreData);
	}

	public object GetKey(CountryExploreScoreData data, int gridIndex)
	{
		return GridIndex;
	}
}
