using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BabelTowerBuffSelectView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EComponentDefine
	{
		public const int CaptionItem = 0;

		public const int LoopScrollView = 1;

		public const int LoopScrollItem = 2;

		public const int ConfirmBtn = 3;

		public const int EmptyItem = 4;

		public const int NotEmptyItem = 5;

		public const int BuffNameText = 6;

		public const int InfoTitleText = 7;

		public const int DesText = 8;

		public const int LevelLayout = 9;

		public const int LevelItem = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BabelTowerBuffSelectView _003C_003E4__this;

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
			BabelTowerBuffSelectView babelTowerBuffSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					babelTowerBuffSelectView.CaptionItem = new PopupCaptionItem();
					UniTask val = babelTowerBuffSelectView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)babelTowerBuffSelectView.GetItem(0)).GetOwner());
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
				babelTowerBuffSelectView.CaptionItem.SetCloseCallBack(babelTowerBuffSelectView.CloseSelf);
				UUILoopScrollViewComponent? loopScrollViewComponent = babelTowerBuffSelectView.GetLoopScrollViewComponent(1);
				AActor owner = ((UActorComponent)babelTowerBuffSelectView.GetItem(2)).GetOwner();
				babelTowerBuffSelectView.LoopScrollView = new LoopScrollView<BabelTowerBuffSelectItem, IBabelTowerBuffInfo>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), babelTowerBuffSelectView.InitItem);
				babelTowerBuffSelectView.LevelLayout = new GenericLayout<BabelTowerBuffSelectViewLevelItem, IBabelTowerBuffSelectViewLevelItemData>((UUILayoutBase)(object)babelTowerBuffSelectView.GetVerticalLayout(9), babelTowerBuffSelectView.InitLevelItem);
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

	private LoopScrollView<BabelTowerBuffSelectItem, IBabelTowerBuffInfo>? LoopScrollView;

	private GenericLayout<BabelTowerBuffSelectViewLevelItem, IBabelTowerBuffSelectViewLevelItemData>? LevelLayout;

	private IBabelTowerBuffSelectViewInfo? BabelTowerBuffSelectViewInfo;

	private readonly List<BabelTowerBuffSelectItem> BuffItemList = new List<BabelTowerBuffSelectItem>();

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickConfirmBtn));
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
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		BabelTowerBuffSelectViewInfo = OpenParam as IBabelTowerBuffSelectViewInfo;
		GetItem(4).SetUIActive(true);
		GetItem(5).SetUIActive(false);
		BabelTowerBuffSelectViewInfo.AllBuffList.Sort((IBabelTowerBuffInfo a, IBabelTowerBuffInfo b) =>
		{
			bool flag = !a.IsRecommend;
			int num = ((!b.IsRecommend) ? 1 : 0);
			return (flag ? 1 : 0) - num;
		});
		LoopScrollView?.RefreshByData(BabelTowerBuffSelectViewInfo.AllBuffList, keepContentPosition: false, () =>
		{
			List<int> list = BabelTowerBuffSelectViewInfo?.CurrentSelectBuffList ?? new List<int>();
			foreach (BabelTowerBuffSelectItem buffItem in BuffItemList)
			{
				if (list.Contains(buffItem.BuffId))
				{
					buffItem.SetToggleState((EToggleState)1);
				}
				else
				{
					buffItem.SetToggleState((EToggleState)0);
				}
			}
		});
		if (BabelTowerBuffSelectViewInfo.ShowBuffId > 0)
		{
			RefreshView(BabelTowerBuffSelectViewInfo.ShowBuffId);
		}
		UActorComponent componentByClass = ((AActor)((UUIScrollViewComponent)GetLoopScrollViewComponent(1)).Content.Get()).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
		UActorComponent obj = ((componentByClass is UUIInturnAnimController) ? componentByClass : null);
		if (obj != null)
		{
			((UUIInturnAnimController)obj).Play("", -1, false);
		}
	}

	private void RefreshView(int buffId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		GetItem(4).SetUIActive(false);
		GetItem(5).SetUIActive(true);
		BabelTowerBuff babelTowerBuff = BabelTowerConfig.Instance.GetBabelTowerBuff(buffId);
		LguiUtil.Instance.SetLocalTextNew(GetText(6), babelTowerBuff.NameText);
		LguiUtil.Instance.SetLocalTextNew(GetText(8), babelTowerBuff.DesText);
		List<IBabelTowerBuffSelectViewLevelItemData> list = new List<IBabelTowerBuffSelectViewLevelItemData>();
		EBabelTowerBuffState buffState = GetBuffState(buffId);
		for (int i = 0; i < babelTowerBuff.DifficultPreLevelLength; i++)
		{
			int levelId = babelTowerBuff.DifficultPreLevel(i);
			list.Add(new BabelTowerBuffSelectViewLevelItemData
			{
				LevelId = levelId,
				BuffId = buffId,
				State = buffState
			});
		}
		switch (buffState)
		{
		case EBabelTowerBuffState.Use:
			((UUIItem)GetText(7)).SetUIActive(false);
			break;
		case EBabelTowerBuffState.Lock:
			((UUIItem)GetText(7)).SetUIActive(true);
			break;
		case EBabelTowerBuffState.Normal:
		{
			int difficultPreLevelLength = babelTowerBuff.DifficultPreLevelLength;
			((UUIItem)GetText(7)).SetUIActive(difficultPreLevelLength > 0);
			break;
		}
		}
		LevelLayout?.RefreshByData(list);
	}

	private void OnClickConfirmBtn()
	{
		foreach (int currentSelectBuff in BabelTowerBuffSelectViewInfo.CurrentSelectBuffList)
		{
			EBabelTowerBuffState buffState = GetBuffState(currentSelectBuff);
			if (buffState == EBabelTowerBuffState.Use || buffState == EBabelTowerBuffState.Lock)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("BabelTowerBuffCannotChose");
				RefreshView(currentSelectBuff);
				return;
			}
		}
		BabelTowerBuffSelectViewInfo?.OnConfirmCallBack?.Invoke(BabelTowerBuffSelectViewInfo?.CurrentSelectBuffList ?? new List<int>());
		CloseMe();
	}

	private BabelTowerBuffSelectItem InitItem()
	{
		BabelTowerBuffSelectItem babelTowerBuffSelectItem = new BabelTowerBuffSelectItem();
		babelTowerBuffSelectItem.CanClickCallBack = CanClickItem;
		babelTowerBuffSelectItem.OnClickToggleCallBack = OnClickBuffItem;
		babelTowerBuffSelectItem.OnCancelClickToggleCallBack = OnCancelClickBuffItem;
		BuffItemList.Add(babelTowerBuffSelectItem);
		return babelTowerBuffSelectItem;
	}

	private BabelTowerBuffSelectViewLevelItem InitLevelItem()
	{
		return new BabelTowerBuffSelectViewLevelItem();
	}

	private bool CanClickItem(int buffId)
	{
		if (BabelTowerBuffSelectViewInfo.MaxSelectBuffCount == 1)
		{
			return true;
		}
		if (BabelTowerBuffSelectViewInfo.CurrentSelectBuffList.Count >= BabelTowerBuffSelectViewInfo.MaxSelectBuffCount)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("BabelTowerBuffMax");
			RefreshView(buffId);
			return false;
		}
		return true;
	}

	private void OnClickBuffItem(int buffId)
	{
		IBabelTowerBuffSelectViewInfo? babelTowerBuffSelectViewInfo = BabelTowerBuffSelectViewInfo;
		if (babelTowerBuffSelectViewInfo != null && babelTowerBuffSelectViewInfo.MaxSelectBuffCount == 1)
		{
			int count = BabelTowerBuffSelectViewInfo.AllBuffList.Count;
			for (int i = 0; i < count; i++)
			{
				BabelTowerBuffSelectItem? babelTowerBuffSelectItem = LoopScrollView?.UnsafeGetGridProxy(i);
				if (babelTowerBuffSelectItem == null || babelTowerBuffSelectItem.BuffId != buffId)
				{
					LoopScrollView?.UnsafeGetGridProxy(i).SetToggleState((EToggleState)0);
				}
			}
			BabelTowerBuffSelectViewInfo.CurrentSelectBuffList.Clear();
		}
		BabelTowerBuffSelectViewInfo?.CurrentSelectBuffList.Add(buffId);
		RefreshView(buffId);
	}

	private void OnCancelClickBuffItem(int buffId)
	{
		List<int> list = BabelTowerBuffSelectViewInfo?.CurrentSelectBuffList;
		if ((list?.Count ?? 0) > 0)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] == buffId)
				{
					BabelTowerBuffSelectViewInfo?.CurrentSelectBuffList.RemoveAt(i);
					break;
				}
			}
		}
		RefreshView(buffId);
	}

	private EBabelTowerBuffState GetBuffState(int buffId)
	{
		foreach (IBabelTowerBuffInfo allBuff in BabelTowerBuffSelectViewInfo.AllBuffList)
		{
			if (allBuff.Id == buffId)
			{
				return allBuff.State;
			}
		}
		return EBabelTowerBuffState.Normal;
	}

	private void BabelTowerRefreshLevelInfo()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(BabelTowerBuffSelectViewInfo.LevelId);
		bool isDifficult = babelTowerLevelConfig.IsDifficult;
		List<IBabelTowerBuffInfo> list = new List<IBabelTowerBuffInfo>();
		BabelTowerData babelTowerData = BabelTowerController.Instance.GetBabelTowerData();
		for (int i = 0; i < babelTowerLevelConfig.OptionalBabelBuffLength; i++)
		{
			int num = babelTowerLevelConfig.OptionalBabelBuff(i);
			EBabelTowerBuffState state = EBabelTowerBuffState.Normal;
			if (isDifficult)
			{
				if (babelTowerData.GetBuffIsLock(num))
				{
					state = EBabelTowerBuffState.Lock;
				}
				else
				{
					int buffIsUse = babelTowerData.GetBuffIsUse(num);
					if (buffIsUse > 0 && buffIsUse != BabelTowerBuffSelectViewInfo.LevelId)
					{
						state = EBabelTowerBuffState.Use;
					}
				}
			}
			bool isRecommend = false;
			for (int j = 0; j < babelTowerLevelConfig.RecommendBuffLength; j++)
			{
				if (babelTowerLevelConfig.RecommendBuff(j) == num)
				{
					isRecommend = true;
					break;
				}
			}
			list.Add(new BabelTowerBuffInfo
			{
				Id = num,
				State = state,
				LevelId = BabelTowerBuffSelectViewInfo.LevelId,
				IsRecommend = isRecommend
			});
		}
		BabelTowerBuffSelectViewInfo.AllBuffList = list;
		foreach (BabelTowerBuffSelectItem buffItem in BuffItemList)
		{
			EBabelTowerBuffState buffState = GetBuffState(buffItem.BuffId);
			buffItem.RefreshState(buffState);
		}
		foreach (BabelTowerBuffSelectViewLevelItem layoutItem in LevelLayout.GetLayoutItemList())
		{
			layoutItem.RefreshState(EBabelTowerBuffState.Normal);
		}
		if (!isDifficult)
		{
			return;
		}
		foreach (IBabelTowerBuffInfo allBuff in BabelTowerBuffSelectViewInfo.AllBuffList)
		{
			if (babelTowerData.GetBuffIsLock(allBuff.Id))
			{
				allBuff.State = EBabelTowerBuffState.Lock;
				continue;
			}
			int buffIsUse2 = babelTowerData.GetBuffIsUse(allBuff.Id);
			if (buffIsUse2 > 0 && buffIsUse2 != BabelTowerBuffSelectViewInfo.LevelId)
			{
				allBuff.State = EBabelTowerBuffState.Use;
			}
			else
			{
				allBuff.State = EBabelTowerBuffState.Normal;
			}
		}
	}
}
