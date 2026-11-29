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

namespace Aki.Game.Module.Activity.ActivityContent.RedNameMonster.Views;

public class RedNameMonsterEnterTipsView : UiTickViewBase
{
	private enum EComponents
	{
		PnlContent
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RedNameMonsterEnterTipsView _003C_003E4__this;

		private UUIItem _003Ccontent_003E5__2;

		private Nullable _003CmonsterConfig_003E5__3;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RedNameMonsterEnterTipsView redNameMonsterEnterTipsView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0122;
				}
				Awaiter<bool> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01bc;
				}
				_003Ccontent_003E5__2 = redNameMonsterEnterTipsView.GetItem(0);
				UUIItem val3 = _003Ccontent_003E5__2;
				if (val3 != null)
				{
					val3.SetUIActive(false);
				}
				if (redNameMonsterEnterTipsView.OpenParam is RedNameMonsterEnterTipsViewData redNameMonsterEnterTipsViewData)
				{
					float num2 = ((redNameMonsterEnterTipsViewData.DurationSeconds > 0f) ? redNameMonsterEnterTipsViewData.DurationSeconds : 3f);
					redNameMonsterEnterTipsView.RemainingTimeMs = num2 * 1000f;
					if (redNameMonsterEnterTipsViewData.MonsterId != 0)
					{
						_003CmonsterConfig_003E5__3 = RedNameMonsterConfig.Instance.GetRedNameMonsterConfig(redNameMonsterEnterTipsViewData.MonsterId);
						if (_003CmonsterConfig_003E5__3.HasValue)
						{
							redNameMonsterEnterTipsView.BuffTipsItem = new RedNameMonsterBuffTipsItem();
							UniTask val4 = redNameMonsterEnterTipsView.BuffTipsItem.CreateByResourceIdAsync("UiItem_AcquireForB", _003Ccontent_003E5__2);
							val = val4.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
								return;
							}
							goto IL_0122;
						}
					}
				}
				goto end_IL_000e;
				IL_01bc:
				val2.GetResult();
				UUIItem val5 = _003Ccontent_003E5__2;
				if (val5 != null)
				{
					val5.SetUIActive(true);
				}
				goto end_IL_000e;
				IL_0122:
				val.GetResult();
				RedNameMonsterBuffTipsItem? buffTipsItem = redNameMonsterEnterTipsView.BuffTipsItem;
				RedNameMonster value = _003CmonsterConfig_003E5__3.Value;
				string playerBuffName = value.PlayerBuffName;
				value = _003CmonsterConfig_003E5__3.Value;
				buffTipsItem.Refresh(playerBuffName, value.PlayerBuffDesc);
				val2 = redNameMonsterEnterTipsView.BuffTipsItem.ShowAsync().GetAwaiter();
				if (!val2.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val2;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
					return;
				}
				goto IL_01bc;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccontent_003E5__2 = null;
				_003CmonsterConfig_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccontent_003E5__2 = null;
			_003CmonsterConfig_003E5__3 = null;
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

	private RedNameMonsterBuffTipsItem? BuffTipsItem;

	private float RemainingTimeMs;

	private bool IsClosing;

	public RedNameMonsterEnterTipsView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIItem));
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

	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		BuffTipsItem?.PlayStartSequence();
		return UniTask.CompletedTask;
	}

	protected override void OnTick(float delta)
	{
		if (!IsClosing)
		{
			RemainingTimeMs -= delta;
			if (!(RemainingTimeMs > 0f))
			{
				IsClosing = true;
				CloseMe();
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		BuffTipsItem?.Destroy();
		BuffTipsItem = null;
	}
}
