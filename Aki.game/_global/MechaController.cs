using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.NewWorld.Character.Role.Mecha.Utils;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

[Controller(0)]
public class MechaController : ControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAsyncMechaCreateRequest_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool isCreate;

		public MechaController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Expected Obj, but got Unknown
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Expected Obj, but got Unknown
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaController mechaController = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_00b5;
				}
				MechaCreateRequest val = default;
				MechaCreateResponse val2;
				if (isCreate && !mechaController.CheckMechaAllowed(checkDisableMechaTag: false))
				{
					if (!mechaController.MechaCreateRequesting)
					{
						mechaController.DoNextCreateRequest();
					}
				}
				else
				{
					if (!mechaController.MechaCreateRequesting)
					{
						mechaController.MechaCreateRequesting = true;
						Log.Instance.Info((ELogModule)357, (ELogAuthor)114, "请求创建机甲", new ReadOnlySpan<(string, object)>(("isCreate", (object)isCreate)));
						val = new MechaCreateRequest();
						val.IsCreate = isCreate;
						val.IsRecover = mechaController.WorldDoneCount < 1;
						val2 = null;
						goto IL_00b5;
					}
					mechaController.MechaCreateQueue.Push(isCreate);
				}
				goto end_IL_000e;
				IL_00b5:
				try
				{
					Awaiter<IMessage> val3;
					if (num != 0)
					{
						val3 = Net.Instance.CallAsync((ERequestMessageId)17558, (IMessage)(object)val, 0).GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CAsyncMechaCreateRequest_003Ed__34>(ref val3, ref this);
							return;
						}
					}
					else
					{
						val3 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					val2 = (MechaCreateResponse)val3.GetResult();
				}
				finally
				{
					if (num < 0)
					{
						mechaController.MechaCreateRequesting = false;
						mechaController.DoNextCreateRequest();
					}
				}
				if (val2 != null && (int)val2.ErrorCode != 0)
				{
					FunctionInstance? functionInstance = FunctionModel.Instance.GetFunctionInstance(10171);
					if (functionInstance == null || !functionInstance.GetIsOpen())
					{
						Log.Instance.Warn((ELogModule)357, (ELogAuthor)114, "MechaCreateRequest failed, Mecha function is not set or open", new ReadOnlySpan<(string, object)>(("errorCode", (object)val2.ErrorCode)));
					}
				}
				end_IL_000e:;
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

	private int enableMechaTagId = GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.准用机甲"];

	private int disableMechaTagId = GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.禁用机甲"];

	private int forceMechaTagId = GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.禁止下机甲"];

	private int switchMechaSkillId = 800072;

	private bool IsWaitingDestroyMecha;

	private bool? TargetActive;

	private bool IsInSwitchMechaSkill;

	private bool UseSkillResult = true;

	private int SkillFailTimes;

	private bool IsWaitingSceneTeamLoad;

	private bool WaitingTeleportBlockSkill;

	private TimerHandle? WaitRetryTimer;

	private const int MechaStateCheckInterval = 100;

	private int MechaStateCheckRetries;

	private TimerHandle? MechaStateCheckTimer;

	private bool LastIsOnMecha;

	private int LastMechaEntityId;

	private EInputDataType LastMechaInputDataType = EInputDataType.MeleeMecha;

	private readonly List<ITagTask> MechaKeyModuleTagTaskList = new List<ITagTask>();

	private Queue<bool>? MechaCreateQueue;

	private bool MechaCreateRequesting;

	private int WorldDoneCount;

	private readonly Dictionary<long, MechaSuitPb> PendingMechaSuits = new Dictionary<long, MechaSuitPb>();

	private static MechaController? _Instance;

	public static MechaController Instance => _Instance;

	protected override bool OnInit()
	{
		MechaCreateQueue = new Queue<bool>(4);
		WorldDoneCount = 0;
		Net.Instance.Register((ENotifyMessageId)22800, (Action<IMessage, CallbackStatus>)MechaSwitchDriverNotify);
		Net.Instance.Register((ENotifyMessageId)15672, (Action<IMessage, CallbackStatus>)OnMechaChangeSuitNotify);
		EventSystem.Instance.Add(EEventName.ChangeMode, (Action)ClearPendingMechaSuits);
		EventSystem.Instance.Add<Entity>(EEventName.CharOnEndPlay, OnMechaOutlookEntityEnded);
		EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenSet, UpdateMechaFunctionOpen);
		EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenUpdate, UpdateMechaFunctionOpen);
		EventSystem.Instance.Add<int, Entity>(EEventName.PlayerEntityStarted, OnPlayerEntityStarted);
		EventSystem.Instance.Add<int, Entity>(EEventName.PlayerEntityEnded, OnPlayerEntityEnded);
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.ChangeMode, (Action)ResetWorldDoneCount);
		EventSystem.Instance.Add(EEventName.EnterGameSuccess, (Action)ResetWorldDoneCount);
		EventSystem.Instance.Add(EEventName.OnSkillEnd, (Delegate)new Action<int, int>(OnSwitchMechaSkillEnd));
		EventSystem.Instance.Add(EEventName.TeleportBlockSkillStateChange, (Action)OnTeleportBlockSkillStateChange);
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)RequestMechaStateCheck);
		EventSystem.Instance.Add(EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity));
		return true;
	}

	protected override bool OnClear()
	{
		MechaCreateQueue?.Clear();
		MechaCreateQueue = null;
		MechaCreateRequesting = false;
		WorldDoneCount = 0;
		IsWaitingDestroyMecha = false;
		CancelMechaStateCheck();
		ResetSwitchMechaBySkillState();
		LastIsOnMecha = false;
		LastMechaEntityId = 0;
		LastMechaInputDataType = EInputDataType.MeleeMecha;
		ClearMechaKeyModuleTagListeners();
		Net.Instance.UnRegister((ENotifyMessageId)22800);
		Net.Instance.UnRegister((ENotifyMessageId)15672);
		EventSystem.Instance.Remove(EEventName.ChangeMode, (Action)ClearPendingMechaSuits);
		EventSystem.Instance.Remove<Entity>(EEventName.CharOnEndPlay, OnMechaOutlookEntityEnded);
		ClearPendingMechaSuits();
		EventSystem.Instance.Remove<EFunctionType, bool>(EEventName.OnFunctionOpenSet, UpdateMechaFunctionOpen);
		EventSystem.Instance.Remove<EFunctionType, bool>(EEventName.OnFunctionOpenUpdate, UpdateMechaFunctionOpen);
		EventSystem.Instance.Remove<int, Entity>(EEventName.PlayerEntityStarted, OnPlayerEntityStarted);
		EventSystem.Instance.Remove<int, Entity>(EEventName.PlayerEntityEnded, OnPlayerEntityEnded);
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.ChangeMode, (Action)ResetWorldDoneCount);
		EventSystem.Instance.Remove(EEventName.EnterGameSuccess, (Action)ResetWorldDoneCount);
		EventSystem.Instance.Remove(EEventName.OnSkillEnd, (Delegate)new Action<int, int>(OnSwitchMechaSkillEnd));
		EventSystem.Instance.Remove(EEventName.TeleportBlockSkillStateChange, (Action)OnTeleportBlockSkillStateChange);
		EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)RequestMechaStateCheck);
		EventSystem.Instance.Remove(EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity));
		return true;
	}

	private void OnChangeRole(EntityHandle newEntityHandle, EntityHandle? oldEntityHandle)
	{
		RequestMechaStateCheck();
		bool flag = MechaFunctionUtils.CurrentIsOnMecha();
		int num = (flag ? (SceneTeamModel.Instance.GetCurrentEntity?.Id ?? 0) : 0);
		if (LastIsOnMecha != flag || LastMechaEntityId != num)
		{
			LastIsOnMecha = flag;
			LastMechaEntityId = num;
			ClearMechaKeyModuleTagListeners();
			if (flag)
			{
				GameBudgetController.Instance.EnterMode((EGameBudgetMode)5);
				ListenMechaKeyModuleTags();
				LastMechaInputDataType = MechaFunctionUtils.GetCurrentMechaInputDataType();
			}
			else
			{
				GameBudgetController.Instance.ExitMode((EGameBudgetMode)5);
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("isOnMecha", flag);
			buffer[1] = ("mechaEntityId", num);
			buffer[2] = ("inputDataType", flag ? LastMechaInputDataType.ToString() : "无");
			instance.Info((ELogModule)357, (ELogAuthor)114, "上下机甲，刷新输入映射", (ReadOnlySpan<(string, object)>)buffer);
			EventSystem.Instance.Emit(EEventName.RefreshInputData, flag ? "进入机甲" : "退出机甲", (int?)0);
		}
	}

	private void ListenMechaKeyModuleTags()
	{
		BaseTagComponent currentMechaTagComponent = MechaFunctionUtils.GetCurrentMechaTagComponent();
		if (currentMechaTagComponent == null)
		{
			Log.Instance.Warn((ELogModule)357, (ELogAuthor)114, "机甲Tag组件不存在，无法监听键位模组Tag变化", default(ReadOnlySpan<(string, object)>));
			return;
		}
		AddMechaKeyModuleTagTask(currentMechaTagComponent, MechaFunctionUtils.MeleeKeyModuleTagId);
		AddMechaKeyModuleTagTask(currentMechaTagComponent, MechaFunctionUtils.RemoteKeyModuleTagId);
	}

	private void AddMechaKeyModuleTagTask(BaseTagComponent tagComponent, int tagId)
	{
		ITagTask tagTask = tagComponent.ListenForTagAddOrRemove(tagId, OnMechaKeyModuleTagChanged);
		if (tagTask != null)
		{
			MechaKeyModuleTagTaskList.Add(tagTask);
		}
	}

	private void ClearMechaKeyModuleTagListeners()
	{
		foreach (ITagTask mechaKeyModuleTagTask in MechaKeyModuleTagTaskList)
		{
			mechaKeyModuleTagTask.EndTask();
		}
		MechaKeyModuleTagTaskList.Clear();
	}

	private void OnMechaKeyModuleTagChanged(int tagId, bool tagExist)
	{
		if (MechaFunctionUtils.CurrentIsOnMecha())
		{
			EInputDataType currentMechaInputDataType = MechaFunctionUtils.GetCurrentMechaInputDataType();
			if (LastMechaInputDataType != currentMechaInputDataType)
			{
				LastMechaInputDataType = currentMechaInputDataType;
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("tag", GameplayTagUtils.GetNameByTagId(tagId));
				buffer[1] = ("tagExist", tagExist);
				buffer[2] = ("inputDataType", currentMechaInputDataType);
				instance.Info((ELogModule)357, (ELogAuthor)114, "机甲键位模组变化，刷新输入映射", (ReadOnlySpan<(string, object)>)buffer);
				EventSystem.Instance.Emit(EEventName.RefreshInputData, "机甲键位模组变化", (int?)0);
				SkillButtonUiModel.Instance.GetCurSkillButtonEntityData()?.RefreshSkillButtonData(ESkillButtonRefreshReason.MechaTypeChange);
			}
		}
	}

	private void OnWorldDone()
	{
		WorldDoneCount++;
	}

	private void ResetWorldDoneCount()
	{
		if (!GameModeModel.Instance.IsMulti)
		{
			WorldDoneCount = 0;
		}
	}

	private SwitchRoleType GetSwitchType()
	{
		if (!BattleTeamModel.Instance.IsInInstanceDungeon)
		{
			if (!GameModeModel.Instance.IsMulti)
			{
				return (SwitchRoleType)0;
			}
			return (SwitchRoleType)1;
		}
		return (SwitchRoleType)2;
	}

	public bool CheckMechaAllowed(bool checkDisableMechaTag = true)
	{
		if (!FunctionModel.Instance.IsOpen(EFunctionType.MechaDevelop))
		{
			return false;
		}
		if (FunctionModel.Instance.IsLimit(10171))
		{
			return false;
		}
		int? num = CreatureModel.Instance?.GetPlayerId();
		WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(num ?? (-1));
		PlayerTagComponent playerTagComponent = ((playerEntity != null) ? ((Entity)playerEntity).CheckGetComponent<PlayerTagComponent>() : null);
		if (playerTagComponent == null || !playerTagComponent.HasTag(enableMechaTagId))
		{
			return false;
		}
		if (checkDisableMechaTag && playerTagComponent.HasTag(disableMechaTagId))
		{
			return false;
		}
		return true;
	}

	public bool IsMechaCreateQueueEmpty()
	{
		if (!MechaCreateRequesting)
		{
			if (MechaCreateQueue != null)
			{
				return MechaCreateQueue.Empty;
			}
			return true;
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003CAsyncMechaCreateRequest_003Ed__34))]
	private UniTask AsyncMechaCreateRequest(bool isCreate)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CAsyncMechaCreateRequest_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isCreate = isCreate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAsyncMechaCreateRequest_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void DoNextCreateRequest()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (MechaCreateQueue != null && !MechaCreateQueue.Empty)
		{
			bool isCreate = MechaCreateQueue.Pop();
			UniTaskExtensions.Forget(AsyncMechaCreateRequest(isCreate));
		}
	}

	private void UpdateMechaFunctionOpen(EFunctionType id, bool isOpen)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (id == EFunctionType.MechaDevelop)
		{
			if (!isOpen)
			{
				TryDestroyMecha();
				return;
			}
			IsWaitingDestroyMecha = false;
			UniTaskExtensions.Forget(AsyncMechaCreateRequest(isOpen));
		}
	}

	public void TryLeaveMecha()
	{
		SceneTeamItem getCurrentTeamItem = SceneTeamModel.Instance.GetCurrentTeamItem;
		if (getCurrentTeamItem == null)
		{
			return;
		}
		if (getCurrentTeamItem.IsMecha())
		{
			EntityHandle? entityHandle = getCurrentTeamItem.EntityHandle;
			object obj;
			if (entityHandle == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = entityHandle.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<MechaPerformComponent>() : null);
			}
			long? num = ((MechaPerformComponent)obj)?.GetDriver();
			if (!num.HasValue || num.Value == 0L)
			{
				Log.Instance.Warn((ELogModule)357, (ELogAuthor)114, "TryLeaveMecha： 未找到驾驶员信息", new ReadOnlySpan<(string, object)>(("mecha CreatureId", (object)getCurrentTeamItem.GetCreatureDataId())));
				return;
			}
			CooperationController.Instance.TryCooperate(num.Value, new CooperationParams
			{
				Source = ECooperationActionSource.MechaCommonSkill
			});
			return;
		}
		EntityHandle playerMecha = CharacterUtils.GetPlayerMecha(CreatureModel.Instance.GetPlayerId());
		if (playerMecha != null)
		{
			WorldEntity? entity2 = playerMecha.Entity;
			if (entity2 != null && ((Entity)entity2).GetComponent<RoleTeamComponent>()?.GetTeamState() == ETeamState.OnStageWithAi)
			{
				CooperationController.Instance.TryGoDownOnly(playerMecha.CreatureDataId, new CooperationParams
				{
					Source = ECooperationActionSource.MechaCommonSkill
				});
			}
		}
	}

	private void RequestMechaStateCheck()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		if (MechaStateCheckTimer == null && SceneTeamModel.Instance.CurrentGroupType == ETeamGroupType.Battle)
		{
			MechaStateCheckRetries = 0;
			MechaStateCheckTimer = TimerSystem.GameplayTimeInstance.Next((TTimerAction)CheckMechaState, (Stat)null, (string)null);
		}
	}

	private void CancelMechaStateCheck()
	{
		TimerHandle? mechaStateCheckTimer = MechaStateCheckTimer;
		if (mechaStateCheckTimer != null)
		{
			mechaStateCheckTimer.Remove();
		}
		MechaStateCheckTimer = null;
		MechaStateCheckRetries = 0;
	}

	private void CheckMechaState(float delta)
	{
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected Obj, but got Unknown
		MechaStateCheckTimer = null;
		SceneTeamModel instance = SceneTeamModel.Instance;
		if (!instance.IsTeamReady || instance.CurrentGroupType != ETeamGroupType.Battle || IsWaitingDestroyMecha)
		{
			return;
		}
		WorldEntity playerEntity = FormationDataController.Instance.GetPlayerEntity(CreatureModel.Instance.GetPlayerId());
		PlayerTagComponent playerTagComponent = ((playerEntity != null && ((ObjectBase)playerEntity).Valid) ? ((Entity)playerEntity).GetComponent<PlayerTagComponent>() : null);
		if (playerTagComponent == null)
		{
			return;
		}
		bool flag = playerTagComponent.TagContainerHasTag(disableMechaTagId);
		bool flag2 = playerTagComponent.TagContainerHasTag(forceMechaTagId);
		if (!flag && !flag2)
		{
			return;
		}
		if (flag & flag2)
		{
			if (MechaStateCheckRetries == 0)
			{
				Log.Instance.Warn((ELogModule)357, (ELogAuthor)114, "禁用机甲和禁止下机甲同时存在，优先按禁用机甲处理", default(ReadOnlySpan<(string, object)>));
			}
			flag2 = false;
		}
		SceneTeamItem getCurrentTeamItem = instance.GetCurrentTeamItem;
		if (getCurrentTeamItem == null || !getCurrentTeamItem.IsMyRole() || getCurrentTeamItem.IsMecha() == flag2 || !CanSwitchMechaItem(getCurrentTeamItem))
		{
			return;
		}
		if (instance.ChangingRole)
		{
			if (MechaStateCheckRetries <= 21)
			{
				MechaStateCheckRetries++;
				MechaStateCheckTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)CheckMechaState, 100f, (Stat)null, (string)null, true, 1f);
			}
			return;
		}
		long param = ((!flag2) ? TsMechaBlueprintFunctionLibrary.GetMechaGoDownTarget(getCurrentTeamItem.GetCreatureDataId()) : (CharacterUtils.GetPlayerMecha()?.CreatureDataId ?? 0));
		SceneTeamItem teamItem = instance.GetTeamItem(param, new GetTeamItemOptions
		{
			ParamType = ETeamParamType.CreatureDataId,
			OnlyMyRole = true,
			IncludeMecha = flag2
		});
		if (teamItem != null && teamItem.IsMecha() == flag2 && CanSwitchMechaItem(teamItem))
		{
			TrySwitchMechaBySkill(flag2);
		}
	}

	private static bool CanSwitchMechaItem(SceneTeamItem item)
	{
		EntityHandle? entityHandle = item.EntityHandle;
		if (entityHandle != null && entityHandle.Valid && item.CanControl())
		{
			WorldEntity? entity = item.EntityHandle.Entity;
			if (entity == null)
			{
				return false;
			}
			return ((Entity)entity).GetComponent<CreatureDataComponent>()?.GetRemoveState() == false;
		}
		return false;
	}

	public void TrySwitchMechaBySkill(bool active)
	{
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		TargetActive = active;
		SceneTeamModel instance = SceneTeamModel.Instance;
		if (instance == null || !instance.IsTeamReady)
		{
			WaitSwitchMechaSceneTeamLoad();
			return;
		}
		SceneTeamItem getCurrentTeamItem = SceneTeamModel.Instance.GetCurrentTeamItem;
		if (getCurrentTeamItem == null)
		{
			return;
		}
		if (WaitRetryTimer != null)
		{
			if (getCurrentTeamItem.IsMecha() == active)
			{
				CompleteSwitchMechaBySkill(active);
			}
		}
		else
		{
			if (IsInSwitchMechaSkill)
			{
				return;
			}
			if (getCurrentTeamItem.IsMecha() != active)
			{
				if (TeleportModel.Instance.IsSkillBlocked)
				{
					WaitTeleportBlockSkill();
					return;
				}
				EntityHandle? entityHandle = getCurrentTeamItem.EntityHandle;
				object obj;
				if (entityHandle == null)
				{
					obj = null;
				}
				else
				{
					WorldEntity? entity = entityHandle.Entity;
					obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterSkillComponent>() : null);
				}
				CharacterSkillComponent characterSkillComponent = (CharacterSkillComponent)obj;
				if (characterSkillComponent == null)
				{
					ResetSwitchMechaBySkillState();
					return;
				}
				if (characterSkillComponent.CurrentSkill?.SkillId == switchMechaSkillId)
				{
					IsInSwitchMechaSkill = true;
					return;
				}
				IsInSwitchMechaSkill = true;
				UseSkillResult = true;
				UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(characterSkillComponent.BeginSkillAsync(switchMechaSkillId), (Action<bool>)((bool result) =>
				{
					UseSkillResult = result;
					if (!result)
					{
						IsInSwitchMechaSkill = false;
						if (TeleportModel.Instance.IsSkillBlocked)
						{
							WaitTeleportBlockSkill();
						}
						else
						{
							SkillFailTimes++;
							if (SkillFailTimes > 10)
							{
								ResetSwitchMechaBySkillState();
								if (IsWaitingDestroyMecha)
								{
									TryDestroyMechaImpl();
								}
							}
							else
							{
								StartWaitRetryTimer();
							}
						}
					}
				})));
			}
			else
			{
				CompleteSwitchMechaBySkill(active);
			}
		}
	}

	private void WaitSwitchMechaSceneTeamLoad()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (IsWaitingSceneTeamLoad)
		{
			return;
		}
		IsWaitingSceneTeamLoad = true;
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(WaitUpdateSceneTeam(), (Action<bool>)((bool _) =>
		{
			IsWaitingSceneTeamLoad = false;
			if (TargetActive.HasValue)
			{
				TrySwitchMechaBySkill(TargetActive.Value);
			}
		})));
	}

	private void WaitTeleportBlockSkill()
	{
		if (!WaitingTeleportBlockSkill)
		{
			WaitingTeleportBlockSkill = true;
		}
	}

	private void OnTeleportBlockSkillStateChange()
	{
		if (!IsInSwitchMechaSkill && WaitingTeleportBlockSkill && !TeleportModel.Instance.IsSkillBlocked)
		{
			WaitingTeleportBlockSkill = false;
			if (TargetActive.HasValue)
			{
				TrySwitchMechaBySkill(TargetActive.Value);
			}
		}
	}

	private UniTask<bool> WaitUpdateSceneTeam()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		return SceneTeamModel.Instance.LoadTeamPromise?.Promise ?? UniTask.FromResult<bool>(true);
	}

	private void StartWaitRetryTimer(float interval = 200f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		if (WaitRetryTimer != null)
		{
			return;
		}
		WaitRetryTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			StopWaitRetryTimer();
			if (!IsInSwitchMechaSkill && !WaitingTeleportBlockSkill && TargetActive.HasValue)
			{
				SceneTeamItem getCurrentTeamItem = SceneTeamModel.Instance.GetCurrentTeamItem;
				if (TargetActive.HasValue && getCurrentTeamItem?.IsMecha() == TargetActive.Value)
				{
					CompleteSwitchMechaBySkill(TargetActive.Value);
				}
				else
				{
					TrySwitchMechaBySkill(TargetActive.Value);
				}
			}
		}), interval, (Stat)null, "MechaController wait retry skill", true, 1f);
	}

	private void StopWaitRetryTimer()
	{
		TimerHandle? waitRetryTimer = WaitRetryTimer;
		if (waitRetryTimer != null)
		{
			waitRetryTimer.Remove();
		}
		WaitRetryTimer = null;
	}

	private void ResetSwitchMechaBySkillState()
	{
		TargetActive = null;
		IsInSwitchMechaSkill = false;
		UseSkillResult = true;
		SkillFailTimes = 0;
		IsWaitingSceneTeamLoad = false;
		WaitingTeleportBlockSkill = false;
		StopWaitRetryTimer();
	}

	private void CompleteSwitchMechaBySkill(bool active)
	{
		ResetSwitchMechaBySkillState();
		if (!active && IsWaitingDestroyMecha)
		{
			TryDestroyMechaImpl();
		}
	}

	public void TryDestroyMecha()
	{
		SceneTeamItem getCurrentTeamItem = SceneTeamModel.Instance.GetCurrentTeamItem;
		if (getCurrentTeamItem == null || !getCurrentTeamItem.IsMecha())
		{
			TryDestroyMechaImpl();
			return;
		}
		EntityHandle? entityHandle = getCurrentTeamItem.EntityHandle;
		object obj;
		if (entityHandle == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = entityHandle.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterSkillComponent>() : null);
		}
		if (obj == null)
		{
			TryDestroyMechaImpl();
			return;
		}
		IsWaitingDestroyMecha = true;
		TrySwitchMechaBySkill(active: false);
	}

	private void TryDestroyMechaImpl()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		IsWaitingDestroyMecha = false;
		UniTaskExtensions.Forget(AsyncMechaCreateRequest(isCreate: false));
	}

	private void OnSwitchMechaSkillEnd(int entityId, int skillId)
	{
		if (skillId != switchMechaSkillId)
		{
			return;
		}
		SceneTeamItem? teamItem = SceneTeamModel.Instance.GetTeamItem(entityId, new GetTeamItemOptions
		{
			ParamType = ETeamParamType.EntityId,
			IncludeMecha = true
		});
		if (teamItem == null || !teamItem.IsMyRole())
		{
			return;
		}
		IsInSwitchMechaSkill = false;
		UseSkillResult = true;
		SkillFailTimes = 0;
		StopWaitRetryTimer();
		SceneTeamItem getCurrentTeamItem = SceneTeamModel.Instance.GetCurrentTeamItem;
		if (TargetActive.HasValue && getCurrentTeamItem?.IsMecha() != TargetActive.Value)
		{
			UseSkillResult = false;
			StartWaitRetryTimer(50f);
			return;
		}
		TargetActive = null;
		if (IsWaitingDestroyMecha)
		{
			if (getCurrentTeamItem == null || !getCurrentTeamItem.IsMecha())
			{
				TryDestroyMechaImpl();
			}
			else
			{
				TrySwitchMechaBySkill(active: false);
			}
		}
	}

	private void OnEnableMechaTagChanged(int gameplayTagId, bool tagExist)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (gameplayTagId == enableMechaTagId)
		{
			if (tagExist)
			{
				IsWaitingDestroyMecha = false;
				UniTaskExtensions.Forget(AsyncMechaCreateRequest(tagExist));
			}
			else
			{
				TryDestroyMecha();
			}
		}
	}

	private void OnDisableMechaTagChanged(int gameplayTagId, bool tagExist)
	{
		if (gameplayTagId == disableMechaTagId && tagExist)
		{
			TrySwitchMechaBySkill(active: false);
		}
	}

	private void OnForceMechaTagChanged(int gameplayTagId, bool tagExist)
	{
		if (gameplayTagId == forceMechaTagId && tagExist)
		{
			TrySwitchMechaBySkill(active: true);
		}
	}

	private void OnPlayerEntityStarted(int playerId, Entity playerEntity)
	{
		if (CreatureModel.Instance.GetPlayerId() == playerId)
		{
			PlayerTagComponent playerTagComponent = playerEntity.CheckGetComponent<PlayerTagComponent>();
			playerTagComponent?.AddTagAddOrRemoveListener(enableMechaTagId, OnEnableMechaTagChanged);
			playerTagComponent?.AddTagAddOrRemoveListener(disableMechaTagId, OnDisableMechaTagChanged);
			playerTagComponent?.AddTagAddOrRemoveListener(forceMechaTagId, OnForceMechaTagChanged);
		}
	}

	private void OnPlayerEntityEnded(int playerId, Entity playerEntity)
	{
		if (CreatureModel.Instance.GetPlayerId() == playerId)
		{
			PlayerTagComponent playerTagComponent = playerEntity.CheckGetComponent<PlayerTagComponent>();
			playerTagComponent?.RemoveTagAddOrRemoveListener(enableMechaTagId, OnEnableMechaTagChanged);
			playerTagComponent?.RemoveTagAddOrRemoveListener(disableMechaTagId, OnDisableMechaTagChanged);
			playerTagComponent?.RemoveTagAddOrRemoveListener(forceMechaTagId, OnForceMechaTagChanged);
		}
	}

	public void RequestChangeMechDriver(long creatureDataId)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Expected Obj, but got Unknown
		if (MechaPerformModel.Instance.ChangeDriverRequesting)
		{
			Log.Instance.Info((ELogModule)357, (ELogAuthor)114, "机甲切换驾驶员请求返回前忽略新的切换请求", new ReadOnlySpan<(string, object)>(("creatureDataId", (object)creatureDataId)));
			return;
		}
		SwitchRoleType switchType = GetSwitchType();
		int playerId = CreatureModel.Instance.GetPlayerId();
		SceneTeamPlayer? teamPlayerData = SceneTeamModel.Instance.GetTeamPlayerData(playerId);
		EntityHandle entity = CreatureModel.Instance.GetEntity(creatureDataId);
		if (teamPlayerData == null)
		{
			return;
		}
		EntityHandle playerMecha = CharacterUtils.GetPlayerMecha(playerId);
		if (playerMecha?.Entity == null)
		{
			Log.Instance.Warn((ELogModule)357, (ELogAuthor)114, "请求切换机甲驾驶员  未找到玩家机甲", default(ReadOnlySpan<(string, object)>));
			return;
		}
		long valueOrDefault = (((Entity)playerMecha.Entity).GetComponent<MechaPerformComponent>()?.GetDriver()).GetValueOrDefault();
		if (valueOrDefault == creatureDataId)
		{
			return;
		}
		CharacterUtils.SetMechaDriver(creatureDataId);
		if (valueOrDefault != 0L)
		{
			EntityHandle? entity2 = CreatureModel.Instance.GetEntity(valueOrDefault);
			object obj;
			if (entity2 == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity3 = entity2.Entity;
				obj = ((entity3 != null) ? ((Entity)entity3).GetComponent<RoleTeamComponent>() : null);
			}
			((RoleTeamComponent)obj)?.CommitChangeRoleCoolDown(SceneTeamModel.Instance.GetChangeRoleCooldown());
		}
		if ((int)switchType == 0 && !GlobalData.Networking())
		{
			return;
		}
		MechaSwitchDriverRequest val = new MechaSwitchDriverRequest();
		val.EntityId = playerMecha.CreatureDataId;
		val.RoleId = entity?.PbDataId ?? 0;
		int requestSeq = MechaPerformModel.Instance.BeginChangeDriverRequest();
		Net.Instance.Call((ERequestMessageId)21744, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected Obj, but got Unknown
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			MechaPerformModel.Instance.CompleteChangeDriverRequest(requestSeq);
			MechaSwitchDriverResponse val2 = (MechaSwitchDriverResponse)msg;
			if (val2 == null)
			{
				Log.Instance.Error((ELogModule)357, (ELogAuthor)114, "机甲切换驾驶员响应为空，前后端当前角色可能不一致", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				Log.Instance.Info((ELogModule)357, (ELogAuthor)114, "机甲切换驾驶员响应", default(ReadOnlySpan<(string, object)>));
				if ((int)val2.ErrorCode != 0 && MechaPerformModel.Instance.IsCurrentChangeDriverRequest(requestSeq))
				{
					Log.Instance.Info((ELogModule)357, (ELogAuthor)114, "机甲切换驾驶员返回失败 回退驾驶员信息", default(ReadOnlySpan<(string, object)>));
					CharacterUtils.RestoreMechaDriver();
				}
			}
		}), 0);
	}

	private void OnMechaChangeSuitNotify(IMessage? message, CallbackStatus? status)
	{
		MechaChangeSuitNotify val = (MechaChangeSuitNotify)(object)((message is MechaChangeSuitNotify) ? message : null);
		if (val == null || val.Suit == null)
		{
			return;
		}
		EntityHandle entity = CreatureModel.Instance.GetEntity(val.EntityId);
		if (entity == null || !entity.PendingRemoving)
		{
			object obj;
			if (entity == null || !entity.Valid)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity2 = entity.Entity;
				obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<MechaOutlookComponent>() : null);
			}
			MechaOutlookComponent mechaOutlookComponent = (MechaOutlookComponent)obj;
			if (mechaOutlookComponent != null && ((EntityComponent)mechaOutlookComponent).Valid)
			{
				PendingMechaSuits.Remove(val.EntityId);
				mechaOutlookComponent.SetServerSuit(val.Suit);
			}
			else
			{
				PendingMechaSuits[val.EntityId] = val.Suit.Clone();
			}
		}
	}

	public MechaSuitPb? TakePendingMechaSuit(long creatureDataId)
	{
		if (!PendingMechaSuits.Remove(creatureDataId, out MechaSuitPb value))
		{
			return null;
		}
		return value;
	}

	private void OnMechaOutlookEntityEnded(Entity entity)
	{
		CreatureDataComponent component = entity.GetComponent<CreatureDataComponent>();
		if (component != null)
		{
			PendingMechaSuits.Remove(component.GetCreatureDataId());
		}
	}

	protected override bool OnLeaveLevel()
	{
		IsWaitingDestroyMecha = false;
		CancelMechaStateCheck();
		ResetSwitchMechaBySkillState();
		ClearPendingMechaSuits();
		return ((ControllerBase)this).OnLeaveLevel();
	}

	private void ClearPendingMechaSuits()
	{
		PendingMechaSuits.Clear();
	}

	private void MechaSwitchDriverNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MechaSwitchDriverNotify val = (MechaSwitchDriverNotify)msg;
		if (val == null)
		{
			return;
		}
		long entityId = val.EntityId;
		EntityHandle entity = CreatureModel.Instance.GetEntity(entityId);
		if (entity == null || !entity.Valid)
		{
			return;
		}
		int roleId = val.RoleId;
		int playerId = ((Entity)entity.Entity).GetComponent<CreatureDataComponent>().GetPlayerId();
		if (roleId == 0)
		{
			CharacterUtils.ClearMechaDriver(clearLast: false, playerId);
			return;
		}
		SceneTeamRole sceneTeamRole = SceneTeamModel.Instance.GetTeamPlayerData(playerId)?.GetCurrentGroup()?.GetRoleByConfigId(roleId);
		if (sceneTeamRole == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("mecha creatureDataId:", entityId);
			buffer[1] = ("driver roleId", roleId);
			instance.Warn((ELogModule)357, (ELogAuthor)114, "机甲切换驾驶员通知： 驾驶员 Role 不存在: ", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("mecha creatureDataId:", entityId);
			buffer2[1] = ("driver roleId", roleId);
			instance2.Info((ELogModule)357, (ELogAuthor)114, "机甲切换驾驶员通知", (ReadOnlySpan<(string, object)>)buffer2);
			CharacterUtils.SetMechaDriver(sceneTeamRole.CreatureDataId, playerId);
		}
	}

	private void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle handle)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		WorldEntity? entity = handle.Entity;
		CreatureDataComponent creatureDataComponent = ((entity != null) ? ((Entity)entity).GetComponent<CreatureDataComponent>() : null);
		if (creatureDataComponent != null)
		{
			bool flag = creatureDataComponent.IsMecha();
			bool flag2 = RoleConfig.Instance.IsTrialRole(creatureDataComponent.GetRoleId());
			bool flag3 = creatureDataComponent.GetPlayerId() == CreatureModel.Instance.GetPlayerId();
			if (flag & flag2 & flag3)
			{
				UniTaskExtensions.Forget(AsyncMechaCreateRequest(isCreate: true));
			}
		}
	}

	public static MechaController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new MechaController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MechaController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
