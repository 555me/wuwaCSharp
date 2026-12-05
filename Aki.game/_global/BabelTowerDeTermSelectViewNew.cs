using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BabelTowerDeTermSelectViewNew(UiViewInfo info) : UiViewBase(info)
{
	private class EComponentDefine
	{
		public const int CaptionItem = 0;

		public const int QuestBtn = 1;

		public const int HardBg = 2;

		public const int BossBg = 3;

		public const int SvBuffItem = 4;

		public const int DesRightItem = 5;

		public const int QuickItem = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BabelTowerDeTermSelectViewNew _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02be: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BabelTowerDeTermSelectViewNew CS_0024_003C_003E8__locals38 = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					CS_0024_003C_003E8__locals38.CaptionItem = new PopupCaptionItem();
					val2 = CS_0024_003C_003E8__locals38.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals38.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_009a;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009a;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0145;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ef;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0145:
					val.GetResult();
					CS_0024_003C_003E8__locals38.DesRightItem.OnClickGoBtn = CS_0024_003C_003E8__locals38.OnClickGoBtn;
					CS_0024_003C_003E8__locals38.DesRightItem.OnBuffClick = CS_0024_003C_003E8__locals38.OnDesRightBuffClick;
					CS_0024_003C_003E8__locals38.SvBuffItem = new BabelTowerSvBuffItem();
					val2 = CS_0024_003C_003E8__locals38.SvBuffItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals38.GetItem(4)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_01ef;
					IL_009a:
					val.GetResult();
					CS_0024_003C_003E8__locals38.CaptionItem.SetHomeBtnShowState(!GameModeController.Instance.IsInInstance());
					CS_0024_003C_003E8__locals38.CaptionItem.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals38.OnCloseHandler();
					});
					CS_0024_003C_003E8__locals38.DesRightItem = new BabelTowerDesRightItem();
					val2 = CS_0024_003C_003E8__locals38.DesRightItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals38.GetItem(5)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_0145;
					IL_01ef:
					val.GetResult();
					CS_0024_003C_003E8__locals38.SvBuffItem.OnBuffClick = CS_0024_003C_003E8__locals38.OnBuffClick;
					CS_0024_003C_003E8__locals38.SvBuffItem.OnDeTermToggle = CS_0024_003C_003E8__locals38.OnDeTermToggle;
					CS_0024_003C_003E8__locals38.SvBuffItem.OnDesRightRefresh = CS_0024_003C_003E8__locals38.OnDesRightRefresh;
					CS_0024_003C_003E8__locals38.SvBuffItem.OnQuickSelectClick = CS_0024_003C_003E8__locals38.OnClickQuickSelectBtn;
					CS_0024_003C_003E8__locals38.SvBuffItem.OnClearClick = CS_0024_003C_003E8__locals38.OnClickClearBtn;
					CS_0024_003C_003E8__locals38.SvBuffItem.OnConfirmClick = CS_0024_003C_003E8__locals38.OnClickConfirmBtn;
					CS_0024_003C_003E8__locals38.SvBuffItem.OnRefreshStarNum = CS_0024_003C_003E8__locals38.OnRefreshStarNum;
					CS_0024_003C_003E8__locals38.QuickItem = new BabelTowerQuickItem();
					val2 = CS_0024_003C_003E8__locals38.QuickItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals38.GetItem(6)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				CS_0024_003C_003E8__locals38.QuickItem.OnQuickSelectApplied = CS_0024_003C_003E8__locals38.OnQuickSelectApplied;
				CS_0024_003C_003E8__locals38.QuickItem.OnQuickSelectCleared = CS_0024_003C_003E8__locals38.OnQuickSelectCleared;
				CS_0024_003C_003E8__locals38.ShowDesRightPanel();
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

	private PopupCaptionItem? CaptionItem;

	private BabelTowerDesRightItem? DesRightItem;

	private BabelTowerSvBuffItem? SvBuffItem;

	private BabelTowerQuickItem? QuickItem;

	private bool IsShowingQuickSelect;

	private bool IsHidingQuickSelect;

	private readonly Dictionary<int, IBabelTowerSelectInfo> BackupDeTermSelectInfo = new Dictionary<int, IBabelTowerSelectInfo>();

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickQuestBtn));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.BabelTowerRefreshLevelInfo, (Action)BabelTowerRefreshLevelInfo);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.BabelTowerRefreshLevelInfo, (Action)BabelTowerRefreshLevelInfo);
	}

	protected override void OnStart()
	{
		int levelId = (int)(OpenParam ?? ((object)0));
		BabelTowerModel.Instance.DeTermSelectInfo.Clear();
		BabelTowerModel.Instance.DeTermSelectIndex = 0;
		InitDeTermSelectInfo(levelId);
		SvBuffItem?.SetLevelId(levelId);
		DesRightItem?.SetLevelId(levelId);
		DesRightItem?.RefreshBuffList();
		QuickItem?.SetLevelId(levelId);
		RefreshView();
	}

	private void InitDeTermSelectInfo(int levelId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(levelId);
		BabelTowerData babelTowerData = BabelTowerController.Instance.GetBabelTowerData();
		HashSet<int> clearedDeTerms = BabelTowerModel.Instance.ClearedDeTerms;
		if (babelTowerLevelConfig.FixBabelDeTermdsLength > 0)
		{
			for (int i = 0; i < babelTowerLevelConfig.FixBabelDeTermdsLength; i++)
			{
				int num = babelTowerLevelConfig.FixBabelDeTermds(i);
				BabelTowerConfig.Instance.GetBabelTowerDeTerm(num);
				BabelTowerSelectInfo value = new BabelTowerSelectInfo
				{
					State = EBabelTowerDeTermState.StaticSelect,
					SelectIndex = BabelTowerModel.Instance.DeTermSelectIndex++
				};
				BabelTowerModel.Instance.DeTermSelectInfo[num] = value;
			}
		}
		for (int j = 0; j < babelTowerLevelConfig.BabelTowerDeTermMutexArrayLength; j++)
		{
			int id = babelTowerLevelConfig.BabelTowerDeTermMutexArray(j);
			BabelTowerDeTermMutex babelTowerDeTermMutual = BabelTowerConfig.Instance.GetBabelTowerDeTermMutual(id);
			for (int k = 0; k < babelTowerDeTermMutual.MutexDeTermGroupLength; k++)
			{
				int id2 = babelTowerDeTermMutual.MutexDeTermGroup(k);
				foreach (BabelTowerDeTerm item in BabelTowerConfig.Instance.GetBabelTowerDeTermByGroupId(id2))
				{
					BabelTowerDeTerm current = item;
					if (babelTowerData.GetDeTermIsLock(current.Id))
					{
						BabelTowerSelectInfo value2 = new BabelTowerSelectInfo
						{
							State = EBabelTowerDeTermState.Lock,
							SelectIndex = BabelTowerModel.Instance.DeTermSelectIndex++
						};
						BabelTowerModel.Instance.DeTermSelectInfo[current.Id] = value2;
					}
					else if (babelTowerData.GetDeTermIsUse(levelId, current.Id))
					{
						EBabelTowerDeTermState state = ((!clearedDeTerms.Contains(current.Id)) ? EBabelTowerDeTermState.Select : EBabelTowerDeTermState.Normal);
						BabelTowerSelectInfo value3 = new BabelTowerSelectInfo
						{
							State = state,
							SelectIndex = BabelTowerModel.Instance.DeTermSelectIndex++
						};
						BabelTowerModel.Instance.DeTermSelectInfo[current.Id] = value3;
					}
					else
					{
						BabelTowerSelectInfo value4 = new BabelTowerSelectInfo
						{
							State = EBabelTowerDeTermState.Normal,
							SelectIndex = BabelTowerModel.Instance.DeTermSelectIndex++
						};
						BabelTowerModel.Instance.DeTermSelectInfo[current.Id] = value4;
					}
				}
			}
		}
	}

	protected override void OnBeforeShow()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		RefreshView();
		RefreshDifficultyBg();
		if (SvBuffItem != null)
		{
			int num = QuickItem?.GetSelectedQuickIndex() ?? (-1);
			if (num >= 0)
			{
				int id = (int)(OpenParam ?? ((object)0));
				BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(id);
				int instId = babelTowerLevelConfig.InstId;
				IReadOnlyList<BabelTowerQuick> babelTowerQuickByInstId = BabelTowerConfig.Instance.GetBabelTowerQuickByInstId(instId);
				Nullable val = ((babelTowerQuickByInstId != null && num < babelTowerQuickByInstId.Count) ? new Nullable(babelTowerQuickByInstId[num]) : ((Nullable)null));
				if (val.HasValue)
				{
					SvBuffItem.ApplyQuickSelectDeTerms(BuildBuffGroupList(val.Value));
				}
			}
			SvBuffItem.RefreshBuffList();
			SvBuffItem.RefreshStarNum();
		}
		if (DesRightItem != null)
		{
			DesRightItem.SetLevelId((int)(OpenParam ?? ((object)0)));
			DesRightItem.RefreshBuffList();
		}
		if (QuickItem != null)
		{
			QuickItem.SetLevelId((int)(OpenParam ?? ((object)0)));
			QuickItem.RefreshQuickListWithSelection();
		}
	}

	private void RefreshView()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		int num = (int)(OpenParam ?? ((object)0));
		BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(num);
		int num2 = 0;
		num2 = ((!babelTowerLevelConfig.IsDifficult) ? (BabelTowerController.Instance.GetBabelTowerData().NormalLevelDataMap.TryGetValue(num, out BabelActivityLevelInfo value) ? value.MaxPassStar : 0) : (BabelTowerController.Instance.GetBabelTowerData().HardLevelDataMap.TryGetValue(num, out BabelActivityLevelInfo value2) ? value2.MaxPassStar : 0));
		DesRightItem?.SetMaxRecordText(num2);
	}

	private void RefreshDifficultyBg()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig((int)(OpenParam ?? ((object)0)));
		bool isDifficult = babelTowerLevelConfig.IsDifficult;
		UUITexture? texture = GetTexture(2);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(isDifficult);
		}
		UUITexture? texture2 = GetTexture(3);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(isDifficult);
		}
		if (isDifficult && !string.IsNullOrEmpty(babelTowerLevelConfig.BossTexture))
		{
			SetTextureByPath(babelTowerLevelConfig.BossTexture, GetTexture(3));
		}
	}

	private void RefreshDifficultyColor(int currentStar)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		int id = (int)(OpenParam ?? ((object)0));
		BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(id);
		Nullable val = BabelTowerModel.Instance.CalculateDifficultyConfigByStarNum(babelTowerLevelConfig.ActivityId, currentStar);
		if (val.HasValue)
		{
			BabelTowerDifficulty value = val.Value;
			FColor colorBg = FColor.FromHex(value.TextBgColor);
			DesRightItem?.SetColorBg(colorBg);
			BabelTowerDesRightItem? desRightItem = DesRightItem;
			if (desRightItem != null)
			{
				value = val.Value;
				desRightItem.SetDifficultyText(value.DifficultyTextKey);
			}
		}
	}

	private void BabelTowerRefreshLevelInfo()
	{
		if (SvBuffItem != null)
		{
			SvBuffItem.RefreshBuffList();
			SvBuffItem.RefreshStarNum();
		}
		if (QuickItem != null)
		{
			QuickItem.SetLevelId((int)(OpenParam ?? ((object)0)));
		}
	}

	private void OnRefreshStarNum(int currentStar)
	{
		DesRightItem?.SetStarNum(currentStar);
		RefreshDifficultyColor(currentStar);
	}

	private void OnDeTermToggle(int deTermId)
	{
		DesRightItem?.RefreshBuffList(deTermId);
	}

	private void OnDesRightRefresh(int deTermId)
	{
		DesRightItem?.RefreshBuffList(deTermId);
	}

	private static List<int> BuildBuffGroupList(BabelTowerQuick quickConfig)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < quickConfig.BuffGroupLength; i++)
		{
			list.Add(quickConfig.BuffGroup(i));
		}
		return list;
	}

	private void OnQuickSelectApplied(BabelTowerQuick quickConfig)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		SvBuffItem?.ApplyQuickSelectDeTerms(BuildBuffGroupList(quickConfig));
		SvBuffItem?.SetQuickSelectComponentsOpacity(QuickItem?.GetSelectedQuickIndex() ?? (-1));
		DesRightItem?.RefreshBuffList();
		QuickItem?.RefreshQuickListWithSelection();
	}

	private void OnQuickSelectCleared()
	{
		SvBuffItem?.ClearAllSelect();
		SvBuffItem?.SetQuickSelectComponentsOpacity(QuickItem?.GetSelectedQuickIndex() ?? (-1));
		DesRightItem?.RefreshBuffList();
	}

	private void OnBuffClick(int index, int deTermId)
	{
		if (deTermId > 0)
		{
			(SvBuffItem?.FindMutexGroupItemByDeTermId(deTermId))?.HandleToggle(deTermId, null);
			BabelTowerItemInfoViewInfo param = new BabelTowerItemInfoViewInfo
			{
				IsDeTerm = true,
				ConfigId = deTermId,
				ShowWays = true
			};
			UiManager.Instance.OpenView(EUiViewName.BabelTowerItemInfoView, param);
		}
	}

	private void OnDesRightBuffClick(int deTermId)
	{
		SvBuffItem?.ScrollToDeTerm(deTermId);
	}

	private void OnClickQuestBtn()
	{
		if (!BabelTowerController.Instance.GetBabelTowerData().CheckIfInOpenTime())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("BabelTowerIsNotOpen");
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.BabelTowerQuestView);
		}
	}

	private void OnClickQuickSelectBtn()
	{
		if (IsShowingQuickSelect)
		{
			HideQuickSelectPanelWithAnimation();
		}
		else
		{
			ShowQuickSelectPanelWithAnimation();
		}
	}

	private void OnCloseHandler()
	{
		if (IsShowingQuickSelect)
		{
			HideQuickSelectPanelWithAnimation();
		}
		else
		{
			CloseMe();
		}
	}

	private void ShowQuickSelectPanelWithAnimation()
	{
		SvBuffItem?.SetQuickSelectPanelVisible(visible: true);
		SvBuffItem?.SetQuickSelectComponentsOpacity(QuickItem?.GetSelectedQuickIndex() ?? (-1));
		UUIItem firstItem = QuickItem?.GetFirstQuickItem();
		UiViewSequence.RemoveSequenceFinishEvent("Switch_In", OnSwitchInFinished);
		UiViewSequence.StopSequenceByKey("Switch_Out", needEvent: true, toLastFrame: true);
		PlayOrReplaySequence("Switch_In");
		UiViewSequence.AddSequenceFinishEvent("Switch_In", OnSwitchInFinished, clear: true);
		QuickItem?.PlayContentAnimController();
		if (firstItem != null)
		{
			QuickItem?.BindLateUpdate((float _) =>
			{
				UiNavigationNewController.Instance.SetNavigationFocusForView(firstItem, checkDirty: true);
				QuickItem?.UnBindLateUpdate();
			});
		}
	}

	private void OnSwitchInFinished(string _)
	{
		UiViewSequence.RemoveSequenceFinishEvent("Switch_In", OnSwitchInFinished);
		IsShowingQuickSelect = true;
		BackupCurrentDeTermState();
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		SvBuffItem?.SetActionButtonsVisible(visible: false, false);
		SvBuffItem?.SetQuickSelectPanelVisible(visible: true);
	}

	private void BackupCurrentDeTermState()
	{
		BackupDeTermSelectInfo.Clear();
		foreach (KeyValuePair<int, IBabelTowerSelectInfo> item in BabelTowerModel.Instance.DeTermSelectInfo)
		{
			BackupDeTermSelectInfo[item.Key] = new BabelTowerSelectInfo
			{
				State = item.Value.State,
				SelectIndex = item.Value.SelectIndex
			};
		}
	}

	private void RestoreBackupDeTermState()
	{
		Dictionary<int, IBabelTowerSelectInfo> deTermSelectInfo = BabelTowerModel.Instance.DeTermSelectInfo;
		deTermSelectInfo.Clear();
		foreach (KeyValuePair<int, IBabelTowerSelectInfo> item in BackupDeTermSelectInfo)
		{
			deTermSelectInfo[item.Key] = new BabelTowerSelectInfo
			{
				State = item.Value.State,
				SelectIndex = item.Value.SelectIndex
			};
		}
		BackupDeTermSelectInfo.Clear();
	}

	private void HideQuickSelectPanelWithAnimation()
	{
		if (!IsHidingQuickSelect)
		{
			IsHidingQuickSelect = true;
			RestoreBackupDeTermState();
			QuickItem?.ClearSelectionWithoutCallback();
			DesRightItem?.RefreshBuffList();
			SvBuffItem?.RefreshBuffList();
			SvBuffItem?.RefreshStarNum();
			UUIItem? item = GetItem(5);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			SvBuffItem?.SetQuickSelectPanelVisible(visible: false);
			SvBuffItem?.SetQuickSelectComponentsOpacity(-1);
			UUIItem? item2 = GetItem(6);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			UiViewSequence.RemoveSequenceFinishEvent("Switch_Out", OnSwitchOutFinished);
			UiViewSequence.RemoveSequenceFinishEvent("Switch_Out", OnConfirmSwitchOutFinished);
			UiViewSequence.StopSequenceByKey("Switch_In", needEvent: true, toLastFrame: true);
			PlayOrReplaySequence("Switch_Out");
			UiViewSequence.AddSequenceFinishEvent("Switch_Out", OnSwitchOutFinished, clear: true);
		}
	}

	private void OnSwitchOutFinished(string _)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		UiViewSequence.RemoveSequenceFinishEvent("Switch_Out", OnSwitchOutFinished);
		IsHidingQuickSelect = false;
		IsShowingQuickSelect = false;
		int id = (int)(OpenParam ?? ((object)0));
		BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(id);
		bool isDifficult = babelTowerLevelConfig.IsDifficult;
		SvBuffItem?.SetActionButtonsVisible(isDifficult, isDifficult);
		EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "BabelTowerDeTermSelectViewShow");
	}

	private void ShowDesRightPanel()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		IsShowingQuickSelect = false;
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		int id = (int)(OpenParam ?? ((object)0));
		BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(id);
		bool isDifficult = babelTowerLevelConfig.IsDifficult;
		SvBuffItem?.SetActionButtonsVisible(isDifficult, isDifficult);
		SvBuffItem?.SetQuickSelectPanelVisible(visible: false);
		SvBuffItem?.SetQuickSelectComponentsOpacity(QuickItem?.GetSelectedQuickIndex() ?? (-1));
		EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "BabelTowerDeTermSelectViewShow");
	}

	private void SwitchToDesRightFromQuickSelect()
	{
		DesRightItem?.RefreshBuffList();
		SvBuffItem?.RefreshBuffList();
		SvBuffItem?.RefreshStarNum();
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		SvBuffItem?.SetQuickSelectPanelVisible(visible: false);
		SvBuffItem?.SetQuickSelectComponentsOpacity(-1);
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UiViewSequence.RemoveSequenceFinishEvent("Switch_Out", OnSwitchOutFinished);
		UiViewSequence.RemoveSequenceFinishEvent("Switch_Out", OnConfirmSwitchOutFinished);
		UiViewSequence.StopSequenceByKey("Switch_In", needEvent: true, toLastFrame: true);
		PlayOrReplaySequence("Switch_Out");
		UiViewSequence.AddSequenceFinishEvent("Switch_Out", OnConfirmSwitchOutFinished, clear: true);
	}

	private void OnConfirmSwitchOutFinished(string _)
	{
		UiViewSequence.RemoveSequenceFinishEvent("Switch_Out", OnConfirmSwitchOutFinished);
		IsShowingQuickSelect = false;
		BackupDeTermSelectInfo.Clear();
		SvBuffItem?.SetActionButtonsVisible(visible: true, true);
		EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "BabelTowerDeTermSelectViewShow");
	}

	private void OnClickClearBtn()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.BabelTowerClearDeTerm);
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			QuickItem?.ClearSelection();
			SvBuffItem?.ClearAllSelect();
			SvBuffItem?.SetQuickSelectComponentsOpacity(QuickItem?.GetSelectedQuickIndex() ?? (-1));
			DesRightItem?.RefreshBuffList();
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void SubmitCurrentSelection(bool jumpToPreBattle)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		List<int> selectedDeTermList = BabelTowerModel.Instance.GetSelectedDeTermList();
		int currentDeTermStar = BabelTowerModel.Instance.GetCurrentDeTermStar();
		int levelId = (int)(OpenParam ?? ((object)0));
		int quickId = QuickItem?.GetSelectedQuickIndex() ?? (-1);
		UniTaskExtensions.Forget(BabelTowerController.Instance.SubmitDeTermSelectionAndJump(levelId, selectedDeTermList, currentDeTermStar, jumpToPreBattle, quickId));
	}

	private void OnClickConfirmBtn()
	{
		if ((QuickItem?.GetSelectedQuickIndex() ?? (-1)) >= 0)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.BabelTowerQuickSelectConfirm);
			confirmBoxDataNew.FunctionMap.Add(2, () =>
			{
				SwitchToDesRightFromQuickSelect();
			});
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			SwitchToDesRightFromQuickSelect();
		}
	}

	private void OnClickGoBtn()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		int currentDeTermStar = BabelTowerModel.Instance.GetCurrentDeTermStar();
		int id = (int)(OpenParam ?? ((object)0));
		BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(id);
		if (currentDeTermStar >= babelTowerLevelConfig.PassStar)
		{
			SubmitCurrentSelection(jumpToPreBattle: true);
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.BabelTowerLowStarConfirm);
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			SubmitCurrentSelection(jumpToPreBattle: true);
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}
}
