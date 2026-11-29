using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BabelTowerQuestView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EComponentDefine
	{
		public const int CaptionItem = 0;

		public const int NormalQuestLoopScrollerView = 1;

		public const int NormalQuestLoopScrollerItem = 2;

		public const int TabScrollerView = 3;

		public const int TabItem = 4;

		public const int DailyQuestItem = 5;

		public const int RefreshTimeText = 6;

		public const int DailyQuestLoopScrollerView = 7;

		public const int DailyQuestLoopScrollerItem = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BabelTowerQuestView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BabelTowerQuestView CS_0024_003C_003E8__locals12 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals12.CaptionItem = new PopupCaptionItem();
					UniTask val = CS_0024_003C_003E8__locals12.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals12.GetItem(0)).GetOwner());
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
				CS_0024_003C_003E8__locals12.CaptionItem.SetHomeBtnShowState(!GameModeController.Instance.IsInInstance());
				CS_0024_003C_003E8__locals12.CaptionItem.SetCloseCallBack(() =>
				{
					CS_0024_003C_003E8__locals12.CloseMe();
				});
				CS_0024_003C_003E8__locals12.TabScrollerView = new GenericScrollViewNew<BabelTowerQuestTabItem, int>(CS_0024_003C_003E8__locals12.GetScrollViewWithScrollbar(3), CS_0024_003C_003E8__locals12.InitTabItem);
				CS_0024_003C_003E8__locals12.NormalLoopScrollerView = new GenericScrollViewNew<BabelTowerNormalQuestItem, int>(CS_0024_003C_003E8__locals12.GetScrollViewWithScrollbar(1), CS_0024_003C_003E8__locals12.InitNormalQuestItem);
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

	private GenericScrollViewNew<BabelTowerQuestTabItem, int>? TabScrollerView;

	private GenericScrollViewNew<BabelTowerNormalQuestItem, int>? NormalLoopScrollerView;

	private EBabelTowerTabItem CurrentSelect;

	private readonly List<int> NormalSimpleList = new List<int>();

	private readonly List<int> NormalDifficultyList = new List<int>();

	private readonly List<EBabelTowerTabItem> QuestTypeList = new List<EBabelTowerTabItem>();

	private UUIExtendToggle? CurrentSelectToggle;

	protected override void OnRegisterComponent()
	{
		int num = 9;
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
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.BabelTowerRefreshQuestState, (Action)BabelTowerRefreshQuestState);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.BabelTowerRefreshQuestState, (Action)BabelTowerRefreshQuestState);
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
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		GetItem(5).SetUIActive(false);
		foreach (KeyValuePair<int, ActivityTask> item in BabelTowerController.Instance.GetBabelTowerData().NormalQuest)
		{
			int key = item.Key;
			BabelTowerTask babelTowerNormalQuest = BabelTowerConfig.Instance.GetBabelTowerNormalQuest(key);
			BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(babelTowerNormalQuest.LevelId);
			if (babelTowerLevelConfig.IsDifficult)
			{
				NormalDifficultyList.Add(key);
			}
			else
			{
				NormalSimpleList.Add(key);
			}
		}
		SortItemList();
		QuestTypeList.Add(EBabelTowerTabItem.NormalQuest);
		QuestTypeList.Add(EBabelTowerTabItem.HardQuest);
		TabScrollerView?.RefreshByData(QuestTypeList.ConvertAll((EBabelTowerTabItem x) => (int)x), () =>
		{
			int count = TabScrollerView.GetScrollItemList().Count;
			BabelTowerData babelTowerData = BabelTowerController.Instance.GetBabelTowerData();
			bool flag = false;
			for (int i = 0; i < count; i++)
			{
				if (babelTowerData.GetQuestTabRedDot((int)QuestTypeList[i]))
				{
					TabScrollerView?.GetScrollItemByIndex(i)?.SelectToggle();
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				TabScrollerView?.GetScrollItemByIndex(0)?.SelectToggle();
			}
		});
	}

	protected override void OnBeforeShow()
	{
		RefreshView();
		EventSystem.Instance.Emit(EEventName.BabelTowerRefreshQuestState);
	}

	private void RefreshView()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		switch (CurrentSelect)
		{
		case EBabelTowerTabItem.NormalQuest:
		{
			((ULGUIBehaviour)GetScrollViewWithScrollbar(1)).RootUIComp.Get().SetUIActive(true);
			UActorComponent componentByClass2 = ((AActor)((UUIScrollViewComponent)GetScrollViewWithScrollbar(1)).Content.Get()).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
			UUIInturnAnimController animController2 = (UUIInturnAnimController)(object)((componentByClass2 is UUIInturnAnimController) ? componentByClass2 : null);
			NormalLoopScrollerView.RefreshByData(NormalSimpleList, () =>
			{
				NormalLoopScrollerView.LateScrollTo(NormalLoopScrollerView.GetItemByIndex(0), () =>
				{
					UUIInturnAnimController val = animController2;
					if (val != null)
					{
						val.Play("", -1, false);
					}
				});
			});
			break;
		}
		case EBabelTowerTabItem.HardQuest:
		{
			((ULGUIBehaviour)GetScrollViewWithScrollbar(1)).RootUIComp.Get().SetUIActive(true);
			UActorComponent componentByClass = ((AActor)((UUIScrollViewComponent)GetScrollViewWithScrollbar(1)).Content.Get()).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
			UUIInturnAnimController animController = (UUIInturnAnimController)(object)((componentByClass is UUIInturnAnimController) ? componentByClass : null);
			NormalLoopScrollerView.RefreshByData(NormalDifficultyList, () =>
			{
				NormalLoopScrollerView.LateScrollTo(NormalLoopScrollerView.GetItemByIndex(0), () =>
				{
					UUIInturnAnimController val = animController;
					if (val != null)
					{
						val.Play("", -1, false);
					}
				});
			});
			break;
		}
		}
	}

	private BabelTowerQuestTabItem InitTabItem()
	{
		return new BabelTowerQuestTabItem
		{
			OnClickToggleCallBack = OnClickTabItem
		};
	}

	private BabelTowerNormalQuestItem InitNormalQuestItem()
	{
		return new BabelTowerNormalQuestItem();
	}

	private void OnClickTabItem(UUIExtendToggle toggle, int index)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? currentSelectToggle = CurrentSelectToggle;
		if (currentSelectToggle != null)
		{
			currentSelectToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		CurrentSelectToggle = toggle;
		CurrentSelect = (EBabelTowerTabItem)index;
		RefreshView();
	}

	private void SortItemList()
	{
		BabelTowerData data = BabelTowerController.Instance.GetBabelTowerData();
		NormalSimpleList.Sort((int a, int b) =>
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Invalid comparison between Unknown and I4
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Invalid comparison between Unknown and I4
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			data.NormalQuest.TryGetValue(a, out ActivityTask value);
			int num = ((value == null || (int)value.Status != 1) ? ((value != null && (int)value.Status == 0) ? 1 : 2) : 0);
			data.NormalQuest.TryGetValue(b, out ActivityTask value2);
			int num2 = ((value2 == null || (int)value2.Status != 1) ? ((value2 != null && (int)value2.Status == 0) ? 1 : 2) : 0);
			return num - num2;
		});
		NormalDifficultyList.Sort((int a, int b) =>
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Invalid comparison between Unknown and I4
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Invalid comparison between Unknown and I4
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			data.NormalQuest.TryGetValue(a, out ActivityTask value);
			int num = ((value == null || (int)value.Status != 1) ? ((value != null && (int)value.Status == 0) ? 1 : 2) : 0);
			data.NormalQuest.TryGetValue(b, out ActivityTask value2);
			int num2 = ((value2 == null || (int)value2.Status != 1) ? ((value2 != null && (int)value2.Status == 0) ? 1 : 2) : 0);
			return num - num2;
		});
	}

	private void BabelTowerRefreshQuestState()
	{
		SortItemList();
		RefreshView();
	}
}
