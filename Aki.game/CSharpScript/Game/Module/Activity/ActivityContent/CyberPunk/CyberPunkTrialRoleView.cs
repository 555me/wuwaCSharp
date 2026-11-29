using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;

public class CyberPunkTrialRoleView : UiViewBase
{
	private class EComponent
	{
		public const int Caption = 0;

		public const int PnlRole1 = 1;

		public const int PnlRole2 = 2;

		public const int RemainTimeText = 3;

		public const int Spine1 = 4;

		public const int Spine2 = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CyberPunkTrialRoleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CyberPunkTrialRoleView cyberPunkTrialRoleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					cyberPunkTrialRoleView.CaptionItem = new PopupCaptionItem();
					cyberPunkTrialRoleView.RolePanel1 = new CyberPunkTrialRolePanel();
					cyberPunkTrialRoleView.RolePanel2 = new CyberPunkTrialRolePanel();
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						cyberPunkTrialRoleView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)cyberPunkTrialRoleView.GetItem(0)).GetOwner()),
						cyberPunkTrialRoleView.RolePanel1.CreateThenShowByActorAsync(((UActorComponent)cyberPunkTrialRoleView.GetItem(1)).GetOwner()),
						cyberPunkTrialRoleView.RolePanel2.CreateThenShowByActorAsync(((UActorComponent)cyberPunkTrialRoleView.GetItem(2)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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

	private PopupCaptionItem? CaptionItem;

	private CyberPunkTrialRolePanel? RolePanel1;

	private CyberPunkTrialRolePanel? RolePanel2;

	private CyberPunkData? ActivityData;

	private int ActivityId;

	public CyberPunkTrialRoleView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (5, typeof(USpineSkeletonAnimationComponent));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		CaptionItem.SetCloseCallBack(OnClickClose);
		CaptionItem.SetHelpCallBack(OnClickHelp);
		CaptionItem.SetHomeBtnShowState(state: true);
		InitData();
		RefreshView();
		PlaySpineIdle();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<IReadOnlySet<int>>(EEventName.OnActivityClose, OnActivityClose);
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnTrialStateChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<IReadOnlySet<int>>(EEventName.OnActivityClose, OnActivityClose);
		EventSystem.Instance.Remove<int>(EEventName.RefreshCommonActivityRedDot, OnTrialStateChange);
	}

	protected override void OnBeforeDestroy()
	{
		SetTrialRoleState(ERoleTrialFlowState.ActivityOff);
	}

	private void SetTrialRoleState(ERoleTrialFlowState state)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<EdgeRunnerTrial> readOnlyList = CyberPunkConfig.Instance?.GetTrialRoleListByCyberPunkActivityId(ActivityId);
		if (readOnlyList == null)
		{
			return;
		}
		foreach (EdgeRunnerTrial item in readOnlyList)
		{
			EdgeRunnerTrial current = item;
			if (ActivityModel.Instance.GetActivityById(current.ActivityId) is ActivityRoleTrialData activityRoleTrialData && (state != ERoleTrialFlowState.ActivityOff || !activityRoleTrialData.IsRoleInstanceOn()))
			{
				activityRoleTrialData.SetRoleTrialState(state);
			}
		}
	}

	private void InitData()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		List<ActivityBaseData> currentActivitiesByType = ActivityModel.Instance.GetCurrentActivitiesByType((ActivityType)100);
		if (currentActivitiesByType != null && currentActivitiesByType.Count > 0)
		{
			ActivityData = currentActivitiesByType[0] as CyberPunkData;
			ActivityId = ActivityData.Id;
		}
		if (ActivityData == null)
		{
			return;
		}
		IReadOnlyList<EdgeRunnerTrial> trialRoleListByCyberPunkActivityId = CyberPunkConfig.Instance.GetTrialRoleListByCyberPunkActivityId(ActivityId);
		if (trialRoleListByCyberPunkActivityId == null || trialRoleListByCyberPunkActivityId.Count == 0)
		{
			return;
		}
		EdgeRunnerTrial val;
		if (trialRoleListByCyberPunkActivityId.Count > 0)
		{
			CyberPunkTrialRolePanel? rolePanel = RolePanel1;
			if (rolePanel != null)
			{
				val = trialRoleListByCyberPunkActivityId[0];
				int id = val.Id;
				val = trialRoleListByCyberPunkActivityId[0];
				rolePanel.SetData(id, val.ActivityId, ActivityId);
			}
		}
		if (trialRoleListByCyberPunkActivityId.Count > 1)
		{
			CyberPunkTrialRolePanel? rolePanel2 = RolePanel2;
			if (rolePanel2 != null)
			{
				val = trialRoleListByCyberPunkActivityId[1];
				int id2 = val.Id;
				val = trialRoleListByCyberPunkActivityId[1];
				rolePanel2.SetData(id2, val.ActivityId, ActivityId);
			}
		}
	}

	private void RefreshView()
	{
		SetTrialRoleState(ERoleTrialFlowState.ActivityOn);
		RefreshRemainTime();
		RolePanel1?.RefreshPanel();
		RolePanel2?.RefreshPanel();
	}

	private void RefreshRemainTime()
	{
		if (ActivityData == null)
		{
			return;
		}
		(bool, string, long) timeVisibleAndRemainTime = ActivityModel.Instance.GetTimeVisibleAndRemainTime(ActivityData);
		bool item = timeVisibleAndRemainTime.Item1;
		string item2 = timeVisibleAndRemainTime.Item2;
		UUIText text = GetText(3);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(item);
			if (item)
			{
				text.SetText(item2, true);
			}
		}
	}

	private void PlaySpineIdle()
	{
		USpineSkeletonAnimationComponent spine = GetSpine(4);
		if (spine != null && ((UnrealObject)spine).IsValid())
		{
			spine.SetAnimation(0, "idle", true);
		}
		USpineSkeletonAnimationComponent spine2 = GetSpine(5);
		if (spine2 != null && ((UnrealObject)spine2).IsValid())
		{
			spine2.SetAnimation(0, "idle", true);
		}
	}

	private void OnClickClose()
	{
		CloseMe();
	}

	private void OnClickHelp()
	{
		HelpController.Instance.OpenHelpById(0);
	}

	private void OnActivityClose(IReadOnlySet<int> closeActivities)
	{
		if (CyberPunkController.Instance.CurrentActivityId == ActivityId)
		{
			CloseMe();
		}
	}

	private void OnTrialStateChange(int activityId)
	{
		if (activityId == ActivityId)
		{
			RolePanel1?.RefreshPanel();
			RolePanel2?.RefreshPanel();
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "BackToBattleViewBtn")
		{
			UActorComponent componentInChildren = ULGUIBPLibrary.GetComponentInChildren(GetRootActor(), TSubclassOf<UActorComponent>.op_Implicit(TsUiHomeHelper.StaticClass()), false);
			AActor val = ((componentInChildren != null) ? componentInChildren.GetOwner() : null);
			if (val == null)
			{
				return null;
			}
			UActorComponent componentInChildren2 = ULGUIBPLibrary.GetComponentInChildren(val, TSubclassOf<UActorComponent>.op_Implicit(UUIButtonComponent.StaticClass()), false);
			UActorComponent obj = ((componentInChildren2 is UUIButtonComponent) ? componentInChildren2 : null);
			UUIItem val2 = ((obj != null) ? ((ULGUIBehaviour)obj).GetRootComponent() : null);
			if (val2 == null)
			{
				return null;
			}
			return new UUIItem[2] { val2, val2 };
		}
		return null;
	}
}
