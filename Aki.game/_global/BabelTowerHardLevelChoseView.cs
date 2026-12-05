using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BabelTowerHardLevelChoseView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EComponentDefine
	{
		public const int CaptionItem = 0;

		public const int TargetText = 1;

		public const int RankBtn = 2;

		public const int RankBtnRedDotItem = 3;

		public const int QuestBtn = 4;

		public const int QuestBtnRedDotItem = 5;

		public const int QuestText1 = 6;

		public const int QuestText2 = 7;

		public const int LoopScrollView = 8;

		public const int LoopScrollItem = 9;

		public const int OneText = 10;

		public const int TowText = 11;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BabelTowerHardLevelChoseView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BabelTowerHardLevelChoseView babelTowerHardLevelChoseView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0169;
					}
					babelTowerHardLevelChoseView.Data = babelTowerHardLevelChoseView.OpenParam as IBabelTowerHardLevelChoseViewData;
					babelTowerHardLevelChoseView.CaptionItem = new PopupCaptionItem();
					val2 = babelTowerHardLevelChoseView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)babelTowerHardLevelChoseView.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				babelTowerHardLevelChoseView.CaptionItem.SetHomeBtnShowState(!GameModeController.Instance.IsInInstance());
				babelTowerHardLevelChoseView.CaptionItem.SetCloseCallBack(babelTowerHardLevelChoseView.OnCloseBtnClick);
				UUILoopScrollViewComponent? loopScrollViewComponent = babelTowerHardLevelChoseView.GetLoopScrollViewComponent(8);
				AActor owner = ((UActorComponent)babelTowerHardLevelChoseView.GetItem(9)).GetOwner();
				babelTowerHardLevelChoseView.LoopScrollView = new LoopScrollView<BabelTowerHardLevelChoseItem, BabelActivityLevelInfo>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), babelTowerHardLevelChoseView.InitItem);
				val2 = BabelTowerController.Instance.RequestRankDataList(BabelTowerController.Instance.GetBabelTowerData());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
					return;
				}
				goto IL_0169;
				IL_0169:
				val.GetResult();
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

	private IBabelTowerHardLevelChoseViewData? Data;

	private PopupCaptionItem? CaptionItem;

	private List<BabelActivityLevelInfo> LevelList = new List<BabelActivityLevelInfo>();

	private LoopScrollView<BabelTowerHardLevelChoseItem, BabelActivityLevelInfo>? LoopScrollView;

	private BabelTowerHardLevelChoseItem? CurrentPlayLoopSeqItem;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIArtText));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickRankBtn));
		num++;
		span2[num] = (4, new Action(OnClickQuestBtn));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.BabelTowerRefreshLevelInfo, (Action)BabelTowerRefreshLevelInfo);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.BabelTowerRefreshLevelInfo, (Action)BabelTowerRefreshLevelInfo);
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

	protected override void OnStart()
	{
		RedDotController.Instance.BindRedDot(ERedDotName.BabelTowerQuestRedDot, GetItem(5));
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		RefreshView();
	}

	protected override void OnBeforeDestroy()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.BabelTowerQuestRedDot, GetItem(5));
	}

	protected override void OnBeforeShow()
	{
		int levelChoseHandle = BabelTowerModel.Instance.LevelChoseHandle;
		if (levelChoseHandle != 0)
		{
			for (int i = 0; i < LevelList.Count; i++)
			{
				if (LevelList[i].LevelsId != levelChoseHandle)
				{
					continue;
				}
				LoopScrollView?.ScrollToGridIndex(i);
				BabelTowerHardLevelChoseItem item = LoopScrollView.UnsafeGetGridProxy(i);
				LoopScrollView?.BindLateUpdate((float _) =>
				{
					if (item != null)
					{
						UiNavigationNewController.Instance.SetNavigationFocusForView(item.GetRootItem(), checkDirty: true);
						if (CurrentPlayLoopSeqItem != item)
						{
							CurrentPlayLoopSeqItem?.StopLoopSequence();
							item.PlayLoopSequence();
						}
						else if (CurrentPlayLoopSeqItem != null && !CurrentPlayLoopSeqItem.IsPlayingSequence())
						{
							item.PlayLoopSequence();
						}
						CurrentPlayLoopSeqItem = item;
					}
					LoopScrollView?.UnBindLateUpdate();
				});
			}
		}
		else
		{
			RefreshView();
		}
	}

	private void RefreshView()
	{
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		BabelTowerData babelTowerData = BabelTowerController.Instance.GetBabelTowerData();
		LevelList = new List<BabelActivityLevelInfo>();
		foreach (KeyValuePair<int, BabelActivityLevelInfo> item in babelTowerData.HardLevelDataMap)
		{
			LevelList.Add(item.Value);
		}
		LoopScrollView?.RefreshByData(LevelList);
		GetArtText(1).SetText(babelTowerData.GetHardLevelStarText());
		LguiUtil.Instance.SetLocalTextNew(GetText(10), "BabelTower_paiming");
		LguiUtil.Instance.SetLocalTextNew(GetText(11), "BabelTowerTaskType_3");
		var (value, value2) = babelTowerData.GetNormalQuestCount();
		GetText(6).SetText($"/{value2}", true);
		GetText(7).SetText($"{value}", true);
		UActorComponent componentByClass = ((AActor)((UUIScrollViewComponent)GetLoopScrollViewComponent(8)).Content.Get()).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
		UActorComponent obj = ((componentByClass is UUIInturnAnimController) ? componentByClass : null);
		if (obj != null)
		{
			((UUIInturnAnimController)obj).Play("", -1, false);
		}
	}

	private void OnCloseBtnClick()
	{
		IBabelTowerHardLevelChoseViewData? data = Data;
		if (data != null && data.IfReturnToBabelTowerMainView)
		{
			BabelTowerMainViewData param = new BabelTowerMainViewData
			{
				IfLeaveInstanceDungeonWhenClose = Data.IfLeaveInstanceDungeonWhenMainViewClose
			};
			UiManager.Instance.OpenView(EUiViewName.BabelTowerMainView, param, (bool _, int _) =>
			{
				CloseMe();
			});
		}
		else
		{
			CloseMe();
		}
	}

	private void OnClickRankBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.BabelTowerRankView);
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

	private void OnClickLoopItem(int levelId)
	{
		BabelTowerController.Instance.SaveNewLevelClickData(levelId, EBabelTowerDifficulty.Hard);
		UiManager.Instance.OpenView(EUiViewName.BabelTowerDeTermSelectViewNew, levelId);
	}

	private BabelTowerHardLevelChoseItem InitItem()
	{
		return new BabelTowerHardLevelChoseItem
		{
			OnClickButtonCallBack = OnClickLoopItem
		};
	}

	private void BabelTowerRefreshLevelInfo()
	{
		RefreshView();
	}

	protected override void OnBeforeHide()
	{
		BabelTowerModel.Instance.LevelChoseHandle = 0;
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams == null || configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "FirstEntry")
		{
			UUIItem val = LoopScrollView?.GetGridByDisplayIndex(0);
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		return null;
	}
}
