using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

public class MotorFightPauseView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponent
	{
		public const int ItemCaption = 0;

		public const int BtnLeave = 1;

		public const int BtnSettleAndLeave = 2;

		public const int BtnReChallenge = 3;

		public const int BtnContinue = 4;

		public const int ItemEmptyPanel = 5;

		public const int ScrollLayoutItem = 6;

		public const int ItemBase = 7;

		public const int LayoutAttribute = 8;

		public const int ItemAttribute = 9;

		public const int BtnDetail = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorFightPauseView _003C_003E4__this;

		private List<MotorcycleArrowCollectionItemData> _003CallItemDataList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorFightPauseView motorFightPauseView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					motorFightPauseView.CaptionItem = new PopupCaptionItem(motorFightPauseView.GetItem(0));
					motorFightPauseView.CaptionItem.SetCloseCallBack(motorFightPauseView.OnCloseBtnClick);
					motorFightPauseView.ItemScrollLayout = new GenericScrollViewNew<CollectionGridItemPanel, MotorcycleArrowCollectionItemData>(motorFightPauseView.GetScrollViewWithScrollbar(6), motorFightPauseView.CreateItem);
					motorFightPauseView.AttrLayout = new GenericLayout<MotorFightSummaryAttrItem, EMotorFightAttrShowType>((UUILayoutBase)(object)motorFightPauseView.GetVerticalLayout(8), motorFightPauseView.CreateAttrItem);
					List<UniTask> list = new List<UniTask>();
					MotorcycleArrowSubModel motorcycleArrowSubModel = (MotorcycleArrowSubModel)KuroSimpleCombatController.Instance.CurSubModel;
					_003CallItemDataList_003E5__2 = motorcycleArrowSubModel.ViewModeCollectionSelect.GetAllMotorFightItemData();
					List<MotorcycleArrowCollectionItemData>.Enumerator enumerator = _003CallItemDataList_003E5__2.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							MotorcycleArrowCollectionItemData current = enumerator.Current;
							if (!motorFightPauseView.ItemNumMap.TryGetValue(current.Config.Type, out Dictionary<int, int> value))
							{
								value = new Dictionary<int, int>();
							}
							if (!value.TryGetValue(current.Config.Quality, out var value2))
							{
								value2 = 0;
							}
							value[current.Config.Quality] = value2 + current.Num;
							motorFightPauseView.ItemNumMap[current.Config.Type] = value;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					_003CallItemDataList_003E5__2.Sort(motorFightPauseView.SortItemList);
					list.Add(motorFightPauseView.ItemScrollLayout.RefreshByDataAsync(_003CallItemDataList_003E5__2));
					list.Add(motorFightPauseView.AttrLayout.RefreshByDataAsync(new _003C_003Ez__ReadOnlyArray<EMotorFightAttrShowType>(new EMotorFightAttrShowType[2]
					{
						EMotorFightAttrShowType.MainGun,
						EMotorFightAttrShowType.Wingman
					})));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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
				UUIItem? item = motorFightPauseView.GetItem(5);
				if (item != null)
				{
					item.SetUIActive(_003CallItemDataList_003E5__2.Count == 0);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CallItemDataList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CallItemDataList_003E5__2 = null;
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

	public Dictionary<int, Dictionary<int, int>> ItemNumMap = new Dictionary<int, Dictionary<int, int>>();

	private PopupCaptionItem? CaptionItem;

	private GenericScrollViewNew<CollectionGridItemPanel, MotorcycleArrowCollectionItemData>? ItemScrollLayout;

	private GenericLayout<MotorFightSummaryAttrItem, EMotorFightAttrShowType>? AttrLayout;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (8, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 5;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnLeaveBtnClick));
		num++;
		span2[num] = (2, new Action(OnSettleAndLeaveBtnClick));
		num++;
		span2[num] = (3, new Action(OnReChallengeBtnClick));
		num++;
		span2[num] = (4, new Action(OnContinueBtnClick));
		num++;
		span2[num] = (10, new Action(OnDetailBtnClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private int SortItemList(MotorcycleArrowCollectionItemData a, MotorcycleArrowCollectionItemData b)
	{
		if (a.Config.Type != b.Config.Type)
		{
			Dictionary<int, int> dictionary = ItemNumMap[a.Config.Type];
			Dictionary<int, int> dictionary2 = ItemNumMap[b.Config.Type];
			if (dictionary.Count != dictionary2.Count)
			{
				return dictionary2.Count - dictionary.Count;
			}
			for (int num = 5; num >= 3; num--)
			{
				if (!dictionary.TryGetValue(num, out var value))
				{
					value = 0;
				}
				if (!dictionary2.TryGetValue(num, out var value2))
				{
					value2 = 0;
				}
				if (value != value2)
				{
					return value2 - value;
				}
			}
			return a.Config.Type - b.Config.Type;
		}
		if (a.Config.Quality != b.Config.Quality)
		{
			return b.Config.Quality - a.Config.Quality;
		}
		return a.Id - b.Id;
	}

	private void OnItemClick(MotorcycleArrowCollectionItemData data)
	{
		UiManager.Instance.OpenView(EUiViewName.MotorcycleArrowCollectionTipsView, data);
	}

	private CollectionGridItemPanel CreateItem()
	{
		return new CollectionGridItemPanel
		{
			OnClickCallBack = OnItemClick,
			NeedSelectedState = false
		};
	}

	private MotorFightSummaryAttrItem CreateAttrItem()
	{
		return new MotorFightSummaryAttrItem();
	}

	private void OnLeaveBtnClick()
	{
		MotorFightController.Instance.LeaveInstanceDungeon();
	}

	private void OnSettleAndLeaveBtnClick()
	{
		MotorFightController.Instance.RequestSettlement(isShowSettleView: true);
		CloseMe();
	}

	private void OnReChallengeBtnClick()
	{
		MotorFightController.Instance.RequestSettlement(isShowSettleView: false, () =>
		{
			MotorFightController.Instance.ReChallengeMotorFightDungeon();
		});
	}

	private void OnContinueBtnClick()
	{
		CloseMe();
	}

	private void OnDetailBtnClick()
	{
		UiManager.Instance.OpenView(EUiViewName.MotorFightAttrDetailView);
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}
}
