using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ExpComponent : UiPanelBase
{
	private enum EComponent
	{
		CurrentLevelText,
		NextLevelText,
		AddExpText,
		IncreaseExpText,
		ArrowItem,
		AddExpSprite,
		CurrentExpSprite,
		AniSprite,
		MaxSprite,
		LevelItem
	}

	protected ExpTweenComponent? ExpTweenComponent;

	private string LevelFormatText = "";

	private readonly UUIItem? SourceItem;

	protected bool IsAddUp;

	private readonly Action? ExpTweenFinish;

	private int LastTimePreviewLevel;

	public ExpComponent(UUIItem uiItem, bool IsAddUp = false)
	{
		this.IsAddUp = IsAddUp;
		SourceItem = uiItem;
	}

	public void Init()
	{
		CreateThenShowByActor(((UActorComponent)SourceItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUISprite)),
			(6, typeof(UUISprite)),
			(7, typeof(UUISprite)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		GetSprite(6).SetFillAmount(0f);
		GetSprite(5).SetFillAmount(0f);
		GetSprite(7).SetFillAmount(0f);
		ExpTweenComponent = new ExpTweenComponent(GetSprite(6), GetSprite(5), GetSprite(7), null, ExpTweenFinish);
	}

	public void SetLevelFormatText(string levelText)
	{
		LevelFormatText = levelText;
	}

	public void PlayExpTween(SelectableExpData expData)
	{
		int i = 1;
		float arrivedFillAmount = expData.GetArrivedFillAmount();
		for (int currentLevel = expData.GetCurrentLevel(); currentLevel + i < expData.GetArrivedLevel(); i++)
		{
		}
		if (i > 2)
		{
			i = 2;
		}
		if (arrivedFillAmount >= 1f)
		{
			i = 1;
		}
		ExpTweenComponent.PlayExpTween(i, arrivedFillAmount, 0f, (LTweenEase)0);
	}

	public void UpdateInitState(SelectableExpData expData)
	{
		if (!StringUtils.IsEmpty(LevelFormatText))
		{
			LguiUtil.Instance.SetLocalText(GetText(0), LevelFormatText, new _003C_003Ez__ReadOnlySingleElementList<object>(expData.GetCurrentLevel().ToString()));
		}
		else
		{
			GetText(0).SetText(expData.GetCurrentLevel().ToString(), true);
		}
		ExpTweenComponent.SetCurrentSpriteActive(bActive: true);
		ExpTweenComponent.SetNextSpriteActive(bActive: false);
		SetNextLevelActive(bActive: false);
		((UUIItem)GetText(2)).SetUIActive(false);
		SetMaxItemActive(expData.GetArrivedLevel() == expData.GetCurrentMaxLevel());
		if (expData.GetCurrentLevel() == expData.GetCurrentMaxLevel())
		{
			ExpTweenComponent.SetCurrentFillAmount(1f);
			ExpTweenComponent.SetAddFillAmount(1f);
			int maxExp = expData.GetMaxExp(expData.GetCurrentLevel() - 1);
			LguiUtil.Instance.SetLocalText(GetText(3), "ExpShow", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { maxExp, maxExp }));
		}
		else
		{
			int num = expData.StageMaxExp(expData.GetCurrentLevel());
			float num2 = (float)expData.GetCurrentExp() / (float)num;
			ExpTweenComponent.SetCurrentFillAmount(num2);
			ExpTweenComponent.SetAddFillAmount(num2);
			int maxExp2 = expData.GetMaxExp(expData.GetCurrentLevel());
			int num3 = (expData.GetIsAddUp() ? (expData.AddUpMaxExp(expData.GetCurrentLevel() - 1) + expData.GetCurrentExp()) : expData.GetCurrentExp());
			LguiUtil.Instance.SetLocalText(GetText(3), "ExpShow", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num3, maxExp2 }));
		}
		LastTimePreviewLevel = expData.GetArrivedLevel();
	}

	public void Update(SelectableExpData expData, bool needPreviewTween = true)
	{
		GetText(2).SetText("+" + Math.Floor(expData.GetCurrentAddExp()), true);
		((UUIItem)GetText(2)).SetUIActive(expData.GetCurrentAddExp() > 0f);
		if (expData.GetIfNext())
		{
			UpdateExpWithLevelUp(expData, needPreviewTween);
		}
		else
		{
			UpdateCurrentExp(expData, needPreviewTween);
		}
	}

	private void UpdateExpWithLevelUp(SelectableExpData expData, bool needPreviewTween = true)
	{
		SetNextLevel(expData.GetArrivedLevel());
		SetMaxItemActive(expData.GetArrivedLevel() == expData.GetCurrentMaxLevel());
		if (needPreviewTween)
		{
			PlayPreviewExp(expData);
		}
		else
		{
			UpdateNextExpState(expData.GetArrivedFillAmount());
		}
	}

	private void UpdateCurrentExp(SelectableExpData expData, bool needPreviewTween = true)
	{
		SetNextLevelActive(bActive: false);
		SetMaxItemActive(expData.GetArrivedLevel() == expData.GetCurrentMaxLevel());
		if (needPreviewTween)
		{
			PlayPreviewExp(expData);
		}
		else
		{
			UpdateCurrentExpState(expData.GetArrivedFillAmount());
		}
	}

	protected void UpdateNextExpState(float fillAmount)
	{
		ExpTweenComponent.SetCurrentSpriteActive(bActive: false);
		ExpTweenComponent.SetAddFillAmount(1f);
		ExpTweenComponent.SetNextSpriteActive(bActive: true);
		ExpTweenComponent.SetNextFillAmount(fillAmount);
	}

	protected void SetMaxItemActive(bool bActive)
	{
		GetItem(8).SetUIActive(bActive);
	}

	private void PlayPreviewExp(SelectableExpData expData)
	{
		ExpTweenComponent.PlayPreviewExpTween(expData.GetCurrentLevel(), LastTimePreviewLevel, expData.GetArrivedLevel(), expData.GetCurrentMaxLevel(), expData.GetArrivedFillAmount());
		LastTimePreviewLevel = expData.GetArrivedLevel();
	}

	public void BindPlayCompleteCallBack(Action<bool> callback)
	{
		ExpTweenComponent.BindPlayCompleteCallBack(callback);
	}

	protected void UpdateCurrentExpState(float fillAmount)
	{
		ExpTweenComponent.SetCurrentSpriteActive(bActive: true);
		ExpTweenComponent.SetAddFillAmount(fillAmount);
		ExpTweenComponent.SetNextSpriteActive(bActive: false);
	}

	private void SetNextLevelActive(bool bActive)
	{
		if (!bActive)
		{
			GetText(1).SetText("", true);
		}
		GetItem(4).SetUIActive(bActive);
	}

	private void SetNextLevel(int nextLevel)
	{
		SetNextLevelActive(bActive: true);
		if (!StringUtils.IsEmpty(LevelFormatText))
		{
			LguiUtil.Instance.SetLocalText(GetText(1), LevelFormatText, new _003C_003Ez__ReadOnlySingleElementList<object>(nextLevel.ToString()));
		}
		else
		{
			GetText(1).SetText(nextLevel.ToString(), true);
		}
	}

	public void SetLevelItemShowState(bool state)
	{
		SetArrowShowState(state);
		SetAfterTextShowState(state);
	}

	public void SetArrowShowState(bool state)
	{
		GetItem(4).SetUIActive(state);
	}

	public void SetAfterTextShowState(bool state)
	{
		((UUIItem)GetText(1)).SetUIActive(state);
	}

	public void RefreshSingleText(string text)
	{
		LguiUtil.Instance.SetLocalText(GetText(0), text);
	}

	protected override void OnBeforeDestroy()
	{
		ExpTweenComponent.Destroy();
	}
}
