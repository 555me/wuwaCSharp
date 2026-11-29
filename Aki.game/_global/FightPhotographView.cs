using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Render;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FightPhotographView : PhotographView
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FightPhotographView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FightPhotographView fightPhotographView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Kuro.DLSS.EnableFixDof 1", (APlayerController)null);
					FightPhotoModel.Instance.RefreshTabList();
					UniTask val = ((PhotographView)fightPhotographView).OnBeforeStartAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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

	private bool IsFinishTask;

	private bool LastStatus;

	private long ColorAdjustOpenMs;

	public FightPhotographView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		FightPhotoModel.Instance.RefreshTabList();
		RefreshFightPhotoOptionTab();
	}

	protected override void OnAfterShow()
	{
		base.OnAfterShow();
		ColorAdjustOpenMs = DateTimeOffset.Now.ToUnixTimeMilliseconds();
		RenderModuleModel.Instance?.EnableForceTickCharRenderShell("FightPhotographView OnAfterShow");
		AudioSystem.Instance.SetState("game_sys_fightphoto", "pause", true);
		TryAddTag();
	}

	protected override void OnAfterHide()
	{
		base.OnAfterHide();
		AccumulateColorAdjustDuration();
	}

	private void AccumulateColorAdjustDuration()
	{
		if (ColorAdjustOpenMs > 0)
		{
			FightPhotoController.Instance?.AddColorAdjustDuration(DateTimeOffset.Now.ToUnixTimeMilliseconds() - ColorAdjustOpenMs);
			ColorAdjustOpenMs = 0L;
		}
	}

	protected override void OnAddEventListener()
	{
		base.OnAddEventListener();
		EventSystem.Instance.Add(EEventName.NotifyBtFightPhotoTaskFinish, (Action)OnFightPhotoTaskFinish);
	}

	protected override void OnAfterTick(float delta)
	{
		RefreshFightPhotoMissionState();
		if (PhotographController.Instance.CurrentBtNode == null || IsFinishTask)
		{
			UiBehaviorLevelSequence? uiViewSequence = UiViewSequence;
			if (uiViewSequence != null && uiViewSequence.HasSequenceNameInPlaying("Loop"))
			{
				UiViewSequence.StopSequenceByKey("Loop", needEvent: false, toLastFrame: true);
			}
			return;
		}
		bool flag = PhotographController.Instance.IsSatisfyAllConditions();
		if (LastStatus != flag)
		{
			LastStatus = flag;
			if (flag)
			{
				UiViewSequence.PlaySequence("ShowChanging");
				UiViewSequence.PlaySequence("Loop");
			}
			else
			{
				UiViewSequence.StopSequenceByKey("Loop", needEvent: false, toLastFrame: true);
			}
		}
	}

	protected override void OnRemoveEventListener()
	{
		base.OnRemoveEventListener();
		EventSystem.Instance.Remove(EEventName.NotifyBtFightPhotoTaskFinish, (Action)OnFightPhotoTaskFinish);
	}

	protected override void OnBeforeDestroy()
	{
		AccumulateColorAdjustDuration();
		RenderModuleModel.Instance?.DisableForceTickCharRenderShell("FightPhotographView OnBeforeDestroy");
		AudioSystem.Instance.SetState("game_sys_fightphoto", "none", true);
		TryRemoveTag();
		PhotographController.SetFightPhotographSetupOption(EFightPhotoSetupOptionType.TiltAngle, 0, isInit: true);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Kuro.DLSS.EnableFixDof 0", (APlayerController)null);
		base.OnBeforeDestroy();
	}

	private void TryAddTag()
	{
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity != null && getCurrentEntity.Valid && getCurrentEntity.Entity != null && ((ObjectBase)getCurrentEntity.Entity).Valid)
		{
			BaseTagComponent component = ((Entity)getCurrentEntity.Entity).GetComponent<BaseTagComponent>();
			if (component != null && !component.HasTag(GameplayTagDefine.EGameplayTagId["系统.活动.拍照活动.虚化调整子镜头"]))
			{
				component.AddTag(GameplayTagDefine.EGameplayTagId["系统.活动.拍照活动.虚化调整子镜头"]);
			}
		}
	}

	private void TryRemoveTag()
	{
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity != null && getCurrentEntity.Valid && getCurrentEntity.Entity != null && ((ObjectBase)getCurrentEntity.Entity).Valid)
		{
			BaseTagComponent component = ((Entity)getCurrentEntity.Entity).GetComponent<BaseTagComponent>();
			if (component != null && component.HasTag(GameplayTagDefine.EGameplayTagId["系统.活动.拍照活动.虚化调整子镜头"]))
			{
				component.RemoveTag(GameplayTagDefine.EGameplayTagId["系统.活动.拍照活动.虚化调整子镜头"]);
			}
		}
	}

	private void OnFightPhotoTaskFinish()
	{
		IsFinishTask = true;
	}

	protected override void OnBackButtonClicked()
	{
		if (PhotographController.Instance.IsFightPhotoCanSettle())
		{
			UiManager.Instance.OpenView(EUiViewName.FightPhotoResultView);
			return;
		}
		PhotographController.Instance.CloseFightPhotographMode();
		FilterSettingController.Instance.ApplyFilterSetting();
	}
}
