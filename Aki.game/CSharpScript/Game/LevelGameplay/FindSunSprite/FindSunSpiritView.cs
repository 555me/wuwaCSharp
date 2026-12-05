using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.FindSunSprite;

public class FindSunSpiritView : UiViewBase
{
	private class EComponentType
	{
		public const int CaptionItem = 0;

		public const int LeftBtn = 1;

		public const int RightBtn = 2;

		public const int TriggerBtn = 3;

		public const int ResetBtn = 4;

		public const int TimesText = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FindSunSpiritView _003C_003E4__this;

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
			FindSunSpiritView findSunSpiritView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					findSunSpiritView.CaptionItem = new PopupCaptionItem();
					UniTask val = findSunSpiritView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)findSunSpiritView.GetItem(0)).GetOwner());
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
				findSunSpiritView.CaptionItem.SetHelpBtnActive(state: true);
				findSunSpiritView.CaptionItem.SetCloseCallBack(findSunSpiritView.OnCloseButtonClick);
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
	private struct _003CTriggerModifierAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FindSunSpiritView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Expected Obj, but got Unknown
			int num = _003C_003E1__state;
			FindSunSpiritView CS_0024_003C_003E8__locals7 = _003C_003E4__this;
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
				if (!CS_0024_003C_003E8__locals7.DisableInput && !FindSunSpiritController.Instance.IsTriggerCooldown())
				{
					CS_0024_003C_003E8__locals7.DisableInput = true;
					FindSunSpiritModel instance = FindSunSpiritModel.Instance;
					List<List<int>> successPaths = FindSunSpiritController.Instance.TriggerModifierAndFindPaths();
					FindSunSpiritController.Instance.StartTriggerCooldown();
					CS_0024_003C_003E8__locals7.RefreshTriggerTimes();
					if (instance.IsGameFinish && !instance.GameFinishResult)
					{
						ScrollingTipsController.Instance.ShowTipsByTextId("LevelPlay_ShootTimesRunOutTip");
						int failResetDelayTime = instance.FailResetDelayTime;
						if (failResetDelayTime <= 0)
						{
							CS_0024_003C_003E8__locals7.ResetFindSunSpirit();
						}
						else
						{
							TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
							{
								CS_0024_003C_003E8__locals7.ResetFindSunSpirit();
							}), (float)failResetDelayTime, (Stat)null, (string)null, true, 1f);
						}
					}
					else
					{
						if (instance.GameFinishResult)
						{
							UniTask val2 = FindSunSpiritController.Instance.PlaySunSpiritPerformAsync(successPaths);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTriggerModifierAsync_003Ed__9>(ref val, ref this);
								return;
							}
							goto IL_0122;
						}
						FindSunSpiritController.Instance.PlaySunSpiritPerformAsync(successPaths);
						CS_0024_003C_003E8__locals7.DisableInput = false;
					}
				}
				goto end_IL_000e;
				IL_0122:
				val.GetResult();
				FindSunSpiritController.Instance.FinishFindSunSpirit();
				CS_0024_003C_003E8__locals7.CloseMe();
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

	private bool DisableInput;

	private PopupCaptionItem? CaptionItem;

	public FindSunSpiritView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnTriggerButtonClick));
		num++;
		span2[num] = (4, new Action(OnResetButtonClick));
		num++;
		span2[num] = (1, new Action(OnLeftButtonClick));
		num++;
		span2[num] = (2, new Action(OnRightButtonClick));
		BtnBindInfo = list2;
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

	protected override void OnBeforeShow()
	{
		RefreshTriggerTimes();
	}

	protected override void OnBeforeDestroy()
	{
		if (FindSunSpiritModel.Instance.Config != null)
		{
			FindSunSpiritController.Instance.FinishFindSunSpirit();
		}
	}

	private void OnTriggerButtonClick()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		TriggerModifierAsync();
	}

	[AsyncStateMachine(typeof(_003CTriggerModifierAsync_003Ed__9))]
	private UniTask TriggerModifierAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTriggerModifierAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTriggerModifierAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnResetButtonClick()
	{
		if (!DisableInput)
		{
			ResetFindSunSpirit();
		}
	}

	private void OnCloseButtonClick()
	{
		if (!DisableInput)
		{
			FindSunSpiritController.Instance.FinishFindSunSpirit();
			CloseMe();
		}
	}

	private void OnLeftButtonClick()
	{
		if (!DisableInput)
		{
			FindSunSpiritController.Instance.SelectModifier(positiveDirection: false);
		}
	}

	private void OnRightButtonClick()
	{
		if (!DisableInput)
		{
			FindSunSpiritController.Instance.SelectModifier(positiveDirection: true);
		}
	}

	private void ResetFindSunSpirit()
	{
		FindSunSpiritController.Instance.ResetFindSunSpirit(() =>
		{
			DisableInput = false;
			RefreshTriggerTimes();
		});
	}

	private void RefreshTriggerTimes()
	{
		FindSunSpiritModel instance = FindSunSpiritModel.Instance;
		FindSunSpiritLevelConfig levelConfig = instance.LevelConfig;
		FindSunSpiritLevelPlay levelPlay = instance.LevelPlay;
		int num = levelConfig.MaxStep - levelPlay.CurrentStep;
		UUIText? text = GetText(5);
		if (text != null)
		{
			text.SetText(num.ToString(), true);
		}
	}
}
