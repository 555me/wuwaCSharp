using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class ActivityRecommendItem : GridProxyAbstract<int>
{
	[StaticVariableRuleIgnore]
	private static readonly FColor FallbackTagColor = FColor.FromHex("FFFFFF");

	private GenericLayout<CommonItemSmallItemGrid, TItem>? RewardLayout;

	private ActivityRecommendViewModel? Vm;

	private int CurrentId;

	private bool RewardShowReceived;

	public void SetViewModel(ActivityRecommendViewModel vm)
	{
		Vm = vm;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUISprite)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUISprite)),
			(7, typeof(UUISprite)),
			(8, typeof(UUIText)),
			(9, typeof(UUIHorizontalLayout)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIButtonComponent)),
			(12, typeof(UUIButtonComponent)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUISprite)),
			(16, typeof(UUIItem)),
			(17, typeof(UUISprite)),
			(18, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(11, new Action(OnClickJumpBtn)),
			(12, new Action(OnClickPreOpenBtn))
		};
	}

	protected override void OnStart()
	{
		RewardLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)GetHorizontalLayout(9), InitRewardItem);
	}

	private CommonItemSmallItemGrid InitRewardItem()
	{
		return new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = (TItem _) => RewardShowReceived
		};
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		CurrentId = data;
		RecommendItemDisplay? recommendItemDisplay = Vm?.GetItemDisplayData(data);
		if (recommendItemDisplay.HasValue)
		{
			ApplyDisplay(recommendItemDisplay.Value);
		}
	}

	private void ApplyDisplay(RecommendItemDisplay display)
	{
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		GetText(3).SetText(display.Title, true);
		UUIText text = GetText(4);
		if (!display.SubTitle.HasValue)
		{
			((UUIItem)text).SetUIActive(false);
		}
		else
		{
			((UUIItem)text).SetUIActive(true);
			LguiUtil.Instance.SetLocalText(text, display.SubTitle.Value.Key, display.SubTitle.Value.Args);
		}
		ApplyIcon(display);
		UUIItem item = GetItem(5);
		if (!display.Tag.HasValue)
		{
			item.SetUIActive(false);
		}
		else
		{
			RecommendTagDisplay value = display.Tag.Value;
			item.SetUIActive(true);
			SetSpriteByPath(value.BgSpritePath, GetSprite(6), setSize: false);
			UUISprite sprite = GetSprite(7);
			if (!string.IsNullOrEmpty(value.IconSpritePath))
			{
				((UUIItem)sprite).SetUIActive(true);
				SetSpriteByPath(value.IconSpritePath, sprite, setSize: false);
				((UUIItem)sprite).SetColor(value.IconColor ?? FallbackTagColor);
			}
			else
			{
				((UUIItem)sprite).SetUIActive(false);
			}
			UUIText text2 = GetText(8);
			if (value.TextLocalize.HasValue)
			{
				LguiUtil.Instance.SetLocalTextNew(text2, value.TextLocalize.Value.Key, value.TextLocalize.Value.Args);
			}
			else
			{
				text2.SetText(value.Text ?? "", true);
			}
			((UUIItem)text2).SetColor(value.IconColor ?? FallbackTagColor);
		}
		RewardShowReceived = display.ShowDownMask;
		ref RecommendTagDisplay? tag = ref display.Tag;
		if (tag.HasValue && tag.GetValueOrDefault().Style == ERecommendTagStyle.Area)
		{
			RewardLayout?.RefreshByData(display.RewardList, () =>
			{
				List<CommonItemSmallItemGrid> layoutItemList = RewardLayout.GetLayoutItemList();
				if (layoutItemList != null)
				{
					foreach (CommonItemSmallItemGrid item2 in layoutItemList)
					{
						item2.SetBottomTextVisible(bVisible: false);
					}
				}
			});
		}
		else
		{
			RewardLayout?.RefreshByData(display.RewardList);
		}
		GenericLayout<CommonItemSmallItemGrid, TItem>? rewardLayout = RewardLayout;
		if (rewardLayout != null)
		{
			UUIItem? rootUiItem = rewardLayout.GetRootUiItem();
			if (rootUiItem != null)
			{
				rootUiItem.SetUIActive(display.RewardList.Count > 0);
			}
		}
		UUIItem val = ((ULGUIBehaviour)GetButton(11)).RootUIComp.Get();
		if (val != null)
		{
			val.SetUIActive(display.ShowJumpBtn);
		}
		UUIItem val2 = ((ULGUIBehaviour)GetButton(12)).RootUIComp.Get();
		if (val2 != null)
		{
			val2.SetUIActive(display.ShowPreOpenBtn);
		}
		GetItem(18).SetUIActive(display.ShowLockedBtn);
		GetItem(13).SetUIActive(display.ShowDownMask);
		GetItem(14).SetUIActive(!display.IsMainQuestFinished);
	}

	private void ApplyIcon(RecommendItemDisplay display)
	{
		UUISprite iconSprite = GetSprite(1);
		UUITexture iconTexture = GetTexture(2);
		UUIItem item = GetItem(16);
		if (display.IsBigIcon)
		{
			((UUIItem)iconSprite).SetUIActive(false);
			((UUIItem)iconTexture).SetUIActive(false);
			if (!string.IsNullOrEmpty(display.IconSpritePath))
			{
				item.SetUIActive(true);
				SetSpriteByPath(display.IconSpritePath, GetSprite(17), setSize: false);
			}
			else
			{
				item.SetUIActive(false);
			}
			return;
		}
		item.SetUIActive(false);
		switch (display.IconSource)
		{
		case ERecommendIconSource.None:
			((UUIItem)iconSprite).SetUIActive(false);
			((UUIItem)iconTexture).SetUIActive(false);
			break;
		case ERecommendIconSource.Sprite:
			if (string.IsNullOrEmpty(display.IconSpritePath))
			{
				((UUIItem)iconSprite).SetUIActive(false);
				((UUIItem)iconTexture).SetUIActive(false);
				break;
			}
			((UUIItem)iconTexture).SetUIActive(false);
			SetSpriteByPath(display.IconSpritePath, iconSprite, setSize: false, null, (bool _) =>
			{
				((UUIItem)iconSprite).SetUIActive(true);
			});
			break;
		case ERecommendIconSource.Texture:
			if (string.IsNullOrEmpty(display.IconTexturePath))
			{
				((UUIItem)iconSprite).SetUIActive(false);
				((UUIItem)iconTexture).SetUIActive(false);
				break;
			}
			((UUIItem)iconSprite).SetUIActive(false);
			SetTextureByPath(display.IconTexturePath, iconTexture, null, (bool _) =>
			{
				((UUIItem)iconTexture).SetUIActive(true);
			});
			break;
		}
	}

	private void OnClickJumpBtn()
	{
		Vm?.OnClickJump(CurrentId);
	}

	private void OnClickPreOpenBtn()
	{
		Vm?.OnClickPreOpen(CurrentId);
	}

	static ActivityRecommendItem()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	}
}
