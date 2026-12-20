using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.GenericPrompt.CountDown;

public abstract class CountDownFloatTipViewBase(UiViewInfo viewInfo) : UiTickViewBase(viewInfo), IUiViewResource, ICountDownTipView
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCloseForceAsync_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CountDownFloatTipViewBase _003C_003E4__this;

		private UiBehaviorLevelSequence _003Csequence_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CountDownFloatTipViewBase countDownFloatTipViewBase = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00c5;
					}
					countDownFloatTipViewBase.StopRunningSequences();
					if (!countDownFloatTipViewBase.Destroyed)
					{
						_003Csequence_003E5__2 = countDownFloatTipViewBase.UiViewSequence;
						if (_003Csequence_003E5__2 != null && countDownFloatTipViewBase.HasSequence(_003Csequence_003E5__2.CloseSequenceName))
						{
							UniTask val2 = countDownFloatTipViewBase.PlaySequenceAsync(_003Csequence_003E5__2.CloseSequenceName);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseForceAsync_003Ed__43>(ref val, ref this);
								return;
							}
							goto IL_00c5;
						}
						goto IL_00e4;
					}
					goto end_IL_0011;
					IL_00c5:
					val.GetResult();
					if (!countDownFloatTipViewBase.Destroyed)
					{
						_003Csequence_003E5__2.CloseSequenceName = "Empty";
					}
					goto IL_00e4;
					IL_00e4:
					_003Csequence_003E5__2 = null;
					end_IL_0011:;
				}
				finally
				{
					if (num < 0 && !countDownFloatTipViewBase.Destroyed)
					{
						countDownFloatTipViewBase.CloseMe();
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
	private struct _003CFinishAndCloseAsync_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CountDownFloatTipViewBase _003C_003E4__this;

		private bool _003CplayedFinish_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CountDownFloatTipViewBase countDownFloatTipViewBase = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003CplayedFinish_003E5__2 = false;
				}
				try
				{
					Awaiter val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00a6;
					}
					countDownFloatTipViewBase.StopRunningSequences();
					if (!countDownFloatTipViewBase.Closing && countDownFloatTipViewBase.HasSequence(countDownFloatTipViewBase.FinishSequenceName))
					{
						UniTask val2 = countDownFloatTipViewBase.PlaySequenceAsync(countDownFloatTipViewBase.FinishSequenceName);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFinishAndCloseAsync_003Ed__42>(ref val, ref this);
							return;
						}
						goto IL_00a6;
					}
					goto end_IL_0019;
					IL_00a6:
					val.GetResult();
					_003CplayedFinish_003E5__2 = true;
					end_IL_0019:;
				}
				finally
				{
					if (num < 0 && !countDownFloatTipViewBase.Closing)
					{
						countDownFloatTipViewBase.Closing = true;
						if (_003CplayedFinish_003E5__2 && countDownFloatTipViewBase.UiViewSequence != null)
						{
							countDownFloatTipViewBase.UiViewSequence.CloseSequenceName = "Empty";
						}
						countDownFloatTipViewBase.CloseMe();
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

	private UUIText? CountDownText;

	protected UUITexture? CountDownTexture;

	private bool Destroyed;

	private bool FinishStarted;

	private int LastDisplayNum = -1;

	private LevelSequencePlayer? LevelSequencePlayer;

	private CountDownTipHandle TipHandle = CountDownTipHandle.Invalid;

	protected bool SequencesReady { get; private set; }

	protected bool FinishRequested { get; private set; }

	protected bool Closing { get; private set; }

	protected virtual int CountDownTextComponent => -1;

	protected virtual int TipTextComponent => -1;

	protected virtual int CountDownTextureComponent => -1;

	protected virtual bool UseLoopSequence => false;

	protected virtual string FinishSequenceName => "Empty";

	protected virtual string CountDownSwitchSequenceName => "Empty";

	public void SetRemainTime(float remainSec)
	{
		if (Closing || FinishRequested)
		{
			return;
		}
		if (remainSec <= 0f)
		{
			if (LastDisplayNum != 0)
			{
				UpdateCountDown(0);
			}
			CloseTip(force: false);
		}
		else
		{
			int num = (int)Math.Ceiling(GetDisplayRemainTime(remainSec));
			if (num != LastDisplayNum)
			{
				UpdateCountDown(num);
			}
		}
	}

	public void CloseTip(bool force)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (!Closing)
		{
			if (force)
			{
				Closing = true;
				UniTaskExtensions.Forget(CloseForceAsync());
			}
			else
			{
				FinishRequested = true;
				TryFinish();
			}
		}
	}

	public string GetExtraResourceId(object? param = null)
	{
		if (!(param is CountDownFloatTipParam countDownFloatTipParam))
		{
			return "";
		}
		return CountDownTipStyleDefine.Get(countDownFloatTipParam.Style)?.ExtraResourceId ?? "";
	}

	protected virtual float GetDisplayRemainTime(float remainSec)
	{
		return remainSec;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>();
		if (CountDownTextComponent >= 0)
		{
			ComponentRegisterInfos.Add((CountDownTextComponent, typeof(UUIText)));
		}
		if (TipTextComponent >= 0)
		{
			ComponentRegisterInfos.Add((TipTextComponent, typeof(UUIText)));
		}
		if (CountDownTextureComponent >= 0)
		{
			ComponentRegisterInfos.Add((CountDownTextureComponent, typeof(UUITexture)));
		}
	}

	protected sealed override void OnStart()
	{
		CountDownText = GetText(CountDownTextComponent);
		CountDownTexture = GetTexture(CountDownTextureComponent);
		CountDownFloatTipParam countDownFloatTipParam = OpenParam as CountDownFloatTipParam;
		if (TipTextComponent >= 0 && !string.IsNullOrEmpty(countDownFloatTipParam?.TidTip))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(TipTextComponent), countDownFloatTipParam.TidTip);
		}
		if (countDownFloatTipParam != null)
		{
			TipHandle = countDownFloatTipParam.Handle;
			if (TipHandle.IsValid)
			{
				CountDownTipService.Instance.BindView(TipHandle, this);
			}
			else
			{
				SetRemainTime(countDownFloatTipParam.RemainSec);
			}
		}
		if (UseLoopSequence && !Closing && !FinishRequested)
		{
			LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		}
	}

	protected sealed override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (Destroyed)
		{
			return UniTask.CompletedTask;
		}
		SequencesReady = true;
		if (Closing)
		{
			StopRunningSequences();
		}
		else
		{
			TryFinish();
		}
		return UniTask.CompletedTask;
	}

	protected sealed override void OnBeforeDestroy()
	{
		Destroyed = true;
		Closing = true;
		try
		{
			OnCountDownDestroy();
		}
		finally
		{
			CountDownTipHandle handle = (TipHandle.IsValid ? TipHandle : ((OpenParam as CountDownFloatTipParam)?.Handle ?? CountDownTipHandle.Invalid));
			TipHandle = CountDownTipHandle.Invalid;
			if (handle.IsValid)
			{
				CountDownTipService.Instance.NotifyViewClosed(handle);
			}
		}
	}

	protected virtual void OnCountDownDestroy()
	{
	}

	private void TryFinish()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (!Closing && !FinishStarted && FinishRequested)
		{
			if (string.IsNullOrEmpty(FinishSequenceName) || FinishSequenceName == "Empty")
			{
				FinishStarted = true;
				Closing = true;
				CloseMe();
			}
			else if (SequencesReady)
			{
				FinishStarted = true;
				UniTaskExtensions.Forget(FinishAndCloseAsync());
			}
		}
	}

	[AsyncStateMachine(typeof(_003CFinishAndCloseAsync_003Ed__42))]
	private UniTask FinishAndCloseAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CFinishAndCloseAsync_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFinishAndCloseAsync_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCloseForceAsync_003Ed__43))]
	private UniTask CloseForceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseForceAsync_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseForceAsync_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void StopRunningSequences()
	{
		UiBehaviorLevelSequence uiViewSequence = UiViewSequence;
		if (uiViewSequence == null)
		{
			return;
		}
		string startSequenceName = uiViewSequence.StartSequenceName;
		if (uiViewSequence.HasSequenceNameInPlaying(startSequenceName))
		{
			uiViewSequence.StopSequenceByKey(startSequenceName, needEvent: true, toLastFrame: true);
		}
		if (!Destroyed)
		{
			if (!string.IsNullOrEmpty(CountDownSwitchSequenceName) && CountDownSwitchSequenceName != "Empty")
			{
				uiViewSequence.StopSequenceByKey(CountDownSwitchSequenceName);
			}
			if (!Destroyed && !string.IsNullOrEmpty(FinishSequenceName) && FinishSequenceName != "Empty")
			{
				uiViewSequence.StopSequenceByKey(FinishSequenceName);
			}
		}
	}

	private bool HasSequence(string sequenceName)
	{
		if (string.IsNullOrEmpty(sequenceName) || sequenceName == "Empty")
		{
			return false;
		}
		UUIItem rootItem = GetRootItem();
		if (rootItem != null && ((UnrealObject)rootItem).IsValid())
		{
			return rootItem.LevelSequences.Contains(sequenceName);
		}
		return false;
	}

	protected override void OnTick(float delta)
	{
		if (!Closing && !FinishRequested && UseLoopSequence && LevelSequencePlayer != null && LevelSequencePlayer.GetCurrentSequence() != "Loop")
		{
			LevelSequencePlayer.PlayLevelSequenceByName("Loop");
		}
	}

	private void UpdateCountDown(int second)
	{
		LastDisplayNum = second;
		UUIText? countDownText = CountDownText;
		if (countDownText != null)
		{
			countDownText.SetText(second.ToString(), true);
		}
		OnCountDownUpdated(second);
	}

	protected virtual void OnCountDownUpdated(int second)
	{
	}
}
