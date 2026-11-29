using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SlowTimeUnit : HudUnitBase
{
	private enum EChildType
	{
		EffectContainerItem,
		ContainerItem,
		BarSprite,
		LeftEffect,
		RightEffect,
		EffectItem,
		AniWarning
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SlowTimeUnit _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Expected Obj, but got Unknown
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Expected Obj, but got Unknown
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SlowTimeUnit CS_0024_003C_003E8__locals9 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals9.LevelSequencePlayer.StopCurrentSequence();
					CS_0024_003C_003E8__locals9.LevelSequencePlayer.PlaySequencePurely("Close");
					CS_0024_003C_003E8__locals9.DestroyPromise();
					CS_0024_003C_003E8__locals9.DestroyTimer();
					CS_0024_003C_003E8__locals9.Promise = new CustomPromise();
					CS_0024_003C_003E8__locals9.Timer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
					{
						CS_0024_003C_003E8__locals9.Timer = null;
						CS_0024_003C_003E8__locals9.DestroyPromise();
					}), 300f, (Stat)null, (string)null, true, 1f);
					UniTask promise = CS_0024_003C_003E8__locals9.Promise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__14>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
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

	private const int CLOSE_ANIM_TIME = 300;

	private LevelSequencePlayer? LevelSequencePlayer;

	private UUISprite? BarSprite;

	private UUIItem? EffectItem;

	private UUIItem? ContainerItem;

	private bool TargetTranslucence;

	private CustomPromise? Promise;

	private TimerHandle? Timer;

	private bool IsPlayWarnAnim;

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
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUINiagara));
		num2++;
		span[num2] = (4, typeof(UUINiagara));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		base.OnStart();
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		BarSprite = GetSprite(2);
		EffectItem = GetItem(5);
		ContainerItem = GetItem(1);
		SetTranslucence(TargetTranslucence);
		InitTweenAnim(6);
	}

	protected override void OnBeforeDestroy()
	{
		StopTweenAnim(6);
		base.OnBeforeDestroy();
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
		BarSprite = null;
		ContainerItem = null;
		DestroyPromise();
		DestroyTimer();
	}

	protected override void OnBeforeShow()
	{
		LevelSequencePlayer.PlaySequencePurely("Start");
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__14))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void DestroyPromise()
	{
		if (Promise != null)
		{
			Promise.SetResult();
			Promise = null;
		}
	}

	private void DestroyTimer()
	{
		if (Timer != null)
		{
			TimerSystem.Instance.Remove(Timer);
			Timer = null;
		}
	}

	public void SetTranslucence(bool value)
	{
		TargetTranslucence = value;
		if (ContainerItem != null)
		{
			if (value)
			{
				PlayWarnAnim(bPlay: false);
			}
			RefreshAlpha();
			UUISprite? barSprite = BarSprite;
			if (barSprite != null)
			{
				((UUIItem)barSprite).SetUIActive(value);
			}
		}
	}

	private void RefreshAlpha()
	{
		UUIItem? containerItem = ContainerItem;
		if (containerItem != null)
		{
			containerItem.SetAlpha(TargetTranslucence ? 0.5f : 1f);
		}
	}

	public void UpdateProgress(float curValue, float maxValue)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (BarSprite != null)
		{
			float num = ((maxValue > 0f) ? (curValue / maxValue) : 0f);
			FVector uIItemScale = new FVector(num, 1f, 1f);
			((UUIItem)BarSprite).SetUIItemScale(uIItemScale);
			EffectItem.SetUIItemScale(uIItemScale);
			GetUiNiagara(3).SetNiagaraVarFloat("Dissolve", num);
			GetUiNiagara(4).SetNiagaraVarFloat("Dissolve", num);
			bool uIActive = num != 0f && num != 1f && !TargetTranslucence;
			EffectItem.SetUIActive(uIActive);
			PlayWarnAnim((double)num < 0.3 && !TargetTranslucence);
		}
	}

	private void PlayWarnAnim(bool bPlay)
	{
		if (IsPlayWarnAnim != bPlay)
		{
			IsPlayWarnAnim = bPlay;
			if (bPlay)
			{
				PlayTweenAnim(6);
				return;
			}
			StopTweenAnim(6);
			RefreshAlpha();
		}
	}
}
