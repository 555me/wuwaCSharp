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

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class SpringManorSubView : ActivitySubViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpringManorSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpringManorSubView springManorSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					springManorSubView.InfoItem = new ActivitySubViewGeneralInfo();
					springManorSubView.InfoItem.SetData(springManorSubView.ActivityBaseData);
					list.Add(springManorSubView.InfoItem.CreateThenShowByActorAsync(((UActorComponent)springManorSubView.GetItem(0)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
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

	private ActivitySubViewGeneralInfo? InfoItem;

	protected new SpringManorData? ActivityBaseData => base.ActivityBaseData as SpringManorData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIArtText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUISprite)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIText)),
			(10, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (8, new Action(OnClickRewardBtn)) };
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

	protected override void OnStart()
	{
		InfoItem?.SetClickFunc(OnClickEnter);
		ActivityBaseData?.ReadFirstOpenRedDot();
	}

	protected override void OnBeforeShow()
	{
		OnRefreshView();
	}

	protected override void OnRefreshView()
	{
		RefreshAtmosphere();
		RefreshReward();
		RefreshInfo();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshRedDot);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshRedDot));
	}

	private void OnRefreshRedDot(int activityId)
	{
		if (activityId == ActivityBaseData?.Id)
		{
			RefreshReward();
			RefreshInfo();
		}
	}

	private void RefreshInfo()
	{
		string text = "";
		text = ((!ActivityBaseData.GetPreGuideQuestFinishState()) ? "JumpToQuestText" : "Spring26_Entrance_Button");
		InfoItem?.SetBtnText(text);
		RefreshFuncButtonRedDot();
	}

	private void RefreshAtmosphere()
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		bool flag = ActivityBaseData?.IsUnLock() ?? false;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (!flag)
		{
			return;
		}
		SpringManorModel instance = SpringManorModel.Instance;
		int atmosphereLevel = instance.GetAtmosphereLevel();
		int atmosphere = instance.ActivityData.GetAtmosphere();
		int nextLevel = instance.GetNextLevel();
		int levelNeedExp = instance.GetLevelNeedExp(nextLevel);
		RefreshAtmosphereProgressText(atmosphereLevel, atmosphere, levelNeedExp);
		Nullable val = SpringManorConfig.Instance?.GetLevelConfigById(atmosphereLevel);
		if (!val.HasValue)
		{
			Log.Instance.Error((ELogModule)324, (ELogAuthor)91, $"获取不到等级配置！{atmosphereLevel}", default(ReadOnlySpan<(string, object)>));
			return;
		}
		MathUtils instance2 = MathUtils.Instance;
		AtmosphereLevel value = val.Value;
		int num = atmosphere - value.AtmosphereNeed;
		value = val.Value;
		int num2 = instance2.Clamp(num / value.AtmosphereNext, 0, 1);
		UUISprite? sprite = GetSprite(7);
		if (sprite != null)
		{
			sprite.SetFillAmount((float)num2);
		}
	}

	private void RefreshAtmosphereProgressText(int curLevel, int curProgress, int targetProgress)
	{
		UUIArtText? artText = GetArtText(4);
		if (artText != null)
		{
			artText.SetText(curLevel.ToString());
		}
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText(curProgress.ToString(), true);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "Spring26_Atmosphere_TargetProgress", new _003C_003Ez__ReadOnlySingleElementList<object>(targetProgress.ToString()));
	}

	private void RefreshFuncButtonRedDot()
	{
		SpringManorData? activityBaseData = ActivityBaseData;
		if (activityBaseData != null && activityBaseData.IsUnLock())
		{
			InfoItem?.SetFunctionRedDotVisible(ActivityBaseData?.HasActivityRedDot() ?? false);
		}
	}

	private void RefreshReward()
	{
		int currentRewardTaskProgress = ActivityBaseData.GetCurrentRewardTaskProgress();
		int totalRewardTaskProgress = ActivityBaseData.GetTotalRewardTaskProgress();
		UUIText? text = GetText(9);
		if (text != null)
		{
			text.SetText($"{currentRewardTaskProgress}/{totalRewardTaskProgress}", true);
		}
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(ActivityBaseData.HasRewardRedDot());
		}
	}

	private void OnClickRewardBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.SpringManorRewardView);
	}

	private void OnClickEnter(ActivityBaseData? _)
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			if (!ActivityBaseData.GetPreGuideQuestFinishState())
			{
				int unFinishPreGuideQuestId = ActivityBaseData.GetUnFinishPreGuideQuestId();
				UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
			}
			else
			{
				GameModeModel instance = GameModeModel.Instance;
				if (instance != null && instance.IsMulti)
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("ErrorCode_2000015_Text");
				}
				else if (QuestNewModel.Instance.IsInFocusMode())
				{
					ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.CloseFocusQuestTips)
					{
						FunctionMap = { 
						{
							2,
							(Action)(() =>
							{
								int curFocusQuestId = QuestNewModel.Instance.GetCurFocusQuestId();
								QuestNewController.Instance.RequestCancelQuestFocusMode(curFocusQuestId, () =>
								{
									SpringManorController.Instance?.EnterBigWorldInstRequestAndUnTrackQuest();
								});
							})
						} }
					};
					ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
				}
				else
				{
					SpringManorController.Instance?.EnterBigWorldInstRequestAndUnTrackQuest();
				}
			}
		});
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "Spring_ConfirmBtn")
		{
			UUIItem val = InfoItem?.GetFunctionalButtonItem();
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		return null;
	}
}
