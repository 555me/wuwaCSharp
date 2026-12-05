using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Morale;

public class MoraleScoreProgressPanel : UiPanelBase
{
	private class EChildType
	{
		public const int TxtSumScoreProgress = 0;

		public const int TxtSumProgressTitle = 1;

		public const int LayoutPercent = 2;

		public const int ItemPercent = 3;

		public const int LayoutReward = 4;

		public const int ItemReward = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleScoreProgressPanel _003C_003E4__this;

		public UUIItem item;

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
			MoraleScoreProgressPanel moraleScoreProgressPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = moraleScoreProgressPanel.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__3>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleScoreProgressPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleScoreProgressPanel moraleScoreProgressPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiPanelBase)moraleScoreProgressPanel).OnBeforeStartAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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
				UUILayoutBase layoutBase = moraleScoreProgressPanel.GetLayoutBase(2);
				UUIItem? item = moraleScoreProgressPanel.GetItem(3);
				AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
				AUIBaseActor gridActor = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
				moraleScoreProgressPanel.RewardPercentLayout = new GenericLayout<MoraleScoreProgressPercentItem, MoraleProgressRewardData>(layoutBase, moraleScoreProgressPanel.CreatePercentItem, gridActor);
				UUILayoutBase layoutBase2 = moraleScoreProgressPanel.GetLayoutBase(4);
				UUIItem? item2 = moraleScoreProgressPanel.GetItem(5);
				AActor obj2 = ((item2 != null) ? ((UActorComponent)item2).GetOwner() : null);
				AUIBaseActor gridActor2 = (AUIBaseActor)(object)((obj2 is AUIBaseActor) ? obj2 : null);
				moraleScoreProgressPanel.RewardRewardLayout = new GenericLayout<MoraleScoreProgressRewardItem, MoraleProgressRewardData>(layoutBase2, moraleScoreProgressPanel.CreateRewardItem, gridActor2);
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

	public GenericLayout<MoraleScoreProgressPercentItem, MoraleProgressRewardData>? RewardPercentLayout;

	public GenericLayout<MoraleScoreProgressRewardItem, MoraleProgressRewardData>? RewardRewardLayout;

	[AsyncStateMachine(typeof(_003CInit_003Ed__3))]
	public UniTask Init(UUIItem item)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUILayoutBase)),
			(3, typeof(UUIItem)),
			(4, typeof(UUILayoutBase)),
			(5, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void UpdateData()
	{
		UpdateDataExcludeReward();
		RewardRewardLayout?.RefreshByData(MoraleModel.Instance.ProgressRewardList);
	}

	public void UpdateDataExcludeReward()
	{
		MoraleModel instance = MoraleModel.Instance;
		RewardPercentLayout?.RefreshByData(instance.ProgressRewardList, UpdatePercentHandle);
		RewardPercentLayout?.BindLateUpdate((float _) =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Expected Obj, but got Unknown
			TimerSystem.Instance.Next((TTimerAction)TimerUpdatePercentHandle, (Stat)null, (string)null);
			RewardPercentLayout?.UnBindLateUpdate();
		});
		int currentProgressScore = instance.GetCurrentProgressScore();
		int progressTotalScore = instance.GetProgressTotalScore();
		UUIText text = GetText(0);
		string textStringId = "Morale_title_17";
		LguiUtil.Instance.SetLocalTextNew(text, textStringId, new _003C_003Ez__ReadOnlyArray<object>(new object[2] { currentProgressScore, progressTotalScore }));
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.ShowTextNew("Morale_title_1");
		}
	}

	protected void TimerUpdatePercentHandle(float _)
	{
		UpdatePercentHandle();
	}

	protected void UpdatePercentHandle()
	{
		List<MoraleScoreProgressPercentItem> list = RewardPercentLayout?.GetLayoutItemList();
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				list[i].UpdatePercentHandle();
			}
		}
	}

	private MoraleScoreProgressPercentItem CreatePercentItem()
	{
		return new MoraleScoreProgressPercentItem();
	}

	private MoraleScoreProgressRewardItem CreateRewardItem()
	{
		return new MoraleScoreProgressRewardItem
		{
			ClickCallBack = OnClickRewardItem
		};
	}

	private void OnClickRewardItem(MoraleProgressRewardData data)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (data.IsCanReceived)
		{
			MoraleModel.Instance.RequestProgressReward(data.Id, isAll: true);
		}
		else
		{
			ItemController.Instance.OpenItemTipsByItemId(data.ItemId);
		}
	}
}
