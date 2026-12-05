using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class AchievementSearchContentItem : UiPanelBase
{
	private enum EComponents
	{
		Confirm,
		CommonGridItem,
		Title,
		Progress,
		Desc,
		StarPos,
		ProgressBox
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AchievementSearchContentItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AchievementSearchContentItem achievementSearchContentItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = achievementSearchContentItem.CreateByActorAsync(((UActorComponent)achievementSearchContentItem.SourceItem).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__8>(ref val2, ref this);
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

	private AchievementStarItem? StarItem;

	private AchievementData? AchievementData;

	private AchievementProgressItem? AchievementProgressItem;

	private AchievementGridItem? AchievementGridItem;

	private AchievementProgressConfirmItem? ConfirmItem;

	private static readonly int MaxStarCount = 3;

	private readonly UUIItem? SourceItem;

	public AchievementSearchContentItem(UUIItem uiItem)
	{
		SourceItem = uiItem;
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__8))]
	public UniTask Init()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public FVector2D GetItemSize(Vector2D vector)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		UUIItem rootItem = GetRootItem();
		vector.Set((double)rootItem.GetWidth(), (double)rootItem.GetHeight());
		return vector.ToUeVector2D(false);
	}

	public void ClearItem()
	{
		Destroy();
	}

	public AUIBaseActor GetUsingItem()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		return (AUIBaseActor)((UActorComponent)GetRootItem()).GetOwner();
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		AchievementProgressItem = new AchievementProgressItem(GetItem(6));
		AchievementProgressItem.SetActive(visibility: true);
		AchievementGridItem = new AchievementGridItem();
		AchievementGridItem.Initialize(((UActorComponent)GetItem(1)).GetOwner());
		ConfirmItem = new AchievementProgressConfirmItem(GetItem(0));
		ConfirmItem.SetClickCallback(OnClickButton);
		AddEventListener();
	}

	protected void AddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.OnAchievementDataWithIdNotify, OnAchievementDataWithIdNotify);
	}

	protected void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnAchievementDataWithIdNotify, (Delegate)new Action<int>(OnAchievementDataWithIdNotify));
	}

	private void OnAchievementDataWithIdNotify(int id)
	{
		if (!AchievementModel.Instance.AchievementSearchState && id == AchievementData?.GetId() && (AchievementData.IfSingleAchievement() || (!AchievementData.IfSingleAchievement() && AchievementData.GetNextLink() == 0)))
		{
			RefreshDesc();
			RefreshProgress();
			RefreshStar();
			RefreshRedPoint();
			RefreshReward();
			RefreshConfirmBtnState();
			RefreshAchievementProgressItem();
		}
	}

	private void OnClickButton()
	{
		AchievementController.Instance.RequestGetAchievementReward(isGroup: false, AchievementData.GetId());
	}

	public void Update(AchievementSearchData data)
	{
		AchievementData = data.AchievementData;
		RefreshTitle();
		RefreshDesc();
		RefreshProgress();
		RefreshStar();
		RefreshRedPoint();
		RefreshReward();
		RefreshConfirmBtnState();
		RefreshAchievementProgressItem();
	}

	private void RefreshTitle()
	{
		if (AchievementModel.Instance.AchievementSearchState)
		{
			GetText(2).SetText(AchievementData.GetReplaceTitle(AchievementModel.Instance.CurrentSearchText), true);
		}
		else
		{
			GetText(2).SetText(AchievementData.GetTitle(), true);
		}
	}

	private void RefreshDesc()
	{
		if (AchievementModel.Instance.AchievementSearchState)
		{
			GetText(4).SetText(AchievementData.GetReplaceDesc(AchievementModel.Instance.CurrentSearchText), true);
		}
		else
		{
			GetText(4).SetText(AchievementData.GetDesc(), true);
		}
	}

	private void RefreshProgress()
	{
		int? currentProgress = AchievementData.GetCurrentProgress();
		int? maxProgress = AchievementData.GetMaxProgress();
		LguiUtil.Instance.SetLocalText(GetText(3), "CollectProgress", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { currentProgress, maxProgress }));
	}

	private void RefreshStar()
	{
		if (StarItem != null)
		{
			StarItem.Destroy();
			StarItem = null;
		}
		int count = (AchievementData.IfSingleAchievement() ? AchievementData.GetAchievementShowStar() : MaxStarCount);
		StarItem = new AchievementStarItem(count, AchievementData, GetItem(5));
	}

	private void RefreshRedPoint()
	{
		ConfirmItem.RefreshRedPoint(AchievementData.RedPoint());
	}

	private void RefreshConfirmBtnState()
	{
		ConfirmItem.SetActive(AchievementData.GetFinishState() == EAchievementStateEnum.CanGetReward);
	}

	private void RefreshAchievementProgressItem()
	{
		AchievementProgressItem.RefreshState(AchievementData);
	}

	private void RefreshReward()
	{
		List<TItem> rewards = AchievementData.GetRewards();
		if (rewards.Count > 0)
		{
			RefreshRewardItem(rewards[0]);
		}
	}

	private void RefreshRewardItem(TItem data)
	{
		AchievementGridItemData achievementGridItemData = new AchievementGridItemData();
		achievementGridItemData.Data = data;
		achievementGridItemData.GetRewardState = AchievementData.GetFinishState() == EAchievementStateEnum.HaveGetReward;
		AchievementGridItem.Refresh(achievementGridItemData, isSelected: false, 0);
	}

	protected override void OnBeforeDestroy()
	{
		if (StarItem != null)
		{
			StarItem.Destroy();
			StarItem = null;
		}
		RemoveEventListener();
	}
}
