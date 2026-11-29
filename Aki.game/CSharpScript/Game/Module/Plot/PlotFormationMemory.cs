using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.LevelLoading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Plot;

public class PlotFormationMemory : IStaticVariableResetter
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWaitTeamLoadedThenCloseMask_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UniTask<bool> loadPromise;

		public PlotFormationMemory _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotFormationMemory plotFormationMemory = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = loadPromise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CWaitTeamLoadedThenCloseMask_003Ed__15>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					val.GetResult();
					plotFormationMemory.FinishRestore("PlotFormationMemory.Restore");
				}
				catch (Exception item)
				{
					Log.Instance.Error((ELogModule)115, (ELogAuthor)7, "[编队内存优化] 等待编队加载异常", new ReadOnlySpan<(string, object)>(("error", (object)item)));
					plotFormationMemory.FinishRestore("PlotFormationMemory.Restore");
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

	public static bool ForceEnableForGm;

	public static bool IgnoreLowMemoryForGm;

	private const float RESTORE_MASK_TIMEOUT_MS = 15000f;

	private const int ENTER_WAIT_ENTITY_TIMEOUT_MS = 15000;

	private bool MaskOpened;

	private TimerHandle? RestoreTimeoutHandle;

	private WaitEntityTask? EnterWaitTask;

	private bool RestoreFinished;

	static PlotFormationMemory()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public void Enter(PlotInfo plotInfo)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		if (!ForceEnableForGm)
		{
			IStateProgramSpecialProcessChangeTeamOptimization? programSpecialProcess = plotInfo.ProgramSpecialProcess;
			if (programSpecialProcess == null || (int)((IStateProgramSpecialProcessBase)programSpecialProcess).Type > 0)
			{
				return;
			}
		}
		if ((!ForceEnableForGm && !IgnoreLowMemoryForGm && !Info.Instance.IsLowMemoryDevice) || PlotModel.Instance.IsFormationMemoryOptimized)
		{
			return;
		}
		if (GameModeModel.Instance.IsMulti)
		{
			Log.Instance.Info((ELogModule)115, (ELogAuthor)7, "[编队内存优化] 跳过：联机下不启用", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			if (AutoRunModel.Instance.IsInLogicTreeGmMode() || plotInfo.IsBackground || plotInfo.IsAsync)
			{
				return;
			}
			bool flag = NeedBlackScreen(plotInfo);
			PlotModel.Instance.FormationMemoryNeedMask = flag;
			TryOpenMask(flag, "PlotFormationMemory.Enter");
			SceneTeamItem sceneTeamItem = PlotController.Instance.FindMainRoleTeamItemForFormationMemory();
			if (sceneTeamItem == null)
			{
				sceneTeamItem = SceneTeamModel.Instance.GetCurrentTeamItem;
				if (sceneTeamItem != null)
				{
					Log.Instance.Info((ELogModule)115, (ELogAuthor)7, "[编队内存优化] 编队中无主角，降级保留当前控制角色", new ReadOnlySpan<(string, object)>(("keepCreatureDataId", (object)sceneTeamItem.GetCreatureDataId())));
				}
			}
			if (sceneTeamItem == null)
			{
				Log.Instance.Warn((ELogModule)115, (ELogAuthor)7, "[编队内存优化] 无主角且无当前控制角色，放弃优化", default(ReadOnlySpan<(string, object)>));
				TryCloseMask("PlotFormationMemory.Enter");
				return;
			}
			if (sceneTeamItem.EntityHandle != null)
			{
				ExecuteShrink(sceneTeamItem);
				TryCloseMask("PlotFormationMemory.Enter");
				return;
			}
			long waitCreatureDataId = sceneTeamItem.GetCreatureDataId();
			Log.Instance.Info((ELogModule)115, (ELogAuthor)7, "[编队内存优化] 保留角色实体未就绪，等待加载后收缩", new ReadOnlySpan<(string, object)>(("keepCreatureDataId", (object)waitCreatureDataId)));
			EnterWaitTask = WaitEntityTask.Create("PlotFormationMemory.Enter", new List<long> { waitCreatureDataId }, (bool? result) =>
			{
				EnterWaitTask = null;
				if (!PlotModel.Instance.IsInPlot)
				{
					Log.Instance.Warn((ELogModule)115, (ELogAuthor)7, "[编队内存优化] 等待保留角色实体期间剧情已结束，放弃收缩", default(ReadOnlySpan<(string, object)>));
					TryCloseMask("PlotFormationMemory.Enter");
				}
				else
				{
					SceneTeamItem teamItem = SceneTeamModel.Instance.GetTeamItem(waitCreatureDataId, new GetTeamItemOptions
					{
						ParamType = ETeamParamType.CreatureDataId
					});
					if (result != true || teamItem?.EntityHandle == null)
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("keepCreatureDataId", waitCreatureDataId);
						buffer[1] = ("result", result);
						instance.Warn((ELogModule)115, (ELogAuthor)7, "[编队内存优化] 保留角色实体加载失败/超时，放弃优化", (ReadOnlySpan<(string, object)>)buffer);
						TryCloseMask("PlotFormationMemory.Enter");
					}
					else
					{
						ExecuteShrink(teamItem);
						TryCloseMask("PlotFormationMemory.Enter");
					}
				}
			}, 15000);
		}
	}

	private void ExecuteShrink(SceneTeamItem keepItem)
	{
		long creatureDataId = keepItem.GetCreatureDataId();
		int getConfigId = keepItem.GetConfigId;
		SceneTeamController.Instance.RequestChangeRole(creatureDataId, new RequestChangeRoleParams
		{
			GoBattleInvincible = true,
			CanUseGoBattleSkill = false
		});
		SceneTeamItem getCurrentTeamItem = SceneTeamModel.Instance.GetCurrentTeamItem;
		if (getCurrentTeamItem == null || getCurrentTeamItem.GetCreatureDataId() != creatureDataId)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("keepCreatureDataId", creatureDataId);
			buffer[1] = ("currentCreatureDataId", getCurrentTeamItem?.GetCreatureDataId());
			instance.Warn((ELogModule)115, (ELogAuthor)7, "[编队内存优化] 切换保留角色失败，放弃优化", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		List<long> list = new List<long>();
		foreach (SceneTeamItem teamItem in SceneTeamModel.Instance.GetTeamItems(onlyMyRole: true))
		{
			long creatureDataId2 = teamItem.GetCreatureDataId();
			if (creatureDataId2 != creatureDataId)
			{
				list.Add(creatureDataId2);
			}
		}
		SceneTeamRole sceneTeamRole = new SceneTeamRole();
		sceneTeamRole.CreatureDataId = creatureDataId;
		sceneTeamRole.RoleId = getConfigId;
		UpdateGroupParams updateGroupParams = new UpdateGroupParams
		{
			GroupType = ETeamGroupType.Battle,
			GroupRoleList = new List<SceneTeamRole> { sceneTeamRole },
			CurrentRoleId = getConfigId
		};
		SceneTeamModel.Instance.UpdateGroupData(CreatureModel.Instance.GetPlayerId(), updateGroupParams);
		foreach (long item in list)
		{
			CreatureController.Instance.RemoveEntity(item, "PlotFormationMemory", (ERemoveEntityType)0);
		}
		WorldController.Instance.ManuallyGarbageCollection(EGarbageCollectionReason.InPlotTransition);
		WorldController.Instance.ForceGarbageCollection(bFullPurge: true);
		PlotModel.Instance.IsFormationMemoryOptimized = true;
		PlotModel.Instance.IsFormationMemoryShrunk = true;
		Log.Instance.Info((ELogModule)115, (ELogAuthor)7, "[编队内存优化] 进入完成", new ReadOnlySpan<(string, object)>(("keepCreatureDataId", (object)creatureDataId)));
	}

	public void EnsureMaskBeforePlotEnd()
	{
		if (PlotModel.Instance.IsFormationMemoryOptimized && PlotModel.Instance.FormationMemoryNeedMask)
		{
			TryOpenMask(needMask: true, "PlotFormationMemory.BeforePlotEnd");
		}
	}

	public void Restore()
	{
		if (EnterWaitTask != null)
		{
			EnterWaitTask.Cancel();
			EnterWaitTask = null;
			Log.Instance.Info((ELogModule)115, (ELogAuthor)7, "[编队内存优化] 剧情结束时仍在等待保留角色实体，取消等待并收幕", default(ReadOnlySpan<(string, object)>));
			TryCloseMask("PlotFormationMemory.Restore.EnterWaitCancel");
			PlotModel.Instance.FormationMemoryNeedMask = false;
		}
		else if (PlotModel.Instance.IsFormationMemoryOptimized)
		{
			Log.Instance.Info((ELogModule)115, (ELogAuthor)7, "[编队内存优化] Restore 开始：请求服务端编队快照", default(ReadOnlySpan<(string, object)>));
			PlotModel.Instance.IsFormationMemoryOptimized = false;
			TryOpenMask(PlotModel.Instance.FormationMemoryNeedMask, "PlotFormationMemory.Restore");
			SceneGroupDataAndCurFormationEntityRequest val = SceneGroupDataAndCurFormationEntityRequest.Create();
			Net.Instance.Call((ERequestMessageId)16481, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Expected Obj, but got Unknown
				SceneGroupDataAndCurFormationEntityResponse response = (SceneGroupDataAndCurFormationEntityResponse)msg;
				OnRestoreResponse(response);
			}), 0);
		}
	}

	private void OnRestoreResponse(SceneGroupDataAndCurFormationEntityResponse? response)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Expected Obj, but got Unknown
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		RestoreFinished = false;
		if (response == null || (int)response.ErrorCode != 0)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("errorCode", (response != null) ? new Nullable(response.ErrorCode) : ((Nullable)null));
			instance.Error((ELogModule)115, (ELogAuthor)7, "[编队内存优化] 还原编队请求失败", new ReadOnlySpan<(string, object)>(in reference));
			FinishRestore("PlotFormationMemory.Restore");
			PlotModel.Instance.IsFormationMemoryShrunk = false;
			return;
		}
		foreach (EntityPb curFormationRoleEntity in response.CurFormationRoleEntitys)
		{
			long id = curFormationRoleEntity.Id;
			if (!CreatureModel.Instance.ExistEntity(id))
			{
				EntityHandle entityHandle = CreatureController.Instance.CreateEntity(curFormationRoleEntity, "PlotFormationMemory.Restore");
				if (entityHandle == null)
				{
					Log.Instance.Warn((ELogModule)115, (ELogAuthor)7, "[编队内存优化] 还原时实体创建失败，跳过该角色", new ReadOnlySpan<(string, object)>(("creatureDataId", (object)id)));
				}
				else
				{
					CreatureController.Instance.LoadEntityAsync(entityHandle);
				}
			}
		}
		List<IUpdatePlayerParams> list = ConvertToUpdatePlayerParams((IList<PlayerSceneGroupDataList>)response.PlayerSceneGroupDataList);
		SceneTeamModel.Instance.UpdateAllPlayerData(list);
		PlotModel.Instance.IsFormationMemoryShrunk = false;
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("entityCount", response.CurFormationRoleEntitys.Count);
		buffer[1] = ("playerCount", list.Count);
		instance2.Info((ELogModule)115, (ELogAuthor)7, "[编队内存优化] Restore 服务端快照已应用", (ReadOnlySpan<(string, object)>)buffer);
		Nullable val = SceneTeamModel.Instance.LoadTeamPromise?.Promise;
		if (val.HasValue)
		{
			RestoreTimeoutHandle = TimerSystem.RealTimeInstance.Delay((TTimerAction)((float _) =>
			{
				Log.Instance.Error((ELogModule)115, (ELogAuthor)7, "[编队内存优化] 等待编队加载超时，强制收幕", default(ReadOnlySpan<(string, object)>));
				FinishRestore("PlotFormationMemory.Restore.Timeout");
			}), 15000f, (Stat)null, "PlotFormationMemory.Restore", true, 1f);
			UniTaskExtensions.Forget(WaitTeamLoadedThenCloseMask(val.Value));
		}
		else
		{
			FinishRestore("PlotFormationMemory.Restore");
		}
		Log.Instance.Info((ELogModule)115, (ELogAuthor)7, "[编队内存优化] 还原编队完成", default(ReadOnlySpan<(string, object)>));
	}

	private void FinishRestore(string reason)
	{
		if (!RestoreFinished)
		{
			RestoreFinished = true;
			TimerHandle? restoreTimeoutHandle = RestoreTimeoutHandle;
			if (restoreTimeoutHandle != null)
			{
				restoreTimeoutHandle.Remove();
			}
			RestoreTimeoutHandle = null;
			TryCloseMask(reason);
			PlotModel.Instance.FormationMemoryNeedMask = false;
		}
	}

	[AsyncStateMachine(typeof(_003CWaitTeamLoadedThenCloseMask_003Ed__15))]
	private UniTask WaitTeamLoadedThenCloseMask(UniTask<bool> loadPromise)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitTeamLoadedThenCloseMask_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.loadPromise = loadPromise;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitTeamLoadedThenCloseMask_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private List<IUpdatePlayerParams> ConvertToUpdatePlayerParams(IList<PlayerSceneGroupDataList> dataList)
	{
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		List<IUpdatePlayerParams> list = new List<IUpdatePlayerParams>();
		foreach (PlayerSceneGroupDataList data in dataList)
		{
			List<IUpdateGroupParams> list2 = new List<IUpdateGroupParams>();
			foreach (PlayerSceneGroupData playerSceneGroupDatum in data.PlayerSceneGroupData)
			{
				List<SceneTeamRole> list3 = new List<SceneTeamRole>();
				foreach (SceneRoleInformation fightRoleInfo in playerSceneGroupDatum.FightRoleInfos)
				{
					SceneTeamRole sceneTeamRole = new SceneTeamRole();
					sceneTeamRole.CreatureDataId = fightRoleInfo.EntityId;
					sceneTeamRole.RoleId = fightRoleInfo.RoleId;
					sceneTeamRole.OnStageWithoutControl = fightRoleInfo.OnStageOutOfControl;
					list3.Add(sceneTeamRole);
				}
				list2.Add(new UpdateGroupParams
				{
					GroupType = (ETeamGroupType)playerSceneGroupDatum.Group,
					GroupRoleList = list3,
					CurrentRoleId = playerSceneGroupDatum.CurRole,
					LivingState = SceneTeamController.Instance.GetLivingSate(playerSceneGroupDatum.LivingStatus)
				});
			}
			list.Add(new UpdatePlayerParams
			{
				PlayerId = data.PlayerId,
				CurrentGroupType = (ETeamGroupType)data.CurrentGroup,
				Groups = list2
			});
		}
		return list;
	}

	private bool NeedBlackScreen(PlotInfo plotInfo)
	{
		if (ForceEnableForGm)
		{
			return true;
		}
		IStateProgramSpecialProcessChangeTeamOptimization? programSpecialProcess = plotInfo.ProgramSpecialProcess;
		if (programSpecialProcess == null)
		{
			return false;
		}
		return programSpecialProcess.IsOpenBlackScreen == true;
	}

	private void TryOpenMask(bool needMask, string context)
	{
		if (needMask && !MaskOpened)
		{
			LevelLoadingController.Instance.OpenLoading(ELoadingReason.PlotFormationMemory, ELoadingPerform.CameraFade, context, null, 0);
			MaskOpened = true;
			Log.Instance.Info((ELogModule)115, (ELogAuthor)7, "[编队内存优化] 开幕（CameraFade 计数+1）", new ReadOnlySpan<(string, object)>(("context", (object)context)));
		}
	}

	private void TryCloseMask(string context)
	{
		if (MaskOpened)
		{
			LevelLoadingController.Instance.CloseLoading(ELoadingReason.PlotFormationMemory, context);
			MaskOpened = false;
			Log.Instance.Info((ELogModule)115, (ELogAuthor)7, "[编队内存优化] 收幕（CameraFade 计数-1）", new ReadOnlySpan<(string, object)>(("context", (object)context)));
		}
	}

	public static void CreateStaticDefaultValue()
	{
		ForceEnableForGm = false;
		IgnoreLowMemoryForGm = false;
	}

	public static void ResetStaticDefaultValue()
	{
		ForceEnableForGm = false;
		IgnoreLowMemoryForGm = false;
	}
}
