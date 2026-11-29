using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class NewPlayerAdventureV2View(UiViewInfo info) : UiViewBase(info)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					List<SoundAreaDetectionRecord> list2 = new List<SoundAreaDetectionRecord>(AdventureGuideModel.Instance.GetCanShowDungeonRecordsByType(EDungeonType.NightMare).Item2);
					list2.AddRange(AdventureGuideModel.Instance.GetCanShowDungeonRecordsByType(EDungeonType.VisionSettlement).Item2);
					for (int i = 0; i < list2.Count; i++)
					{
						SoundAreaDetectionRecord soundAreaDetectionRecord = list2[i];
						if (soundAreaDetectionRecord.SilentAreaDetectionRecord != null)
						{
							SilentAreaDetection conf = soundAreaDetectionRecord.SilentAreaDetectionRecord.Conf;
							int mapId = conf.MapId;
							conf = soundAreaDetectionRecord.SilentAreaDetectionRecord.Conf;
							int levelPlayId = conf.GetLevelPlayListArray()[0];
							if (AdventureGuideModel.Instance.IsNightMareHaveConfig(mapId, levelPlayId))
							{
								list.Add(AdventureGuideController.Instance.RequestLevelPlayVarAsync(mapId, levelPlayId));
							}
						}
					}
					list.Add(ActivityRegressController.Instance.NewTrialRoleGetNightmarePhantomInstInfoRequest());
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

	private const int TimerIntervalMs = 1000;

	private int CurrentSelectRoleId;

	private UUIExtendToggle? CurrentSelectToggle;

	private GenericLayout<NewPlayerAdventureV2RoleItem, int>? RoleLayout;

	private GenericLayout<NewPlayerAdventureV2AdventureItem, int>? AdventureLayout;

	private GenericLayout<NewPlayerAdventureV2AdventureItem, int>? AdventureLayout2;

	private PopupCaptionItem? CaptionItem;

	private TimerHandle? RefreshTimer;

	private readonly string RemainTimeFormat = ConfigMultiTextLang.GetLocalTextNew("ActivityRemainingTime", (string)null) ?? "";

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIHorizontalLayout)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIVerticalLayout)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIVerticalLayout)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected Obj, but got Unknown
		RoleLayout = new GenericLayout<NewPlayerAdventureV2RoleItem, int>((UUILayoutBase)(object)GetHorizontalLayout(0), InitRoleItem);
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(2);
		Func<NewPlayerAdventureV2AdventureItem> gridProxyCreateFunction = InitAdventureItem;
		AActor owner = ((UActorComponent)GetItem(3)).GetOwner();
		AdventureLayout = new GenericLayout<NewPlayerAdventureV2AdventureItem, int>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		UUIVerticalLayout? verticalLayout2 = GetVerticalLayout(4);
		Func<NewPlayerAdventureV2AdventureItem> gridProxyCreateFunction2 = InitAdventureItem;
		AActor owner2 = ((UActorComponent)GetItem(3)).GetOwner();
		AdventureLayout2 = new GenericLayout<NewPlayerAdventureV2AdventureItem, int>((UUILayoutBase)(object)verticalLayout2, gridProxyCreateFunction2, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
		CaptionItem = new PopupCaptionItem(GetItem(7));
		CaptionItem.SetCloseCallBack(OnClickCloseBtn);
		RefreshTime(0f);
		RefreshTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)RefreshTime, 1000f, 1f, (Stat)null, (string)null, true);
		RefreshRolePanelState();
	}

	protected override void OnBeforeDestroy()
	{
		if (RefreshTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(RefreshTimer);
			RefreshTimer = null;
		}
	}

	private void RefreshTime(float delta)
	{
		GetText(8).SetText(GetRemainTimeText(), true);
	}

	private string GetRemainTimeText()
	{
		ActivityNewPlayerSupportActivityV2Data activityNewPlayerSupportActivityV2Data = GetActivityController()?.ActivityData;
		if (activityNewPlayerSupportActivityV2Data == null)
		{
			return "";
		}
		long displayRemainEndTime = activityNewPlayerSupportActivityV2Data.GetDisplayRemainEndTime();
		if (displayRemainEndTime <= 0 || !activityNewPlayerSupportActivityV2Data.CheckIfInShowTime())
		{
			return "";
		}
		return ActivityModel.Instance.GetRemainTimeText(displayRemainEndTime, RemainTimeFormat) ?? "";
	}

	private ActivityNewPlayerSupportActivityV2Controller? GetActivityController()
	{
		return ActivityManager.GetActivityController((ActivityType)108) as ActivityNewPlayerSupportActivityV2Controller;
	}

	private void OnClickCloseBtn()
	{
		CloseMe();
	}

	private List<int> GetRoleIdList()
	{
		return (OpenParam as INewPlayerAdventureV2ViewOpenData)?.RoleIdList ?? new List<int>();
	}

	private void RefreshRolePanelState()
	{
		List<int> roleList = GetRoleIdList();
		bool flag = roleList.Count > 0;
		GetItem(5).SetUIActive(flag);
		GetItem(6).SetUIActive(!flag);
		if (!flag)
		{
			CurrentSelectRoleId = 0;
			CurrentSelectToggle = null;
			AdventureLayout?.RefreshByData(new List<int>(), null, playGridAnim: true);
			AdventureLayout2?.RefreshByData(new List<int>(), null, playGridAnim: true);
		}
		else
		{
			RoleLayout?.RefreshByData(roleList, () =>
			{
				int num = ((CurrentSelectRoleId != 0) ? roleList.IndexOf(CurrentSelectRoleId) : 0);
				RoleLayout?.GetLayoutItemByIndex((num >= 0) ? num : 0)?.SelectToggle();
			});
		}
	}

	private NewPlayerAdventureV2RoleItem InitRoleItem()
	{
		return new NewPlayerAdventureV2RoleItem
		{
			OnClickToggleCallBack = OnClickRoleToggleCallBack
		};
	}

	private NewPlayerAdventureV2AdventureItem InitAdventureItem()
	{
		return new NewPlayerAdventureV2AdventureItem
		{
			OnClickJumpToCallBack = RefreshRolePanelState
		};
	}

	private void OnClickRoleToggleCallBack(int roleId, UUIExtendToggle toggle)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		RefreshRolePanelState();
		PlayOrReplaySequence("Switch");
		if (CurrentSelectRoleId == roleId)
		{
			return;
		}
		CurrentSelectRoleId = roleId;
		UUIExtendToggle? currentSelectToggle = CurrentSelectToggle;
		if (currentSelectToggle != null)
		{
			currentSelectToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		CurrentSelectToggle = toggle;
		IReadOnlyList<GachaRoleDevelopIns> gachaRoleDevelopInsByRoleId = ActivityRegressConfig.Instance.GetGachaRoleDevelopInsByRoleId(roleId);
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		if (gachaRoleDevelopInsByRoleId != null)
		{
			for (int i = 0; i < gachaRoleDevelopInsByRoleId.Count; i++)
			{
				GachaRoleDevelopIns val = gachaRoleDevelopInsByRoleId[i];
				if (val.Type == 1)
				{
					list.Add(val.Id);
				}
				if (val.Type == 2)
				{
					list2.Add(val.Id);
				}
			}
		}
		AdventureLayout?.RefreshByData(list, null, playGridAnim: true);
		AdventureLayout2?.RefreshByData(list2, null, playGridAnim: true);
	}
}
