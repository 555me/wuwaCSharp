using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MechaSkillItem : UiPanelBase
{
	private enum EComponents
	{
		SkillToggle,
		SkillIconSprite,
		LevelCounterTxt,
		LevelPointLayoutPnl,
		LevelPointTemplatePnl,
		SkillTypeTxt,
		LockPnl,
		RedDotItem,
		RecommendPnl,
		RecommendTexture,
		NormalPnl,
		LockSkillIconSprite
	}

	private bool IsLeft;

	private MechaSkillViewData? ViewData;

	private Action<int>? OnClickedAction;

	private bool IsRedDotVisible;

	private int? BoundRedDotSkillId;

	private readonly List<MechaSkillLevelItem> LevelItems = new List<MechaSkillLevelItem>();

	public const string RECOMMEND_SKILL_SHOW_TAG_RESOURCE_ID = "T_RoleDevelopRecommendA";

	public const string CORE_SKILL_SHOW_TAG_RESOURCE_ID = "T_RoleDevelopRecommendB";

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUITexture)),
			(10, typeof(UUIItem)),
			(11, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnToggleClick)) };
	}

	protected override void OnBeforeShow()
	{
		Refresh();
	}

	protected override void OnBeforeDestroy()
	{
		UnBindSkillRedDot();
		foreach (MechaSkillLevelItem levelItem in LevelItems)
		{
			levelItem.Destroy();
		}
		LevelItems.Clear();
	}

	public void SetLeft(bool isLeft)
	{
		IsLeft = isLeft;
	}

	public void SetOnClickedAction(Action<int> action)
	{
		OnClickedAction = action;
	}

	public void SetSkillTarget(MechaSkillViewData data)
	{
		UnBindSkillRedDot();
		ViewData = data;
	}

	public void Refresh()
	{
		ViewData.Refresh();
		RefreshView(ViewData);
	}

	public void SetRecommendVisible(bool visible)
	{
		GetItem(8).SetUIActive(visible);
	}

	public void SetToggleState(EToggleState state, bool fireEvent = false)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState(state, fireEvent, false, false);
	}

	public void SetToggleOnSelect(bool on)
	{
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.bToggleOnSelect = on;
		}
	}

	public void SetRedDotVisible(bool visible)
	{
		IsRedDotVisible = visible;
		if (!IsRegister && !IsCreateOrCreating && !IsStarting)
		{
			RefreshSkillRedDot();
		}
	}

	public int GetSkillId()
	{
		return ViewData?.SkillId ?? 0;
	}

	public MechaSkillViewData? GetViewData()
	{
		return ViewData;
	}

	private void OnToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			OnClickedAction?.Invoke(ViewData.SkillId);
		}
	}

	private void RefreshView(MechaSkillViewData viewData)
	{
		if (!viewData.SkillConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)113, "机甲技能配置为空", new ReadOnlySpan<(string, object)>(("skillId", (object)viewData.SkillId)));
			return;
		}
		RefreshTextAndIcon(viewData);
		RefreshCounter(viewData);
		RefreshLevelPoints(viewData);
		RefreshState(viewData);
		RefreshSkillRedDot();
	}

	private void RefreshSkillRedDot()
	{
		UUIItem item = GetItem(7);
		if (item == null)
		{
			return;
		}
		bool flag = IsRedDotVisible && ViewData != null && MechaSystemModel.Instance.CanShowDevelopRedDot(EMechaSystemMode.Normal, ViewData.ModelId);
		if (!flag || BoundRedDotSkillId != ViewData.SkillId)
		{
			UnBindSkillRedDot();
			if (flag)
			{
				BoundRedDotSkillId = ViewData.SkillId;
				RedDotController.Instance.BindRedDot(ERedDotName.MechaSkillItem, item, null, BoundRedDotSkillId.Value);
			}
			else
			{
				item.SetUIActive(false);
			}
		}
	}

	private void UnBindSkillRedDot()
	{
		if (BoundRedDotSkillId.HasValue)
		{
			RedDotController.Instance.UnBindGivenUi(ERedDotName.MechaSkillItem, GetItem(7), BoundRedDotSkillId.Value);
			BoundRedDotSkillId = null;
		}
	}

	private void RefreshTextAndIcon(MechaSkillViewData viewData)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		string skillTypeName = viewData.GetSkillTypeName();
		GetText(5).SetText(skillTypeName ?? "", true);
		UUISprite sprite = GetSprite(1);
		UUISprite sprite2 = GetSprite(11);
		string skillIcon = viewData.GetSkillIcon();
		bool flag = !string.IsNullOrEmpty(skillIcon);
		((UUIItem)sprite).SetUIActive(flag);
		if (flag)
		{
			SetSpriteByPath(skillIcon, sprite, setSize: false);
			SetSpriteByPath(skillIcon, sprite2, setSize: false);
		}
		Nullable skillConfig = viewData.SkillConfig;
		int num;
		if (!skillConfig.HasValue)
		{
			num = 0;
		}
		else
		{
			Skill valueOrDefault = skillConfig.GetValueOrDefault();
			num = valueOrDefault.SkillShowTagType;
		}
		int num2 = num;
		UUITexture texture = GetTexture(9);
		switch (num2)
		{
		case 0:
			((UUIItem)texture).SetUIActive(false);
			break;
		case 1:
		{
			string resourcePath2 = UiResourceConfig.Instance.GetResourcePath("T_RoleDevelopRecommendA");
			SetTextureByPath(resourcePath2, texture);
			((UActorComponent)texture).SetActive(true, false);
			break;
		}
		case 2:
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_RoleDevelopRecommendB");
			SetTextureByPath(resourcePath, texture);
			((UActorComponent)texture).SetActive(true, false);
			break;
		}
		default:
			((UUIItem)texture).SetUIActive(false);
			break;
		}
	}

	private void RefreshCounter(MechaSkillViewData viewData)
	{
		GetText(2).SetText($"{viewData.CurLevel}/{viewData.MaxLevel}", true);
	}

	private void RefreshLevelPoints(MechaSkillViewData viewData)
	{
		UUIItem item = GetItem(4);
		UUIItem item2 = GetItem(3);
		item.SetUIActive(false);
		for (int i = LevelItems.Count; i < viewData.MaxLevel; i++)
		{
			LevelItems.Add(new MechaSkillLevelItem(LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)item2)));
		}
		for (int j = 0; j < LevelItems.Count; j++)
		{
			bool flag = j < viewData.MaxLevel;
			LevelItems[j].SetActive(flag);
			if (flag)
			{
				bool data = (IsLeft ? (j >= viewData.MaxLevel - viewData.CurLevel) : (j < viewData.CurLevel));
				LevelItems[j].SetData(data);
			}
		}
	}

	private void RefreshState(MechaSkillViewData viewData)
	{
		GetItem(6).SetUIActive(viewData.GetUpgradeState() == EMechaSkillUpgradeState.Locked);
		GetItem(10).SetUIActive(viewData.GetUpgradeState() != EMechaSkillUpgradeState.Locked);
	}
}
