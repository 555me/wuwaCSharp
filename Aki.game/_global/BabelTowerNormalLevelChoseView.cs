using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BabelTowerNormalLevelChoseView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EComponentDefine
	{
		public const int CaptionItem = 0;

		public const int TargetText = 1;

		public const int ShopItem = 2;

		public const int ShopBtnRedDotItem = 3;

		public const int QuestBtn = 4;

		public const int QuestBtnRedDotItem = 5;

		public const int QuestBtnText1 = 6;

		public const int QuestBtnText2 = 7;

		public const int LoopScrollView = 8;

		public const int LoopScrollItem = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BabelTowerNormalLevelChoseView _003C_003E4__this;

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
			BabelTowerNormalLevelChoseView babelTowerNormalLevelChoseView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					babelTowerNormalLevelChoseView.Data = babelTowerNormalLevelChoseView.OpenParam as IBabelTowerNormalLevelChoseViewData;
					babelTowerNormalLevelChoseView.CaptionItem = new PopupCaptionItem();
					UniTask val = babelTowerNormalLevelChoseView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)babelTowerNormalLevelChoseView.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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
				babelTowerNormalLevelChoseView.CaptionItem.SetCloseCallBack(babelTowerNormalLevelChoseView.OnCloseBtnClick);
				babelTowerNormalLevelChoseView.CaptionItem.SetHomeBtnShowState(!GameModeController.Instance.IsInInstance());
				UUILoopScrollViewComponent? loopScrollViewComponent = babelTowerNormalLevelChoseView.GetLoopScrollViewComponent(8);
				AActor owner = ((UActorComponent)babelTowerNormalLevelChoseView.GetItem(9)).GetOwner();
				babelTowerNormalLevelChoseView.LoopScrollView = new LoopScrollView<BabelTowerNormalLevelChoseItem, BabelActivityLevelInfo>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), babelTowerNormalLevelChoseView.InitItem);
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

	private IBabelTowerNormalLevelChoseViewData? Data;

	private PopupCaptionItem? CaptionItem;

	private LoopScrollView<BabelTowerNormalLevelChoseItem, BabelActivityLevelInfo>? LoopScrollView;

	private List<BabelActivityLevelInfo> LevelList = new List<BabelActivityLevelInfo>();

	private BabelTowerNormalLevelChoseItem? CurrentPlayLoopSeqItem;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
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
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickQuestBtn));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		int levelChoseHandle = BabelTowerModel.Instance.LevelChoseHandle;
		if (levelChoseHandle == 0)
		{
			return;
		}
		for (int i = 0; i < LevelList.Count; i++)
		{
			if (LevelList[i].LevelsId != levelChoseHandle)
			{
				continue;
			}
			LoopScrollView?.ScrollToGridIndex(i);
			BabelTowerNormalLevelChoseItem item = LoopScrollView.UnsafeGetGridProxy(i);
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
						CurrentPlayLoopSeqItem.PlayLoopSequence();
					}
					CurrentPlayLoopSeqItem = item;
				}
				LoopScrollView?.UnBindLateUpdate();
			});
		}
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		RedDotController.Instance.BindRedDot(ERedDotName.BabelTowerQuestRedDot, GetItem(5));
		RefreshView();
	}

	protected override void OnBeforeDestroy()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.BabelTowerQuestRedDot, GetItem(5));
	}

	private void RefreshView()
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		BabelTowerData babelTowerData = BabelTowerController.Instance.GetBabelTowerData();
		LevelList = new List<BabelActivityLevelInfo>();
		int num = 0;
		foreach (KeyValuePair<int, BabelActivityLevelInfo> item in babelTowerData.NormalLevelDataMap)
		{
			LevelList.Add(item.Value);
			if (item.Value.IsFinished)
			{
				num++;
			}
		}
		LoopScrollView?.RefreshByData(LevelList);
		GetText(1).SetText(num + "/" + babelTowerData.NormalLevelDataMap.Count, true);
		UActorComponent componentByClass = ((AActor)((UUIScrollViewComponent)GetLoopScrollViewComponent(8)).Content.Get()).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
		UActorComponent obj = ((componentByClass is UUIInturnAnimController) ? componentByClass : null);
		if (obj != null)
		{
			((UUIInturnAnimController)obj).Play("", -1, false);
		}
		RefreshQuestText();
	}

	private void RefreshQuestText()
	{
		(int Finished, int Total) normalQuestCount = BabelTowerController.Instance.GetBabelTowerData().GetNormalQuestCount();
		int item = normalQuestCount.Finished;
		int item2 = normalQuestCount.Total;
		int value = item;
		int value2 = item2;
		GetText(6).SetText($"/{value2}", true);
		GetText(7).SetText($"{value}", true);
	}

	private void OnCloseBtnClick()
	{
		IBabelTowerNormalLevelChoseViewData? data = Data;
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
		BabelTowerController.Instance.SaveNewLevelClickData(levelId, EBabelTowerDifficulty.Normal);
		UiManager.Instance.OpenView(EUiViewName.BabelTowerDeTermSelectViewNew, levelId);
	}

	protected override void OnBeforeHide()
	{
		BabelTowerModel.Instance.LevelChoseHandle = 0;
	}

	private BabelTowerNormalLevelChoseItem InitItem()
	{
		return new BabelTowerNormalLevelChoseItem
		{
			OnClickButtonCallBack = OnClickLoopItem
		};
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
