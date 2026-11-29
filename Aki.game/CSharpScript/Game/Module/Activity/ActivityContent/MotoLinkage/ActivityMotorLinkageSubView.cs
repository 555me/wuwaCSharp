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

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotoLinkage;

public class ActivityMotorLinkageSubView : ActivitySubViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateButtonList_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityMotorLinkageSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityMotorLinkageSubView activityMotorLinkageSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<int> sortedIpList = activityMotorLinkageSubView.MotorData.GetSortedIpList();
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < activityMotorLinkageSubView.buttonDefineList.Length; i++)
					{
						int name = activityMotorLinkageSubView.buttonDefineList[i];
						MotorLinkageButton motorLinkageButton = new MotorLinkageButton();
						activityMotorLinkageSubView.ButtonList.Add(motorLinkageButton);
						motorLinkageButton.SetIpId(sortedIpList[i]);
						motorLinkageButton.SetClickCallback(activityMotorLinkageSubView.OnButtonClick);
						motorLinkageButton.SetEnterCallback(activityMotorLinkageSubView.OnButtonEnter);
						motorLinkageButton.SetExitCallback(activityMotorLinkageSubView.OnButtonExit);
						list.Add(motorLinkageButton.CreateThenShowByActorAsync(((UActorComponent)activityMotorLinkageSubView.GetItem(name)).GetOwner()));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateButtonList_003Ed__22>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityMotorLinkageSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityMotorLinkageSubView CS_0024_003C_003E8__locals8 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask> { CS_0024_003C_003E8__locals8.CreateButtonList() };
					CS_0024_003C_003E8__locals8.CommonInfoPanel = new ActivitySubViewGeneralInfo();
					CS_0024_003C_003E8__locals8.CommonInfoPanel?.SetData(CS_0024_003C_003E8__locals8.MotorData);
					CS_0024_003C_003E8__locals8.CommonInfoPanel?.SetClickFunc((ActivityBaseData? _) =>
					{
						CS_0024_003C_003E8__locals8.OnClickDetail();
					});
					list.Add(CS_0024_003C_003E8__locals8.CommonInfoPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals8.GetItem(0)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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

	private string[][] roleAnimNameDefine = new string[3][]
	{
		new string[2] { "RoleLDark", "RoleLBright" },
		new string[2] { "RoleMDark", "RoleMBright" },
		new string[2] { "RoleRDark", "RoleRBright" }
	};

	private int[] fxDefineList = new int[3] { 6, 7, 5 };

	private int[] buttonDefineList = new int[3] { 2, 3, 4 };

	private const int RESET_TIME_MS = 2000;

	private ActivitySubViewGeneralInfo? CommonInfoPanel;

	private readonly List<MotorLinkageButton> ButtonList = new List<MotorLinkageButton>();

	private bool[]? PlayerStateList;

	private TimerHandle? ResetStateHandle;

	private ActivityMotorLinkageData? MotorData => ActivityBaseData as ActivityMotorLinkageData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		CommonInfoPanel?.SetBtnText("MotorLinkage_Go");
		MotorData?.ReadRedDot();
	}

	protected override void OnRefreshView()
	{
		foreach (MotorLinkageButton button in ButtonList)
		{
			button.Refresh();
		}
		RefreshProgress();
		RefreshRedDot();
		RefreshTab();
	}

	protected override void OnBeforeDestroy()
	{
		CancelResetTimerHandle();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRedDotRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRedDotRefresh));
	}

	private void OnRedDotRefresh(int activityId)
	{
		if (activityId == MotorData?.Id)
		{
			OnRefreshView();
		}
	}

	private void RefreshTab()
	{
		EventSystem.Instance.Emit(EEventName.RefreshActivityTab, MotorData.Id);
	}

	public override void PlaySubViewSequence(string name, bool blockClick = false)
	{
		string name2 = name;
		if (name == "ShowView")
		{
			ActivityMotorLinkageData? motorData = MotorData;
			name2 = ((motorData == null || !motorData.CanSubViewPlayShowView()) ? "ShowView01" : "ShowView02");
		}
		base.PlaySubViewSequence(name2, blockClick);
	}

	private void RefreshProgress()
	{
		int allIpCurrentProgress = MotorData.GetAllIpCurrentProgress();
		int allIpTotalProgress = MotorData.GetAllIpTotalProgress();
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(allIpCurrentProgress + "/" + allIpTotalProgress, true);
		}
	}

	private void RefreshRedDot()
	{
		bool flag = MotorData.HasAnyRewardCanReceive();
		bool flag2 = MotorData.HasSkipRedDot();
		CommonInfoPanel?.SetFunctionRedDotVisible(flag2 | flag);
	}

	[AsyncStateMachine(typeof(_003CCreateButtonList_003Ed__22))]
	private UniTask CreateButtonList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateButtonList_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateButtonList_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickDetail()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			EventSystem.Instance.Emit<bool, EActivityViewState, bool?>(EEventName.SetActivityViewState, p1: false, EActivityViewState.Side, null);
			MotorData?.ReadSkipRedDot();
		});
	}

	private void OnButtonClick(int ipId)
	{
		UiManager.Instance.OpenView(EUiViewName.MotorLinkageRewardView, ipId);
		CancelTimerAndResetState();
		MotorData?.SetCanSubViewPlayShowView(value: true);
	}

	public override void OnCommonViewStateChange(bool show)
	{
		LevelSequencePlayer?.StopPlayingSequence();
		string sequenceName = (show ? "ShowView01" : "HideView01");
		LevelSequencePlayer?.PlaySequencePurely(sequenceName, blockClick: true);
		if (show)
		{
			CancelTimerAndResetState();
		}
	}

	private void OnButtonEnter(int ipId)
	{
		int num = IpToIndex(ipId);
		if (PlayerStateList == null)
		{
			PlayerStateList = new bool[roleAnimNameDefine.Length];
			for (int i = 0; i < PlayerStateList.Length; i++)
			{
				PlayerStateList[i] = true;
			}
		}
		CancelResetTimerHandle();
		bool flag = true;
		bool[] playerStateList = PlayerStateList;
		for (int j = 0; j < playerStateList.Length; j++)
		{
			if (!playerStateList[j])
			{
				flag = false;
				break;
			}
		}
		for (int k = 0; k < roleAnimNameDefine.Length; k++)
		{
			string[] array = roleAnimNameDefine[k];
			bool flag2 = num == k;
			if (flag2)
			{
				UUIItem? item = GetItem(fxDefineList[k]);
				if (item != null)
				{
					item.SetUIActive(true);
				}
				UUIItem? item2 = GetItem(fxDefineList[k]);
				if (item2 != null)
				{
					item2.SetAlpha(1f);
				}
			}
			if (PlayerStateList[k] != flag2 || flag)
			{
				PlayerStateList[k] = flag2;
				LevelSequencePlayer?.StopSequenceByKey(array[(!flag2) ? 1u : 0u]);
				LevelSequencePlayer?.PlaySequencePurely(array[flag2 ? 1u : 0u]);
			}
		}
	}

	private void OnButtonExit()
	{
		CancelResetTimerHandle();
		StartResetTimerHandle();
	}

	private void CancelTimerAndResetState()
	{
		CancelResetTimerHandle();
		ResetState();
	}

	private void ResetState()
	{
		if (PlayerStateList == null)
		{
			return;
		}
		for (int i = 0; i < roleAnimNameDefine.Length; i++)
		{
			string[] array = roleAnimNameDefine[i];
			int name = fxDefineList[i];
			UUIItem? item = GetItem(name);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			if (!PlayerStateList[i])
			{
				PlayerStateList[i] = true;
				LevelSequencePlayer?.StopSequenceByKey(array[0]);
				LevelSequencePlayer?.PlaySequencePurely(array[1]);
			}
		}
	}

	private void CancelResetTimerHandle()
	{
		if (ResetStateHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(ResetStateHandle);
			ResetStateHandle = null;
		}
	}

	private void StartResetTimerHandle()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		ResetStateHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			ResetState();
			ResetStateHandle = null;
		}), 2000f, (Stat)null, (string)null, true, 1f);
	}

	private int IpToIndex(int ipId)
	{
		return ActivityMotorLinkageController.Instance.ActivityData.GetSortedIpList().FindIndex((int id) => id == ipId);
	}
}
