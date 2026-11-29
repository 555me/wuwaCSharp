using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivitySubViewMapExplore : ActivitySubViewBase
{
	private class EChildType
	{
		public const int TxtLeftTitle = 0;

		public const int TxtProgress = 1;

		public const int TxtAreaName = 2;

		public const int TxtMainTitle = 3;

		public const int TxtRemainTime = 4;

		public const int ItemDescRoot = 5;

		public const int TxtDesc = 6;

		public const int ItemRewardTitleRoot = 7;

		public const int TxtRewardNum = 8;

		public const int TxtRewardDesc = 9;

		public const int ScrollBarReward = 10;

		public const int ItemReward = 11;

		public const int BtnJump = 12;

		public const int TxtJumpDesc = 13;

		public const int ItemUnlocked = 14;

		public const int TextureLeftBg = 15;

		public const int TextureLeftBgAni = 16;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewMapExplore _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewMapExplore CS_0024_003C_003E8__locals9 = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val;
				Awaiter<bool> val2;
				switch (num)
				{
				default:
					val3 = ((UiPanelBase)CS_0024_003C_003E8__locals9).OnBeforeStartAsync();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
						return;
					}
					goto IL_0077;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0077;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00de;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00de:
					val2.GetResult();
					CS_0024_003C_003E8__locals9.ItemLayout = new GenericScrollViewNew<ActivitySubMapExploreItem, IActivitySubMapExploreItemData>(CS_0024_003C_003E8__locals9.GetScrollViewWithScrollbar(10), CS_0024_003C_003E8__locals9.CreateItem);
					CS_0024_003C_003E8__locals9.PanelLock = new FunctionalPanelConditionLock();
					val3 = CS_0024_003C_003E8__locals9.PanelLock.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals9.GetItem(14)).GetOwner());
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
						return;
					}
					break;
					IL_0077:
					val.GetResult();
					val2 = ExploreProgressController.Instance.AllExploreProgressAsyncRequest().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
						return;
					}
					goto IL_00de;
				}
				val.GetResult();
				CS_0024_003C_003E8__locals9.PanelLock.ButtonCallBack = () =>
				{
					ActivityController.Instance.OpenActivityConditionView(CS_0024_003C_003E8__locals9.ActivityBaseData.Id);
				};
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

	private GenericScrollViewNew<ActivitySubMapExploreItem, IActivitySubMapExploreItemData>? ItemLayout;

	private FunctionalPanelConditionLock? PanelLock;

	private Nullable ExploreInfo;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUIText)),
			(10, typeof(UUIScrollViewWithScrollbarComponent)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIButtonComponent)),
			(13, typeof(UUIText)),
			(14, typeof(UUIItem)),
			(15, typeof(UUITexture)),
			(16, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (12, new Action(OnBtnJump)) };
	}

	private void OnBtnJump()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			if (ExploreInfo.HasValue)
			{
				ExploreActivity value = ExploreInfo.Value;
				int recommendAreaListLength = value.RecommendAreaListLength;
				if (recommendAreaListLength != 0)
				{
					ExploreAreaData jumpExploreInfo = GetJumpExploreInfo();
					if (jumpExploreInfo != null)
					{
						int areaId = jumpExploreInfo.AreaId;
						if (!MapModel.Instance.CheckAreasUnlocked(areaId))
						{
							int num = -1;
							for (int i = 0; i < recommendAreaListLength; i++)
							{
								if (value.RecommendAreaList(i) == areaId)
								{
									num = i;
									break;
								}
							}
							if (num >= 0 && num < value.SourceListLength)
							{
								int num2 = value.SourceList(num);
								if (num2 != 0)
								{
									SkipTaskManager.RunByConfigId(num2);
									return;
								}
							}
						}
						List<ExploreAreaItemData> recommendExploreItemDataList = jumpExploreInfo.GetRecommendExploreItemDataList(hasNumLimit: false);
						ExploreAreaItemData exploreAreaItemData = null;
						if (recommendExploreItemDataList != null)
						{
							for (int j = 0; j < recommendExploreItemDataList.Count; j++)
							{
								if (!recommendExploreItemDataList[j].IsCompleted())
								{
									exploreAreaItemData = recommendExploreItemDataList[j];
									break;
								}
							}
						}
						SkipTaskManager.Run(ESkipName.SkipToExploreAreaDetailView, areaId, exploreAreaItemData?.ExploreType);
					}
				}
			}
		});
	}

	public ExploreAreaData? GetJumpExploreInfo()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (!ExploreInfo.HasValue)
		{
			return null;
		}
		ExploreActivity value = ExploreInfo.Value;
		int recommendAreaListLength = value.RecommendAreaListLength;
		if (recommendAreaListLength == 1)
		{
			return ExploreProgressModel.Instance.GetExploreAreaData(value.RecommendAreaList(0));
		}
		ExploreAreaData exploreAreaData = null;
		for (int i = 0; i < recommendAreaListLength; i++)
		{
			int areaId = value.RecommendAreaList(i);
			ExploreAreaData exploreAreaData2 = ExploreProgressModel.Instance.GetExploreAreaData(areaId);
			if (exploreAreaData2 != null && (exploreAreaData == null || exploreAreaData2.GetProgress() < exploreAreaData.GetProgress()))
			{
				exploreAreaData = exploreAreaData2;
			}
		}
		return exploreAreaData;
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

	private ActivitySubMapExploreItem CreateItem()
	{
		return new ActivitySubMapExploreItem
		{
			GetRewardCallBack = OnGetReward
		};
	}

	private void OnGetReward(IActivitySubMapExploreItemData data)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (ActivityManager.GetActivityController(ActivityBaseData.Type) is ActivityMapExploreController activityMapExploreController)
		{
			activityMapExploreController.RequestGetReward(data.TaskId);
		}
	}

	protected override void OnStart()
	{
		if (ActivityBaseData is ActivityMapExploreData activityMapExploreData && activityMapExploreData.IsFirstUnlockState(EActivityExploreFirstUnlockState.Set))
		{
			activityMapExploreData.SetFirstUnlockState(EActivityExploreFirstUnlockState.Done);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityMapExploreData.Id);
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.ActivityMapExploreStateUpdate, (Action)OnActivityMapExploreStateUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.ActivityMapExploreStateUpdate, (Action)OnActivityMapExploreStateUpdate);
	}

	protected override void OnRefreshView()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		UpdateTaskList();
		if (!(ActivityBaseData is ActivityMapExploreData activityMapExploreData))
		{
			return;
		}
		ExploreInfo = ActivityMapExploreConfig.Instance.GetActivityInfo(activityMapExploreData.Id);
		if (ExploreInfo.HasValue)
		{
			ExploreActivity value = ExploreInfo.Value;
			string percentDesc = value.PercentDesc;
			string areaTitle = value.AreaTitle;
			bool flag = !string.IsNullOrEmpty(percentDesc) && !string.IsNullOrEmpty(areaTitle);
			UUIText text = GetText(0);
			UUIText text2 = GetText(1);
			UUIText text3 = GetText(2);
			if (flag)
			{
				int areaId = ((value.RecommendAreaListLength > 0) ? value.RecommendAreaList(0) : 0);
				string multiTextByKey = TextConfig.Instance.GetMultiTextByKey(percentDesc ?? "", percentDesc ?? "");
				text.SetText(multiTextByKey, true);
				int value2 = ExploreProgressModel.Instance.GetExploreAreaData(areaId)?.GetProgress() ?? 0;
				text2.SetText($"{value2}%", true);
				LguiUtil.Instance.SetLocalTextNew(text3, areaTitle ?? "");
			}
			((UUIItem)text).SetUIActive(flag);
			((UUIItem)text2).SetUIActive(flag);
			((UUIItem)text3).SetUIActive(flag);
			LguiUtil.Instance.SetLocalTextNew(GetText(3), value.MainTitle ?? "");
			UpdateRemainTime();
			LguiUtil.Instance.SetLocalTextNew(GetText(6), value.Desc ?? "");
			GetText(8).SetText(value.SumRewardNum.ToString(), true);
			LguiUtil.Instance.SetLocalTextNew(GetText(9), value.SumRewardDesc ?? "");
			LguiUtil.Instance.SetLocalTextNew(GetText(13), "Activity_Exploration_Go");
			UpdateUnlockedState();
			UUITexture texture = GetTexture(16);
			UUITexture texture2 = GetTexture(15);
			SetTextureShowUntilLoaded(value.Bg ?? "", texture);
			SetTextureShowUntilLoaded(value.Bg ?? "", texture2);
		}
	}

	public void UpdateRemainTime()
	{
		if (ActivityBaseData != null)
		{
			(bool, string, long) timeVisibleAndRemainTime = ActivityModel.Instance.GetTimeVisibleAndRemainTime(ActivityBaseData);
			bool item = timeVisibleAndRemainTime.Item1;
			string item2 = timeVisibleAndRemainTime.Item2;
			UUIText? text = GetText(4);
			text.SetText(item2, true);
			((UUIItem)text).SetUIActive(item);
		}
	}

	protected override void OnTimer(float gap)
	{
		UpdateRemainTime();
	}

	private void UpdateTaskList()
	{
		if (ActivityBaseData is ActivityMapExploreData activityMapExploreData)
		{
			ItemLayout?.SelectGridProxy();
			ItemLayout?.RefreshByData(activityMapExploreData.TaskList, null, playGridAnim: true);
		}
	}

	private void UpdateUnlockedState()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (!(ActivityBaseData is ActivityMapExploreData activityMapExploreData) || PanelLock == null)
		{
			return;
		}
		bool flag = activityMapExploreData.CanPreOpen();
		PanelLock.SetUiActive(!flag);
		((ULGUIBehaviour)GetButton(12)).RootUIComp.Get().SetUIActive(flag);
		if (flag)
		{
			return;
		}
		PanelLock.SetButtonVisible(bVisible: true);
		bool flag2 = activityMapExploreData.HasPreOpenCondition();
		int preOpenConditionGroupId = activityMapExploreData.PreOpenConditionGroupId;
		int num = (flag2 ? preOpenConditionGroupId : activityMapExploreData.ConditionGroupId);
		if (num != 0)
		{
			string conditionGroupHintText = LevelGeneralCommons.GetConditionGroupHintText(num);
			if (!string.IsNullOrEmpty(conditionGroupHintText))
			{
				PanelLock.SetTextByTextId(conditionGroupHintText);
			}
		}
	}

	private void OnActivityMapExploreStateUpdate()
	{
		UpdateTaskList();
	}
}
