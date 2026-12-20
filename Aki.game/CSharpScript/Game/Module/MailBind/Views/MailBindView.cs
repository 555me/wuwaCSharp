using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.MailBind.Views;

public class MailBindView : UiViewBase
{
	private enum EComponents
	{
		TitleItem,
		DescriptionItem,
		RewardListItem,
		FunctionAreaItem,
		CaptionItem,
		HasRewardItem,
		UnDoneItem,
		ReceiveButton
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MailBindView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MailBindView mailBindView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (mailBindView.OpenParam == null)
					{
						Log.Instance.Error((ELogModule)202, (ELogAuthor)44, "邮箱绑定界面必须传入参数", default(ReadOnlySpan<(string, object)>));
					}
					object openParam = mailBindView.OpenParam;
					bool flag = default;
					int num2;
					if (openParam is bool)
					{
						flag = (bool)openParam;
						num2 = 1;
					}
					else
					{
						num2 = 0;
					}
					mailBindView.IsGlobalSdk = (byte)((uint)num2 & (flag ? 1u : 0u)) != 0;
					UUIItem item = mailBindView.GetItem(0);
					mailBindView.TitleComponent = new ActivityTitleTypeA();
					UUIItem item2 = mailBindView.GetItem(1);
					mailBindView.DescriptionComponent = new ActivityDescriptionTypeA();
					UUIItem item3 = mailBindView.GetItem(2);
					mailBindView.RewardListComponent = new ActivityRewardList<CommonItemSmallItemGrid, TItem>();
					UUIItem item4 = mailBindView.GetItem(3);
					mailBindView.FunctionalComponent = new ActivityFunctionalTypeA(null);
					mailBindView.CaptionItem = new PopupCaptionItem(mailBindView.GetItem(4));
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						mailBindView.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()),
						mailBindView.DescriptionComponent.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner()),
						mailBindView.RewardListComponent.CreateThenShowByActorAsync(((UActorComponent)item3).GetOwner()),
						mailBindView.FunctionalComponent.CreateThenShowByActorAsync(((UActorComponent)item4).GetOwner())
					});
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnCreateAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = MailBindController.Instance.MailBindInfoRequestAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnCreateAsync_003Ed__8>(ref val, ref this);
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

	private ActivityTitleTypeA? TitleComponent;

	private ActivityDescriptionTypeA? DescriptionComponent;

	private ActivityRewardList<CommonItemSmallItemGrid, TItem>? RewardListComponent;

	private ActivityFunctionalTypeA? FunctionalComponent;

	private PopupCaptionItem? CaptionItem;

	private bool IsGlobalSdk;

	public MailBindView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__8))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (7, new Action(OnRewardButtonClick)) };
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
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		string textId = (IsGlobalSdk ? "Mail_Activity_Function_Entry02" : "Mail_Activity_Function_Entry01");
		CaptionItem.SetTitleByTextIdAndArgNew(textId);
		CaptionItem.SetCloseCallBack(OnBackBtnClick);
		CaptionItem?.SetHelpCallBack(OnHelpButtonClick);
		string titleIconByResourceId = (IsGlobalSdk ? "SP_MailBindIcon" : "SP_KuroStreetIcon");
		CaptionItem.SetTitleIconByResourceId(titleIconByResourceId);
		string textId2 = (IsGlobalSdk ? "Mail_Activity_Title02" : "Mail_Activity_Title");
		TitleComponent.SetTitleByTextId(textId2);
		TitleComponent.SetSubTitleVisible(bVisible: false);
		string textId3 = (IsGlobalSdk ? "Mail_Activity_Desc02" : "Mail_Activity_Desc01");
		DescriptionComponent.SetContentByTextId(textId3);
		int? intConfig = ConfigCommonParamById.GetIntConfig("MailBindReward");
		if (intConfig.HasValue)
		{
			List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(intConfig.Value);
			RewardListComponent.InitGridLayout(RewardListComponent.InitCommonGridItem);
			RewardListComponent.RefreshItemLayout(dropPackagePreviewItemList);
			string textId4 = (IsGlobalSdk ? "Mail_Activity_Binding" : "Mail_Activity_Login");
			FunctionalComponent.FunctionButton.SetFunction(OnGotoMailBindBtnClick);
			FunctionalComponent.FunctionButton.SetLocalTextNew(textId4);
			string textId5 = (IsGlobalSdk ? "Mail_Activity_Finish02" : "Mail_Activity_Finish01");
			FunctionalComponent.SetActivateTextByTextId(textId5);
			MailBindController.Instance.RecordMailBindNextShowRedDotTime();
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnMailBindInfoNotify, (Action)OnMailBindInfoNotify);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnMailBindInfoNotify, (Action)OnMailBindInfoNotify);
	}

	protected override void OnBeforeShow()
	{
		Refresh();
	}

	private void OnGotoMailBindBtnClick()
	{
		MailBindController.Instance.MailBindRequest();
		if (IsGlobalSdk)
		{
			KuroSdkController.Instance.PostKuroSdkEvent(EKuroSdkEventKey.KuroOpenUserCenter);
		}
		else
		{
			ChannelController.Instance.OpenKuroStreet();
		}
		MailBindController.Instance.RecordMailBindJumpToWebView();
	}

	private void OnBackBtnClick()
	{
		CloseMe();
	}

	private void OnRewardButtonClick()
	{
		MailBindController.Instance.MailBindRewardRequest();
	}

	private void OnHelpButtonClick()
	{
		int? intConfig = ConfigCommonParamById.GetIntConfig(IsGlobalSdk ? "Mail_Activity_HelpId02" : "Mail_Activity_HelpId01");
		if (intConfig.HasValue)
		{
			HelpController.Instance.OpenHelpById(intConfig.Value);
		}
	}

	private void OnMailBindInfoNotify()
	{
		Refresh();
	}

	public void Refresh()
	{
		RefreshTimerText();
		RefreshState();
	}

	private void RefreshTimerText()
	{
		MailBindModel instance = MailBindModel.Instance;
		bool flag = IsGlobalSdk && instance.GetIsReward();
		TitleComponent.SetTimeTextVisible(flag);
		if (flag)
		{
			string timeTextByText = instance.GetRemainTimeText(instance.GetCloseTime()) ?? "";
			TitleComponent.SetTimeTextByText(timeTextByText);
		}
	}

	private void RefreshState()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		EMailBindState state = MailBindModel.Instance.GetState();
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(state == EMailBindState.NotBind);
		}
		UUIButtonComponent? button = GetButton(7);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(state == EMailBindState.CanReward);
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(state == EMailBindState.HasReward);
		}
		FunctionalComponent.SetLockConditionButtonVisible(bVisible: false);
		FunctionalComponent.SetActivatePanelConditionVisible(state != EMailBindState.NotBind);
		FunctionalComponent.FunctionButton?.SetUiActive(state == EMailBindState.NotBind);
	}
}
