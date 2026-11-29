using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;

public class SolarSpeedRewardView : UiViewBase
{
	private class EComponent
	{
		public const int CaptionItem = 0;

		public const int RewardItem = 1;

		public const int PointText = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSpeedRewardView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSpeedRewardView solarSpeedRewardView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = solarSpeedRewardView.RewardPlayer.LitePlayAsync("Close").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeHideAsync_003Ed__11>(ref val, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSpeedRewardView _003C_003E4__this;

		private ISolarSpeedRewardViewData _003Cdata_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSpeedRewardView solarSpeedRewardView = _003C_003E4__this;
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
						goto IL_0125;
					}
					_003Cdata_003E5__2 = solarSpeedRewardView.OpenParam as ISolarSpeedRewardViewData;
					solarSpeedRewardView.CaptionItem = new PopupCaptionItem();
					val2 = solarSpeedRewardView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)solarSpeedRewardView.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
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
				solarSpeedRewardView.RewardItem = new SolarSpeedRewardPanel();
				val2 = solarSpeedRewardView.RewardItem.CreateThenShowByActorAsync(((UActorComponent)solarSpeedRewardView.GetItem(1)).GetOwner(), _003Cdata_003E5__2.RewardPanelData);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
					return;
				}
				goto IL_0125;
				IL_0125:
				val.GetResult();
				solarSpeedRewardView.CaptionPlayer = new UiSequencePlayer(solarSpeedRewardView.CaptionItem.GetRootItem());
				solarSpeedRewardView.RewardPlayer = new UiSequencePlayer(solarSpeedRewardView.RewardItem.GetRootItem());
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cdata_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cdata_003E5__2 = null;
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

	private PopupCaptionItem CaptionItem;

	private SolarSpeedRewardPanel RewardItem;

	private UiSequencePlayer CaptionPlayer;

	private UiSequencePlayer RewardPlayer;

	public SolarSpeedRewardView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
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
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		ISolarSpeedRewardViewData solarSpeedRewardViewData = OpenParam as ISolarSpeedRewardViewData;
		CaptionItem.SetTitleByTextIdAndArgNew(solarSpeedRewardViewData.TitleTextId);
		CaptionItem.SetTitleIcon(solarSpeedRewardViewData.TitleIconPath);
		CaptionItem.SetCloseCallBack(HandleOnCloseClick);
		UUIText? text = GetText(2);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		RefreshByOpenParam();
		CaptionPlayer.LitePlayAsync("Start");
		RewardPlayer.LitePlayAsync("Start");
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.SolarSpeedClickRewardTab, HandleSolarSpeedClickRewardTab);
		EventSystem.Instance.Add(EEventName.SolarSpeedRewarded, (Action)HandleSolarSpeedRewarded);
		EventSystem.Instance.Add<string>(EEventName.OnActivitySequenceEmitEvent, HandleOnActivitySequenceEmitEvent);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.SolarSpeedClickRewardTab, (Delegate)new Action<int>(HandleSolarSpeedClickRewardTab));
		EventSystem.Instance.Remove(EEventName.SolarSpeedRewarded, (Action)HandleSolarSpeedRewarded);
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(HandleOnActivitySequenceEmitEvent));
	}

	protected override void OnBeforeShow()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		CaptionPlayer.LitePlayAsync("Start");
		RewardPlayer.LitePlayAsync("Start");
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__11))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshByOpenParam()
	{
		ISolarSpeedRewardViewData solarSpeedRewardViewData = OpenParam as ISolarSpeedRewardViewData;
		RewardItem.OpenParam = solarSpeedRewardViewData.RewardPanelData;
		RewardItem.RefreshByOpenParam();
	}

	private void HandleOnCloseClick()
	{
		CloseMe();
	}

	private void HandleSolarSpeedClickRewardTab(int id)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		ISolarSpeedRewardViewData solarSpeedRewardViewData = (ISolarSpeedRewardViewData)(OpenParam = SolarSpeedModel.Instance.BuildSolarSpeedRewardViewDataById(id));
		RewardItem.OpenParam = solarSpeedRewardViewData.RewardPanelData;
		RewardItem.RefreshByOpenParam();
		RewardPlayer.LiteStop();
		RewardPlayer.LitePlayAsync("Switch");
	}

	private void HandleSolarSpeedRewarded()
	{
		SolarSpeedModel instance = SolarSpeedModel.Instance;
		if (instance.CurrentChosenTabInRewardView.HasValue)
		{
			OpenParam = instance.BuildSolarSpeedRewardViewDataById(instance.CurrentChosenTabInRewardView.Value);
			RefreshByOpenParam();
		}
	}

	private void HandleOnActivitySequenceEmitEvent(string param)
	{
		RewardItem.PlayStart(param);
	}
}
