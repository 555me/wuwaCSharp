using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.ActivityPOI;

public class ActivityPoiSubView : ActivitySubViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityPoiSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityPoiSubView activityPoiSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					activityPoiSubView.CommonInfoPanel = new ActivitySubViewGeneralInfo();
					activityPoiSubView.CommonInfoPanel.SetData(activityPoiSubView.ActivityBaseData);
					activityPoiSubView.CommonInfoPanel.SetClickFunc(activityPoiSubView.OnConfirmBtnClick);
					AActor owner = ((UActorComponent)activityPoiSubView.GetItem(0)).GetOwner();
					UniTask val = activityPoiSubView.CommonInfoPanel.CreateThenShowByActorAsync(owner);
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
				if (activityPoiSubView.ActivityBaseData != null)
				{
					Nullable config = ConfigRoleGuideActivityById.GetConfig(activityPoiSubView.ActivityBaseData.Id, true);
					if (config.HasValue)
					{
						RoleGuideActivity value = config.Value;
						if (value.HideRemainingTime)
						{
							activityPoiSubView.CommonInfoPanel.HideRemainTime();
						}
					}
				}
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

	protected ActivitySubViewGeneralInfo? CommonInfoPanel;

	protected new ActivityPoiData? ActivityBaseData => base.ActivityBaseData as ActivityPoiData;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	protected override void OnAddEventListener()
	{
	}

	protected override void OnRemoveEventListener()
	{
	}

	private void OnConfirmBtnClick(ActivityBaseData? _)
	{
		if (!ActivityBaseData.GetPreGuideQuestFinishState())
		{
			ActivityController.Instance.JumpToViewOrOpenPreGuideQuest(ActivityBaseData, EUiViewName.QuestView);
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.QuestView, ActivityBaseData.RoleQuestId);
		}
	}

	protected override void OnRefreshView()
	{
		CommonInfoPanel.SetBtnText("PrefabTextItem_2329755894_Text");
		CommonInfoPanel?.RefreshFunction();
		if (ActivityBaseData.FinishShowState)
		{
			CommonInfoPanel?.GetFunctional()?.FunctionButton?.SetUiActive(visibility: false);
			CommonInfoPanel?.GetFunctional()?.SetPanelConditionVisible(bVisible: false);
			CommonInfoPanel?.GetFunctional()?.SetActivatePanelConditionVisible(bVisible: true);
		}
	}
}
