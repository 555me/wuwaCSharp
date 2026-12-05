using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Giant.Activity;

public class GiantActivitySubView : ActivitySubViewBase
{
	private class EComponent
	{
		public const int ComActivityInfo = 0;

		public const int PnlProgress = 1;

		public const int TxtValue01 = 2;

		public const int TxtValue02 = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GiantActivitySubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GiantActivitySubView giantActivitySubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					giantActivitySubView.InfoPanel = new GiantActivityInfoPanel(giantActivitySubView.ActivityBaseData, giantActivitySubView.OnEnterButtonClick);
					UniTask val = giantActivitySubView.InfoPanel.CreateThenShowByActorAsync(((UActorComponent)giantActivitySubView.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val2, ref this);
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

	private GiantActivityInfoPanel? InfoPanel;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__3))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnEnterButtonClick()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			if (!ActivityBaseData.GetPreGuideQuestFinishState())
			{
				UiManager.Instance.OpenView(EUiViewName.QuestView, ActivityBaseData.GetUnFinishPreGuideQuestId());
			}
			else
			{
				EventSystem.Instance.Emit(EEventName.ChangeActivityViewNeedBlurState, p1: false);
				IGiantSystemMainOpenParam param = new GiantSystemMainOpenParam
				{
					ActivityId = ActivityBaseData.Id
				};
				UiManager.Instance.OpenView(EUiViewName.GiantSystemMainView, param);
			}
		});
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRedDotDirty);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.RefreshCommonActivityRedDot, OnRedDotDirty);
	}

	private void OnRedDotDirty(int activityId)
	{
		if (activityId == ActivityBaseData?.Id)
		{
			InfoPanel?.RefreshFunctionArea();
		}
	}

	protected override void OnRefreshView()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		Nullable localConfig = ActivityBaseData.LocalConfig;
		if (localConfig.HasValue)
		{
			InfoPanel.SetTitle(ActivityBaseData.GetTitle());
			var (visible, text, _) = GetTimeVisibleAndRemainTime();
			InfoPanel.SetTimer(visible, text);
			GiantActivityInfoPanel? infoPanel = InfoPanel;
			Activity value = localConfig.Value;
			infoPanel.SetDesc(value.Desc);
			InfoPanel.SetReward(ActivityBaseData.GetPreviewReward());
			InfoPanel.RefreshFunctionArea();
			RefreshProgress();
		}
	}

	private void RefreshProgress()
	{
		bool preGuideQuestFinishState = ActivityBaseData.GetPreGuideQuestFinishState();
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(preGuideQuestFinishState);
		}
		if (preGuideQuestFinishState)
		{
			double num = GiantModel.Instance?.GetTotalStableValue() ?? 0.0;
			int[] totalNodeGoals = GiantConfig.GetTotalNodeGoals();
			int value = ((totalNodeGoals.Length != 0) ? totalNodeGoals[^1] : 0);
			UUIText? text = GetText(2);
			if (text != null)
			{
				text.SetText(num.ToString(), true);
			}
			UUIText? text2 = GetText(3);
			if (text2 != null)
			{
				text2.SetText($"/{value}", true);
			}
		}
	}

	protected override void OnTimer(float gap)
	{
		var (visible, text, _) = GetTimeVisibleAndRemainTime();
		InfoPanel?.SetTimer(visible, text);
	}
}
