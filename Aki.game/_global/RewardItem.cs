using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RewardItem : UiPanelBase
{
	private static class ERewardItem
	{
		public const int Icon = 0;

		public const int LastValue = 1;

		public const int ChangeValue = 2;

		public const int CurrentValue = 3;

		public const int RatioItem = 4;

		public const int Ratio = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RewardItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RewardItem rewardItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					rewardItem.SequencePlayer = new LevelSequencePlayer(rewardItem.RootItem);
					UniTask val = rewardItem.SetItemIconAsync(rewardItem.GetTexture(0), rewardItem.ItemId);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val2, ref this);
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
	private struct _003CPlayAddAnimAndTween_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RewardItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RewardItem rewardItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = rewardItem.SequencePlayer.PlaySequenceAsync("Addition01", new CustomPromise<bool>());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAddAnimAndTween_003Ed__19>(ref val2, ref this);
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
				if (!rewardItem.IsDestroyOrDestroying)
				{
					if (rewardItem.CurrentValue == rewardItem.BaseValue)
					{
						rewardItem.ExpTweener = ULTweenBPLibrary.IntTo((UObject)(object)GlobalData.World, rewardItem.CurrentValueDelegate, rewardItem.LastValue, rewardItem.CurrentValue, 1f, 0f, (LTweenEase)5);
						rewardItem.ExpTweener.OnCompleteCallBack.Bind((Action)rewardItem.FinishCurrentValueAmount);
					}
					else
					{
						rewardItem.ExpTweener = ULTweenBPLibrary.IntTo((UObject)(object)GlobalData.World, rewardItem.CurrentValueDelegate, rewardItem.LastValue, rewardItem.BaseValue, 1f, 0f, (LTweenEase)5);
						rewardItem.ExpTweener.OnCompleteCallBack.Bind((Action)rewardItem.PlaySecondTween);
					}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowAddValue_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RewardItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RewardItem rewardItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIText? text = rewardItem.GetText(2);
					if (text != null)
					{
						((UUIItem)text).SetUIActive(true);
					}
					UUIText? text2 = rewardItem.GetText(2);
					if (text2 != null)
					{
						text2.SetText("+" + rewardItem.BaseValue, true);
					}
					UniTask val = rewardItem.PlayAddAnimAndTween();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowAddValue_003Ed__18>(ref val2, ref this);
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

	private readonly int LastValue;

	private int BaseValue;

	private int CurrentValue;

	protected FLTweenIntSetterDynamic? CurrentValueDelegate;

	protected ULTweener? ExpTweener;

	private LevelSequencePlayer? SequencePlayer;

	private const int TWEEN_TIME = 1;

	protected int ItemId { get; }

	public RewardItem(int itemId)
	{
		ItemId = itemId;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(true);
		}
		UUIText? text2 = GetText(2);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(false);
		}
		UUIText? text3 = GetText(3);
		if (text3 != null)
		{
			((UUIItem)text3).SetUIActive(false);
		}
		ShowRatio(isNeedRatio: false);
		CurrentValueDelegate = DelegateUtils.ToManualReleaseDelegate<FLTweenIntSetterDynamic>((Delegate)new Action<int>(PlayCurrentValueAmount));
	}

	protected override void OnBeforeDestroy()
	{
		KillExpTweener();
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<int>(PlayCurrentValueAmount));
		CurrentValueDelegate = null;
		SequencePlayer?.Clear();
	}

	protected void KillExpTweener()
	{
		if (ExpTweener != null)
		{
			ExpTweener.Kill(false);
			ExpTweener = null;
		}
	}

	private void ShowLastValue()
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(LastValue.ToString(), true);
		}
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			text2.SetText(CurrentValue.ToString(), true);
		}
	}

	[AsyncStateMachine(typeof(_003CShowAddValue_003Ed__18))]
	public UniTask ShowAddValue()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CShowAddValue_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowAddValue_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayAddAnimAndTween_003Ed__19))]
	private UniTask PlayAddAnimAndTween()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayAddAnimAndTween_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayAddAnimAndTween_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ShowRatio(bool isNeedRatio)
	{
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(isNeedRatio);
		}
		if (isNeedRatio)
		{
			DelegationResultData resultData = MoonChasingBusinessModel.Instance.GetResultData();
			UUIText? text = GetText(5);
			if (text != null)
			{
				text.SetText(resultData.Ratio + "%", true);
			}
		}
	}

	private void PlayCurrentValueAmount(int value)
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(value.ToString(), true);
		}
	}

	private void PlaySecondTween()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		KillExpTweener();
		AudioSystem.Instance.PostEvent("play_ui_figure_up_2");
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(SequencePlayer.PlaySequenceAsync("Add", new CustomPromise<bool>()), (Action)(() =>
		{
			if (!IsDestroyOrDestroying)
			{
				ExpTweener = ULTweenBPLibrary.IntTo((UObject)(object)GlobalData.World, CurrentValueDelegate, BaseValue, CurrentValue, 1f, 0f, (LTweenEase)5);
				ExpTweener.OnCompleteCallBack.Bind((Action)FinishCurrentValueAmount);
			}
		})));
	}

	private void FinishCurrentValueAmount()
	{
		KillExpTweener();
		UUIText? text = GetText(3);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(true);
		}
		UUIText? text2 = GetText(2);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(false);
		}
		SequencePlayer?.PlayLevelSequenceByName("Addition02");
	}

	public void UpdateItem(int addValue, int baseValue, bool isNeedRatio)
	{
		CurrentValue = addValue;
		BaseValue = baseValue;
		ShowLastValue();
		ShowRatio(isNeedRatio);
	}
}
