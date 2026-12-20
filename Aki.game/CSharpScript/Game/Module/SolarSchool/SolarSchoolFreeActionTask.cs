using System;
using System.Collections.Generic;
using Aki.Config;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolFreeActionTask : SolarSchoolTaskBase
{
	private readonly List<SolarSchoolActionBase> FixedActions = new List<SolarSchoolActionBase>();

	private bool FixedFinished;

	private bool ExitOpened;

	private bool ActionPointConsumed;

	private int PendingEnterLocationId;

	private int PendingOpenLocationId;

	public bool StartAtHome { get; set; }

	public bool IsFatigueBlocked { get; set; }

	public bool IsActionPointConsumed => ActionPointConsumed;

	public bool CanChoose
	{
		get
		{
			if (FixedFinished)
			{
				return !ActionPointConsumed;
			}
			return false;
		}
	}

	public SolarSchoolFreeActionTask(IReadOnlyList<SolarSchoolActionBase>? fixedActions = null)
	{
		if (fixedActions != null)
		{
			FixedActions.AddRange(fixedActions);
		}
	}

	protected override void OnExecute()
	{
		FixedFinished = false;
		ExitOpened = false;
		ActionPointConsumed = false;
		PendingEnterLocationId = 0;
		PendingOpenLocationId = 0;
		foreach (SolarSchoolActionBase fixedAction in FixedActions)
		{
			PushAction(fixedAction);
		}
		FixedActions.Clear();
		Log.Instance.Info((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 自由行动点进入", new ReadOnlySpan<(string, object)>(("slot", (object)SlotTag)));
	}

	protected override void OnTick(float deltaTime)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (!HandlerHasWork)
		{
			if (PendingEnterLocationId != 0)
			{
				int pendingEnterLocationId = PendingEnterLocationId;
				PendingEnterLocationId = 0;
				SolarSchoolGamePlayModel.Instance.MapData.SetCurrentLocation(pendingEnterLocationId);
				OpenMapWaitPlayer();
			}
			else if (PendingOpenLocationId != 0)
			{
				int pendingOpenLocationId = PendingOpenLocationId;
				PendingOpenLocationId = 0;
				ExitOpened = true;
				UniTaskExtensions.Forget(SolarSchoolGamePlayModel.Instance.OpenLocationViewAsync(pendingOpenLocationId));
			}
			else if (!FixedFinished)
			{
				FixedFinished = true;
				OpenFirstExit();
			}
			else if (ActionPointConsumed)
			{
				Complete();
			}
			else if (!ExitOpened)
			{
				OpenMapWaitPlayer();
			}
		}
	}

	private void OpenFirstExit()
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		if (IsFatigueBlocked)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("SolarSchool_Tired_4");
		}
		if (!StartAtHome)
		{
			OpenMapWaitPlayer();
			return;
		}
		StartAtHome = false;
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		Nullable activityHomeLocation = SolarSchoolConfig.Instance.GetActivityHomeLocation(instance.ActivityId);
		if (!activityHomeLocation.HasValue)
		{
			OpenMapWaitPlayer();
			return;
		}
		ExitOpened = true;
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("slot", SlotTag);
		ref(string, object) reference = ref buffer[1];
		SolarSchoolLocation value = activityHomeLocation.Value;
		reference = ("locationId", value.Id);
		instance2.Info((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 自由行动点：白天格空，出口开在家", (ReadOnlySpan<(string, object)>)buffer);
		value = activityHomeLocation.Value;
		UniTaskExtensions.Forget(instance.OpenLocationViewAsync(value.Id));
	}

	private void OpenMapWaitPlayer()
	{
		ExitOpened = true;
		Log.Instance.Info((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 自由行动点：打开地图", new ReadOnlySpan<(string, object)>(("slot", (object)SlotTag)));
		SolarSchoolGamePlayModel.Instance.OpenMapView();
	}

	public void OnClickMapLocation(int locationId)
	{
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		if (CanPlayerChoose())
		{
			SolarSchoolActionBase action2;
			if (SolarSchoolQuestCenter.Instance.TryTakePendingNode(ESolarSchoolTriggerTiming.AtLocationAffinity, locationId, out int nodeId, out SolarSchoolActionBase action) && action != null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("locationId", locationId);
				buffer[1] = ("nodeId", nodeId);
				instance.Info((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 进入地点触发事件剧情，播完回地图", (ReadOnlySpan<(string, object)>)buffer);
				PendingEnterLocationId = locationId;
				ExitOpened = false;
				PushAction(action);
			}
			else if (SolarSchoolQuestCenter.Instance.TryTakePendingNode(ESolarSchoolTriggerTiming.AtLocationFirst, locationId, out nodeId, out action2) && action2 != null)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("locationId", locationId);
				buffer2[1] = ("nodeId", nodeId);
				instance2.Info((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 首次进入地点剧情，播完进地点", (ReadOnlySpan<(string, object)>)buffer2);
				PendingOpenLocationId = locationId;
				ExitOpened = false;
				PushAction(action2);
			}
			else
			{
				UniTaskExtensions.Forget(SolarSchoolGamePlayModel.Instance.OpenLocationViewAsync(locationId));
			}
		}
	}

	public void OnPlayerChooseOption(int locationId, int optionId)
	{
		if (CanPlayerChoose() && SolarSchoolGamePlayModel.Instance.TryGetOptionAction(locationId, optionId, out SolarSchoolActionBase action) && action != null)
		{
			RunAction(action);
		}
	}

	public void OnPlayerChooseRoleOption(int roleId, int optionId)
	{
		if (CanPlayerChoose() && SolarSchoolGamePlayModel.Instance.TryGetRoleOptionAction(roleId, optionId, out SolarSchoolActionBase action) && action != null)
		{
			RunAction(action);
		}
	}

	public void OnPlayerChooseBehavior(int behaviorId)
	{
		if (CanPlayerChoose())
		{
			SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
			List<SolarSchoolActionBase> list = instance.CreateBehaviorActionSequence(behaviorId);
			if (list.Count != 0)
			{
				instance.MarkCurrentLocationPresentFinished();
				RunActions(list);
			}
		}
	}

	public void OnClickGoOut()
	{
		if (CanPlayerChoose())
		{
			int num = ((!IsFatigueBlocked) ? SolarSchoolGamePlayModel.Instance.GetBehaviorIdBySlot(SlotTag) : 0);
			if (num != 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("slot", SlotTag);
				buffer[1] = ("behaviorId", num);
				instance.Info((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 自由行动点：检出本格补排的行为，直接执行", (ReadOnlySpan<(string, object)>)buffer);
				RunActions(SolarSchoolGamePlayModel.Instance.CreateBehaviorActionSequence(num));
			}
			else
			{
				OpenMapWaitPlayer();
			}
		}
	}

	private bool CanPlayerChoose()
	{
		if (HandlerHasWork)
		{
			Log.Instance.Warn((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 当前有 action 执行中，忽略本次自由选择", new ReadOnlySpan<(string, object)>(("slot", (object)SlotTag)));
			return false;
		}
		if (!FixedFinished)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 固定剧情未播完，暂不能交互", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (ActionPointConsumed)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 行动点已耗尽，不能再自由选择", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		return true;
	}

	private void RunAction(SolarSchoolActionBase action)
	{
		if (action.ConsumesActionPoint)
		{
			ActionPointConsumed = true;
		}
		PushAction(action);
	}

	private void RunActions(IReadOnlyList<SolarSchoolActionBase> actions)
	{
		foreach (SolarSchoolActionBase action in actions)
		{
			RunAction(action);
		}
	}

	protected override void OnComplete()
	{
	}

	public override bool TryPushAction(SolarSchoolActionBase action)
	{
		if (!IsExecuting || action == null)
		{
			return false;
		}
		RunAction(action);
		return true;
	}
}
