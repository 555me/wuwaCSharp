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

namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaGalRewardButtonItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int ItemBtn = 0;

		public const int TextName = 1;

		public const int TextNum = 2;

		public const int TextTime = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CiacconaGalRewardButtonItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CiacconaGalRewardButtonItem ciacconaGalRewardButtonItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					ciacconaGalRewardButtonItem.Button = new ButtonSpriteItem();
					ciacconaGalRewardButtonItem.Button.SetFunction(ciacconaGalRewardButtonItem.OnClickInternal);
					UniTask val = ciacconaGalRewardButtonItem.Button.CreateThenShowByActorAsync(((UActorComponent)ciacconaGalRewardButtonItem.GetItem(0)).GetOwner());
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

	private ButtonSpriteItem? Button;

	private bool NeedRemainTime;

	private TimerHandle? TimerHandle;

	private Action OnClick = () =>
	{
	};

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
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

	protected override void OnStart()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		if (NeedRemainTime)
		{
			RefreshTimeStr();
			TimerHandle = TimerSystem.Instance.Forever((TTimerAction)OnTick, (float)TimeUtil.Instance.InverseMillisecond, 1f, (Stat)null, (string)null, true);
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (TimerHandle != null)
		{
			TimerSystem.Instance.Remove(TimerHandle);
		}
	}

	public void SetNeedRemainTime(bool need)
	{
		NeedRemainTime = need;
	}

	public void SetOnClick(Action callback)
	{
		OnClick = callback;
	}

	public void BindRedDot(ERedDotName redDotName, int uId = 0)
	{
		Button.BindRedDot(redDotName, uId);
	}

	public void UnBindRedDot()
	{
		Button.UnBindRedDot();
	}

	public void SetRedDotVisible(bool visible)
	{
		Button.SetRedDotVisible(visible);
	}

	public void SetProgressText(string text)
	{
		GetText(2).SetText(text, true);
	}

	public void SetTitle(string textId)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textId);
	}

	private void RefreshTimeStr()
	{
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew("Xkjsx_Rewards_Timeless", (string)null);
		string rewardRemainTimeStr = CiacconaGalModel.Instance.ActivityData.RewardRemainTimeStr;
		string text = localTextNew + " " + rewardRemainTimeStr;
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	private void OnTick(float _)
	{
		RefreshTimeStr();
		bool? flag = CiacconaGalModel.Instance.ActivityData?.IsInRewardTime;
		if (!flag.HasValue || !flag.Value)
		{
			TimerSystem.Instance.Remove(TimerHandle);
			TimerHandle = null;
			SetActive(visibility: false);
		}
	}

	private void OnClickInternal()
	{
		OnClick();
	}
}
