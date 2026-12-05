using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhantomBatchConfirmPopupView : UiViewBase
{
	private class EPhantomBatchConfirmComp
	{
		public const int TxtTitle = 0;

		public const int TxtCount = 1;

		public const int Scroller = 2;

		public const int LoopItem = 3;

		public const int BtnLeft = 4;

		public const int BtnMiddle = 5;

		public const int TxtSubTitle = 6;

		public const int BtnRight = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomBatchConfirmPopupView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomBatchConfirmPopupView phantomBatchConfirmPopupView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					phantomBatchConfirmPopupView.LeftButton = new ButtonItem();
					list.Add(phantomBatchConfirmPopupView.LeftButton.CreateThenShowByActorAsync(((UActorComponent)phantomBatchConfirmPopupView.GetItem(4)).GetOwner()));
					phantomBatchConfirmPopupView.MiddleButton = new ButtonItem();
					list.Add(phantomBatchConfirmPopupView.MiddleButton.CreateThenShowByActorAsync(((UActorComponent)phantomBatchConfirmPopupView.GetItem(5)).GetOwner()));
					phantomBatchConfirmPopupView.RightButton = new ButtonItem();
					list.Add(phantomBatchConfirmPopupView.RightButton.CreateThenShowByActorAsync(((UActorComponent)phantomBatchConfirmPopupView.GetItem(7)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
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

	private LoopScrollView<PhantomConfirmMediumItemGrid, int>? LoopScrollView;

	private ButtonItem? LeftButton;

	private ButtonItem? MiddleButton;

	private ButtonItem? RightButton;

	private IPhantomConfirmPopupViewData? ViewData;

	public PhantomBatchConfirmPopupView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	protected override void OnStart()
	{
		ViewData = OpenParam as IPhantomConfirmPopupViewData;
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(2);
		AActor owner = ((UActorComponent)GetItem(3)).GetOwner();
		LoopScrollView = new LoopScrollView<PhantomConfirmMediumItemGrid, int>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CreateGridItem);
		if (ViewData?.OnLeft != null)
		{
			LeftButton?.SetUiActive(visibility: true);
			LeftButton?.SetFunction(OnClickLeft);
			LeftButton?.SetShowText(ViewData.LeftTxtKey);
		}
		else
		{
			LeftButton?.SetUiActive(visibility: false);
		}
		if (ViewData?.OnMiddle != null)
		{
			MiddleButton?.SetUiActive(visibility: true);
			MiddleButton?.SetFunction(OnClickMiddle);
			MiddleButton?.SetShowText(ViewData.MiddleTxtKey);
		}
		else
		{
			MiddleButton?.SetUiActive(visibility: false);
		}
		if (ViewData?.OnRight != null)
		{
			RightButton?.SetUiActive(visibility: true);
			RightButton?.SetFunction(OnClickRight);
			RightButton?.SetShowText(ViewData.RightTxtKey);
		}
		else
		{
			RightButton?.SetUiActive(visibility: false);
		}
		RefreshView();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.OnItemFuncValueChange, OnItemFuncValueChange);
		EventSystem.Instance.Add<IReadOnlyList<int>>(EEventName.OnItemFuncValueBatchChange, OnItemFuncValueBatchChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnItemFuncValueChange, (Delegate)new Action<int>(OnItemFuncValueChange));
		EventSystem.Instance.Remove(EEventName.OnItemFuncValueBatchChange, (Delegate)new Action<IReadOnlyList<int>>(OnItemFuncValueBatchChange));
	}

	private void RefreshView()
	{
		if (ViewData != null)
		{
			UUIText text = GetText(0);
			if (text != null)
			{
				text.ShowTextNew(ViewData.Title);
			}
			UUIText text2 = GetText(1);
			if (text2 != null)
			{
				LguiUtil.Instance.SetLocalTextNew(text2, "PhantomBatchConfirmCount", new _003C_003Ez__ReadOnlySingleElementList<object>(PhantomStackUtil.GetStackUnitCountByIncIdList(ViewData.PhantomUniqueIdList)));
			}
			UUIText text3 = GetText(6);
			if (text3 != null)
			{
				text3.ShowTextNew(ViewData.SubTitle);
			}
			LoopScrollView?.RefreshByData(ViewData.PhantomUniqueIdList);
		}
	}

	private PhantomConfirmMediumItemGrid CreateGridItem()
	{
		PhantomConfirmMediumItemGrid phantomConfirmMediumItemGrid = new PhantomConfirmMediumItemGrid();
		phantomConfirmMediumItemGrid.SetUseFixedAsync(bUseFixedAsync: true);
		return phantomConfirmMediumItemGrid;
	}

	private void OnClickLeft(int _)
	{
		ViewData?.OnLeft?.Invoke();
		CloseMe();
	}

	private void OnClickMiddle(int _)
	{
		ViewData?.OnMiddle?.Invoke();
		CloseMe();
	}

	private void OnClickRight(int _)
	{
		ViewData?.OnRight?.Invoke();
		CloseMe();
	}

	private void OnItemFuncValueChange(int changeId)
	{
		for (int i = 0; i < ViewData.PhantomUniqueIdList.Count; i++)
		{
			int num = ViewData.PhantomUniqueIdList[i];
			if (changeId == num)
			{
				LoopScrollView?.RefreshGridProxy(i);
				break;
			}
		}
	}

	private void OnItemFuncValueBatchChange(IReadOnlyList<int> uniqueIdList)
	{
		HashSet<int> hashSet = new HashSet<int>(uniqueIdList);
		for (int i = 0; i < ViewData.PhantomUniqueIdList.Count; i++)
		{
			int item = ViewData.PhantomUniqueIdList[i];
			if (hashSet.Contains(item))
			{
				LoopScrollView?.RefreshGridProxy(i);
			}
		}
	}
}
