using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DangoAbyssBattlePanel : BattleVisibleChildView
{
	private enum EComponent
	{
		Button,
		TimeText,
		ProgressSlider,
		RewardItemRoot,
		RewardItem,
		DeadText,
		ProgressText,
		TitleText,
		BarText
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass13_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRefreshTreasureItem_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass13_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0098: Unknown result type (might be due to invalid IL or missing references)
				//IL_009d: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
				//IL_0060: Unknown result type (might be due to invalid IL or missing references)
				//IL_0065: Unknown result type (might be due to invalid IL or missing references)
				//IL_0068: Unknown result type (might be due to invalid IL or missing references)
				//IL_006d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0081: Unknown result type (might be due to invalid IL or missing references)
				//IL_0082: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass13_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						obj._003C_003E4__this.FullTime = DangoAbyssModel.Instance.GetCurrentAbyssTotalScore();
						obj._003C_003E4__this.RewardTimeMap = DangoAbyssModel.Instance.GetCurrentAbyssTreasureMap();
						UniTask val = obj._003C_003E4__this.DangoAbyssBattleTreasureRoot.Init(obj._003C_003E4__this.RewardTimeMap, obj._003C_003E4__this.FullTime);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefreshTreasureItem_003Eb__0_003Ed>(ref val2, ref this);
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
					obj._003C_003E4__this.DangoAbyssBattleTreasureRoot?.RefreshRewardItem(obj.progress * 100f);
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

		public DangoAbyssBattlePanel _003C_003E4__this;

		public float progress;

		[AsyncStateMachine(typeof(_003C_003CRefreshTreasureItem_003Eb__0_003Ed))]
		internal UniTask _003CRefreshTreasureItem_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRefreshTreasureItem_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRefreshTreasureItem_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoAbyssBattlePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Expected Obj, but got Unknown
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoAbyssBattlePanel dangoAbyssBattlePanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_016e;
					}
					dangoAbyssBattlePanel.FullTime = DangoAbyssModel.Instance.GetCurrentAbyssTotalScore();
					dangoAbyssBattlePanel.RewardTimeMap = DangoAbyssModel.Instance.GetCurrentAbyssTreasureMap();
					EventSystem.Instance.Add(EEventName.OnShareReviveTimesChange, (Action)dangoAbyssBattlePanel.OnShareReviveTimesChange);
					EventSystem.Instance.Add(EEventName.OnAbyssRoomInfoUpdate, (Action)dangoAbyssBattlePanel.OnRoomInfoUpdate);
					dangoAbyssBattlePanel.DangoAbyssBattleTreasureRoot = new DangoAbyssBattleTreasureRoot();
					val2 = dangoAbyssBattlePanel.DangoAbyssBattleTreasureRoot.CreateThenShowByActorAsync(((UActorComponent)dangoAbyssBattlePanel.GetItem(3)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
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
				dangoAbyssBattlePanel.DangoAbyssBattleTreasureRoot.InitItem(dangoAbyssBattlePanel.GetItem(3), dangoAbyssBattlePanel.GetItem(4));
				val2 = dangoAbyssBattlePanel.DangoAbyssBattleTreasureRoot.Init(dangoAbyssBattlePanel.RewardTimeMap, dangoAbyssBattlePanel.FullTime);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
					return;
				}
				goto IL_016e;
				IL_016e:
				val.GetResult();
				dangoAbyssBattlePanel.RefreshTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)dangoAbyssBattlePanel.OnRefreshTime, 1000f, 1f, (Stat)null, (string)null, true);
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

	public Dictionary<int, int> RewardTimeMap = new Dictionary<int, int>();

	public float FullTime;

	private DangoAbyssBattleTreasureRoot? DangoAbyssBattleTreasureRoot;

	private TimerHandle? RefreshTimer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUISliderComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(5, typeof(UUIText)),
			(7, typeof(UUIText)),
			(8, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickBtn)) };
	}

	private void OnClickBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.DangoAbyssInfoView);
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

	private void OnRoomInfoUpdate()
	{
		RefreshProgressText();
		RefreshProgressElements();
		RefreshBarText();
	}

	private void RefreshBarText()
	{
		float instanceProgress = DangoAbyssModel.Instance.GetInstanceProgress();
		UUIText? text = GetText(8);
		if (text != null)
		{
			text.SetText(StringUtils.Format("{0}%", new string[1] { (instanceProgress * 100f).ToString("F0") }), true);
		}
	}

	private void OnShareReviveTimesChange()
	{
		RefreshDeadText();
	}

	private void OnRefreshTime(float _)
	{
		RefreshTimeText();
		RefreshProgressElements();
	}

	private void RefreshProgressElements()
	{
		float instanceProgress = DangoAbyssModel.Instance.GetInstanceProgress();
		RefreshProgressSlider(instanceProgress);
		RefreshTreasureItem(instanceProgress);
	}

	private void RefreshTreasureItem(float progress)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass13_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass13_0();
		CS_0024_003C_003E8__locals3._003C_003E4__this = this;
		CS_0024_003C_003E8__locals3.progress = progress;
		UiAsyncTask task = new UiAsyncTask("DangoAbyss.UpdateRoomData", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass13_0._003C_003CRefreshTreasureItem_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass13_0._003C_003CRefreshTreasureItem_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals3;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass13_0._003C_003CRefreshTreasureItem_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
	}

	protected override void OnBeforeShow()
	{
		RefreshProgressElements();
		RefreshDeadText();
		RefreshProgressText();
		RefreshBarText();
	}

	private void RefreshDeadText()
	{
		string instanceReviveTipTips = DangoAbyssModel.Instance.GetInstanceReviveTipTips();
		UUIText? text = GetText(5);
		if (text != null)
		{
			text.SetText(instanceReviveTipTips, true);
		}
	}

	private void RefreshProgressText()
	{
		string instanceFloorText = DangoAbyssModel.Instance.GetInstanceFloorText();
		UUIText? text = GetText(6);
		if (text != null)
		{
			text.SetText(instanceFloorText ?? "", true);
		}
	}

	private void RefreshProgressSlider(float progress)
	{
		UUISliderComponent? slider = GetSlider(2);
		if (slider != null)
		{
			slider.SetValue(progress, true);
		}
	}

	private void RefreshTimeText()
	{
		string instanceRemainTimeText = DangoAbyssModel.Instance.GetInstanceRemainTimeText();
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(instanceRemainTimeText, true);
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (RefreshTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(RefreshTimer);
			RefreshTimer = null;
		}
		EventSystem.Instance.Remove(EEventName.OnShareReviveTimesChange, (Action)OnShareReviveTimesChange);
		EventSystem.Instance.Remove(EEventName.OnAbyssRoomInfoUpdate, (Action)OnRoomInfoUpdate);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "DangoMissionButton")
		{
			UUIButtonComponent? button = GetButton(0);
			UUIItem val = ((button != null) ? ((ULGUIBehaviour)button).GetRootComponent() : null);
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		return null;
	}
}
