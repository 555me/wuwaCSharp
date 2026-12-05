using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeLevelSelectView : UiViewBase
{
	private class EComponents
	{
		public const int UiItemCaption = 0;

		public const int SvTab = 1;

		public const int TogTabLevelTemplate = 2;

		public const int TxtNum1 = 3;

		public const int TxtNum2 = 4;

		public const int SvInfo = 5;

		public const int PnlInfo = 6;

		public const int TexRole1 = 7;

		public const int TxtUnlock = 8;

		public const int BtnRogueConfirm2 = 9;

		public const int BtnRogueConfirm = 10;

		public const int BtnRogueCommon = 11;

		public const int PnlRole2 = 12;

		public const int TexRole2 = 13;

		public const int PnlMaskDone = 14;

		public const int PnlAactivedB = 15;

		public const int PnlRole1 = 16;

		public const int TitleText = 17;

		public const int UnlockItem = 18;

		public const int BubbleItem = 19;

		public const int PnlRole3 = 20;

		public const int TexRole3 = 21;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoverlikeLevelSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoverlikeLevelSelectView roverlikeLevelSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roverlikeLevelSelectView.LootButton = new RoverlikeSelectButton();
					roverlikeLevelSelectView.AttributeButton = new RoverlikeSelectButton();
					roverlikeLevelSelectView.CommonButton = new RoverlikeCommonButton();
					roverlikeLevelSelectView.LockedPanel = new RoverlikeRoleSelectUnlockPanel();
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						roverlikeLevelSelectView.LootButton.CreateThenShowByActorAsync(((UActorComponent)roverlikeLevelSelectView.GetItem(10)).GetOwner()),
						roverlikeLevelSelectView.AttributeButton.CreateThenShowByActorAsync(((UActorComponent)roverlikeLevelSelectView.GetItem(9)).GetOwner()),
						roverlikeLevelSelectView.CommonButton.CreateThenShowByActorAsync(((UActorComponent)roverlikeLevelSelectView.GetItem(11)).GetOwner()),
						roverlikeLevelSelectView.LockedPanel.CreateThenShowByActorAsync(((UActorComponent)roverlikeLevelSelectView.GetItem(15)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				roverlikeLevelSelectView.LockedPanel.SetFunctionButtonActive(active: false);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StaticVariableRuleIgnore]
	private static readonly IReadOnlyList<FColor> TierTextColors = new List<FColor>
	{
		FColor.FromHex("#469FFBFF"),
		FColor.FromHex("#856FF8FF"),
		FColor.FromHex("#F22647FF")
	};

	private PopupCaptionItem? CaptionItem;

	private GenericLayout<RoverlikeLevelItem, RoverlikeLevelSelectItemData>? LevelLayout;

	private RoverlikeLevelInfoList? InfoList;

	private RoverlikeLevelSelectData? LevelData;

	private int CurSelectInstId;

	private RoverlikeSelectButton? LootButton;

	private RoverlikeSelectButton? AttributeButton;

	private RoverlikeCommonButton? CommonButton;

	private RoverlikeRoleSelectUnlockPanel? LockedPanel;

	private RoverlikeActivityData? ActivityData => RoverlikeActivityController.Instance.GetCurrentActivityData();

	public RoverlikeLevelSelectView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 22;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUITexture));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIText));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RoverlikeEquippedLootChange, (Delegate)new Action<int>(OnEquippedLootChange));
		EventSystem.Instance.Add(EEventName.RoverlikeLootInfoUpdate, (Action)OnLootInfoUpdate);
		EventSystem.Instance.Add(EEventName.RoverlikeLevelInfoUpdate, (Action)OnLevelInfoUpdate);
	}

	protected override void OnStart()
	{
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnCloseBtnClick);
		RoverlikeActivityData activityData = ActivityData;
		LevelData = activityData?.LevelSelectData;
		if (LevelData != null)
		{
			activityData?.MarkLevelUnlockRedDotRead();
			BuildDetailButtons();
			BuildLevelLayout();
			BuildInfoLayout();
			RefreshLevelList();
		}
	}

	private void OnEquippedLootChange(int lootId)
	{
		RefreshDetailButtonTexts();
	}

	private void OnLootInfoUpdate()
	{
		RefreshDetailButtonTexts();
	}

	private void OnLevelInfoUpdate()
	{
		RefreshLevelList();
	}

	private void BuildDetailButtons()
	{
		LootButton?.SetClickCallback(OnClickLoot);
		AttributeButton?.SetClickCallback(OnClickAttribute);
		CommonButton?.SetClickCallback(OnClickGo);
		LootButton?.SetStarListActive(active: true);
		AttributeButton?.SetStarListActive(active: false);
	}

	public void Refresh()
	{
		RefreshLevelList();
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RoverlikeEquippedLootChange, (Delegate)new Action<int>(OnEquippedLootChange));
		EventSystem.Instance.Remove(EEventName.RoverlikeLootInfoUpdate, (Action)OnLootInfoUpdate);
		EventSystem.Instance.Remove(EEventName.RoverlikeLevelInfoUpdate, (Action)OnLevelInfoUpdate);
	}

	protected override void OnBeforeDestroy()
	{
		if (LevelData != null)
		{
			LevelData.LastSelectedInstId = CurSelectInstId;
		}
		LevelLayout = null;
		InfoList = null;
		LootButton = null;
		AttributeButton = null;
		CommonButton = null;
		LockedPanel = null;
	}

	private void BuildLevelLayout()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((AActor)((UUIScrollViewComponent)GetScrollViewWithScrollbar(1)).GetContent()).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUILayoutBase.StaticClass()));
		UUILayoutBase layout = (UUILayoutBase)(object)((componentByClass is UUILayoutBase) ? componentByClass : null);
		LevelLayout = new GenericLayout<RoverlikeLevelItem, RoverlikeLevelSelectItemData>(layout, () => new RoverlikeLevelItem
		{
			OnSelectCallback = OnSelectLevel
		});
	}

	private void BuildInfoLayout()
	{
		InfoList = new RoverlikeLevelInfoList(GetScrollViewWithScrollbar(5));
	}

	private void RefreshLevelList()
	{
		if (LevelLayout == null || LevelData == null)
		{
			return;
		}
		LevelLayout.RefreshByData(LevelData.GetItemDataList(), () =>
		{
			if (CurSelectInstId <= 0)
			{
				SelectDefault(scrollToView: true);
			}
			else
			{
				SelectByInstId(CurSelectInstId, scrollToView: true);
			}
		});
	}

	private void SelectDefault(bool scrollToView = false)
	{
		int num = LevelData?.GetDefaultSelectInstId() ?? 0;
		if (num > 0)
		{
			SelectByInstId(num, scrollToView);
		}
	}

	private void OnSelectLevel(int instId)
	{
		SelectByInstId(instId);
	}

	private void SelectByInstId(int instId, bool scrollToView = false)
	{
		if (instId <= 0 || LevelLayout == null || LevelData == null)
		{
			return;
		}
		RoverlikeLevelSelectItemData itemData = LevelData.GetItemData(instId);
		if (itemData != null)
		{
			bool num = CurSelectInstId > 0 && CurSelectInstId != instId;
			int? gridIndexByKey = LevelLayout.GetGridIndexByKey(instId);
			if (gridIndexByKey.HasValue)
			{
				LevelLayout.SelectGridProxy(gridIndexByKey.Value);
			}
			CurSelectInstId = instId;
			if (scrollToView)
			{
				ScrollToSelectedLevel(instId);
			}
			RefreshDetailPanel(itemData);
			if (num)
			{
				PlayOrReplaySequence("Switch");
			}
		}
	}

	private void ScrollToSelectedLevel(int instId)
	{
		if (LevelLayout == null)
		{
			return;
		}
		TTimerAction val2 = default;
		LevelLayout.BindLateUpdate((float _) =>
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			TimerSystemInstance gameplayTimeInstance = TimerSystem.GameplayTimeInstance;
			TTimerAction val = val2;
			if (val == null)
			{
				val2 = (float __) =>
				{
					UUIItem val4 = LevelLayout?.GetItemByKey(instId);
					if (val4 != null)
					{
						UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(1);
						if (scrollViewWithScrollbar != null)
						{
							scrollViewWithScrollbar.ScrollTo(val4, true);
						}
					}
				};
				TTimerAction val3 = val2;
				val2 = val2;
				val = val3;
			}
			gameplayTimeInstance.Next(val, (Stat)null, (string)null);
			LevelLayout?.UnBindLateUpdate();
		});
	}

	private RoverlikeLevelSelectItemData? GetCurrentItemData()
	{
		if (CurSelectInstId <= 0)
		{
			return null;
		}
		return LevelData?.GetItemData(CurSelectInstId);
	}

	private void RefreshDetailPanel(RoverlikeLevelSelectItemData? itemData)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (itemData != null)
		{
			Nullable insConfig = RoverlikeConfig.Instance.GetInsConfig(itemData.InstId);
			IReadOnlyList<RoverRogueBlessRole> blessRoleConfigListByUnlockInsId = RoverlikeConfig.Instance.GetBlessRoleConfigListByUnlockInsId(itemData.InstId);
			RefreshNumTexts(itemData, insConfig);
			RefreshUnlockText(itemData, blessRoleConfigListByUnlockInsId);
			RefreshInfoList(insConfig);
			RefreshBlessRolePanel(blessRoleConfigListByUnlockInsId);
			UUIItem? item = GetItem(14);
			if (item != null)
			{
				item.SetUIActive(itemData.Passed);
			}
			UUIItem? item2 = GetItem(18);
			if (item2 != null)
			{
				item2.SetUIActive(blessRoleConfigListByUnlockInsId.Count > 0);
			}
			UUIText text = GetText(8);
			if (text != null)
			{
				bool passed = itemData.Passed;
				Nullable val = ((UUIItem)text).changeColor;
				((UUIItem)text).SetChangeColor(passed, ref val);
			}
			RefreshLockedPanel(itemData.Unlocked);
			RefreshDetailButtons(itemData.Unlocked);
		}
	}

	private void RefreshLockedPanel(bool isUnlocked)
	{
		RoverlikeRoleSelectUnlockPanel? lockedPanel = LockedPanel;
		if (lockedPanel != null)
		{
			UUIItem? rootItem = lockedPanel.GetRootItem();
			if (rootItem != null)
			{
				rootItem.SetUIActive(!isUnlocked);
			}
		}
		if (!isUnlocked)
		{
			LockedPanel?.RefreshUnlockDesc("RoverRogue_StageLockedHint");
		}
	}

	private void RefreshNumTexts(RoverlikeLevelSelectItemData itemData, Nullable cfg)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		int num;
		RoverRogueIns valueOrDefault;
		if (!cfg.HasValue)
		{
			num = 1;
		}
		else
		{
			valueOrDefault = cfg.GetValueOrDefault();
			num = valueOrDefault.Difficulty;
		}
		int index = Math.Min(Math.Max(num - 1, 0), 2);
		FColor color = TierTextColors[index];
		UUIText? text = GetText(4);
		if (text != null)
		{
			int level;
			if (!cfg.HasValue)
			{
				level = 0;
			}
			else
			{
				valueOrDefault = cfg.GetValueOrDefault();
				level = valueOrDefault.SortId;
			}
			text.SetText(FormatLevelNum(level), true);
		}
		UUIText? text2 = GetText(4);
		if (text2 != null)
		{
			((UUIItem)text2).SetColor(color);
		}
		UUIText? text3 = GetText(3);
		if (text3 != null)
		{
			text3.SetText("/" + FormatLevelNum(LevelData?.GetMaxLevelSortId() ?? 0), true);
		}
	}

	private void RefreshUnlockText(RoverlikeLevelSelectItemData itemData, IReadOnlyList<RoverRogueBlessRole> blessRoleList)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(8);
		if (text != null)
		{
			if (blessRoleList.Count >= 3)
			{
				LguiUtil.Instance.SetLocalTextNew(text, "RoverRogue_GodUnlock_Triple", new _003C_003Ez__ReadOnlyArray<object>(new object[3]
				{
					GetBlessRoleName(blessRoleList[0]),
					GetBlessRoleName(blessRoleList[1]),
					GetBlessRoleName(blessRoleList[2])
				}));
			}
			else if (blessRoleList.Count == 2)
			{
				LguiUtil.Instance.SetLocalTextNew(text, "RoverRogue_GodUnlock_Double", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
				{
					GetBlessRoleName(blessRoleList[0]),
					GetBlessRoleName(blessRoleList[1])
				}));
			}
			else if (blessRoleList.Count == 1)
			{
				LguiUtil.Instance.SetLocalTextNew(text, "RoverRogue_GodUnlock_Single", new _003C_003Ez__ReadOnlySingleElementList<object>(GetBlessRoleName(blessRoleList[0])));
			}
			else
			{
				text.SetText("", true);
			}
		}
	}

	private string GetBlessRoleName(RoverRogueBlessRole blessRole)
	{
		return ConfigMultiTextLang.GetLocalTextNew(blessRole.BlessRoleName, (string)null) ?? "";
	}

	private void RefreshInfoList(Nullable cfg)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		InfoList?.RefreshByConfig(cfg);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(17);
		object textStringId;
		if (!cfg.HasValue)
		{
			textStringId = null;
		}
		else
		{
			RoverRogueIns valueOrDefault = cfg.GetValueOrDefault();
			textStringId = valueOrDefault.LevelName;
		}
		instance.SetLocalTextNew(text, (string?)textStringId);
	}

	private void RefreshBlessRolePanel(IReadOnlyList<RoverRogueBlessRole> blessRoleList)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		RefreshSingleBlessRole(16, 7, (blessRoleList.Count > 0) ? new Nullable(blessRoleList[0]) : ((Nullable)null));
		RefreshSingleBlessRole(12, 13, (blessRoleList.Count > 1) ? new Nullable(blessRoleList[1]) : ((Nullable)null));
		RefreshSingleBlessRole(20, 21, (blessRoleList.Count > 2) ? new Nullable(blessRoleList[2]) : ((Nullable)null));
	}

	private void RefreshSingleBlessRole(int pnlComp, int texComp, Nullable blessRole)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(pnlComp);
		if (blessRole.HasValue)
		{
			RoverRogueBlessRole value = blessRole.Value;
			if (!string.IsNullOrEmpty(value.RoleIcon))
			{
				if (item != null)
				{
					item.SetUIActive(true);
				}
				UUITexture texture = GetTexture(texComp);
				if (texture != null)
				{
					((UUIItem)texture).SetUIActive(true);
					value = blessRole.Value;
					SetTextureByPath(value.RoleIcon, texture);
				}
				return;
			}
		}
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	private void RefreshDetailButtons(bool isUnlocked)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		RoverlikeCommonButton? commonButton = CommonButton;
		if (commonButton != null)
		{
			UUIItem? rootItem = commonButton.GetRootItem();
			if (rootItem != null)
			{
				rootItem.SetUIActive(isUnlocked);
			}
		}
		if (isUnlocked)
		{
			Nullable insConfig = RoverlikeConfig.Instance.GetInsConfig(CurSelectInstId);
			RoverlikeCommonButton? commonButton2 = CommonButton;
			if (commonButton2 != null)
			{
				int difficulty;
				if (!insConfig.HasValue)
				{
					difficulty = 1;
				}
				else
				{
					RoverRogueIns valueOrDefault = insConfig.GetValueOrDefault();
					difficulty = valueOrDefault.Difficulty;
				}
				commonButton2.RefreshByDifficulty(difficulty);
			}
		}
		RefreshDetailButtonTexts();
	}

	private void RefreshDetailButtonTexts()
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		bool flag = !IsLootFeatureUnlocked();
		LootButton?.SetLock(flag, interactiveWhenLocked: true);
		if (flag)
		{
			LootButton?.SetLocalTextNew("RoverRogue_LootUnlockHint");
			LootButton?.SetImage("");
			LootButton?.SetStars(0, 0);
			RefreshAttributeButtonText();
			return;
		}
		int num = LevelData?.SelectedLootId ?? 0;
		Nullable val = ((num > 0) ? RoverlikeConfig.Instance.GetLootConfig(num) : ((Nullable)null));
		if (val.HasValue)
		{
			RoverlikeSelectButton? lootButton = LootButton;
			RoverRogueLoot value;
			if (lootButton != null)
			{
				value = val.Value;
				lootButton.SetLocalTextNew(value.Name);
			}
			RoverlikeSelectButton? lootButton2 = LootButton;
			if (lootButton2 != null)
			{
				value = val.Value;
				lootButton2.SetImage(value.Icon);
			}
			value = val.Value;
			RefreshLootStars(value.MaxLevel);
		}
		else
		{
			LootButton?.SetLocalTextNew("RoverRogue_DefaultLoot");
			LootButton?.SetImage("");
			LootButton?.SetStars(0, 0);
		}
		RefreshAttributeButtonText();
	}

	private void RefreshLootStars(int maxLevel)
	{
		LootButton?.SetStars(RoverlikeController.Instance.GetEquippedLootLevel(), maxLevel);
	}

	private bool IsLootFeatureUnlocked()
	{
		return ActivityData?.IsLootFeatureUnlocked() ?? false;
	}

	private void RefreshAttributeButtonText()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		AttributeButton?.SetLock(locked: false, interactiveWhenLocked: true);
		Nullable roleTypeConfig = RoverlikeConfig.Instance.GetRoleTypeConfig(GetSelectedRoleTypeId());
		object value;
		RoverRogueRoleType val;
		if (!roleTypeConfig.HasValue)
		{
			value = null;
		}
		else
		{
			val = roleTypeConfig.GetValueOrDefault();
			value = val.Element;
		}
		if (!string.IsNullOrEmpty((string?)value))
		{
			RoverlikeSelectButton? attributeButton = AttributeButton;
			if (attributeButton != null)
			{
				val = roleTypeConfig.Value;
				attributeButton.SetLocalTextNew(val.Element);
			}
			RoverlikeSelectButton? attributeButton2 = AttributeButton;
			if (attributeButton2 != null)
			{
				val = roleTypeConfig.Value;
				attributeButton2.SetImage(val.ElementIcon);
			}
		}
		else
		{
			AttributeButton?.SetLocalTextNew("RoverRogue_DefaultElement");
			AttributeButton?.SetImage("");
		}
		RefreshAttributeBubble();
	}

	private void RefreshAttributeBubble()
	{
		UUIItem item = GetItem(19);
		if (item != null)
		{
			item.SetUIActive(IsLootRoleTypeMismatch());
		}
	}

	private bool IsRoleSelectLocked()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Nullable insConfig = RoverlikeConfig.Instance.GetInsConfig(CurSelectInstId);
		int num;
		if (!insConfig.HasValue)
		{
			num = 0;
		}
		else
		{
			RoverRogueIns valueOrDefault = insConfig.GetValueOrDefault();
			num = valueOrDefault.RoverListLength;
		}
		return num <= 1;
	}

	private int GetSelectedRoleTypeId()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (IsRoleSelectLocked())
		{
			return GetUniqueAllowedRoleTypeId();
		}
		int num = LevelData?.GetSelectedRoleTypeId(CurSelectInstId) ?? 0;
		if (num > 0)
		{
			return num;
		}
		int lastPassRoleTypeId = RoverlikeModel.Instance.GetLastPassRoleTypeId();
		if (lastPassRoleTypeId > 0 && RoverlikeConfig.Instance.GetRoleTypeConfig(lastPassRoleTypeId).HasValue)
		{
			return lastPassRoleTypeId;
		}
		IReadOnlyList<RoverRogueRoleType> roleTypeConfigList = RoverlikeConfig.Instance.GetRoleTypeConfigList();
		if (roleTypeConfigList.Count <= 0)
		{
			return 0;
		}
		RoverRogueRoleType val = roleTypeConfigList[0];
		return val.Id;
	}

	private int GetUniqueAllowedRoleTypeId()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RoverRogueRoleType> roleTypeConfigList = RoverlikeConfig.Instance.GetRoleTypeConfigList();
		int num;
		if (roleTypeConfigList.Count <= 0)
		{
			num = 0;
		}
		else
		{
			RoverRogueRoleType val = roleTypeConfigList[0];
			num = val.Id;
		}
		int result = num;
		Nullable insConfig = RoverlikeConfig.Instance.GetInsConfig(CurSelectInstId);
		int num2;
		if (insConfig.HasValue)
		{
			RoverRogueIns value = insConfig.Value;
			if (value.RoverListLength > 0)
			{
				value = insConfig.Value;
				num2 = value.RoverList(0);
				goto IL_0069;
			}
		}
		num2 = 0;
		goto IL_0069;
		IL_0069:
		int num3 = num2;
		if (num3 <= 0)
		{
			return result;
		}
		return num3;
	}

	private string FormatLevelNum(int level)
	{
		int num = ((level > 0) ? level : 0);
		if (num >= 10)
		{
			return num.ToString();
		}
		return "0" + num;
	}

	private void OnClickGo()
	{
		RoverlikeLevelSelectItemData itemData = GetCurrentItemData();
		if (itemData == null || !itemData.Unlocked)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("RoverRogue_LevelSelect_LockedTip");
		}
		else if (IsLootRoleTypeMismatch())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RoverRogueLootNotMatchConfirm);
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				EnterLevel(itemData);
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			EnterLevel(itemData);
		}
	}

	private bool IsLootRoleTypeMismatch()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		int num = LevelData?.SelectedLootId ?? 0;
		Nullable val = ((num > 0) ? RoverlikeConfig.Instance.GetLootConfig(num) : ((Nullable)null));
		int num2;
		if (!val.HasValue)
		{
			num2 = 0;
		}
		else
		{
			RoverRogueLoot valueOrDefault = val.GetValueOrDefault();
			num2 = valueOrDefault.ApplyRoleType;
		}
		int num3 = num2;
		if (num3 != 0)
		{
			return num3 != GetSelectedRoleTypeId();
		}
		return false;
	}

	private void EnterLevel(RoverlikeLevelSelectItemData itemData)
	{
		int mainRoleId = RoverlikeModel.Instance.GetMainRoleId();
		int roleType = GetSelectedRoleTypeId();
		bool continueLastProgress = false;
		int lootId = LevelData?.SelectedLootId ?? 0;
		RoverlikeController.Instance.RoverRogueStartRequest(itemData.InstId, mainRoleId, roleType, continueLastProgress, lootId, (bool success) =>
		{
			if (!success)
			{
				Log.Instance.Error((ELogModule)199, (ELogAuthor)100, "RoverlikeLevelSelectView 前往失败", new ReadOnlySpan<(string, object)>(("InstId", (object)itemData.InstId)));
			}
			else
			{
				RoverlikeModel.Instance.SetCurrentRunRoleTypeId(roleType);
			}
		});
	}

	private void OnClickAttribute()
	{
		RoverlikeLevelSelectItemData currentItemData = GetCurrentItemData();
		if (currentItemData != null && currentItemData.Unlocked)
		{
			RoverlikeRoleSelectViewOpenParam param = new RoverlikeRoleSelectViewOpenParam
			{
				DefaultRoleTypeId = GetSelectedRoleTypeId(),
				InstId = CurSelectInstId,
				OnConfirm = OnRoleTypeConfirm
			};
			UiManager.Instance.OpenView(EUiViewName.RoverlikeRoleSelectView, param);
		}
	}

	private void OnRoleTypeConfirm(int roleTypeId)
	{
		LevelData?.SetSelectedRoleTypeId(CurSelectInstId, roleTypeId);
		RefreshAttributeButtonText();
	}

	private void OnClickLoot()
	{
		RoverlikeLevelSelectItemData currentItemData = GetCurrentItemData();
		if (currentItemData != null && currentItemData.Unlocked)
		{
			if (!IsLootFeatureUnlocked())
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("RoverRogue_LootUnlockHint");
			}
			else
			{
				RoverlikeController.Instance.OpenRoverRogueLootSelectView(LevelData?.SelectedLootId ?? 0, OnLootConfirm);
			}
		}
	}

	private void OnLootConfirm(int lootId, int lootLv)
	{
		RoverlikeController.Instance.RoverRogueOutGameLootChangeRequest(lootId, lootLv, (bool success) =>
		{
			if (success)
			{
				RefreshDetailButtonTexts();
			}
		});
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}

	static RoverlikeLevelSelectView()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
	}
}
