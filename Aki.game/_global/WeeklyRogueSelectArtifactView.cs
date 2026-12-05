using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WeeklyRogueSelectArtifactView : UiViewBase
{
	private enum EWeeklyRogueSelectTokenDefine
	{
		CaptionItem,
		ArtifactLayout,
		ArtifactItem,
		BtnConfirm
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WeeklyRogueSelectArtifactView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WeeklyRogueSelectArtifactView weeklyRogueSelectArtifactView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					IReadOnlyList<RogueWeeklyEntry> data = (IReadOnlyList<RogueWeeklyEntry>)weeklyRogueSelectArtifactView.OpenParam;
					weeklyRogueSelectArtifactView.TokenLayout = new GenericLayout<WeeklyRogueArtifactItem, RogueWeeklyEntry>((UUILayoutBase)(object)weeklyRogueSelectArtifactView.GetHorizontalLayout(1), weeklyRogueSelectArtifactView.CreateTokenItem);
					weeklyRogueSelectArtifactView.CaptionItem = new WeeklyRogueCaptionItem(needCurrency: false);
					weeklyRogueSelectArtifactView.CaptionItem.SetCloseCallBack(weeklyRogueSelectArtifactView.OnBtnBack);
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						weeklyRogueSelectArtifactView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)weeklyRogueSelectArtifactView.GetItem(0)).GetOwner()),
						weeklyRogueSelectArtifactView.TokenLayout.RefreshByDataAsync(data)
					});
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
				((UUISelectableComponent)weeklyRogueSelectArtifactView.GetButton(3)).SetSelfInteractive(false);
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

	private GenericLayout<WeeklyRogueArtifactItem, RogueWeeklyEntry>? TokenLayout;

	private WeeklyRogueCaptionItem? CaptionItem;

	public WeeklyRogueSelectArtifactView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIHorizontalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action(OnBtnConfirm)) };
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
		TokenLayout.PlayGridAnim();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.WeeklyRogueCycleRefresh, (Action)OnCycleRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.WeeklyRogueCycleRefresh, (Action)OnCycleRefresh);
	}

	private void OnCycleRefresh()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.WeeklyRogueCycleRefresh);
		confirmBoxDataNew.FunctionMap.Add(1, ConfirmCallback);
		confirmBoxDataNew.FunctionMap.Add(0, ConfirmCallback);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		static void ConfirmCallback()
		{
			UiManager.Instance.ResetToBattleView();
		}
	}

	private WeeklyRogueArtifactItem CreateTokenItem()
	{
		return new WeeklyRogueArtifactItem
		{
			OnSelectedChange = OnSelectChange
		};
	}

	private void OnSelectChange(int? selectIndex)
	{
		if (!selectIndex.HasValue)
		{
			TokenLayout?.DeselectCurrentGridProxy();
			((UUISelectableComponent)GetButton(3)).SetSelfInteractive(false);
		}
		else
		{
			TokenLayout?.SelectGridProxy(selectIndex.Value);
			((UUISelectableComponent)GetButton(3)).SetSelfInteractive(true);
		}
	}

	private void OnBtnConfirm()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		UiLayer.Instance.SetShowMaskLayer("WeeklyRogueSelectArtifactView.SelectArtifactRequest", show: true);
		UniTaskExtensions.ContinueWith<bool>(WeeklyRogueController.Instance.SelectArtifactRequest(), (Action<bool>)((bool success) =>
		{
			if (success)
			{
				List<int> selectRoleIdList = WeeklyRogueModel.Instance.SelectRoleIdList;
				WeeklyRogueController.Instance.RogueWeeklyStartRequest(selectRoleIdList);
			}
			UiLayer.Instance.SetShowMaskLayer("WeeklyRogueSelectArtifactView.SelectArtifactRequest", show: false);
		}));
	}

	private void OnBtnBack()
	{
		CloseMe();
	}
}
