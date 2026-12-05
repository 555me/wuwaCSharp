using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivitySoarSubView : ActivitySubViewBase
{
	private class EComponents
	{
		public const int ItemCommonInfo = 0;

		public const int SpriteUnlock = 1;

		public const int ItemLock = 2;

		public const int TextState = 3;

		public const int ItemMale = 4;

		public const int ItemFemale = 5;

		public const int TextDesc = 6;

		public const int NiagaraUnlock = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySoarSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySoarSubView activitySoarSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					activitySoarSubView.CommonInfoPanel = new ActivitySubViewGeneralInfo();
					activitySoarSubView.CommonInfoPanel.SetData(activitySoarSubView.ActivityData);
					UniTask val = activitySoarSubView.CommonInfoPanel.CreateThenShowByActorAsync(((UActorComponent)activitySoarSubView.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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
				activitySoarSubView.CommonInfoPanel.SetBtnText("LongShanStage_Join01");
				activitySoarSubView.CommonInfoPanel.SetClickFunc(activitySoarSubView.OnConfirmBtnClick);
				bool flag = PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Female;
				UUIItem? item = activitySoarSubView.GetItem(5);
				if (item != null)
				{
					item.SetUIActive(flag);
				}
				UUIItem? item2 = activitySoarSubView.GetItem(4);
				if (item2 != null)
				{
					item2.SetUIActive(!flag);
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

	protected ActivitySoarData? ActivityData;

	protected ActivitySubViewGeneralInfo? CommonInfoPanel;

	private bool IsShowConfirmBox;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUINiagara));
		ComponentRegisterInfos = list;
	}

	protected override void OnSetData()
	{
		ActivityData = (ActivitySoarData)ActivityBaseData;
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

	protected override void OnRefreshView()
	{
		bool flag = FunctionModel.Instance.IsOpen(10026010);
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(flag);
		}
		UUINiagara? uiNiagara = GetUiNiagara(7);
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetUIActive(flag);
		}
		string textStringId = (flag ? "JinZhouFly_FunctionUnLock" : "JinZhouFly_FunctionLock");
		LguiUtil.Instance.SetLocalTextNew(GetText(3), textStringId);
		string textStringId2 = (flag ? "JinZhouFly_FunctionUnLockDes" : "JinZhouFly_FunctionLockDes");
		LguiUtil.Instance.SetLocalTextNew(GetText(6), textStringId2);
		CommonInfoPanel?.RefreshView();
		bool redPointShowState = ActivityData.RedPointShowState;
		CommonInfoPanel?.SetFunctionRedDotVisible(redPointShowState);
		if (QuestNewModel.Instance.CheckQuestFinished(ActivityData.GetQuestId()))
		{
			ActivityFunctionalTypeA? activityFunctionalTypeA = CommonInfoPanel?.GetFunctional();
			activityFunctionalTypeA.FunctionButton.SetUiActive(visibility: false);
			activityFunctionalTypeA.SetPanelConditionVisible(bVisible: false);
			activityFunctionalTypeA.SetActivatePanelConditionVisible(bVisible: true);
			activityFunctionalTypeA.SetActivateTextByTextId("DangoMonopoly_title_21");
		}
	}

	protected override void OnTimer(float gap)
	{
		if (!IsShowConfirmBox && !ActivityData.CheckIfInShowTime())
		{
			IsShowConfirmBox = true;
			ActivityModel.Instance.RefreshShowingActivities();
		}
	}

	private void OnConfirmBtnClick(ActivityBaseData? _)
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			ActivityData.SaveFirstClick();
			UiManager.Instance.OpenView(EUiViewName.QuestView, ActivityData.GetQuestId());
		});
	}
}
