using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WeeklyRogueActivityView : UiViewBase
{
	private enum EWeeklyRogueActivityViewDefine
	{
		CaptionItem,
		TxtTitle,
		TxtSubTitle,
		TxtBuffDescription,
		BtnConfirm,
		TextureBg,
		TxtDesc
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WeeklyRogueActivityView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WeeklyRogueActivityView CS_0024_003C_003E8__locals22 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01d4;
				}
				WeeklyRogueData activityDataNew = WeeklyRogueModel.Instance.ActivityDataNew;
				if (activityDataNew != null)
				{
					CS_0024_003C_003E8__locals22.ActivityBaseData = activityDataNew;
					CS_0024_003C_003E8__locals22.CycleId = activityDataNew.CycleId;
					CS_0024_003C_003E8__locals22.CaptionItem = new PopupCaptionItem();
					CS_0024_003C_003E8__locals22.CaptionItem.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals22.CloseMe();
					});
					CS_0024_003C_003E8__locals22.CaptionItem.SetHelpCallBack(CS_0024_003C_003E8__locals22.OnBtnHelpBtn);
					Nullable cycleConfig = CS_0024_003C_003E8__locals22.ActivityBaseData.GetCycleConfig();
					LguiUtil instance = LguiUtil.Instance;
					UUIText? text = CS_0024_003C_003E8__locals22.GetText(2);
					RogueWeeklyCycle value = cycleConfig.Value;
					instance.SetLocalTextNew(text, value.CycleName);
					CS_0024_003C_003E8__locals22.GetText(6).SetText(CS_0024_003C_003E8__locals22.ActivityBaseData.GetCycleBlackFlowerCost().ToString(), true);
					CS_0024_003C_003E8__locals22.GetText(1).SetText(CS_0024_003C_003E8__locals22.ActivityBaseData.GetTitle(), true);
					CS_0024_003C_003E8__locals22.ConfirmButton = new ButtonItem();
					CS_0024_003C_003E8__locals22.ConfirmButton.SetFunction(CS_0024_003C_003E8__locals22.OnBtnConfirmClick);
					UniTask[] array = new UniTask[4]
					{
						CS_0024_003C_003E8__locals22.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals22.GetItem(0)).GetOwner()),
						CS_0024_003C_003E8__locals22.ConfirmButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals22.GetItem(4)).GetOwner()),
						default,
						default
					};
					value = cycleConfig.Value;
					array[2] = CS_0024_003C_003E8__locals22.SetTextureAsync(value.ViewBackground, CS_0024_003C_003E8__locals22.GetTexture(5));
					array[3] = WeeklyRogueController.Instance.RogueWeeklyLastInfoRequest();
					UniTask val2 = UniTask.WhenAll(array);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
						return;
					}
					goto IL_01d4;
				}
				goto end_IL_000e;
				IL_01d4:
				val.GetResult();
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

	protected WeeklyRogueData ActivityBaseData;

	private PopupCaptionItem? CaptionItem;

	private ButtonItem? ConfirmButton;

	private int CycleId;

	public WeeklyRogueActivityView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUITexture)),
			(6, typeof(UUIText))
		};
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

	protected override void OnStart()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		WeeklyRogueModel.Instance.IsOpenedViewByWorld = OpenParam is EWeeklyRogueOpenWay eWeeklyRogueOpenWay && eWeeklyRogueOpenWay == EWeeklyRogueOpenWay.World;
		RogueWeeklyCycle value = ActivityBaseData.GetCycleConfig().Value;
		LguiUtil.Instance.SetLocalTextNew(GetText(6), value.BuffDesc, value.BuffDescParam());
		ActivityBaseData.SaveFirstCheckRedDotState();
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
		Action value = () =>
		{
			CloseMe();
		};
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.WeeklyRogueCycleRefresh);
		confirmBoxDataNew.FunctionMap.Add(1, value);
		confirmBoxDataNew.FunctionMap.Add(0, value);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	protected override void OnBeforeShow()
	{
		if (CycleId != ActivityBaseData.CycleId)
		{
			OnCycleRefresh();
		}
		RefreshButton();
	}

	private void RefreshButton()
	{
		if (WeeklyRogueModel.Instance.HasLastInfo())
		{
			ConfirmButton.SetLocalTextNew("WeRougeHomePageButtonTextContinue");
		}
		else
		{
			ConfirmButton.SetLocalTextNew("WeRougeHomePageButtonTextStart");
		}
	}

	private void OnBtnConfirmClick(int _)
	{
		if (WeeklyRogueModel.Instance.HasLastInfo())
		{
			RogueWeeklyLastInfo lastInstInfo = ActivityBaseData.LastInstInfo;
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RoguelikeEnter);
			confirmBoxDataNew.IsEscViewTriggerCallBack = false;
			confirmBoxDataNew.SetTextArgs(lastInstInfo.CurLayer.ToString(), lastInstInfo.MaxLayer.ToString());
			Action value = () =>
			{
				if (RoleController.Instance.IsInRoleTrial())
				{
					GenericPromptController.Instance.ShowPromptByCode("TrialRoleDungeonsLimit");
				}
				else
				{
					WeeklyRogueController.Instance.RogueWeeklyStartRequest(new List<int>());
				}
			};
			Action value2 = () =>
			{
				WeeklyRogueController.Instance.InstanceSettleRequest((bool success) =>
				{
					if (success)
					{
						RefreshButton();
					}
				});
			};
			confirmBoxDataNew.FunctionMap.Add(1, value2);
			confirmBoxDataNew.FunctionMap.Add(2, value);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			return;
		}
		UiManager.Instance.OpenView(EUiViewName.WeeklyRogueRoleSelectView, null, (bool success, int viewId) =>
		{
			if (success && UiManager.Instance.IsViewShow(EUiViewName.WeeklyRogueActivityView))
			{
				UiManager.Instance.GetViewByName(EUiViewName.WeeklyRogueActivityView)?.AddChildViewById(viewId);
			}
		});
	}

	private void OnBtnHelpBtn()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable cycleConfig = ActivityBaseData.GetCycleConfig();
		HelpController instance = HelpController.Instance;
		RogueWeeklyCycle value = cycleConfig.Value;
		instance.OpenHelpById(value.HelpId);
	}
}
