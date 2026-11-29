using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.CiacconaGal;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CiacconaActivitySubView : ActivitySubViewBase
{
	private class EComponentDefine
	{
		public const int ItemCommonActivityInfo = 0;

		public const int ItemBtnConfirm = 1;

		public const int ItemRedDot = 2;

		public const int LayoutEndings = 3;

		public const int ItemEndingIcon = 4;

		public const int TextProgress = 5;

		public const int SpriteProgress = 6;

		public const int ItemEndings = 7;

		public const int ItemProgress = 8;

		public const int ItemProgressReward = 9;

		public const int ItemEndingReward = 10;

		public const int ItemQuestTips = 11;

		public const int TextRewardLimitTime = 12;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CiacconaActivitySubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CiacconaActivitySubView ciacconaActivitySubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					ciacconaActivitySubView.CommonActivityInfo = new CiacconaActivityInfoPanel(ciacconaActivitySubView.ActivityBaseData);
					ciacconaActivitySubView.EndingRewardItem = new ActivityCircleButtonItem();
					ciacconaActivitySubView.ProgressRewardItem = new ActivityCircleButtonItem();
					ciacconaActivitySubView.QuestTipsItem = new ActivityQuestTipsItem();
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						ciacconaActivitySubView.CommonActivityInfo.CreateThenShowByActorAsync(((UActorComponent)ciacconaActivitySubView.GetItem(0)).GetOwner()),
						ciacconaActivitySubView.EndingRewardItem.CreateThenShowByActorAsync(((UActorComponent)ciacconaActivitySubView.GetItem(10)).GetOwner()),
						ciacconaActivitySubView.ProgressRewardItem.CreateThenShowByActorAsync(((UActorComponent)ciacconaActivitySubView.GetItem(9)).GetOwner()),
						ciacconaActivitySubView.QuestTipsItem.CreateThenShowByActorAsync(((UActorComponent)ciacconaActivitySubView.GetItem(11)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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
				ciacconaActivitySubView.EndingRewardItem.SetOnClick(ciacconaActivitySubView.OnEndingRewardClick);
				ciacconaActivitySubView.ProgressRewardItem.SetOnClick(ciacconaActivitySubView.OnProgressRewardClick);
				ciacconaActivitySubView.LayoutEndings = new GenericLayout<CiacconaEndingIcon, CiacconaGalEndingData>((UUILayoutBase)(object)ciacconaActivitySubView.GetHorizontalLayout(3), ciacconaActivitySubView.GetEndingItem);
				ciacconaActivitySubView.QuestTipsItem.SetRewardButtonFunction(ciacconaActivitySubView.OnQuestTipsClick);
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

	private CiacconaActivityInfoPanel CommonActivityInfo;

	private GenericLayout<CiacconaEndingIcon, CiacconaGalEndingData> LayoutEndings;

	private ActivityCircleButtonItem EndingRewardItem;

	private ActivityCircleButtonItem ProgressRewardItem;

	private ActivityQuestTipsItem QuestTipsItem;

	protected override void OnRegisterComponent()
	{
		int num = 13;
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
		span[num2] = (3, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIText));
		ComponentRegisterInfos = list;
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
		Refresh();
	}

	protected override void OnBeforeDestroy()
	{
		EndingRewardItem?.UnBindRedDot();
		ProgressRewardItem?.UnBindRedDot();
	}

	protected override void OnRefreshView()
	{
		Refresh();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnCiacconaActivityStateUpdate, (Action)OnDataUpdate);
		EventSystem.Instance.Add(EEventName.OnCiacconaChapterDataUpdate, (Action)OnDataUpdate);
		EventSystem.Instance.Add(EEventName.OnCiacconaEndingDataUpdate, (Action)OnDataUpdate);
		EventSystem.Instance.Add(EEventName.OnCiacconaRewardDataUpdate, (Action)OnDataUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnCiacconaActivityStateUpdate, (Action)OnDataUpdate);
		EventSystem.Instance.Remove(EEventName.OnCiacconaChapterDataUpdate, (Action)OnDataUpdate);
		EventSystem.Instance.Remove(EEventName.OnCiacconaEndingDataUpdate, (Action)OnDataUpdate);
		EventSystem.Instance.Remove(EEventName.OnCiacconaRewardDataUpdate, (Action)OnDataUpdate);
	}

	protected override void OnTimer(float _)
	{
		CiacconaGalActivityData activityDataById = CiacconaGalModel.Instance.GetActivityDataById(ActivityBaseData?.Id ?? 0);
		if (activityDataById != null)
		{
			ProgressRewardItem?.SetUiActive(activityDataById.IsInRewardTime && activityDataById.State2Unlock);
			UUIItem? item = GetItem(8);
			if (item != null)
			{
				item.SetUIActive(activityDataById.State2Unlock && activityDataById.IsInRewardTime);
			}
			RefreshRewardTimeText();
		}
	}

	private void Refresh()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		CommonActivityInfo.SetTitle(ActivityBaseData.GetTitle());
		Nullable localConfig = ActivityBaseData.LocalConfig;
		CiacconaActivityInfoPanel commonActivityInfo = CommonActivityInfo;
		object obj;
		Activity valueOrDefault;
		if (!localConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = localConfig.GetValueOrDefault();
			obj = valueOrDefault.DescTheme;
		}
		bool visible = !StringUtils.IsEmpty((string)obj);
		object obj2;
		if (!localConfig.HasValue)
		{
			obj2 = null;
		}
		else
		{
			valueOrDefault = localConfig.GetValueOrDefault();
			obj2 = valueOrDefault.DescTheme;
		}
		if (obj2 == null)
		{
			obj2 = "";
		}
		commonActivityInfo.SetSubTitle(visible, (string)obj2);
		CiacconaActivityInfoPanel commonActivityInfo2 = CommonActivityInfo;
		object obj3;
		if (!localConfig.HasValue)
		{
			obj3 = null;
		}
		else
		{
			valueOrDefault = localConfig.GetValueOrDefault();
			obj3 = valueOrDefault.Desc;
		}
		bool visible2 = !StringUtils.IsEmpty((string)obj3);
		object obj4;
		if (!localConfig.HasValue)
		{
			obj4 = null;
		}
		else
		{
			valueOrDefault = localConfig.GetValueOrDefault();
			obj4 = valueOrDefault.Desc;
		}
		if (obj4 == null)
		{
			obj4 = "";
		}
		commonActivityInfo2.SetDesc(visible2, (string)obj4);
		CommonActivityInfo.SetReward(visible: true, ActivityBaseData.GetPreviewReward());
		RefreshTimeText();
		CiacconaGalActivityData activityDataById = CiacconaGalModel.Instance.GetActivityDataById(ActivityBaseData.Id);
		CommonActivityInfo.RefreshFunctionArea();
		CiacconaGalEndingData[] allEndingDataList = CiacconaGalModel.Instance.GetAllEndingDataList();
		LayoutEndings.RefreshByData(allEndingDataList);
		GetItem(7).SetUIActive(false);
		var (num, num2) = CiacconaGalModel.Instance.GetProgressRewardProgress();
		GetSprite(6).fillAmount = (float)num / (float)num2;
		GetText(5).SetText($"{num}/{num2}", true);
		GetItem(8).SetUIActive(activityDataById.State2Unlock && activityDataById.IsInRewardTime);
		RefreshRewardTimeText();
		QuestTipsItem.SetContentByTextId(activityDataById.RecommendQuestTipsTextId);
		QuestTipsItem.SetUiActive(activityDataById.RecommendQuestId > 0 && !QuestNewModel.Instance.CheckQuestFinished(activityDataById.RecommendQuestId));
		var (value, value2) = CiacconaGalModel.Instance.GetEndingProgress();
		EndingRewardItem.SetSubText($"{value}/{value2}");
		EndingRewardItem.SetUiActive(activityDataById.State3Unlock);
		EndingRewardItem.SetRedDotVisible(CiacconaGalModel.Instance.HasAnyEndingReward());
		ProgressRewardItem.SetSubText($"{num}/{num2}");
		ProgressRewardItem.SetUiActive(activityDataById.IsInRewardTime && activityDataById.State2Unlock);
		ProgressRewardItem.SetRedDotVisible(CiacconaGalModel.Instance.HasAnyProgressReward());
	}

	private void RefreshTimeText()
	{
		string item = GetTimeVisibleAndRemainTime().Item2;
		CommonActivityInfo?.SetTimer(visible: false, item);
	}

	private void RefreshRewardTimeText()
	{
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew("Xkjsx_Rewards_Timeless", (string)null);
		string rewardRemainTimeStr = CiacconaGalModel.Instance.ActivityData.RewardRemainTimeStr;
		string text = localTextNew + " " + rewardRemainTimeStr;
		UUIText? text2 = GetText(12);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	private CiacconaEndingIcon GetEndingItem()
	{
		return new CiacconaEndingIcon();
	}

	private void OnEndingRewardClick()
	{
		CiacconaGalController.Instance.OpenEndingView();
	}

	private void OnProgressRewardClick()
	{
		CiacconaGalController.Instance.OpenRewardViewByActivityId(ActivityBaseData.Id);
	}

	private void OnQuestTipsClick()
	{
		CiacconaGalActivityData activityDataById = CiacconaGalModel.Instance.GetActivityDataById(ActivityBaseData.Id);
		if (activityDataById.RecommendQuestId > 0)
		{
			UiManager.Instance.OpenView(EUiViewName.QuestView, activityDataById.RecommendQuestId);
		}
	}

	private void OnDataUpdate()
	{
		Refresh();
	}

	public override UUIItem[] GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		return CommonActivityInfo?.GetGuideUiItemAndUiItemForShowEx(configParams);
	}
}
