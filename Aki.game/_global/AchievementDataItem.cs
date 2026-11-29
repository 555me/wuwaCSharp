using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class AchievementDataItem : GridProxyAbstract<AchievementData>
{
	private enum EComponents
	{
		Toggle,
		RedDot,
		ReceiveBtn,
		AchieveStateText,
		CompleteItem,
		AchieveTitle,
		AchieveDesc,
		AchieveProgress,
		CommonGridItem,
		StarPos
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AchievementDataItem _003C_003E4__this;

		public UUIItem item;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AchievementDataItem achievementDataItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = achievementDataItem.CreateByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__17>(ref val2, ref this);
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

	private AchievementGridItem? AchievementGridItem;

	private static readonly int MaxStarCount = 3;

	public new ScrollViewDelegate<IGridProxy<AchievementData>, AchievementData>? ScrollViewDelegate { get; set; }

	public new int GridIndex { get; set; }

	public new int DisplayIndex { get; set; }

	[AsyncStateMachine(typeof(_003CInit_003Ed__17))]
	public UniTask Init(UUIItem item)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIText));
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
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		if (AchievementGridItem == null)
		{
			AchievementGridItem = new AchievementGridItem();
			AchievementGridItem.Initialize(((UActorComponent)GetItem(8)).GetOwner());
		}
		AchievementGridItem.SetActive(visibility: false);
		AddEventListener();
	}

	public override void Refresh(AchievementData data, bool isSelected, int gridIndex)
	{
		RefreshUi(data);
	}

	public void RefreshUi(AchievementData data)
	{
		if (data == null)
		{
			Log.Instance.Error((ELogModule)191, (ELogAuthor)59, "AchievementDataItem Data为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		AchievementData = data;
		int? currentProgress = data.GetCurrentProgress();
		int? maxProgress = data.GetMaxProgress();
		EAchievementStateEnum finishState = data.GetFinishState();
		UUIText text = GetText(5);
		UUIText text2 = GetText(6);
		UUIText text3 = GetText(3);
		if (AchievementModel.Instance.AchievementSearchState)
		{
			string currentSearchText = AchievementModel.Instance.CurrentSearchText;
			text.SetText(data.GetReplaceTitle(currentSearchText), true);
			text2.SetText(data.GetReplaceDesc(currentSearchText), true);
		}
		else
		{
			text.SetText(data.GetTitle(), true);
			text2.SetText(data.GetDesc(), true);
		}
		LguiUtil.Instance.SetLocalText(GetText(7), "CollectProgress", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { currentProgress, maxProgress }));
		SetButtonUiActive(2, finishState == EAchievementStateEnum.CanGetReward);
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(data.RedPoint());
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(finishState == EAchievementStateEnum.HaveGetReward);
		}
		switch (finishState)
		{
		case EAchievementStateEnum.UnFinished:
			if (text3 != null)
			{
				((UUIItem)text3).SetUIActive(true);
			}
			LguiUtil.Instance.SetLocalTextNew(text3, "Text_Doing_Text");
			break;
		case EAchievementStateEnum.CanGetReward:
			if (text3 != null)
			{
				((UUIItem)text3).SetUIActive(false);
			}
			break;
		default:
		{
			if (text3 != null)
			{
				((UUIItem)text3).SetUIActive(true);
			}
			DateTime localDateTime = DateTimeOffset.FromUnixTimeMilliseconds(data.GetFinishTime().Value * TimeUtil.Instance.InverseMillisecond).LocalDateTime;
			string text4 = TimeUtil.Instance.DateFormat4(localDateTime);
			if (text3 != null)
			{
				text3.SetText(text4, true);
			}
			break;
		}
		}
		List<TItem> rewards = data.GetRewards();
		if (rewards.Count > 0)
		{
			RefreshRewardItem(rewards[0]);
		}
		RefreshStar();
	}

	public void ClearItem()
	{
		Destroy();
	}

	public AUIBaseActor GetUsingItem(AchievementData data)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		return (AUIBaseActor)((UActorComponent)GetRootItem()).GetOwner();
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
		if (AchievementData != null && id == AchievementData.GetId() && (AchievementData.IfSingleAchievement() || (!AchievementData.IfSingleAchievement() && AchievementData.GetNextLink() == 0)))
		{
			RefreshUi(AchievementData);
		}
	}

	private void OnClickButton()
	{
		AchievementController.Instance.RequestGetAchievementReward(isGroup: false, AchievementData.GetId());
	}

	private void RefreshStar()
	{
		if (StarItem != null)
		{
			StarItem.Destroy();
			StarItem = null;
		}
		int count = (AchievementData.IfSingleAchievement() ? AchievementData.GetAchievementShowStar() : MaxStarCount);
		StarItem = new AchievementStarItem(count, AchievementData, GetItem(9));
	}

	private void RefreshRewardItem(TItem data)
	{
		AchievementGridItem.SetActive(visibility: true);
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
		}
		if (AchievementGridItem != null)
		{
			AchievementGridItem.Destroy();
		}
		if (AchievementData != null)
		{
			AchievementData = null;
		}
		RemoveEventListener();
	}
}
