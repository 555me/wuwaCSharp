using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class AnniversaryCelebrationAwardSubView : ActivitySubViewBase
{
	private class EComponentDefine
	{
		public const int TimeItem = 0;

		public const int TimeText = 1;

		public const int AwardItemA = 2;

		public const int AwardItemB = 3;

		public const int TitleText = 4;

		public const int TipsText = 5;

		public const int ActivityLogoTexture = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AnniversaryCelebrationAwardSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AnniversaryCelebrationAwardSubView anniversaryCelebrationAwardSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					for (int i = 2; i <= 3; i++)
					{
						AwardPanel awardPanel = new AwardPanel();
						anniversaryCelebrationAwardSubView.AwardPanelArray.Add(awardPanel);
						list.Add(awardPanel.CreateThenShowByActorAsync(((UActorComponent)anniversaryCelebrationAwardSubView.GetItem(i)).GetOwner()));
					}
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

	protected ActivityTimePointRewardData? ActivityTimePointRewardData;

	private readonly List<AwardPanel> AwardPanelArray = new List<AwardPanel>();

	private const int AwardPanelBegin = 2;

	private const int AwardPanelEnd = 3;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnSetData()
	{
		ActivityTimePointRewardData = ActivityBaseData as ActivityTimePointRewardData;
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

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshCommonActivityRedDot);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshCommonActivityRedDot));
	}

	protected override void OnStart()
	{
		GetText(4).SetText(ActivityBaseData.GetTitle(), true);
		string activityLogo = CelebrationUtils.GetActivityLogo();
		SetTextureByPath(activityLogo, GetTexture(6));
		RefreshTimeTitle();
		RefreshRewardPanels();
		RefreshRewardState();
		ActivityTimePointRewardData.SaveClickRedDotState();
	}

	private void RefreshRewardPanels()
	{
		List<TimePointRewardData> rewardDataList = ActivityTimePointRewardData.GetRewardDataList();
		for (int i = 0; i < AwardPanelArray.Count; i++)
		{
			AwardPanel awardPanel = AwardPanelArray[i];
			TimePointRewardData data = rewardDataList[i];
			awardPanel.SetActivityId(ActivityTimePointRewardData.Id);
			awardPanel.Refresh(data);
		}
	}

	private string GetTipsTextId(int i)
	{
		if (i == 0)
		{
			return "Anniversary_WelfareTime_430";
		}
		return "Anniversary_WelfareTime_523";
	}

	private void RefreshRewardState()
	{
		List<TimePointRewardData> rewardDataList = ActivityTimePointRewardData.GetRewardDataList();
		for (int i = 0; i < AwardPanelArray.Count; i++)
		{
			AwardPanel awardPanel = AwardPanelArray[i];
			TimePointRewardData data = rewardDataList[i];
			awardPanel.RefreshState(data, GetTipsTextId(i));
		}
	}

	private void OnRefreshCommonActivityRedDot(int id)
	{
		if (ActivityBaseData.Id == id)
		{
			RefreshRewardPanels();
			RefreshRewardState();
		}
	}

	private void RefreshTimeTitle()
	{
		var (uIActive, text, _) = ActivityModel.Instance.GetTimeVisibleAndRemainTime(ActivityTimePointRewardData);
		GetText(1).SetText(text, true);
		GetItem(0).SetUIActive(uIActive);
	}

	protected override void OnTimer(float gap)
	{
		RefreshRewardState();
		RefreshTimeTitle();
	}
}
