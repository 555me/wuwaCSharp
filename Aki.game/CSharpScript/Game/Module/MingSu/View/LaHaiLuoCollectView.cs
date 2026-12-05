using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.MingSu.View;

public class LaHaiLuoCollectView : CollectItemViewBase
{
	private static class EChildType
	{
		public const int LeftButton = 0;

		public const int RightButton = 1;

		public const int ProgressBarSprite = 2;

		public const int LevelText = 3;

		public const int NeedCountText = 4;

		public const int ContentItem = 5;

		public const int TipsText = 6;

		public const int ConfirmButton = 7;

		public const int ConfirmButtonText = 8;

		public const int ConfirmButtonItem = 9;

		public const int ItemCountText = 10;

		public const int ItemButton = 11;

		public const int CloseButton = 12;

		public const int AllDoneItem = 13;

		public const int TextureCostItemIcon = 14;

		public const int TextureCostItemIcon2 = 15;

		public const int TxtTitle = 16;

		public const int SprTitle = 17;

		public const int SprXXIcon = 18;

		public const int ItemShengXiaBG = 19;

		public const int ItemRiLingBg = 20;
	}

	private MingSuDefine.EMingSuShowState CurrentShowState;

	private GenericLayout<CollectSmallItemGrid, IRewardItemData>? RewardItemScrollView;

	private UUISprite? ProgressBarSprite;

	private bool IsInLevelUpDisplay;

	private MingSuModel? MingSuMod;

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<int, string> TitleMap = new Dictionary<int, string>
	{
		{ 6, "NpcSystemBackground_10132_Title" },
		{ 7, "NpcSystemBackground_10133_Title" }
	};

	public LaHaiLuoCollectView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIText)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIText)),
			(11, typeof(UUIButtonComponent)),
			(12, typeof(UUIButtonComponent)),
			(13, typeof(UUIItem)),
			(14, typeof(UUITexture)),
			(15, typeof(UUITexture)),
			(16, typeof(UUIText)),
			(17, typeof(UUISprite)),
			(18, typeof(UUISprite)),
			(19, typeof(UUIItem)),
			(20, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnClickedLeftButton)),
			(1, new Action(OnClickedRightButton)),
			(7, new Action(OnClickedConfirmButton)),
			(11, new Action(OnClickedItemButton)),
			(12, new Action(OnClickedCloseButton))
		};
	}

	protected override void OnBegined()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		UUIItem item = GetItem(5);
		RewardItemScrollView = new GenericLayout<CollectSmallItemGrid, IRewardItemData>((UUILayoutBase)((UActorComponent)item).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUILayoutBase.StaticClass())), OnCreateRewardItem);
		ProgressBarSprite = GetSprite(2);
		MingSuMod = MingSuModel.Instance;
		UUIText text = GetText(16);
		if (TitleMap.TryGetValue(PoolConfigId, out string value))
		{
			LguiUtil.Instance.SetLocalTextNew(text, value);
		}
		GetItem(19).SetUIActive(PoolConfigId == 6);
		GetItem(20).SetUIActive(PoolConfigId == 7);
		string path = "";
		string path2 = "";
		if (PoolConfigId == 6)
		{
			path = UiResourceConfig.Instance.GetResourcePath("ShengXiaIcon");
			path2 = UiResourceConfig.Instance.GetResourcePath("ShengXiaIcon2");
		}
		else if (PoolConfigId == 7)
		{
			path = UiResourceConfig.Instance.GetResourcePath("RiLingIcon");
			path2 = UiResourceConfig.Instance.GetResourcePath("RiLingIcon2");
		}
		SetSpriteByPath(path, GetSprite(17), setSize: false);
		SetSpriteByPath(path2, GetSprite(18), setSize: false);
		Refresh();
	}

	protected override void OnEnded()
	{
		RewardItemScrollView = null;
		ProgressBarSprite = null;
		MingSuMod = null;
		EventSystem.Instance.Emit(EEventName.OnExitNpcInteract);
	}

	protected override void OnUpdateDragonPoolView()
	{
		JumpNextLevel();
	}

	protected override void OnSubmitItemLevelUp()
	{
		SetActive(visibility: false);
		EventSystem.Instance.Emit(EEventName.HangPlotViewHud, p1: true);
	}

	protected override void OnSubmitItemLevelMax()
	{
		SetActive(visibility: false);
		EventSystem.Instance.Emit(EEventName.HangPlotViewHud, p1: true);
	}

	protected override void OnLevelUpSequenceFinished()
	{
		SetActive(visibility: true);
		IsInLevelUpDisplay = false;
		EventSystem.Instance.Emit(EEventName.HangPlotViewHud, p1: false);
	}

	protected override void OnLevelMaxSequenceFinished()
	{
		CloseMe();
	}

	protected override void OnSubmitItemLevelUpSequencePlayFail()
	{
		Log.Instance.Info((ELogModule)186, (ELogAuthor)59, "[CollectionItemDisplay]当交付等级提升Sequence播放失败时，重新显示提交道具界面", default(ReadOnlySpan<(string, object)>));
		IsInLevelUpDisplay = false;
		SetActive(visibility: true);
		EventSystem.Instance.Emit(EEventName.HangPlotViewHud, p1: false);
	}

	protected override void OnCollectItemCountChanged(int count)
	{
		RefreshCountText();
	}

	protected override void OnCloseRewardView()
	{
		Log.Instance.Info((ELogModule)186, (ELogAuthor)59, "[CollectionItemDisplay]当关闭了交付奖励结算界面时，重新显示提交道具界面", default(ReadOnlySpan<(string, object)>));
		IsInLevelUpDisplay = false;
		SetActive(visibility: true);
		EventSystem.Instance.Emit(EEventName.HangPlotViewHud, p1: false);
	}

	private CollectSmallItemGrid OnCreateRewardItem()
	{
		CollectSmallItemGrid collectSmallItemGrid = new CollectSmallItemGrid();
		collectSmallItemGrid.BindOnExtendToggleRelease(OnExtendToggleRelease);
		collectSmallItemGrid.BindOnCanExecuteChange((object? _, bool __, EToggleState ___) => false);
		return collectSmallItemGrid;
	}

	private void OnExtendToggleRelease(MediumItemGridExtendCallback callbackParameter)
	{
		if (callbackParameter.MediumItemGrid.IsHover)
		{
			IRewardItemData rewardItemData = callbackParameter.Data as IRewardItemData;
			if (rewardItemData?.ItemInfo != null)
			{
				ItemController.Instance.OpenItemTipsByItemId(rewardItemData.ItemInfo.Id);
			}
		}
	}

	private void OnClickedLeftButton()
	{
		CurrentShowLevel--;
		Refresh();
	}

	private void OnClickedRightButton()
	{
		CurrentShowLevel++;
		Refresh();
	}

	private void OnClickedConfirmButton()
	{
		if (IsInLevelUpDisplay)
		{
			Log.Instance.Info((ELogModule)186, (ELogAuthor)59, "[CollectionItemDisplay]当点击交付按钮时，在播放等级提升动画，不做任何响应", new ReadOnlySpan<(string, object)>(("PoolConfigId", (object)PoolConfigId)));
			return;
		}
		int targetDragonPoolLevelById = MingSuMod.GetTargetDragonPoolLevelById(PoolConfigId);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("CurrentShowLevel", CurrentShowLevel);
		buffer[1] = ("dragonPoolLevel", targetDragonPoolLevelById);
		buffer[2] = ("PoolConfigId", PoolConfigId);
		instance.Info((ELogModule)186, (ELogAuthor)59, "[CollectionItemDisplay]当点击交付按钮时", (ReadOnlySpan<(string, object)>)buffer);
		if (CurrentShowLevel == targetDragonPoolLevelById + 1)
		{
			if (MingSuMod.CheckUp(PoolConfigId))
			{
				MingSuMod.MingSuLastLevel = MingSuMod.GetTargetDragonPoolLevelById(PoolConfigId);
				if (MingSuMod.CanLevelUp(PoolConfigId))
				{
					Log.Instance.Info((ELogModule)186, (ELogAuthor)59, "[CollectionItemDisplay]提交声匣之后，等级提升会播放等级提升Sequence，IsInLevelUpDisplay设置为true", default(ReadOnlySpan<(string, object)>));
					IsInLevelUpDisplay = true;
				}
				Log.Instance.Info((ELogModule)186, (ELogAuthor)59, "[CollectionItemDisplay]提交声匣之后，隐藏界面并发送给服务端", new ReadOnlySpan<(string, object)>(("PoolConfigId", (object)PoolConfigId)));
				MingSuController.SendHandInMingSuRequest(PoolConfigId);
			}
			else
			{
				Log.Instance.Info((ELogModule)186, (ELogAuthor)59, "[CollectionItemDisplay]当点击交付按钮时,当前经验无法升级，不会播放提交道具表现", default(ReadOnlySpan<(string, object)>));
				EventSystem.Instance.Emit(EEventName.OnSubmitItemFail);
			}
		}
		else
		{
			JumpNextLevel();
		}
	}

	private void OnClickedItemButton()
	{
		ItemController.Instance.OpenItemTipsByItemId(CollectItemConfigId);
	}

	private void OnClickedCloseButton()
	{
		CloseMe();
	}

	private void JumpNextLevel()
	{
		int targetDragonPoolMaxLevelById = MingSuMod.GetTargetDragonPoolMaxLevelById(PoolConfigId);
		int targetDragonPoolLevelById = MingSuMod.GetTargetDragonPoolLevelById(PoolConfigId);
		CurrentShowLevel = Math.Min(targetDragonPoolMaxLevelById, targetDragonPoolLevelById + 1);
		Refresh();
	}

	private void Refresh()
	{
		RefreshShowLevel(CurrentShowLevel);
		RefreshLeftRightBtnState();
		RefreshProgressBar();
		RefreshReward();
		RefreshTipsText();
		RefreshConfirmButton();
		RefreshCountText();
		RefreshItemIcon();
	}

	private void RefreshItemIcon()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(14);
		UUITexture texture2 = GetTexture(15);
		Nullable dragonPoolConfigById = CollectItemConfig.Instance.GetDragonPoolConfigById(PoolConfigId);
		if (dragonPoolConfigById.HasValue)
		{
			ItemConfig instance = ItemConfig.Instance;
			DragonPool value = dragonPoolConfigById.Value;
			Nullable config = instance.GetConfig(value.CoreId);
			if (config.HasValue)
			{
				ItemInfo value2 = config.Value;
				SetTextureShowUntilLoaded(value2.IconSmall, texture);
				value2 = config.Value;
				SetTextureShowUntilLoaded(value2.IconSmall, texture2);
			}
		}
	}

	private void RefreshShowLevel(int level)
	{
		UUIText text = GetText(3);
		int num = Math.Min(MingSuMod.GetTargetDragonPoolMaxLevelById(PoolConfigId), level);
		LguiUtil.Instance.SetLocalTextNew(text, "PupuVillage_LevelText", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			num - 1,
			num
		}));
		CurrentShowLevel = num;
		MingSuModel.Instance.CurrentPreviewLevel = CurrentShowLevel;
	}

	private void RefreshLeftRightBtnState()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		UUIItem val = ((ULGUIBehaviour)GetButton(0)).RootUIComp.Get();
		UUIItem val2 = ((ULGUIBehaviour)GetButton(1)).RootUIComp.Get();
		val.SetUIActive(CurrentShowLevel != 1);
		val2.SetUIActive(CurrentShowLevel != MingSuMod.GetTargetDragonPoolMaxLevelById(PoolConfigId));
	}

	private void RefreshProgressBar()
	{
		int targetDragonPoolLevelById = MingSuMod.GetTargetDragonPoolLevelById(PoolConfigId);
		int targetDragonPoolMaxLevelById = MingSuMod.GetTargetDragonPoolMaxLevelById(PoolConfigId);
		UUIText text = GetText(4);
		int targetDragonPoolActiveById = MingSuMod.GetTargetDragonPoolActiveById(PoolConfigId);
		if (CurrentShowLevel == targetDragonPoolLevelById + 1 || (CurrentShowLevel == targetDragonPoolLevelById && CurrentShowLevel == targetDragonPoolMaxLevelById))
		{
			int num = targetDragonPoolLevelById;
			CurrentShowState = MingSuDefine.EMingSuShowState.OnGoing;
			if (targetDragonPoolActiveById == 2)
			{
				CurrentShowState = MingSuDefine.EMingSuShowState.Done;
			}
			if (targetDragonPoolLevelById == targetDragonPoolMaxLevelById)
			{
				num--;
			}
			int targetDragonPoolLevelNeedCoreById = MingSuMod.GetTargetDragonPoolLevelNeedCoreById(PoolConfigId, num);
			int num2 = ((targetDragonPoolActiveById == 2) ? targetDragonPoolLevelNeedCoreById : MingSuMod.GetTargetDragonPoolCoreCountById(PoolConfigId));
			float fillAmount = (float)num2 / (float)targetDragonPoolLevelNeedCoreById;
			ProgressBarSprite.SetFillAmount(fillAmount);
			text.SetText(num2 + "/" + targetDragonPoolLevelNeedCoreById, true);
		}
		else if (CurrentShowLevel <= targetDragonPoolLevelById)
		{
			CurrentShowState = MingSuDefine.EMingSuShowState.Done;
			int targetDragonPoolLevelNeedCoreById2 = MingSuMod.GetTargetDragonPoolLevelNeedCoreById(PoolConfigId, CurrentShowLevel - 1);
			text.SetText(targetDragonPoolLevelNeedCoreById2 + "/" + targetDragonPoolLevelNeedCoreById2, true);
			ProgressBarSprite.SetFillAmount(1f);
		}
		else if (CurrentShowLevel > targetDragonPoolLevelById + 1)
		{
			CurrentShowState = MingSuDefine.EMingSuShowState.NoStart;
			text.SetText("0/" + MingSuMod.GetTargetDragonPoolLevelNeedCoreById(PoolConfigId, CurrentShowLevel - 1), true);
			ProgressBarSprite.SetFillAmount(0f);
		}
	}

	private void RefreshReward()
	{
		List<IRewardItemData> targetDragonPoolLevelRewardById = MingSuMod.GetTargetDragonPoolLevelRewardById(PoolConfigId, CurrentShowLevel - 1);
		RewardItemScrollView.RefreshByData(targetDragonPoolLevelRewardById);
	}

	private void RefreshTipsText()
	{
		UUIText text = GetText(6);
		if (MingSuMod.GetTargetDragonPoolActiveById(PoolConfigId) == 2)
		{
			CurrentShowState = MingSuDefine.EMingSuShowState.Finish;
		}
		if (CurrentShowState == MingSuDefine.EMingSuShowState.OnGoing)
		{
			((UUIItem)text).SetUIActive(false);
		}
		else if (CurrentShowState == MingSuDefine.EMingSuShowState.Done)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "MingSuDoneTips");
			((UUIItem)text).SetUIActive(true);
		}
		else if (CurrentShowState == MingSuDefine.EMingSuShowState.NoStart)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "MingSuNotDoneTips");
			((UUIItem)text).SetUIActive(true);
		}
		else if (CurrentShowState == MingSuDefine.EMingSuShowState.Finish)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "MingSuDoneTips");
			((UUIItem)text).SetUIActive(false);
		}
	}

	private void RefreshConfirmButton()
	{
		UUIText text = GetText(8);
		bool flag = MingSuMod.GetTargetDragonPoolActiveById(PoolConfigId) == 2;
		GetItem(9).SetUIActive(!flag);
		GetItem(13).SetUIActive(flag);
		if (!flag)
		{
			int targetDragonPoolLevelById = MingSuMod.GetTargetDragonPoolLevelById(PoolConfigId);
			if (CurrentShowLevel == targetDragonPoolLevelById + 1)
			{
				LguiUtil.Instance.SetLocalText(text, "MingSuTi_Text3");
			}
			else
			{
				LguiUtil.Instance.SetLocalText(text, "MingSuTi_Text4");
			}
		}
	}

	private void RefreshCountText()
	{
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(CollectItemConfigId);
		GetText(10).SetText(itemCountByConfigId.ToString(), true);
	}
}
