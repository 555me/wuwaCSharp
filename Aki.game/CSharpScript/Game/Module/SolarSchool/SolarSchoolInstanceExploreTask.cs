using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.ActivityAction;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolInstanceExploreTask : SolarSchoolTaskBase
{
	private enum ESolarSchoolInstancePhase
	{
		Enter,
		WaitGoOut,
		Explore,
		End
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGoOutAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolInstanceExploreTask _003C_003E4__this;

		private SolarSchoolGamePlayModel _003Cmodel_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolInstanceExploreTask solarSchoolInstanceExploreTask = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Cmodel_003E5__2 = SolarSchoolGamePlayModel.Instance;
					UniTask val = _003Cmodel_003E5__2.OpenMapViewAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGoOutAsync_003Ed__12>(ref val2, ref this);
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
				Nullable instance = SolarSchoolConfig.Instance.GetInstance(_003Cmodel_003E5__2.ActivityId, _003Cmodel_003E5__2.InstanceId);
				List<SolarSchoolActionBase> list = new List<SolarSchoolActionBase>();
				object actionIds;
				if (!instance.HasValue)
				{
					actionIds = null;
				}
				else
				{
					SolarSchoolInstance valueOrDefault = instance.GetValueOrDefault();
					actionIds = valueOrDefault.GetMapActionIdListArray();
				}
				solarSchoolInstanceExploreTask.AppendActions(list, (int[]?)actionIds);
				solarSchoolInstanceExploreTask.RunThen(list, solarSchoolInstanceExploreTask.DrainInstanceMapNodes);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cmodel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cmodel_003E5__2 = null;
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

	private readonly Dictionary<int, int> LocationAvgProgress = new Dictionary<int, int>();

	private int EndLocationId;

	private int PendingSettleLocation;

	private int PendingOptionLocation;

	private ESolarSchoolInstancePhase Phase;

	public bool IsEnding => Phase == ESolarSchoolInstancePhase.End;

	protected override void OnExecute()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		LocationAvgProgress.Clear();
		EndLocationId = 0;
		PendingSettleLocation = 0;
		PendingOptionLocation = 0;
		Phase = ESolarSchoolInstancePhase.Enter;
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		int activityId = instance.ActivityId;
		int instanceId = instance.InstanceId;
		foreach (SolarSchoolLocation location in SolarSchoolConfig.Instance.GetLocationList(activityId, instanceId))
		{
			SolarSchoolLocation current = location;
			if (current.IsEndLocation)
			{
				EndLocationId = current.Id;
				break;
			}
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("instanceId", instanceId);
		buffer[1] = ("instanceType", instance.InstanceType);
		buffer[2] = ("endLocationId", EndLocationId);
		instance2.Info((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 副本进入探索", (ReadOnlySpan<(string, object)>)buffer);
		Log.Instance.Info((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 副本探索中（GM: 进地点#locId / 选选项#optionId）", default(ReadOnlySpan<(string, object)>));
		List<SolarSchoolActionBase> list = new List<SolarSchoolActionBase>();
		SolarSchoolActionBase solarSchoolActionBase = instance.CreateAction(EActivityActionType.SolarSchoolTimeSlotSwitch, new Dictionary<string, string> { 
		{
			"SolarSchoolTimeSlot",
			1.ToString()
		} });
		if (solarSchoolActionBase != null)
		{
			list.Add(solarSchoolActionBase);
		}
		SolarSchoolActionBase solarSchoolActionBase2 = instance.CreateAction(EActivityActionType.SolarSchoolGoHome);
		if (solarSchoolActionBase2 != null)
		{
			list.Add(solarSchoolActionBase2);
		}
		Nullable instance3 = SolarSchoolConfig.Instance.GetInstance(activityId, instanceId);
		object actionIds;
		if (!instance3.HasValue)
		{
			actionIds = null;
		}
		else
		{
			SolarSchoolInstance valueOrDefault = instance3.GetValueOrDefault();
			actionIds = valueOrDefault.GetEnterActionIdListArray();
		}
		AppendActions(list, (int[]?)actionIds);
		RunThen(list, OnEnterActionsFinished);
	}

	private void OnEnterActionsFinished()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		if (SolarSchoolConfig.Instance.GetLocationList(instance.ActivityId, instance.InstanceId).Count == 0)
		{
			Nullable instance2 = SolarSchoolConfig.Instance.GetInstance(instance.ActivityId, instance.InstanceId);
			int num;
			if (!instance2.HasValue)
			{
				num = 0;
			}
			else
			{
				SolarSchoolInstance valueOrDefault = instance2.GetValueOrDefault();
				num = valueOrDefault.MapActionIdListLength;
			}
			if (num > 0)
			{
				Log.Instance.Warn((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 副本没配地点，MapActionIdList 不会播，剧情要挪到 Enter/EndActionIdList", new ReadOnlySpan<(string, object)>(("instanceId", (object)instance.InstanceId)));
			}
			Log.Instance.Info((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 副本没配地点，开场剧情播完直接结束这一天", new ReadOnlySpan<(string, object)>(("instanceId", (object)instance.InstanceId)));
			BeginEnd();
		}
		else
		{
			Phase = ESolarSchoolInstancePhase.WaitGoOut;
			Log.Instance.Info((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 副本入场流程结束，等待玩家【前往】", default(ReadOnlySpan<(string, object)>));
		}
	}

	private void AppendActions(List<SolarSchoolActionBase> target, int[]? actionIds)
	{
		if (actionIds == null)
		{
			return;
		}
		foreach (int num in actionIds)
		{
			SolarSchoolActionBase solarSchoolActionBase = SolarSchoolGamePlayModel.Instance.CreateAction(num);
			if (solarSchoolActionBase == null)
			{
				Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 副本流程 action 造失败", new ReadOnlySpan<(string, object)>(("actionId", (object)num)));
			}
			else
			{
				target.Add(solarSchoolActionBase);
			}
		}
	}

	public void OnClickGoOut()
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (!IsExecuting)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 副本未激活，无法【前往】", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (Phase == ESolarSchoolInstancePhase.Enter)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 副本开场播放中，忽略【前往】", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Log.Instance.Info((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 【前往】副本：打开地图界面", default(ReadOnlySpan<(string, object)>));
		if (Phase != ESolarSchoolInstancePhase.WaitGoOut)
		{
			SolarSchoolGamePlayModel.Instance.OpenMapView();
			return;
		}
		Phase = ESolarSchoolInstancePhase.Explore;
		UniTaskExtensions.Forget(GoOutAsync());
	}

	[AsyncStateMachine(typeof(_003CGoOutAsync_003Ed__12))]
	private UniTask GoOutAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGoOutAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGoOutAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void DrainInstanceMapNodes()
	{
		int instanceId = SolarSchoolGamePlayModel.Instance.InstanceId;
		if (!SolarSchoolQuestCenter.Instance.TryTakePendingNode(ESolarSchoolTriggerTiming.AtInstanceMap, instanceId, out int nodeId, out SolarSchoolActionBase action) || action == null)
		{
			EvaluateProgress();
			return;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("instanceId", instanceId);
		buffer[1] = ("nodeId", nodeId);
		instance.Info((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 副本地图流程结束触发 QuestNode 剧情线", (ReadOnlySpan<(string, object)>)buffer);
		RunThen(new List<SolarSchoolActionBase> { action }, () =>
		{
			SolarSchoolQuestNodeData? nodeData = SolarSchoolGamePlayModel.Instance.QuestData.GetNodeData(nodeId);
			if (nodeData != null && nodeData.Completed)
			{
				DrainInstanceMapNodes();
			}
			else
			{
				EvaluateProgress();
			}
		});
	}

	public void OnClickMapLocation(int locationId)
	{
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		if (!CanInteract())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("locationId", locationId);
			buffer[1] = ("executing", IsExecuting);
			buffer[2] = ("handlerBusy", HandlerHasWork);
			buffer[3] = ("phase", Phase);
			instance.Warn((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 当前不可进地点", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		if (EndLocationId != 0 && locationId == EndLocationId)
		{
			if (!IsAllLocationCompleted())
			{
				Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 有地点未完成，结束地点不可点", new ReadOnlySpan<(string, object)>(("locationId", (object)locationId)));
			}
			else
			{
				AskEndConfirm();
			}
			return;
		}
		if (!IsLocationOpen(locationId))
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 该地点当前显示/解锁条件不满足，不可进入", new ReadOnlySpan<(string, object)>(("locationId", (object)locationId)));
			return;
		}
		SolarSchoolGamePlayModel instance2 = SolarSchoolGamePlayModel.Instance;
		Nullable location = SolarSchoolConfig.Instance.GetLocation(locationId);
		object obj;
		SolarSchoolLocation valueOrDefault;
		if (!location.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = location.GetValueOrDefault();
			obj = valueOrDefault.GetActionIdListArray();
		}
		if (obj == null)
		{
			obj = Array.Empty<int>();
		}
		int[] array = (int[])obj;
		int valueOrDefault2 = LocationAvgProgress.GetValueOrDefault(locationId, 0);
		int num;
		if (valueOrDefault2 < array.Length)
		{
			if (location.HasValue)
			{
				valueOrDefault = location.GetValueOrDefault();
				if (valueOrDefault.IsSeparate)
				{
					num = 1;
					goto IL_01b0;
				}
			}
			num = array.Length - valueOrDefault2;
			goto IL_01b0;
		}
		if (HasOptions(locationId))
		{
			Log.Instance.Info((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 地点剧情已播完，进入地点界面选选项", new ReadOnlySpan<(string, object)>(("locationId", (object)locationId)));
			UniTaskExtensions.Forget(instance2.OpenLocationViewAsync(locationId));
		}
		else
		{
			Log.Instance.Warn((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 地点剧情已播完且无选项，点了没内容，检查该地点的显示条件是否漏配", new ReadOnlySpan<(string, object)>(("locationId", (object)locationId)));
		}
		return;
		IL_01b0:
		int num2 = num;
		if (RunLocationActions(array, valueOrDefault2, num2, locationId))
		{
			LocationAvgProgress[locationId] = valueOrDefault2 + num2;
			instance2.MapData.MarkLocationEntered(locationId);
		}
	}

	public void OnPlayerChooseOption(int locationId, int optionId)
	{
		SolarSchoolActionBase action;
		if (!CanInteract())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("locationId", locationId);
			buffer[1] = ("optionId", optionId);
			instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 副本忙碌中或未激活，忽略选项 action", (ReadOnlySpan<(string, object)>)buffer);
		}
		else if (SolarSchoolGamePlayModel.Instance.TryGetOptionAction(locationId, optionId, out action) && action != null)
		{
			PendingOptionLocation = locationId;
			RunThen(new List<SolarSchoolActionBase> { action }, OnLocationActionFinished);
		}
	}

	private bool CanInteract()
	{
		if (IsExecuting && !HandlerHasWork)
		{
			return Phase == ESolarSchoolInstancePhase.Explore;
		}
		return false;
	}

	private bool RunLocationActions(int[] actionIds, int startIndex, int count, int settleLocation)
	{
		List<SolarSchoolActionBase> list = new List<SolarSchoolActionBase>();
		for (int i = startIndex; i < startIndex + count && i < actionIds.Length; i++)
		{
			SolarSchoolActionBase solarSchoolActionBase = SolarSchoolGamePlayModel.Instance.CreateAction(actionIds[i]);
			if (solarSchoolActionBase == null)
			{
				Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 副本地点 action 造失败", new ReadOnlySpan<(string, object)>(("actionId", (object)actionIds[i])));
			}
			else
			{
				list.Add(solarSchoolActionBase);
			}
		}
		if (list.Count == 0)
		{
			return false;
		}
		PendingSettleLocation = settleLocation;
		RunThen(list, OnLocationActionFinished);
		return true;
	}

	private void OnLocationActionFinished()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (PendingOptionLocation != 0)
		{
			int pendingOptionLocation = PendingOptionLocation;
			PendingOptionLocation = 0;
			PendingSettleLocation = 0;
			Log.Instance.Info((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 选项执行完，停留地点", new ReadOnlySpan<(string, object)>(("locationId", (object)pendingOptionLocation)));
			UniTaskExtensions.Forget(SolarSchoolGamePlayModel.Instance.OpenLocationViewAsync(pendingOptionLocation));
			EvaluateProgress();
		}
		else if (PendingSettleLocation == 0)
		{
			EvaluateProgress();
		}
		else
		{
			int pendingSettleLocation = PendingSettleLocation;
			PendingSettleLocation = 0;
			SettleLocation(pendingSettleLocation);
		}
	}

	private void SettleLocation(int locationId)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		Nullable location = SolarSchoolConfig.Instance.GetLocation(locationId);
		int? num;
		SolarSchoolLocation valueOrDefault;
		if (!location.HasValue)
		{
			num = null;
		}
		else
		{
			valueOrDefault = location.GetValueOrDefault();
			num = valueOrDefault.GetActionIdListArray()?.Length;
		}
		int? num2 = num;
		int valueOrDefault2 = num2.GetValueOrDefault();
		int valueOrDefault3 = LocationAvgProgress.GetValueOrDefault(locationId, 0);
		if (valueOrDefault3 < valueOrDefault2)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("locationId", locationId);
			buffer[1] = ("played", valueOrDefault3);
			buffer[2] = ("total", valueOrDefault2);
			instance.Info((ELogModule)355, (ELogAuthor)79, "[SolarSchool] AVG 段播完，返回地图等待续播", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("locationId", locationId);
			buffer2[1] = ("total", valueOrDefault2);
			instance2.Info((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 地点剧情全部播完", (ReadOnlySpan<(string, object)>)buffer2);
			if (location.HasValue)
			{
				valueOrDefault = location.GetValueOrDefault();
				if (valueOrDefault.IsSeparate)
				{
					goto IL_01af;
				}
			}
			if (HasOptions(locationId))
			{
				Log.Instance.Info((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 地点不分段：剧情连播完直接进选项界面", new ReadOnlySpan<(string, object)>(("locationId", (object)locationId)));
				UniTaskExtensions.Forget(SolarSchoolGamePlayModel.Instance.OpenLocationViewAsync(locationId));
			}
		}
		goto IL_01af;
		IL_01af:
		EvaluateProgress();
	}

	private void EvaluateProgress()
	{
		if (Phase != ESolarSchoolInstancePhase.End)
		{
			SolarSchoolGamePlayModel.Instance.RefreshMapView();
			if (IsAllLocationCompleted() && EndLocationId == 0)
			{
				Log.Instance.Info((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 无结束地点：地点全部完成，自动结束", default(ReadOnlySpan<(string, object)>));
				BeginEnd();
			}
		}
	}

	private void AskEndConfirm()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.SolarSchoolInstanceEndConfirm);
		confirmBoxDataNew.FunctionMap[2] = BeginEnd;
		if (!ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew))
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 副本结束确认框弹出失败，检查 ConfirmBox 配表", new ReadOnlySpan<(string, object)>(("configId", (object)577)));
		}
	}

	private void BeginEnd()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if (Phase != ESolarSchoolInstancePhase.End)
		{
			Phase = ESolarSchoolInstancePhase.End;
			SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
			Nullable instance2 = SolarSchoolConfig.Instance.GetInstance(instance.ActivityId, instance.InstanceId);
			List<SolarSchoolActionBase> list = new List<SolarSchoolActionBase>();
			object actionIds;
			if (!instance2.HasValue)
			{
				actionIds = null;
			}
			else
			{
				SolarSchoolInstance valueOrDefault = instance2.GetValueOrDefault();
				actionIds = valueOrDefault.GetEndActionIdListArray();
			}
			AppendActions(list, (int[]?)actionIds);
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("instanceId", instance.InstanceId);
			buffer[1] = ("endActionCount", list.Count);
			instance3.Info((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 副本结束流程开始", (ReadOnlySpan<(string, object)>)buffer);
			RunThen(list, DrainInstanceEndNodes);
		}
	}

	private void DrainInstanceEndNodes()
	{
		int instanceId = SolarSchoolGamePlayModel.Instance.InstanceId;
		if (!SolarSchoolQuestCenter.Instance.TryTakePendingNode(ESolarSchoolTriggerTiming.AtInstanceEnd, instanceId, out int nodeId, out SolarSchoolActionBase action) || action == null)
		{
			Complete();
			return;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("instanceId", instanceId);
		buffer[1] = ("nodeId", nodeId);
		instance.Info((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 副本结束触发 QuestNode 剧情线", (ReadOnlySpan<(string, object)>)buffer);
		RunThen(new List<SolarSchoolActionBase> { action }, DrainInstanceEndNodes);
	}

	private bool IsLocationOpen(int locationId)
	{
		return SolarSchoolGamePlayModel.Instance.MapData.IsLocationAvailable(locationId);
	}

	private bool IsAllLocationCompleted()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		foreach (SolarSchoolLocation location in SolarSchoolConfig.Instance.GetLocationList(instance.ActivityId, instance.InstanceId))
		{
			SolarSchoolLocation current = location;
			if (!current.IsEndLocation && IsLocationOpen(current.Id) && !IsLocationCompleted(current))
			{
				return false;
			}
		}
		return true;
	}

	private bool IsLocationCompleted(SolarSchoolLocation insLoc)
	{
		int num = insLoc.GetActionIdListArray()?.Length ?? 0;
		int num2 = ((insLoc.IsSeparate && num > 0) ? 1 : num);
		return LocationAvgProgress.GetValueOrDefault(insLoc.Id, 0) >= num2;
	}

	private bool HasOptions(int locationId)
	{
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		return SolarSchoolConfig.Instance.HasOptionRows(instance.ActivityId, instance.InstanceId, 1, locationId);
	}
}
