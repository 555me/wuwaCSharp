using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.FloroRanch;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FloroRanchTechnologyView : UiViewBase
{
	private class EComponents
	{
		public const int BtnClose = 0;

		public const int ItemCost = 1;

		public const int ItemTechDetailPanel = 2;

		public const int LoopScrollView = 3;

		public const int LayoutTechGrid = 4;

		public const int ItemTechGrid = 5;

		public const int BtnMask = 6;

		public const int ItemMask = 7;

		public const int ItemUnlockSuccessPanel = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchTechnologyView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchTechnologyView floroRanchTechnologyView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					floroRanchTechnologyView.TechDetailPanel = new FloroRanchTechDetailPanel();
					floroRanchTechnologyView.TechDetailPanel.UnlockSuccessCallback = floroRanchTechnologyView.UnlockSuccessCallback;
					list.Add(floroRanchTechnologyView.TechDetailPanel.CreateByActorAsync(((UActorComponent)floroRanchTechnologyView.GetItem(2)).GetOwner()));
					floroRanchTechnologyView.UnlockSuccessPanel = new FloroRanchUnlockSuccessPanel();
					list.Add(floroRanchTechnologyView.UnlockSuccessPanel.CreateByActorAsync(((UActorComponent)floroRanchTechnologyView.GetItem(8)).GetOwner()));
					floroRanchTechnologyView.CostItem = new FloroRanchCurrencyItem();
					list.Add(floroRanchTechnologyView.CostItem.CreateThenShowByActorAsync(((UActorComponent)floroRanchTechnologyView.GetItem(1)).GetOwner()));
					UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = floroRanchTechnologyView.GetScrollViewWithScrollbar(3);
					Func<FloroRanchTechGridPanel> gridProxyCreateFunction = floroRanchTechnologyView.CreateGridPanel;
					AActor owner = ((UActorComponent)floroRanchTechnologyView.GetItem(5)).GetOwner();
					floroRanchTechnologyView.ScrollView = new GenericScrollViewNew<FloroRanchTechGridPanel, List<FloroRanchTechnologyData>>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					floroRanchTechnologyView.ActivityData = FloroRanchModel.Instance.GetActivityData();
					floroRanchTechnologyView.TechnologyTreeList = floroRanchTechnologyView.ActivityData.GetTechnologyTreeList();
					list.Add(floroRanchTechnologyView.ScrollView.RefreshByDataAsync(floroRanchTechnologyView.TechnologyTreeList));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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
				floroRanchTechnologyView.RefreshCurrencyNum();
				UUIItem? item = floroRanchTechnologyView.GetItem(8);
				if (item != null)
				{
					item.SetUIActive(false);
				}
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

	private FloroRanchActivityData? ActivityData;

	private List<List<FloroRanchTechnologyData>> TechnologyTreeList = new List<List<FloroRanchTechnologyData>>();

	public FloroRanchTechNodeItem? CurSelectNode;

	public FloroRanchTechDetailPanel? TechDetailPanel;

	public FloroRanchUnlockSuccessPanel? UnlockSuccessPanel;

	public FloroRanchCurrencyData TechnologyCoinData;

	private FloroRanchCurrencyItem? CostItem;

	public GenericScrollViewNew<FloroRanchTechGridPanel, List<FloroRanchTechnologyData>>? ScrollView;

	public FloroRanchTechnologyView(UiViewInfo info)
		: base(info)
	{
		TechnologyCoinData = new FloroRanchCurrencyData(ECurrencyType.TechnologyCoin);
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnBtnCloseClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshCurrencyNum()
	{
		int technologyCoinNum = ActivityData.GetTechnologyCoinNum();
		TechnologyCoinData.SetAmount(technologyCoinNum);
		CostItem?.SetCurrencyData(TechnologyCoinData);
	}

	private void UnlockSuccessCallback(string textId)
	{
		UnlockSuccessPanel?.RefreshPanel(textId);
		ScrollView?.RefreshByData(TechnologyTreeList);
		RefreshCurrencyNum();
	}

	public void TrySelectTechNode(FloroRanchTechNodeItem technologyNode)
	{
		if (CurSelectNode == null)
		{
			CurSelectNode = technologyNode;
			OnSelectTechNode(technologyNode);
		}
	}

	private void OnSelectTechNode(FloroRanchTechNodeItem technologyNode)
	{
		if (CurSelectNode != null)
		{
			CurSelectNode.SetToggleState((EToggleState)0);
		}
		CurSelectNode = technologyNode;
		CurSelectNode.SetToggleState((EToggleState)1);
		TechDetailPanel.Refresh(technologyNode.Data);
		TechDetailPanel.SetUiActive(visibility: true);
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(true);
		}
	}

	private void OnBtnCloseClick()
	{
		EventSystem.Instance.Emit(EEventName.FloroRanchDataRedDot);
		CloseMe();
	}

	private FloroRanchTechGridPanel CreateGridPanel()
	{
		return new FloroRanchTechGridPanel
		{
			OnSelectTechNode = OnSelectTechNode
		};
	}
}
