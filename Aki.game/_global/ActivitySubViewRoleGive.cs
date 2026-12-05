using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivitySubViewRoleGive : ActivitySubViewBase
{
	private class EActivitySubViewRoleGiveDefine
	{
		public const int TitleItem = 0;

		public const int DescItem = 1;

		public const int RoleDescriptionItem = 2;

		public const int BtnPreview = 3;

		public const int FunctionItem = 4;

		public const int RewardItem = 5;

		public const int TxtProgress = 6;

		public const int SpriteProgress = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewRoleGive _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_025b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0260: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_0269: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_027e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0280: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewRoleGive activitySubViewRoleGive = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUIItem item2;
				UUIItem item3;
				UUIItem item4;
				UUIItem item5;
				switch (num)
				{
				default:
				{
					UUIItem item = activitySubViewRoleGive.GetItem(0);
					activitySubViewRoleGive.TitleComponent = new ActivityTitleTypeA();
					val2 = activitySubViewRoleGive.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_00a3;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a3;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0125;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01af;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0233;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0233:
					val.GetResult();
					activitySubViewRoleGive.CommonItemGrid = new CommonItemSmallItemGrid();
					item2 = activitySubViewRoleGive.GetItem(5);
					val2 = activitySubViewRoleGive.CommonItemGrid.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					break;
					IL_00a3:
					val.GetResult();
					item3 = activitySubViewRoleGive.GetItem(1);
					activitySubViewRoleGive.DescriptionComponent = new ActivityDescriptionTypeA();
					val2 = activitySubViewRoleGive.DescriptionComponent.CreateThenShowByActorAsync(((UActorComponent)item3).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0125;
					IL_01af:
					val.GetResult();
					activitySubViewRoleGive.RoleDescComponent = new RoleDescribeComponent();
					item4 = activitySubViewRoleGive.GetItem(2);
					val2 = activitySubViewRoleGive.RoleDescComponent.CreateThenShowByActorAsync(((UActorComponent)item4).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0233;
					IL_0125:
					val.GetResult();
					item5 = activitySubViewRoleGive.GetItem(4);
					activitySubViewRoleGive.FunctionalComponent = new ActivityFunctionalTypeA(activitySubViewRoleGive.Data);
					val2 = activitySubViewRoleGive.FunctionalComponent.CreateThenShowByActorAsync(((UActorComponent)item5).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_01af;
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

	private ActivityFunctionalTypeA? FunctionalComponent;

	private RoleDescribeComponent? RoleDescComponent;

	private CommonItemSmallItemGrid? CommonItemGrid;

	private ActivityRoleGiveData? Data;

	protected override void OnRegisterComponent()
	{
		int num = 8;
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
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickPreview));
		BtnBindInfo = list2;
	}

	protected override void OnSetData()
	{
		Data = ActivityBaseData as ActivityRoleGiveData;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		Nullable localConfig = Data.LocalConfig;
		Nullable extraConfig = Data.GetExtraConfig();
		if (!localConfig.HasValue || !extraConfig.HasValue)
		{
			return;
		}
		Activity value = localConfig.Value;
		string descTheme = value.DescTheme;
		bool flag = !StringUtils.IsEmpty(descTheme);
		TitleComponent.SetSubTitleVisible(flag);
		if (flag)
		{
			TitleComponent.SetSubTitleByTextId(descTheme);
		}
		TitleComponent.SetActivityBaseData(ActivityBaseData);
		TitleComponent.SetTitleByText(ActivityBaseData.GetTitle());
		value = localConfig.Value;
		string desc = value.Desc;
		DescriptionComponent.SetContentByTextId(desc);
		FunctionalComponent.FunctionButton?.SetFunction(FunctionExecute);
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew("CollectActivity_Button_ahead", (string)null);
		FunctionalComponent.FunctionButton.SetText(localTextNew);
		TrialRoleConfig instance = TrialRoleConfig.Instance;
		TrackMoonPhaseActivity value2 = extraConfig.Value;
		Nullable trialRoleConfig = instance.GetTrialRoleConfig(value2.RoleTrialId);
		TrialRoleInfo value3;
		if (trialRoleConfig.HasValue)
		{
			RoleDescribeComponent? roleDescComponent = RoleDescComponent;
			if (roleDescComponent != null)
			{
				value3 = trialRoleConfig.Value;
				roleDescComponent.Update(value3.ParentId);
			}
		}
		if (trialRoleConfig.HasValue)
		{
			CommonItemSmallItemGrid? commonItemGrid = CommonItemGrid;
			if (commonItemGrid != null)
			{
				value3 = trialRoleConfig.Value;
				commonItemGrid.RefreshByConfigId(value3.ParentId);
			}
		}
		OnRefreshView();
	}

	protected override void OnTimer(float gap)
	{
		OnRefreshView();
	}

	protected override void OnRefreshView()
	{
		RefreshCondition();
		RefreshTimerText();
		RefreshRedDot();
		RefreshProgress();
	}

	private void RefreshProgress()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		Nullable extraConfig = Data.GetExtraConfig();
		if (extraConfig.HasValue)
		{
			int num = MoonChasingModel.Instance?.GetPopularityValue() ?? 0;
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(6);
			object[] array = new object[2] { num, null };
			TrackMoonPhaseActivity value = extraConfig.Value;
			array[1] = value.PopularityNeed;
			instance.SetLocalTextNew(text, "Moonfiesta_PopularityProgress", new _003C_003Ez__ReadOnlyArray<object>(array));
			UUISprite? sprite = GetSprite(7);
			if (sprite != null)
			{
				float num2 = num;
				value = extraConfig.Value;
				sprite.SetFillAmount(num2 / (float)value.PopularityNeed);
			}
		}
	}

	private void RefreshTimerText()
	{
		string item = GetTimeVisibleAndRemainTime().Item2;
		TitleComponent.SetTimeTextByText(item);
	}

	protected void RefreshCondition()
	{
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		Nullable extraConfig = Data.GetExtraConfig();
		if (!extraConfig.HasValue)
		{
			return;
		}
		if (!ActivityBaseData.IsUnLock())
		{
			FunctionalComponent.FunctionButton?.SetUiActive(visibility: false);
			FunctionalComponent.SetPerformanceConditionLock(ActivityBaseData.ConditionGroupId, ActivityBaseData.Id);
			return;
		}
		ActivityRoleGiveData? data = Data;
		if (data != null && data.IsGetReward)
		{
			FunctionalComponent.FunctionButton?.SetUiActive(visibility: false);
			FunctionalComponent.SetActivatePanelConditionVisible(bVisible: true);
			FunctionalComponent.SetPanelConditionVisible(bVisible: false);
		}
		else
		{
			FunctionalComponent.FunctionButton?.SetUiActive(visibility: true);
			FunctionalComponent.SetActivatePanelConditionVisible(bVisible: false);
			FunctionalComponent.SetPanelConditionVisible(bVisible: false);
		}
		ActivityRoleGiveData? data2 = Data;
		if (data2 == null || !data2.IsGetReward)
		{
			int num = MoonChasingModel.Instance?.GetPopularityValue() ?? 0;
			TrackMoonPhaseActivity value = extraConfig.Value;
			if (num >= value.PopularityNeed)
			{
				FunctionalComponent.FunctionButton?.SetText(ConfigMultiTextLang.GetLocalTextNew("CollectActivity_state_CanRecive", (string)null));
				return;
			}
		}
		FunctionalComponent.FunctionButton?.SetText(ConfigMultiTextLang.GetLocalTextNew("CollectActivity_Button_ahead", (string)null));
	}

	private void RefreshRedDot()
	{
		FunctionalComponent?.SetFunctionRedDotVisible(Data.RedPointShowState);
	}

	private void FunctionExecute()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			Log.Instance.Info((ELogModule)233, (ELogAuthor)35, "点击领取奖励", default(ReadOnlySpan<(string, object)>));
			ActivityRoleGiveData? data = Data;
			if (data == null || !data.RedPointShowState)
			{
				foreach (ActivityBaseData item in ActivityModel.Instance.GetActivitiesByType(17))
				{
					if (item is ActivityMoonChasingData { ActivityFlowState: EMoonChasingActivityFlow.Activity } activityMoonChasingData)
					{
						if (!activityMoonChasingData.GetPreGuideQuestFinishState())
						{
							UiManager.Instance.OpenView(EUiViewName.QuestView, activityMoonChasingData.GetUnFinishPreGuideQuestId());
							break;
						}
						Nullable activityMoonChasingConfig = ActivityMoonChasingConfig.Instance.GetActivityMoonChasingConfig(item.Id);
						if (activityMoonChasingConfig.HasValue)
						{
							WorldMapViewOpenParams worldMapViewOpenParams = new WorldMapViewOpenParams();
							TrackMoonActivity value = activityMoonChasingConfig.Value;
							worldMapViewOpenParams.MarkId = value.FocusMarkId;
							worldMapViewOpenParams.MarkType = EMarkType.SmallTeleport;
							WorldMapViewOpenParams data2 = worldMapViewOpenParams;
							WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, data2);
							break;
						}
					}
				}
				return;
			}
			Nullable val = Data?.GetExtraConfig();
			int? num = MoonChasingModel.Instance?.GetPopularityValue();
			if (val.HasValue && num.HasValue)
			{
				int value2 = num.Value;
				TrackMoonPhaseActivity value3 = val.Value;
				if (value2 >= value3.PopularityNeed)
				{
					ActivityRoleGiveController.Instance.TrackMoonActivityRewardRequest();
				}
			}
		});
	}

	private void OnClickPreview()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		Nullable extraConfig = Data.GetExtraConfig();
		if (extraConfig.HasValue)
		{
			RoleController instance = RoleController.Instance;
			int num = 1;
			List<int> list = new List<int>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<int> span = CollectionsMarshal.AsSpan(list);
			int index = 0;
			ref int reference = ref span[index];
			TrackMoonPhaseActivity value = extraConfig.Value;
			reference = value.RoleTrialId;
			instance.OpenRoleMainView(ERoleAgentType.Preview, 0, list);
		}
	}
}
