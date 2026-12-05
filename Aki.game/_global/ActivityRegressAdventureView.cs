using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivityRegressAdventureView : ActivityRegressMainSubViewBase
{
	private class EComponents
	{
		public const int RoleLayout = 0;

		public const int RoleItem = 1;

		public const int AdventureItemLayout = 2;

		public const int AdventureItem = 3;

		public const int AdventureItemLayout2 = 4;

		public const int RoleLayoutItem = 5;

		public const int LockTipsItem = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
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

	private int CurrentSelectRoleId;

	private UUIExtendToggle? CurrentSelectToggle;

	private GenericLayout<ActivityRegressAdventureRoleItem, int>? RoleLayout;

	private GenericLayout<ActivityRegressAdventureAdventureItem, int>? AdventureLayout;

	private GenericLayout<ActivityRegressAdventureAdventureItem, int>? AdventureLayout2;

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
			(6, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		base.OnStart();
		RoleLayout = new GenericLayout<ActivityRegressAdventureRoleItem, int>((UUILayoutBase)(object)GetHorizontalLayout(0), InitRoleItem);
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(2);
		Func<ActivityRegressAdventureAdventureItem> gridProxyCreateFunction = InitAdventureItem;
		AActor owner = ((UActorComponent)GetItem(3)).GetOwner();
		AdventureLayout = new GenericLayout<ActivityRegressAdventureAdventureItem, int>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		UUIVerticalLayout? verticalLayout2 = GetVerticalLayout(4);
		Func<ActivityRegressAdventureAdventureItem> gridProxyCreateFunction2 = InitAdventureItem;
		AActor owner2 = ((UActorComponent)GetItem(3)).GetOwner();
		AdventureLayout2 = new GenericLayout<ActivityRegressAdventureAdventureItem, int>((UUILayoutBase)(object)verticalLayout2, gridProxyCreateFunction2, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
		RefreshRolePanelState();
	}

	private void RefreshRolePanelState()
	{
		List<int> roleList = ActivityRegressModel.Instance.GetGachaPoolUpRole();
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

	private ActivityRegressAdventureRoleItem InitRoleItem()
	{
		return new ActivityRegressAdventureRoleItem
		{
			OnClickToggleCallBack = OnClickRoleToggleCallBack
		};
	}

	private ActivityRegressAdventureAdventureItem InitAdventureItem()
	{
		return new ActivityRegressAdventureAdventureItem
		{
			OnClickJumpToCallBack = RefreshRolePanelState
		};
	}

	private void OnClickRoleToggleCallBack(int roleId, UUIExtendToggle toggle)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		RefreshRolePanelState();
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
