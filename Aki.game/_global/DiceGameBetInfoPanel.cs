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

internal sealed class DiceGameBetInfoPanel : UiPanelBase
{
	private enum EComponents
	{
		PortraitTexture,
		PlayerNameText,
		WinnerText,
		CurrencyAmountText,
		EmoteRoot,
		EmoteTexture,
		UnusedDecorationRoot,
		UnusedCurrencyTexture,
		CurrencyIconTexture,
		WinnerRoot,
		RankRoot
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass12_0
	{
		public int generation;

		public DiceGameBetInfoPanel _003C_003E4__this;

		public UUIText amountText;

		public long before;

		public long delta;

		internal bool _003CAnimateAmountAsync_003Eb__0()
		{
			if (generation == _003C_003E4__this.Generation)
			{
				return !_003C_003E4__this.IsDestroyOrDestroying;
			}
			return false;
		}

		internal void _003CAnimateAmountAsync_003Eb__1(float t)
		{
			double num = (0.0 - (Math.Cos(Math.PI * (double)t) - 1.0)) / 2.0;
			amountText.SetText((before + (long)Math.Round((double)delta * num)).ToString(), true);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAnimateAmountAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int generation;

		public DiceGameBetInfoPanel _003C_003E4__this;

		public long before;

		public long delta;

		private _003C_003Ec__DisplayClass12_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBetInfoPanel diceGameBetInfoPanel = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass12_0();
					_003C_003E8__1.generation = generation;
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.before = before;
					_003C_003E8__1.delta = delta;
					_003C_003E8__1.amountText = diceGameBetInfoPanel.GetText(3);
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = DiceGameUtil.PlayTweenAnimAsync(300, () => _003C_003E8__1.generation == _003C_003E8__1._003C_003E4__this.Generation && !_003C_003E8__1._003C_003E4__this.IsDestroyOrDestroying, (float t) =>
						{
							double num2 = (0.0 - (Math.Cos(Math.PI * (double)t) - 1.0)) / 2.0;
							_003C_003E8__1.amountText.SetText((_003C_003E8__1.before + (long)Math.Round((double)_003C_003E8__1.delta * num2)).ToString(), true);
						}, linear: true, TimerSystem.GameplayTimeInstance);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAnimateAmountAsync_003Ed__12>(ref val2, ref this);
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
				catch (OperationCanceledException)
				{
					goto end_IL_000e;
				}
				_003C_003E8__1.amountText.SetText($"{_003C_003E8__1.before + _003C_003E8__1.delta} ({diceGameBetInfoPanel.FormatAmount(_003C_003E8__1.delta)})", true);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBetInfoPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBetInfoPanel diceGameBetInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					diceGameBetInfoPanel.Rank = new DiceGameEntryRankPanel();
					UniTask val = diceGameBetInfoPanel.Rank.CreateByActorAsync(((UActorComponent)diceGameBetInfoPanel.GetItem(10)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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

	private DiceGameEntryRankPanel? Rank;

	private int Generation;

	private long BeforeAmount;

	private long DeltaAmount;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal void Refresh(bool self, long beforeAmount, long delta, bool isWinner)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		Generation++;
		BeforeAmount = beforeAmount;
		DeltaAmount = delta;
		DiceGameEntryContext current = DiceGameEntryState.Current;
		string text;
		string path;
		int num;
		if (self)
		{
			text = FunctionModel.Instance.GetPlayerName() ?? string.Empty;
			path = DiceGameUtil.GetPlayerPortrait(current?.ActivityId ?? 0);
			num = current?.RankLevel ?? 0;
		}
		else
		{
			Nullable npc = DiceGameConfig.Instance.GetNpc(current?.NpcId ?? 0);
			text = DiceGameEntryController.GetNpcName(current?.NpcId ?? 0);
			object obj;
			if (!npc.HasValue)
			{
				obj = null;
			}
			else
			{
				DiceGameNpc valueOrDefault = npc.GetValueOrDefault();
				obj = valueOrDefault.NpcPose;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			path = (string)obj;
			num = current?.NpcRankLevel ?? 0;
		}
		GetText(1).SetText(text, true);
		UUIText? text2 = GetText(3);
		text2.SetText(beforeAmount.ToString(), true);
		((UUIItem)text2).SetColor(FColor.FromHex((self && delta < 0) ? "F36B6B" : "FFFFFF"));
		UUITexture texture = GetTexture(0);
		bool flag = DiceGamePresentationConfig.IsValidAssetPath(path);
		((UUIItem)texture).SetUIActive(flag);
		if (flag)
		{
			SetTextureByPath(path, texture);
		}
		string rewardItemIcon = DiceGameUtil.GetRewardItemIcon(current?.CostItemId ?? 0);
		UUITexture texture2 = GetTexture(8);
		bool flag2 = DiceGamePresentationConfig.IsValidAssetPath(rewardItemIcon);
		((UUIItem)texture2).SetUIActive(flag2);
		if (flag2)
		{
			SetTextureByPath(rewardItemIcon, texture2);
		}
		((ULGUIBehaviour)GetHorizontalLayout(9)).RootUIComp.Get().SetUIActive(isWinner);
		Rank.SetActive(current != null && num > 0);
		if (current != null && num > 0)
		{
			Rank.Refresh(current.ActivityId, num, useSmallIcon: false, showStars: true, showRankEffect: true);
		}
	}

	internal UniTask PlayAmountAsync()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return AnimateAmountAsync(BeforeAmount, DeltaAmount, Generation);
	}

	protected override void OnBeforeHide()
	{
		Generation++;
	}

	protected override void OnBeforeDestroy()
	{
		Generation++;
	}

	private string FormatAmount(long delta)
	{
		if (delta > 0)
		{
			return $"+{delta}";
		}
		return delta.ToString();
	}

	[AsyncStateMachine(typeof(_003CAnimateAmountAsync_003Ed__12))]
	private UniTask AnimateAmountAsync(long before, long delta, int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CAnimateAmountAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.before = before;
		obj.delta = delta;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAnimateAmountAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
