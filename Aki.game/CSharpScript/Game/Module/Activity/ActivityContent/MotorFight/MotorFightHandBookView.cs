using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

public class MotorFightHandBookView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponents
	{
		public const int ItemCaption = 0;

		public const int ItemDetailPanel = 1;

		public const int MultiTemplateScrollView = 2;

		public const int ItemTitle = 3;

		public const int ItemGrid = 4;

		public const int TextCollectNum = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorFightHandBookView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorFightHandBookView motorFightHandBookView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					motorFightHandBookView.MotorFightActivityData = (MotorFightActivityData)motorFightHandBookView.OpenParam;
					motorFightHandBookView.CaptionItem = new PopupCaptionItem(motorFightHandBookView.GetItem(0));
					motorFightHandBookView.CaptionItem.SetCloseCallBack(motorFightHandBookView.OnCloseBtnClick);
					List<UniTask> list = new List<UniTask>();
					motorFightHandBookView.DetailPanel = new MotorFightItemDetailPanel();
					list.Add(motorFightHandBookView.DetailPanel.CreateThenShowByActorAsync(((UActorComponent)motorFightHandBookView.GetItem(1)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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
				motorFightHandBookView.ItemMultiTemplateScrollView = new MultiTemplateScrollView(motorFightHandBookView.GetMultiTemplateScrollViewComponent(2));
				motorFightHandBookView.InitScrollViewData();
				MultiTemplateScrollViewRefreshContext context = new MultiTemplateScrollViewRefreshContext(motorFightHandBookView.ScrollDataList)
				{
					ScrollToGridIndex = 0,
					GridAnimName = "Start",
					PlayGridAnim = true
				};
				motorFightHandBookView.ItemMultiTemplateScrollView.RefreshByData(context);
				MotorFightGridItem motorFightGridItem = (MotorFightGridItem)motorFightHandBookView.ItemMultiTemplateScrollView.GetProxyByGridIndex(motorFightHandBookView.SelectedIndex);
				if (motorFightGridItem != null && motorFightGridItem.Data != null)
				{
					motorFightHandBookView.OnItemClick(motorFightGridItem.Data, motorFightHandBookView.SelectedIndex);
				}
				(int, int) allItemUnlockNum = motorFightHandBookView.MotorFightActivityData.GetAllItemUnlockNum();
				LguiUtil.Instance.SetLocalTextNew(motorFightHandBookView.GetText(5), "PrefabTextItem_878845910_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { allItemUnlockNum.Item1, allItemUnlockNum.Item2 }));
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

	private MotorFightActivityData? MotorFightActivityData;

	private int SelectedIndex = 1;

	private readonly List<IMultiTemplateGridData> ScrollDataList = new List<IMultiTemplateGridData>();

	private MotorFightItemDetailPanel DetailPanel;

	private PopupCaptionItem? CaptionItem;

	private MotorFightItemData? SelectedItemData;

	private MultiTemplateScrollView? ItemMultiTemplateScrollView;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIMultiTemplateScrollViewComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		ComponentRegisterInfos = list;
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

	private void InitScrollViewData()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		foreach (MotorFightItemType motorFightItemType in MotorFightActivityData.GetMotorFightItemTypeList())
		{
			MotorFightItemType current = motorFightItemType;
			MotorFightItemTypeTemplateData motorFightItemTypeTemplateData = new MotorFightItemTypeTemplateData();
			motorFightItemTypeTemplateData.Data = current;
			motorFightItemTypeTemplateData.GetUnlockNum = GetUnlockNum;
			ScrollDataList.Add(motorFightItemTypeTemplateData);
			foreach (MotorFightItemData item in MotorFightActivityData.GetMotorFightItemDataListByType(current.Id))
			{
				MotorFightGridTemplateData motorFightGridTemplateData = new MotorFightGridTemplateData();
				motorFightGridTemplateData.Data = item;
				motorFightGridTemplateData.OnClickCb = OnItemClick;
				motorFightGridTemplateData.IsSelected = IsSelected;
				ScrollDataList.Add(motorFightGridTemplateData);
			}
		}
	}

	protected override void OnBeforeHide()
	{
		MotorFightActivityData.ReadHandBookRedDot();
	}

	private Tuple<int, int> GetUnlockNum(int type)
	{
		return MotorFightActivityData.GetItemUnlockNum(type);
	}

	private void OnItemClick(MotorFightItemData data, int index)
	{
		SelectedItemData = data;
		ItemMultiTemplateScrollView.RefreshProxyDirectly(SelectedIndex);
		SelectedIndex = index;
		ItemMultiTemplateScrollView.RefreshProxyDirectly(index);
		DetailPanel?.Refresh(data);
		PlayOrReplaySequence("Switch");
	}

	private bool IsSelected(int id)
	{
		if (SelectedItemData != null)
		{
			return SelectedItemData.Id == id;
		}
		return false;
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}
}
