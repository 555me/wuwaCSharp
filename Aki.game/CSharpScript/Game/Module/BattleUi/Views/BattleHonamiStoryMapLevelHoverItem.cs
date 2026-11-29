using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleHonamiStoryMapLevelHoverItem : UiPanelBase
{
	private enum EHoverItemType
	{
		SpriteBg,
		ItemInfo
	}

	private enum EInfoItemType
	{
		TxtTitle,
		ItemDescInfo,
		LayoutContent
	}

	private enum EDescItemType
	{
		TitleText,
		DescText
	}

	public class HonamiStoryHoverDescItem : UiPanelBase
	{
		protected override void OnRegisterComponent()
		{
			int num = 2;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIText));
			num2++;
			span[num2] = (1, typeof(UUIText));
			ComponentRegisterInfos = list;
		}

		protected override void OnStart()
		{
			((UUIItem)GetText(0)).SetUIActive(false);
		}

		public void Refresh()
		{
			int pollutionLevel = HonamiStoryModel.Instance.PollutionLevel;
			IHonamiStoryPollution honamiStoryPollution = HonamiStoryModel.Instance.PollutionLevelMap?.GetValueOrDefault(pollutionLevel);
			int num = (int)Math.Floor(0.5 + (double)((float)(honamiStoryPollution?.PersistMilliseconds ?? 0) * 0.001f));
			int num2 = honamiStoryPollution?.MonsterEnhanceLevel ?? 0;
			if (HonamiStoryUtil.CheckInHonamiStoryTopTower())
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(1), "HonamiStory_PollutionTowerLevelTips", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { pollutionLevel, num2 }));
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(1), "HonamiStory_PollutionLevelTips", new _003C_003Ez__ReadOnlyArray<object>(new object[3] { pollutionLevel, num, num2 }));
			}
		}
	}

	public class HonamiStoryHoverInfoItem : UiPanelBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COnBeforeStartAsync_003Ed__2 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public HonamiStoryHoverInfoItem _003C_003E4__this;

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
				HonamiStoryHoverInfoItem honamiStoryHoverInfoItem = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						honamiStoryHoverInfoItem.DescItem = new HonamiStoryHoverDescItem();
						UniTask val = honamiStoryHoverInfoItem.DescItem.CreateThenShowByActorAsync(((UActorComponent)honamiStoryHoverInfoItem.GetItem(1)).GetOwner());
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__2>(ref val2, ref this);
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

		private HonamiStoryHoverDescItem? DescItem;

		protected override void OnRegisterComponent()
		{
			int num = 3;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIText));
			num2++;
			span[num2] = (1, typeof(UUIItem));
			num2++;
			span[num2] = (2, typeof(UUILayoutBase));
			ComponentRegisterInfos = list;
		}

		[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__2))]
		protected override UniTask OnBeforeStartAsync()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003COnBeforeStartAsync_003Ed__2 obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__2>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		protected override void OnStart()
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), "HonamiStory_PollutionLevel");
		}

		protected override void OnBeforeShow()
		{
			Refresh();
		}

		public void Refresh()
		{
			DescItem?.Refresh();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleHonamiStoryMapLevelHoverItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleHonamiStoryMapLevelHoverItem battleHonamiStoryMapLevelHoverItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					TimerHandle? timerHandle = battleHonamiStoryMapLevelHoverItem.TimerHandle;
					if (timerHandle != null)
					{
						timerHandle.Remove();
					}
					battleHonamiStoryMapLevelHoverItem.TimerHandle = null;
					battleHonamiStoryMapLevelHoverItem.SequencePlayer.StopPrevSequence(needEvent: false, toLastFrame: true);
					UniTask val = battleHonamiStoryMapLevelHoverItem.SequencePlayer.PlaySequenceAsync("Close", new CustomPromise<bool>());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__13>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleHonamiStoryMapLevelHoverItem _003C_003E4__this;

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
			BattleHonamiStoryMapLevelHoverItem battleHonamiStoryMapLevelHoverItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					battleHonamiStoryMapLevelHoverItem.InfoItem = new HonamiStoryHoverInfoItem();
					UniTask val = battleHonamiStoryMapLevelHoverItem.InfoItem.CreateThenShowByActorAsync(((UActorComponent)battleHonamiStoryMapLevelHoverItem.GetItem(1)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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

	private HonamiStoryHoverInfoItem? InfoItem;

	private UiSequencePlayer? SequencePlayer;

	private TimerHandle? TimerHandle;

	private Action? OnAutoClose;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIItem rootItem = RootItem;
		rootItem.SetAnchorHAlign((UIAnchorHorizontalAlign)2);
		rootItem.SetAnchorVAlign((UIAnchorVerticalAlign)1);
		rootItem.SetAnchorOffsetX(0f);
		rootItem.SetAnchorOffsetY(0f);
		SequencePlayer = new UiSequencePlayer(rootItem);
	}

	protected override void OnBeforeShow()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		SequencePlayer.StopPrevSequence(needEvent: false, toLastFrame: true);
		SequencePlayer.PlaySequencePurely("Start");
		TimerHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			TimerHandle = null;
			SequencePlayer?.StopPrevSequence(needEvent: false, toLastFrame: true);
			SetActive(visibility: false);
			OnAutoClose?.Invoke();
		}), 8000f, (Stat)null, (string)null, true, 1f);
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__13))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Refresh()
	{
		InfoItem?.Refresh();
	}

	public void RegisterOnAutoClose(Action onAutoClose)
	{
		OnAutoClose = onAutoClose;
	}
}
