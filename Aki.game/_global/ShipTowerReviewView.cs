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

public class ShipTowerReviewView : UiViewBase
{
	private static class EChildType
	{
		public const int LoopScrollRoot = 0;

		public const int BtnSure = 1;

		public const int ItemReview = 2;

		public const int TextLastReviewProgress = 3;

		public const int CanQuickPassTipText = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerReviewView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerReviewView shipTowerReviewView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					shipTowerReviewView.InitDataParam();
					UniTask val = ((UiPanelBase)shipTowerReviewView).OnBeforeStartAsync();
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
				UUILoopScrollViewComponent? loopScrollViewComponent = shipTowerReviewView.GetLoopScrollViewComponent(0);
				AActor owner = ((UActorComponent)shipTowerReviewView.GetItem(2)).GetOwner();
				shipTowerReviewView.ReviewLoopView = new LoopScrollView<ShipTowerReviewItem, ShipTowerReviewItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), shipTowerReviewView.CreateReviewItem, isAsync: true);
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

	private LoopScrollView<ShipTowerReviewItem, ShipTowerReviewItemData>? ReviewLoopView;

	public new ShipTowerReviewViewParams? OpenParam => base.OpenParam as ShipTowerReviewViewParams;

	public ShipTowerReviewView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUILoopScrollViewComponent)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(CloseSelf)) };
	}

	private void InitDataParam()
	{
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

	protected override void OnBeforeShow()
	{
		UpdateData();
	}

	protected override void OnBeforeDestroy()
	{
		OpenParam?.Promise?.SetResult(true);
	}

	private ShipTowerReviewItem CreateReviewItem()
	{
		return new ShipTowerReviewItem();
	}

	public void UpdateData()
	{
		List<ShipTowerReviewItemData> reviewList = ShipTowerModel.Instance.ReviewList;
		ReviewLoopView?.RefreshByData(reviewList);
		bool uIActive = false;
		foreach (ShipTowerReviewItemData item in reviewList)
		{
			if (item.IsQuickPass)
			{
				uIActive = true;
				break;
			}
		}
		UUIText? text = GetText(4);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(uIActive);
		}
		List<int> reviewProgressList = ShipTowerModel.Instance.ReviewProgressList;
		string textStringId = "GhostShipLastReview_Text";
		UUIText text2 = GetText(3);
		if (reviewProgressList.Count >= 2)
		{
			LguiUtil.Instance.SetLocalTextNew(text2, textStringId, new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				reviewProgressList[0],
				reviewProgressList[1]
			}));
		}
	}
}
