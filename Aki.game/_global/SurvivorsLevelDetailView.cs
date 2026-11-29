using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SurvivorsLevelDetailView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsLevelDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsLevelDetailView survivorsLevelDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					survivorsLevelDetailView.RoleHeadComp = new RoleItemComponent();
					list.Add(survivorsLevelDetailView.RoleHeadComp.CreateThenShowByActorAsync(((UActorComponent)survivorsLevelDetailView.GetItem(21)).GetOwner()));
					survivorsLevelDetailView.FunctionArea = new ActivityFunctionalTypeA(null);
					list.Add(survivorsLevelDetailView.FunctionArea.CreateThenShowByActorAsync(((UActorComponent)survivorsLevelDetailView.GetItem(19)).GetOwner()));
					survivorsLevelDetailView.CaptionComp = new PopupCaptionItem();
					list.Add(survivorsLevelDetailView.CaptionComp.CreateThenShowByActorAsync(((UActorComponent)survivorsLevelDetailView.GetItem(25)).GetOwner()));
					survivorsLevelDetailView.WeaponItemScroll = new GenericScrollViewNew<WeaponItemComponent, int>(survivorsLevelDetailView.GetScrollViewWithScrollbar(22), survivorsLevelDetailView.CreateWeaponGrid);
					survivorsLevelDetailView.RewardLoopScroll = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(survivorsLevelDetailView.GetScrollViewWithScrollbar(29), survivorsLevelDetailView.CreateRewardGrid);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val2, ref this);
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

	private readonly string[] bgTexturePath = new string[3] { "UiTexture_SurvivorsLevelDetailBg1", "UiTexture_SurvivorsLevelDetailBg2", "UiTexture_SurvivorsLevelDetailBg3" };

	private int CachedLevelId = -1;

	private bool CachedEndlessEnable;

	private UUIItem? CachedNormalBackground;

	private UUIItem? CachedNormalTag;

	private LevelSequencePlayer? LevelSequencePlayer;

	private ActivityFunctionalTypeA? FunctionArea;

	private PopupCaptionItem? CaptionComp;

	private RoleItemComponent? RoleHeadComp;

	private GenericScrollViewNew<WeaponItemComponent, int>? WeaponItemScroll;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardLoopScroll;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIText)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIText)),
			(13, typeof(UUIText)),
			(14, typeof(UUIText)),
			(15, typeof(UUIExtendToggle)),
			(16, typeof(UUIText)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIItem)),
			(20, typeof(UUIText)),
			(21, typeof(UUIItem)),
			(22, typeof(UUIScrollViewWithScrollbarComponent)),
			(23, typeof(UUIItem)),
			(24, typeof(UUIItem)),
			(25, typeof(UUIItem)),
			(26, typeof(UUIItem)),
			(27, typeof(UUITexture)),
			(28, typeof(UUITexture)),
			(29, typeof(UUIScrollViewWithScrollbarComponent)),
			(30, typeof(UUIText)),
			(31, typeof(UUIItem)),
			(32, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (15, new Action<EToggleState>(OnClickTogEndless)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		SurvivorsActivityDefine.SurvivorsLevelInfo selectLevelInfo = SurvivorsRogueModel.Instance.SelectLevelInfo;
		Nullable survivorsLevel = SurvivorsRogueConfig.Instance.GetSurvivorsLevel(selectLevelInfo.LevelId);
		CachedLevelId = selectLevelInfo.LevelId;
		InitializeCaption();
		SurvivorsLevel value = survivorsLevel.Value;
		UpdateLevelName(value.Name);
		value = survivorsLevel.Value;
		InitializeNormalBgAndTag(value.Diff);
		value = survivorsLevel.Value;
		int[] initRolesArray = value.GetInitRolesArray();
		value = survivorsLevel.Value;
		RefreshLeftBottomArea(initRolesArray, value.GetInitWeaponsArray());
		if (FunctionArea?.FunctionButton != null)
		{
			FunctionArea.FunctionButton.SetFunction(OnClickFunctionButton);
		}
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(SequenceFinish);
		RefreshEndlessToggle();
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
	}

	private void InitializeNormalBgAndTag(int diff)
	{
		int[][] array = new int[3][]
		{
			new int[2] { 0, 5 },
			new int[2] { 1, 7 },
			new int[2] { 2, 9 }
		};
		for (int i = 0; i < array.Length; i++)
		{
			int[] array2 = array[i];
			UUIItem item = GetItem(array2[0]);
			UUIItem item2 = GetItem(array2[1]);
			if (i == diff)
			{
				CachedNormalBackground = item;
				CachedNormalTag = item2;
			}
			if (item != null)
			{
				item.SetUIActive(i == diff);
			}
			if (item2 != null)
			{
				item2.SetUIActive(i == diff);
			}
		}
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(bgTexturePath[diff]);
		SetTextureShowUntilLoaded(resourcePath, GetTexture(28));
	}

	private CommonItemSmallItemGrid CreateRewardGrid()
	{
		return new CommonItemSmallItemGrid();
	}

	private WeaponItemComponent CreateWeaponGrid()
	{
		return new WeaponItemComponent();
	}

	private void OnClickFunctionButton()
	{
		UiManager.Instance.OpenView(EUiViewName.SurvivorsTeamEditView);
	}

	private void OnClickTogEndless(EToggleState state)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Invalid comparison between Unknown and I4
		if (!CachedEndlessEnable)
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(15);
			if (extendToggle != null)
			{
				extendToggle.SetToggleStateForce((EToggleState)0, false, false, true);
			}
			ScrollingTipsController.Instance.ShowTipsByTextId("Survivors_EndlessDisableTips");
		}
		else if ((int)state == 1)
		{
			if (CheckIsRecordedSwitchOn())
			{
				SetEndlessMode(isEndless: true);
				return;
			}
			UUIExtendToggle toggle = GetExtendToggle(15);
			UUIExtendToggle val = toggle;
			if (val != null)
			{
				val.SetToggleStateForce((EToggleState)0, false, false, true);
			}
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.SurvivorsLevelFirstEndlessConfirm);
			confirmBoxDataNew.FunctionMap.Add(2, () =>
			{
				UUIExtendToggle val2 = toggle;
				if (val2 != null)
				{
					val2.SetToggleStateForce((EToggleState)1, false, false, false);
				}
				SetEndlessMode(isEndless: true);
			});
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			SetEndlessMode(isEndless: false);
		}
	}

	private void OnClickClose()
	{
		CloseMe();
	}

	private void InitializeCaption()
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		CaptionComp?.SetCloseCallBack(OnClickClose);
		CaptionComp?.SetHelpCallBack(() =>
		{
			SurvivorsRogueController.Instance.OpenRogueHelp();
		});
		Nullable val = SurvivorsRogueModel.Instance.ActivityData?.LocalConfig;
		if (val.HasValue)
		{
			PopupCaptionItem? captionComp = CaptionComp;
			if (captionComp != null)
			{
				Activity value = val.Value;
				captionComp.SetTitleLocalText(value.Title);
			}
		}
	}

	private void SetEndlessMode(bool isEndless)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		Nullable survivorsLevel = SurvivorsRogueConfig.Instance.GetSurvivorsLevel(CachedLevelId);
		if (survivorsLevel.HasValue)
		{
			SurvivorsRogueModel.Instance.ActivityData?.SaveCacheState(ESurvivorsActivitySaveFlags.EndlessMode, CachedLevelId, 0, isEndless ? 1 : 0);
			SurvivorsActivityDefine.SurvivorsLevelInfo selectLevelInfo = SurvivorsRogueModel.Instance.SelectLevelInfo;
			selectLevelInfo.IsEndless = isEndless;
			int num = (isEndless ? 1 : 0);
			SurvivorsLevel value = survivorsLevel.Value;
			DicIntString value2 = value.InstDesc(num).Value;
			UpdateLevelDesc(value2.Value);
			value = survivorsLevel.Value;
			value2 = value.TargetDesc(num).Value;
			UpdateLevelTarget(value2.Value, selectLevelInfo.LevelId, isEndless);
			UpdateToggleTextColor(isEndless);
			UpdateLevelTag(isEndless);
			PlayEndlessSwitchAnimation(isEndless);
			value = survivorsLevel.Value;
			RefreshRewardByDropPackage(value.RewardId(num), SurvivorsRogueModel.Instance.ActivityData.GetCurrentLevelInfoByLevelId(selectLevelInfo.LevelId).Info.IsFinish);
		}
	}

	private void PlayEndlessSwitchAnimation(bool isEndless)
	{
		if (isEndless)
		{
			UUIItem? item = GetItem(3);
			if (item != null)
			{
				item.SetUIActive(true);
			}
		}
		else
		{
			UUIItem? cachedNormalBackground = CachedNormalBackground;
			if (cachedNormalBackground != null)
			{
				cachedNormalBackground.SetUIActive(true);
			}
		}
		LevelSequencePlayer?.StopCurrentSequence();
		LevelSequencePlayer?.PlayLevelSequenceByName(isEndless ? "Switch1" : "Switch2");
	}

	private void SequenceFinish(string name)
	{
		if (name == "Switch1")
		{
			UUIItem? cachedNormalBackground = CachedNormalBackground;
			if (cachedNormalBackground != null)
			{
				cachedNormalBackground.SetUIActive(false);
			}
		}
		else if (name == "Switch2")
		{
			UUIItem? item = GetItem(3);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
	}

	private void UpdateLevelName(string titleId)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(4), titleId);
	}

	private void UpdateEndlessToggleEnable(bool isEnable)
	{
		CachedEndlessEnable = isEnable;
		UUITexture? texture = GetTexture(27);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(!isEnable);
		}
		UUIItem? item = GetItem(32);
		if (item != null)
		{
			item.SetUIActive(isEnable);
		}
	}

	private void RefreshLeftBottomArea(IReadOnlyList<int> survivorsRoleIdList, IReadOnlyList<int> survivorsWeaponIdList)
	{
		bool flag = RefreshRoleHead(survivorsRoleIdList);
		WeaponItemScroll?.RefreshByData(survivorsWeaponIdList);
		bool uIActive = flag || survivorsWeaponIdList.Count > 0;
		UUIItem? item = GetItem(31);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	private bool RefreshRoleHead(IReadOnlyList<int> survivorsRoleIdList)
	{
		for (int i = 0; i < survivorsRoleIdList.Count; i++)
		{
			int num = survivorsRoleIdList[i];
			SurvivorsActivityData? activityData = SurvivorsRogueModel.Instance.ActivityData;
			if (activityData != null && activityData.IsRoleIdCanShow(num))
			{
				RoleHeadComp?.SetUiActive(visibility: true);
				RoleHeadComp?.Refresh(num);
				return true;
			}
		}
		RoleHeadComp?.SetUiActive(visibility: false);
		return false;
	}

	public void RefreshRewardByDropPackage(int dropPackageId, bool isCleared)
	{
		List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(dropPackageId);
		RewardLoopScroll.RefreshByData(dropPackagePreviewItemList, () =>
		{
			List<CommonItemSmallItemGrid> scrollItemList = RewardLoopScroll.GetScrollItemList();
			for (int i = 0; i < scrollItemList.Count; i++)
			{
				scrollItemList[i].SetReceivedVisible(isCleared);
			}
		});
	}

	private void RefreshEndlessToggle()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		SurvivorsActivityDefine.SurvivorsLevelInfo selectLevelInfo = SurvivorsRogueModel.Instance.SelectLevelInfo;
		Nullable survivorsLevel = SurvivorsRogueConfig.Instance.GetSurvivorsLevel(selectLevelInfo.LevelId);
		SurvivorsLevel value = survivorsLevel.Value;
		if (!value.EndlessMode)
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(15);
			if (extendToggle != null)
			{
				((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(false);
			}
			EventSystem.Instance.Emit(EEventName.SurvivorsRogueLevelDetailViewEndlessToggleRefresh, p1: false);
		}
		else
		{
			bool levelUnlockState = SurvivorsRogueModel.Instance.ActivityData.GetLevelUnlockState(selectLevelInfo.LevelId, isInfinite: true);
			UpdateEndlessToggleEnable(levelUnlockState);
			EventSystem.Instance.Emit(EEventName.SurvivorsRogueLevelDetailViewEndlessToggleRefresh, levelUnlockState);
		}
		bool flag = SurvivorsRogueModel.Instance.ActivityData.IsEndlessMode(selectLevelInfo.LevelId);
		UUIExtendToggle? extendToggle2 = GetExtendToggle(15);
		if (extendToggle2 != null)
		{
			extendToggle2.SetToggleStateForce((EToggleState)(flag ? 1 : 0), false, false, true);
		}
		SetEndlessMode(flag);
		value = survivorsLevel.Value;
		if ((value.Diff >= 2) | flag)
		{
			AudioSystem.Instance.PostEvent("play_ui_xingcunzhe_leveldetail_open_difficult");
		}
		else
		{
			AudioSystem.Instance.PostEvent("play_ui_xingcunzhe_leveldetail_open_normal");
		}
	}

	private void UpdateLevelDesc(string descId)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(14), descId);
	}

	private void UpdateLevelTarget(string targetDescId, int levelId, bool isEndless)
	{
		List<string> list = new List<string>();
		ISurvivorsLevelInfo currentLevelInfoByLevelId = SurvivorsRogueModel.Instance.ActivityData.GetCurrentLevelInfoByLevelId(levelId);
		if (isEndless)
		{
			list.Add(currentLevelInfoByLevelId.Info.KillMonsterCount.ToString());
		}
		else
		{
			int maxWaveNumByLevelId = SurvivorsRogueConfig.Instance.GetMaxWaveNumByLevelId(levelId);
			list.Add(currentLevelInfoByLevelId.Info.WaveId.ToString());
			list.Add(maxWaveNumByLevelId.ToString());
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(13), targetDescId, list.ToArray());
	}

	private void UpdateToggleTextColor(bool bUseChangeColor)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(16);
		if (text != null)
		{
			bool flag = bUseChangeColor;
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(flag, ref val);
		}
	}

	private void UpdateLevelTag(bool isEndless)
	{
		UUIItem? cachedNormalTag = CachedNormalTag;
		if (cachedNormalTag != null)
		{
			cachedNormalTag.SetUIActive(!isEndless);
		}
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(isEndless);
		}
	}

	private bool CheckIsRecordedSwitchOn()
	{
		return SurvivorsRogueModel.Instance.ActivityData.SaveCacheState(ESurvivorsActivitySaveFlags.EndlessFirstCheck, 0);
	}
}
