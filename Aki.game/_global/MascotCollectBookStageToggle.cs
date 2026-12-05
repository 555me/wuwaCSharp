using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MascotCollectBookStageToggle : GridProxyAbstract<HonamiStoryAreaData>
{
	private enum EMascotCollectBookStageToggleComponent
	{
		Toggle,
		BgTexture,
		DescTexture,
		LockTexture,
		GiftSprite,
		FindOneSprite,
		FindTwoSprite,
		FindThreeSprite,
		NameText,
		EmptyPanel,
		InfoPanel,
		MascotStatePanel,
		GrayBgTexture
	}

	private HonamiStoryActivityData ActivityData;

	private HonamiStoryAreaData AreaData;

	private Action<MascotCollectBookStageToggle>? StageToggleClick;

	private UiBehaviorLevelSequence? LevelPlaySequence;

	public HonamiStoryAreaData Data => AreaData;

	protected override void OnBeforeCreateImplement()
	{
		LevelPlaySequence = new UiBehaviorLevelSequence(this);
		AddUiBehavior(LevelPlaySequence);
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture)),
			(3, typeof(UUITexture)),
			(4, typeof(UUISprite)),
			(5, typeof(UUISprite)),
			(6, typeof(UUISprite)),
			(7, typeof(UUISprite)),
			(8, typeof(UUIText)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnToggle)) };
	}

	protected override void OnStart()
	{
		if (ActivityData == null)
		{
			ActivityData = HonamiStoryModel.Instance.GetActivityData();
		}
		GetExtendToggle(0).SetToggleStateForce((EToggleState)0, false, false, false);
	}

	public override void Refresh(HonamiStoryAreaData areaData, bool isSelected, int gridIndex)
	{
		AreaData = areaData;
		RefreshItem();
		if (areaData.IsSecretFinished)
		{
			LevelPlaySequence?.PlaySequence("Unlock");
		}
	}

	private void RefreshItem()
	{
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		bool isAreaUnlock = AreaData.IsAreaUnlock;
		GetItem(9).SetUIActive(!isAreaUnlock);
		GetItem(10).SetUIActive(isAreaUnlock);
		GetItem(11).SetUIActive(isAreaUnlock);
		((UUISelectableComponent)GetExtendToggle(0)).SetSelfInteractive(isAreaUnlock);
		UUIText? text = GetText(8);
		if (text != null)
		{
			text.ShowTextNew(AreaData.Name);
		}
		HonamiStoryArea value;
		if (isAreaUnlock)
		{
			EHonamiStoryCollectState collectMascotState = AreaData.CollectMascotState;
			UUISprite? sprite = GetSprite(4);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(collectMascotState == EHonamiStoryCollectState.Finished);
			}
			UUITexture? texture = GetTexture(3);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(collectMascotState == EHonamiStoryCollectState.Unfinished);
			}
			UUITexture texture2 = GetTexture(1);
			if (collectMascotState != EHonamiStoryCollectState.Unfinished)
			{
				value = AreaData.Config.Value;
				SetTextureShowUntilLoaded(value.ToggleBgPath, texture2);
			}
			((UUIItem)texture2).SetUIActive(collectMascotState != EHonamiStoryCollectState.Unfinished);
			List<HonamiStoryMascotData> honamiStoryMascotDataListByAreaId = ActivityData.GetHonamiStoryMascotDataListByAreaId(AreaData.Id);
			int num = 5;
			foreach (HonamiStoryMascotData item in honamiStoryMascotDataListByAreaId)
			{
				UUISprite? sprite2 = GetSprite(num);
				if (sprite2 != null)
				{
					((UUIItem)sprite2).SetUIActive(item.State != EHonamiStoryCollectState.Unfinished);
				}
				num++;
			}
		}
		else
		{
			UUIText? text2 = GetText(8);
			if (text2 != null)
			{
				text2.ShowTextNew("HonamiStory_UnknownAreaName");
			}
		}
		value = AreaData.Config.Value;
		SetTextureShowUntilLoaded(value.ToggleBgPath, GetTexture(12));
	}

	public void BindStageToggleClick(Action<MascotCollectBookStageToggle> callback)
	{
		StageToggleClick = callback;
	}

	private void OnToggle(EToggleState toggleState)
	{
		StageToggleClick?.Invoke(this);
	}

	public override void OnSelected(bool fireEvent)
	{
		GetExtendToggle(0).SetToggleStateForce((EToggleState)1, false, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		GetExtendToggle(0).SetToggleStateForce((EToggleState)0, false, false, false);
	}
}
