using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PhoneMessage;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivityChatItem : SyncGridProxyAbstract<PhoneMsgChatData>
{
	private enum EItemActivityComponent
	{
		SpriteColor,
		SpriteIconTask,
		TxtTaskState,
		TxtTaskName,
		BtnGoTo,
		SpriteFinish,
		PnlTag
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayActivityAnimationAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityChatItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityChatItem activityChatItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val = activityChatItem.LevelSequencePlayer.PlaySequenceAsync("In", stopPromise);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayActivityAnimationAsync_003Ed__13>(ref val2, ref this);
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

	private PhoneMsgChatData? PhoneMsgChatData;

	private LevelSequencePlayer? LevelSequencePlayer;

	private UiPanelBase? activitypre;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUISprite)),
			(6, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (4, new Action(OnGoToClick)) };
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		EventSystem.Instance.Add(EEventName.OnActivityUpdate, (Action)OnActivityUpdate);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnActivityUpdate, (Action)OnActivityUpdate);
	}

	private void OnActivityUpdate()
	{
		if (PhoneMsgChatData != null)
		{
			Refresh(PhoneMsgChatData);
		}
	}

	public override void Refresh(PhoneMsgChatData data)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		PhoneMsgChatData = data;
		if (!ActivityModel.Instance.IsActivityOpen(data.ActivityId))
		{
			SetActive(visibility: false);
			return;
		}
		SetActive(visibility: true);
		((UUIItem)GetSprite(5)).SetUIActive(false);
		ActivityBaseData activityById = ActivityModel.Instance.GetActivityById(data.ActivityId);
		string text = ((activityById != null) ? activityById.GetTitle() : "");
		GetText(3).SetText(text, true);
		if (activityById != null && activityById.LocalConfig.HasValue)
		{
			Activity value = activityById.LocalConfig.Value;
			int num = value.ShowTabTypeId;
			if (num != 4 && num != 5 && num != 8)
			{
				num = 0;
			}
			string resourceId = "SP_PhoneSystemActivity" + num;
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
			if (!string.IsNullOrEmpty(resourcePath))
			{
				SetSpriteByPath(resourcePath, GetSprite(1), setSize: false);
			}
		}
		Nullable phoneMsgConfig = PhoneMsgConfig.Instance.GetPhoneMsgConfig(data.ShortMessageId);
		if (activitypre == null && phoneMsgConfig.HasValue)
		{
			ShortMessage value2 = phoneMsgConfig.Value;
			if (!string.IsNullOrEmpty(value2.ActivityPre))
			{
				UUIItem item = GetItem(6);
				if (item != null)
				{
					activitypre = new UiPanelBase();
					UiPanelBase? uiPanelBase = activitypre;
					value2 = phoneMsgConfig.Value;
					uiPanelBase.CreateThenShowByPathAsync(value2.ActivityPre, item);
				}
			}
		}
		bool flag = activityById == null || activityById.IsHiddenByConfig() || IsJumpToActivityRestricted();
		if (data.ContentType == EChatMsgType.ActivityMainView)
		{
			flag = flag || !activityById.IsUnLock();
		}
		((UUIItem)GetText(2)).SetUIActive(true);
		if (flag)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "PhoneSystem_ConnotToActivity");
			((UUISelectableComponent)GetButton(4)).SetSelfInteractive(false);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "PhoneSystem_ToActivity");
			((UUISelectableComponent)GetButton(4)).SetSelfInteractive(true);
		}
	}

	private void OnGoToClick()
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (PhoneMsgChatData != null && PhoneMsgChatData.ActivityId != 0 && !IsJumpToActivityRestricted())
		{
			JumpToActivity(PhoneMsgChatData);
			Nullable phoneMsgConfig = PhoneMsgConfig.Instance.GetPhoneMsgConfig(PhoneMsgChatData.ShortMessageId);
			if (phoneMsgConfig.HasValue)
			{
				OnJumpInShortMessageLogEvent onJumpInShortMessageLogEvent = new OnJumpInShortMessageLogEvent();
				onJumpInShortMessageLogEvent.i_id = PhoneMsgChatData.ActivityId;
				onJumpInShortMessageLogEvent.i_type = (PhoneMsgChatData.IsGroupChat ? 1 : 2);
				ShortMessage value = phoneMsgConfig.Value;
				onJumpInShortMessageLogEvent.i_role_id = value.WhichChat;
				onJumpInShortMessageLogEvent.l_received_time = PhoneMsgChatData.UnLockTime;
				onJumpInShortMessageLogEvent.i_trigger_type = 3;
				onJumpInShortMessageLogEvent.i_config_id = PhoneMsgChatData.ActivityId;
				LogReportController.Instance.LogReport(onJumpInShortMessageLogEvent);
			}
		}
	}

	private void JumpToActivity(PhoneMsgChatData data)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		if (UiManager.Instance.GetViewByName(EUiViewName.QuestView) != null)
		{
			UiManager.Instance.CloseView(EUiViewName.QuestView);
		}
		if (UiManager.Instance.GetViewByName(EUiViewName.FunctionView) != null)
		{
			UiManager.Instance.CloseView(EUiViewName.FunctionView);
		}
		if (data.ContentType == EChatMsgType.ActivityMainView)
		{
			Nullable config = ConfigActivityViewNameById.GetConfig(data.ActivityId, true);
			if (config.HasValue)
			{
				ActivityViewName value = config.Value;
				if (!string.IsNullOrEmpty(value.ViewName))
				{
					value = config.Value;
					IActivityControllerBase activityController = ActivityManager.GetActivityController(value.Type);
					if (activityController != null)
					{
						value = config.Value;
						UniTaskExtensions.Forget<bool>(activityController.OpenViewByViewName((EUiViewName)value.ViewName, data.ActivityId));
						if (UiManager.Instance.GetViewByName(EUiViewName.CommonActivityView) != null)
						{
							UiManager.Instance.CloseView(EUiViewName.CommonActivityView);
						}
						ClosePhoneMsgViews();
						return;
					}
				}
			}
			Log.Instance.Error((ELogModule)316, (ELogAuthor)44, "活动主界面跳转缺少 ActivityViewName 配置，回退到活动中心", new ReadOnlySpan<(string, object)>(("activityId", (object)data.ActivityId)));
			ActivityController.Instance.OpenActivityById(data.ActivityId);
		}
		else
		{
			ActivityController.Instance.OpenActivityById(data.ActivityId);
		}
	}

	private static bool IsJumpToActivityRestricted()
	{
		return GameModeController.Instance.IsInInstance();
	}

	private void ClosePhoneMsgViews()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.PhoneMsgPanelViewBig))
		{
			UiManager.Instance.CloseView(EUiViewName.PhoneMsgPanelViewBig);
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.PhoneMsgPanelViewSmall))
		{
			UiManager.Instance.CloseView(EUiViewName.PhoneMsgPanelViewSmall);
		}
	}

	[AsyncStateMachine(typeof(_003CPlayActivityAnimationAsync_003Ed__13))]
	public UniTask PlayActivityAnimationAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayActivityAnimationAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayActivityAnimationAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void StopActivityAnimation()
	{
		LevelSequencePlayer.StopSequenceByKey("In", needEvent: false, toLastFrame: true);
	}
}
