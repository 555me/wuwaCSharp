using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BabelTowerMainView : UiViewBase
{
	private class EComponentDefine
	{
		public const int CaptionItem = 0;

		public const int ShopBtn = 1;

		public const int ShopBtnRedDotItem = 2;

		public const int QuestBtn = 3;

		public const int QuestRedDotItem = 4;

		public const int QuestText1 = 5;

		public const int QuestText2 = 6;

		public const int NewLevelTimeText = 7;

		public const int NewLevelTimeItem = 8;

		public const int NormalProgressText = 9;

		public const int NormalDesText = 10;

		public const int NormalTipsText = 11;

		public const int HardStarText = 12;

		public const int NormalBtn = 13;

		public const int HardBtn = 14;

		public const int HardLevelRedDotItem = 15;

		public const int NormalLevelRedDotItem = 16;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BabelTowerMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BabelTowerMainView babelTowerMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					babelTowerMainView.Data = babelTowerMainView.OpenParam as IBabelTowerMainViewData;
					babelTowerMainView.CaptionItem = new PopupCaptionItem();
					UniTask val = babelTowerMainView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)babelTowerMainView.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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
				babelTowerMainView.CaptionItem.SetHomeBtnShowState(!GameModeController.Instance.IsInInstance());
				babelTowerMainView.CaptionItem.SetCloseCallBack(babelTowerMainView.OnCloseBtnClick);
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

	private IBabelTowerMainViewData? Data;

	private PopupCaptionItem? CaptionItem;

	public BabelTowerMainView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 17;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIArtText));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIArtText));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (14, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickQuestBtn));
		num++;
		span2[num] = (13, new Action(OnClickNormalBtn));
		num++;
		span2[num] = (14, new Action(OnClickHardBtn));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		RedDotController.Instance.BindRedDot(ERedDotName.BabelTowerNewLevelDifficulty, GetItem(15), null, 1);
		RedDotController.Instance.BindRedDot(ERedDotName.BabelTowerNewLevelDifficulty, GetItem(16));
		RedDotController.Instance.BindRedDot(ERedDotName.BabelTowerQuestRedDot, GetItem(4));
		int newLevel = BabelTowerController.Instance.GetBabelTowerData().GetNewLevel();
		bool value = default;
		if (newLevel != 0 && !((LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.BabelTowerNewLevel)?.TryGetValue(newLevel, out value) ?? false) & value))
		{
			UiManager.Instance.OpenView(EUiViewName.BabelTowerNewLevelTipsView, newLevel);
		}
	}

	protected override void OnBeforeShow()
	{
		RefreshView();
	}

	protected override void OnBeforeDestroy()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.BabelTowerNewLevelDifficulty, GetItem(15), 1);
		RedDotController.Instance.UnBindGivenUi(ERedDotName.BabelTowerNewLevelDifficulty, GetItem(16));
		RedDotController.Instance.UnBindGivenUi(ERedDotName.BabelTowerQuestRedDot, GetItem(4));
		BabelTowerModel.Instance.CurrentSelectLevel = 0;
	}

	private void RefreshView()
	{
		BabelTowerData babelTowerData = BabelTowerController.Instance.GetBabelTowerData();
		if (babelTowerData != null)
		{
			string nextLevelOpenTimeText = babelTowerData.GetNextLevelOpenTimeText();
			if (string.IsNullOrEmpty(nextLevelOpenTimeText))
			{
				double remainTime = ((babelTowerData.EndOpenTime == 0L) ? 0.0 : ((double)babelTowerData.EndOpenTime - TimeUtil.Instance.GetServerTime()));
				string countDownText = TimeUtil.Instance.GetRemainTimeDataFormat(remainTime).CountDownText;
				LguiUtil.Instance.SetLocalTextNew(GetText(7), "BabelTowerCloseTime", new _003C_003Ez__ReadOnlySingleElementList<object>(countDownText));
			}
			else
			{
				GetItem(8).SetUIActive(true);
				LguiUtil.Instance.SetLocalTextNew(GetText(7), "BabelUiTimeNew", new _003C_003Ez__ReadOnlySingleElementList<object>(nextLevelOpenTimeText));
			}
			string normalLevelPassText = babelTowerData.GetNormalLevelPassText();
			LguiUtil.Instance.SetLocalTextNew(GetText(10), "BabelTowerNormalLevelTips", new _003C_003Ez__ReadOnlySingleElementList<object>(normalLevelPassText));
			string hardLevelStarText = babelTowerData.GetHardLevelStarText();
			GetArtText(12).SetText(hardLevelStarText);
			LguiUtil.Instance.SetLocalTextNew(GetText(11), "Babeleasy_pass");
			RefreshQuestText();
		}
	}

	private void RefreshQuestText()
	{
		(int Finished, int Total) normalQuestCount = BabelTowerController.Instance.GetBabelTowerData().GetNormalQuestCount();
		int item = normalQuestCount.Finished;
		int item2 = normalQuestCount.Total;
		int value = item;
		int value2 = item2;
		GetText(5).SetText($"/{value2}", true);
		GetText(6).SetText($"{value}", true);
	}

	private void OnCloseBtnClick()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		IBabelTowerMainViewData? data = Data;
		if (data != null && data.IfLeaveInstanceDungeonWhenClose)
		{
			InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon();
		}
		else
		{
			CloseMe();
		}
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

	private void OnClickNormalBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.BabelTowerNormalLevelChoseView);
	}

	private void OnClickHardBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.BabelTowerHardLevelChoseView);
	}
}
