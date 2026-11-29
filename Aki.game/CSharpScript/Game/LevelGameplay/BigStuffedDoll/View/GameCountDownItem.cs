using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.BigStuffedDoll.View;

public class GameCountDownItem : UiPanelBase
{
	private class EViewComponent
	{
		public const int TitleText = 0;

		public const int TimeText = 1;

		public const int RedBar = 2;

		public const int BlueBar = 3;

		public const int TextAddTime = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CStartCountDown_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public float time;

		public GameCountDownItem _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GameCountDownItem gameCountDownItem = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0091;
				}
				if (time != 0f)
				{
					gameCountDownItem.EnableCountDown = true;
					gameCountDownItem.RemainTime = time;
					val = gameCountDownItem.ShowAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CStartCountDown_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_0091;
				}
				gameCountDownItem.EnableCountDown = false;
				goto end_IL_000e;
				IL_0091:
				val.GetResult();
				gameCountDownItem.UpdateCountDown(time);
				end_IL_000e:;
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

	private const int ONE_HUNDRED = 100;

	private bool EnableCountDown;

	private float RemainTime;

	private string Millisecond = "";

	private string MinuteText = "";

	private string SecondText = "";

	private Nullable WhiteColor;

	protected LevelSequencePlayer? LevelSequencePlayer;

	private UUIText? TitleText;

	private UUIText? TimeText;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUINiagara));
		num2++;
		span[num2] = (3, typeof(UUINiagara));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		base.OnStart();
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		TitleText = GetText(0);
		TimeText = GetText(1);
		WhiteColor = FColor.FromHex("FFFFFFFF");
	}

	[AsyncStateMachine(typeof(_003CStartCountDown_003Ed__13))]
	public UniTask StartCountDown(float time)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CStartCountDown_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.time = time;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartCountDown_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnTick(float delta)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		if (BigStuffedDollModel.Instance.GetGameStage() != EGameStage.GamePlaying || !EnableCountDown)
		{
			return;
		}
		RemainTime -= delta / 1000f;
		if (RemainTime <= 10f)
		{
			if (LevelSequencePlayer.GetCurrentSequence() != "Loop")
			{
				LevelSequencePlayer.PlayLevelSequenceByName("Loop");
			}
		}
		else
		{
			if (LevelSequencePlayer.GetCurrentSequence() == "Loop")
			{
				LevelSequencePlayer.StopCurrentSequence();
			}
			UUIText? titleText = TitleText;
			if (titleText != null)
			{
				((UUIItem)titleText).SetColor(WhiteColor.Value);
			}
			UUIText? timeText = TimeText;
			if (timeText != null)
			{
				((UUIItem)timeText).SetColor(WhiteColor.Value);
			}
			UUIText? titleText2 = TitleText;
			if (titleText2 != null)
			{
				((UUIItem)titleText2).SetUIItemScale(Vector.OneVector);
			}
			UUIText? timeText2 = TimeText;
			if (timeText2 != null)
			{
				((UUIItem)timeText2).SetUIItemScale(Vector.OneVector);
			}
		}
		UpdateCountDown(RemainTime);
	}

	public void UpdateCountDown(float remainTime)
	{
		if (remainTime <= 0f)
		{
			((UUIItem)GetUiNiagara(2)).SetUIActive(false);
			((UUIItem)GetUiNiagara(3)).SetUIActive(false);
			UUIText? timeText = TimeText;
			if (timeText != null)
			{
				timeText.SetText("00:00:00", true);
			}
			BigStuffedDollModel.Instance.GameResult = false;
			BigStuffedDollModel.Instance.EnterNextGameStage();
			return;
		}
		((UUIItem)GetUiNiagara(2)).SetUIActive(remainTime <= 10f);
		((UUIItem)GetUiNiagara(3)).SetUIActive(remainTime > 10f);
		int num = (int)Math.Floor((double)remainTime % TimeUtil.Instance.Hour / TimeUtil.Instance.Minute);
		MinuteText = $"{((num < 10) ? "0" : "")}{num}";
		int num2 = (int)Math.Floor((double)remainTime % TimeUtil.Instance.Minute);
		SecondText = $"{((num2 < 10) ? "0" : "")}{num2}";
		int num3 = (int)Math.Floor(((double)remainTime - Math.Floor(remainTime)) * 100.0);
		Millisecond = $"{((num3 < 10) ? "0" : "")}{num3}";
		UUIText? timeText2 = TimeText;
		if (timeText2 != null)
		{
			timeText2.SetText($"{MinuteText}:{SecondText}:{Millisecond}", true);
		}
	}
}
