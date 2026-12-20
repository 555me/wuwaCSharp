using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using AkiClient.Game.Aki.Sequence.Common_Seq.Video.SplitScreen;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.MapRogue;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.Module.Battle;

[Controller(0)]
public class BattleLinkController : ControllerBase
{
	private sealed class AnSequenceCameraHandoffState
	{
		public readonly float TimeoutMs;

		public TimerHandle? Timer;

		public AnSequenceCameraHandoffState(float timeoutMs)
		{
			TimeoutMs = timeoutMs;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNewLinkBurstTest_003Ed__78 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleLinkController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleLinkController battleLinkController = _003C_003E4__this;
			try
			{
				if ((uint)num <= 1u)
				{
					goto IL_0057;
				}
				if (!battleLinkController.IsLinkTesting && !BattleLinkModel.Instance.IsLinkPreloading && !battleLinkController.IsPlayingSplitScreen)
				{
					battleLinkController.IsLinkTesting = true;
					goto IL_0057;
				}
				Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink]拒绝加载或演出期间重复GM测试", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_0057:
				try
				{
					Awaiter<bool> val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00cb;
					}
					if (num != 1)
					{
						battleLinkController.InitSequenceActor();
						if (battleLinkController.RoleIdQueue != null)
						{
							val = battleLinkController.PreloadRes(1).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CNewLinkBurstTest_003Ed__78>(ref val, ref this);
								return;
							}
							goto IL_00cb;
						}
						battleLinkController.RefreshAliveRoleIdList();
						val = BattleLinkModel.Instance.PreloadRes().Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CNewLinkBurstTest_003Ed__78>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					if (val.GetResult())
					{
						goto IL_0164;
					}
					goto end_IL_0057;
					IL_00cb:
					if (val.GetResult())
					{
						BattleLinkModel.Instance.SetRoleIdList(battleLinkController.RoleIdQueue);
						BattleLinkModel.Instance.ResetMainBp();
						goto IL_0164;
					}
					goto end_IL_0057;
					IL_0164:
					battleLinkController.TryPlaySplitScreen();
					end_IL_0057:;
				}
				finally
				{
					if (num < 0)
					{
						battleLinkController.IsLinkTesting = false;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPreloadRes_003Ed__79 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int id;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f0;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0168;
				}
				Nullable linkPreloadConfig = BattleLinkConfig.Instance.GetLinkPreloadConfig(id);
				if (!linkPreloadConfig.HasValue)
				{
					Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink]找不到预加载配置", new ReadOnlySpan<(string, object)>(("id", (object)id)));
					result = false;
				}
				else
				{
					LinkPreload value = linkPreloadConfig.Value;
					int linkPreloadType = value.LinkPreloadType;
					if (linkPreloadType == 0)
					{
						val = BattleLinkModel.Instance.PreloadRes(id, EBattlleLinkType.Normal).Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPreloadRes_003Ed__79>(ref val, ref this);
							return;
						}
						goto IL_00f0;
					}
					if (linkPreloadType == 1)
					{
						val = BattleLinkModel.Instance.PreloadRes(id, EBattlleLinkType.AnimNotify).Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPreloadRes_003Ed__79>(ref val, ref this);
							return;
						}
						goto IL_0168;
					}
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("id", id);
					ref(string, object) reference = ref buffer[1];
					value = linkPreloadConfig.Value;
					reference = ("type", value.LinkPreloadType);
					instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink]无效预加载类型", (ReadOnlySpan<(string, object)>)buffer);
					result = false;
				}
				goto end_IL_0007;
				IL_00f0:
				result = val.GetResult();
				goto end_IL_0007;
				IL_0168:
				result = val.GetResult();
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	[StaticVariableRuleIgnore]
	private static readonly FName SeqCameraTag;

	[StaticVariableRuleIgnore]
	private static readonly FName CharacterTag;

	private bool HasBindEvents;

	private int? VisibleId;

	private long? MessageId;

	private bool IsPlayingSplitScreen;

	private int ScreenEffectCueHandle;

	private ALevelSequenceActor? LevelSeqActor;

	private readonly TArray<AActor> BindingActors = new TArray<AActor>();

	private Nullable RecoverRotation;

	private TimerHandle? Timer;

	private readonly Dictionary<int, EntityHandle> EntityCache = new Dictionary<int, EntityHandle>();

	private bool NeedEntityCache = true;

	private bool IsInLinkExplosion;

	private readonly List<int> TeamEntityIdList = new List<int>();

	private List<long>? CurrentLinkBurstBuffs;

	private WorldEntity? AbilityEventEntity;

	private Dictionary<long, int>? LinkBuffRoleIdMap;

	private List<int>? RoleIdQueue;

	private AnSequenceCameraHandoffState? AnSequenceCameraHandoff;

	private bool IsLinkTesting;

	private static BattleLinkController? _Instance;

	public static BattleLinkController Instance => _Instance;

	protected override bool OnInit()
	{
		Net.Instance.Register((ENotifyMessageId)21249, (Action<IMessage, CallbackStatus>)HandleRemovePreloadLinkResourceNotify);
		Net.Instance.Register((ENotifyMessageId)17795, (Action<IMessage, CallbackStatus>)HandleLinkingStateNotify);
		Net.Instance.Register((ENotifyMessageId)23233, (Action<IMessage, CallbackStatus>)HandleLinkExitNotify);
		return true;
	}

	protected override bool OnClear()
	{
		StopAnLink();
		CancelAnSequenceCameraHandoff();
		Net.Instance.UnRegister((ENotifyMessageId)21249);
		Net.Instance.UnRegister((ENotifyMessageId)17795);
		Net.Instance.UnRegister((ENotifyMessageId)23233);
		UnbindEvents();
		return true;
	}

	protected override (string, CustomPromise<bool>)? OnPreload()
	{
		if (!BattleLinkModel.Instance.CheckInBattleLink())
		{
			return null;
		}
		BindEvents();
		InitSequenceActor();
		if (BattleLinkModel.Instance.CheckInDreamLink())
		{
			CustomPromise<bool> item = BattleLinkModel.Instance.PreloadTeamRoleRes();
			return ("BattleLinkController", item);
		}
		MapRogueGameInfo? gameInfo = MapRogueModel.Instance.GameInfo;
		if (gameInfo != null && gameInfo.InBattle && BattleLinkModel.Instance.CheckInNewBattleLink())
		{
			CustomPromise<bool> item2 = BattleLinkModel.Instance.PreloadTeamRoleRes();
			return ("BattleLinkController", item2);
		}
		return null;
	}

	protected override bool OnLeaveLevel()
	{
		UnbindEvents();
		StopAnLink();
		CancelAnSequenceCameraHandoff();
		IsPlayingSplitScreen = false;
		ALevelSequenceActor? levelSeqActor = LevelSeqActor;
		if (levelSeqActor != null && ((UnrealObject)levelSeqActor).IsValid())
		{
			ULevelSequencePlayer sequencePlayer = LevelSeqActor.SequencePlayer;
			if (sequencePlayer != null)
			{
				((FMulticastScriptDelegate)((UMovieSceneSequencePlayer)sequencePlayer).OnFinished).Clear();
			}
			ULevelSequencePlayer sequencePlayer2 = LevelSeqActor.SequencePlayer;
			if (sequencePlayer2 != null && ((UMovieSceneSequencePlayer)sequencePlayer2).IsPlaying())
			{
				ULevelSequencePlayer sequencePlayer3 = LevelSeqActor.SequencePlayer;
				if (sequencePlayer3 != null)
				{
					((UMovieSceneSequencePlayer)sequencePlayer3).Stop();
				}
			}
			ActorSystem.Instance.Put("BattleLinkController.OnLeaveLevel", (AActor)(object)LevelSeqActor, (TClearFunction)null);
		}
		LevelSeqActor = null;
		if (Timer != null)
		{
			TimerSystem.Instance.Remove(Timer);
			Timer = null;
			OnTimerEnd();
		}
		if (VisibleId.HasValue)
		{
			BattleUiControl.Instance.SetBattleViewVisible(VisibleId.Value);
		}
		VisibleId = null;
		if (IsInLinkExplosion)
		{
			UiTimeDilation.Instance.DeleteWaitSetTimeDilationTag("BattleLinkController.LinkExplosionStart");
			GameModeController.Instance.SetTimeDilation(1f);
		}
		IsInLinkExplosion = false;
		EntityCache.Clear();
		NeedEntityCache = true;
		RecoverRotation = null;
		CurrentLinkBurstBuffs = null;
		RoleIdQueue = null;
		FinishBattleLinkType();
		return true;
	}

	private void BindEvents()
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		if (HasBindEvents)
		{
			return;
		}
		HasBindEvents = true;
		if (BattleLinkModel.Instance.CheckInDreamLink())
		{
			EventSystem.Instance.Add<int, int, bool>(EEventName.CharUseSkill, OnCharUseSkill);
			EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnUpdateSceneTeam);
		}
		if (BattleLinkModel.Instance.CheckInNewBattleLink())
		{
			EventSystem.Instance.Add(EEventName.CharOnRoleDead, (Delegate)new Action<int>(OnCharDead));
			EventSystem.Instance.Add<Entity>(EEventName.OnRevive, OnCharRevive);
		}
		if (!BattleLinkModel.Instance.CheckInSpecialBattleLink())
		{
			return;
		}
		int playerId = CreatureModel.Instance.GetPlayerId();
		WorldEntity playerEntity = FormationDataController.Instance.GetPlayerEntity(playerId);
		if (playerEntity == null)
		{
			return;
		}
		Nullable linkParam = BattleLinkConfig.Instance.GetLinkParam(1);
		if (linkParam.HasValue)
		{
			LinkParam valueOrDefault = linkParam.GetValueOrDefault();
			LinkBuffRoleIdMap = new Dictionary<long, int>();
			foreach (KeyValuePair<int, int> item in valueOrDefault.LinkBuffRoleMap())
			{
				AbilityEvent.Instance.Add(playerEntity, EAbilityEventName.OnBuffAdd, item.Key, new Action<long, int>(OnBuffAdd));
				LinkBuffRoleIdMap[item.Key] = item.Value;
			}
		}
		AbilityEventEntity = playerEntity;
	}

	private void UnbindEvents()
	{
		if (!HasBindEvents)
		{
			return;
		}
		HasBindEvents = false;
		if (EventSystem.Instance.Has(EEventName.OnUpdateSceneTeam, OnUpdateSceneTeam))
		{
			EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnUpdateSceneTeam);
		}
		if (EventSystem.Instance.Has<int, int, bool>(EEventName.CharUseSkill, OnCharUseSkill))
		{
			EventSystem.Instance.Remove<int, int, bool>(EEventName.CharUseSkill, OnCharUseSkill);
		}
		if (EventSystem.Instance.Has(EEventName.CharOnRoleDead, (Delegate)new Action<int>(OnCharDead)))
		{
			EventSystem.Instance.Remove(EEventName.CharOnRoleDead, (Delegate)new Action<int>(OnCharDead));
		}
		if (EventSystem.Instance.Has(EEventName.OnRevive, (Delegate)new Action<Entity>(OnCharRevive)))
		{
			EventSystem.Instance.Remove(EEventName.OnRevive, (Delegate)new Action<Entity>(OnCharRevive));
		}
		if (BattleLinkModel.Instance.CheckInSpecialBattleLink() && AbilityEventEntity != null && LinkBuffRoleIdMap != null)
		{
			foreach (long key in LinkBuffRoleIdMap.Keys)
			{
				AbilityEvent.Instance.Remove(AbilityEventEntity, EAbilityEventName.OnBuffAdd, key, new Action<long, int>(OnBuffAdd));
			}
		}
		AbilityEventEntity = null;
		LinkBuffRoleIdMap = null;
	}

	private void InitSequenceActor()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		ALevelSequenceActor? levelSeqActor = LevelSeqActor;
		if (levelSeqActor == null || !((UnrealObject)levelSeqActor).IsValid())
		{
			LevelSeqActor = null;
		}
		if (LevelSeqActor == null)
		{
			AActor val = ActorSystem.Instance.Get(ALevelSequenceActor.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, false);
			LevelSeqActor = (ALevelSequenceActor?)(object)((val is ALevelSequenceActor) ? val : null);
		}
	}

	private void OnCharUseSkill(int entityId, int skillId, bool isAutonomousProxy)
	{
		if (NeedEntityCache && !EntityCache.ContainsKey(entityId))
		{
			AddEntityCache(entityId);
		}
		if (EntityCache.TryGetValue(entityId, out EntityHandle value))
		{
			WorldEntity? entity = value.Entity;
			CharacterSkillComponent obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterSkillComponent>() : null);
			if (obj != null && obj.HasSkillGenre(skillId, ESkillGenre.大招3) && BattleLinkModel.Instance.CanUseLinkSkill(entityId))
			{
				BattleLinkModel.Instance.AddLinkEntityId(entityId);
				EventSystem.Instance.Emit(EEventName.OnBattleLinkStop);
				EventSystem.Instance.Emit(EEventName.OnBattleLinkStatusChanged, ELinkStatus.Link);
			}
		}
	}

	private void OnUpdateSceneTeam()
	{
		if (BattleLinkModel.Instance.CheckInNewBattleLink())
		{
			TeamEntityIdList.Clear();
			foreach (SceneTeamItem teamItem in SceneTeamModel.Instance.GetTeamItems())
			{
				int valueOrDefault = (((ObjectBase)(teamItem.EntityHandle?.Entity?)).Id).GetValueOrDefault();
				if (valueOrDefault != 0)
				{
					TeamEntityIdList.Add(valueOrDefault);
				}
			}
			EventSystem.Instance.Emit(EEventName.OnNewLinkStatusChanged, BattleLinkModel.Instance.GetNewLinkStatus());
		}
		else
		{
			List<int> teamRoleConfigIdList = SceneTeamModel.Instance.GetTeamRoleConfigIdList(onlyMyRole: false, getBaseRoleId: true);
			BattleLinkModel.Instance.SetRoleIdList(teamRoleConfigIdList);
			BattleLinkModel.Instance.ResetMainBp();
			EntityCache.Clear();
			NeedEntityCache = true;
		}
	}

	private void OnCharDead(int entityId)
	{
		OnCharDeadOrAliveChanged(entityId, isDead: true);
	}

	private void OnCharRevive(Entity entity)
	{
		OnCharDeadOrAliveChanged(((ObjectBase)entity).Id, isDead: false);
	}

	private void OnCharDeadOrAliveChanged(int entityId, bool isDead)
	{
		if (TeamEntityIdList.Contains(entityId))
		{
			EventSystem.Instance.Emit(EEventName.OnNewLinkStatusChanged, BattleLinkModel.Instance.GetNewLinkStatus());
		}
	}

	private void OnBuffAdd(long buffId, int handle)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		int num = LinkBuffRoleIdMap?.GetValueOrDefault(buffId) ?? 0;
		if (num == 0)
		{
			return;
		}
		if (RoleIdQueue == null)
		{
			RoleIdQueue = new List<int>();
		}
		if (RoleIdQueue.Contains(num))
		{
			return;
		}
		int item = num;
		Nullable linkParam = BattleLinkConfig.Instance.GetLinkParam(1);
		if (linkParam.HasValue)
		{
			LinkParam valueOrDefault = linkParam.GetValueOrDefault();
			if (valueOrDefault.ChangeGenderMap().ContainsKey(num))
			{
				Nullable mainRoleById = RoleConfig.Instance.GetMainRoleById(num);
				if (mainRoleById.HasValue)
				{
					MainRoleConfig valueOrDefault2 = mainRoleById.GetValueOrDefault();
					if (valueOrDefault2.Gender != (int)PlayerInfoModel.Instance.GetPlayerGender())
					{
						int valueOrDefault3 = valueOrDefault.ChangeGenderMap().GetValueOrDefault(num, 0);
						if (valueOrDefault3 != 0)
						{
							item = valueOrDefault3;
						}
					}
				}
			}
		}
		if (!RoleIdQueue.Contains(item))
		{
			RoleIdQueue.Insert(0, item);
		}
		if (RoleIdQueue.Count > 3)
		{
			RoleIdQueue.RemoveRange(3, RoleIdQueue.Count - 3);
		}
	}

	private void AddEntityCache(int entityId)
	{
		if (EntityCache.ContainsKey(entityId))
		{
			return;
		}
		int playerId = CreatureModel.Instance.GetPlayerId();
		List<SceneTeamRole> roleList = SceneTeamModel.Instance.GetTeamPlayerData(playerId).GetCurrentGroup().GetRoleList();
		int num = 0;
		foreach (SceneTeamRole item in roleList)
		{
			EntityHandle entity = CreatureModel.Instance.GetEntity(item.CreatureDataId);
			if (((ObjectBase)entity.Entity).Id == entityId)
			{
				EntityCache[((ObjectBase)entity.Entity).Id] = entity;
			}
			if (EntityCache.ContainsKey(((ObjectBase)entity.Entity).Id))
			{
				num++;
			}
		}
		if (num == roleList.Count)
		{
			NeedEntityCache = false;
		}
	}

	public void UseLinkSkill(Entity? entity)
	{
		if (entity != null && MessageId.HasValue && !BattleLinkModel.Instance.HasLinkEntityId(((ObjectBase)entity).Id))
		{
			CharacterBuffComponent component = entity.GetComponent<CharacterBuffComponent>();
			long value = MessageId.Value;
			long? long54Config = ConfigCommonParamById.GetLong54Config("LinkSkillNotifyBuff");
			if (long54Config.HasValue)
			{
				component.AddBuff(long54Config.Value, new AddBuffParam
				{
					InstigatorId = component.CreatureDataId,
					Reason = "触发Link大招",
					PreMessageId = value
				});
			}
		}
	}

	public void StartLink(double startTime = 0.0)
	{
		double num = ((startTime == 0.0) ? TimeUtil.Instance.GetServerTimeStamp() : startTime);
		if (UiManager.Instance.IsViewOpen(EUiViewName.BattleLinkView))
		{
			EventSystem.Instance.Emit(EEventName.OnBattleLinkRestart, num);
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.BattleLinkView, num);
		}
	}

	public void StopLink()
	{
		EventSystem.Instance.Emit(EEventName.OnBattleLinkStop);
	}

	public void StartLinkExplosion()
	{
		StopLink();
		TryPlaySplitScreen();
	}

	public void TryPlaySplitScreen()
	{
		StartSplitScreen();
	}

	private bool StartSplitScreen()
	{
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected Obj, but got Unknown
		if (IsPlayingSplitScreen)
		{
			return false;
		}
		BattleLinkModel instance = BattleLinkModel.Instance;
		if (instance.CheckInAnLink() && !instance.HasPreloadedResources(instance.BattleLinkType))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("playType", instance.BattleLinkType);
			buffer[1] = ("loadedType", instance.PreloadedLinkType);
			instance2.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink]播放类型与预加载资源不匹配", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (instance.CheckSplitScreenRes())
		{
			ALevelSequenceActor? levelSeqActor = LevelSeqActor;
			if (levelSeqActor != null && ((UnrealObject)levelSeqActor).IsValid())
			{
				try
				{
					IsPlayingSplitScreen = true;
					instance.PlayRoleAnim(isPreload: true);
					if (instance.GetSplitScreenMainBp().IsT2)
					{
						Timer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
						{
							Timer = null;
							PlaySplitScreenSeq();
						}), 100f, (Stat)null, (string)null, true, 1f);
					}
					else
					{
						PlaySplitScreenEffect();
					}
					LinkExplosionStart();
					return true;
				}
				catch (Exception ex)
				{
					Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink]启动分屏失败", new ReadOnlySpan<(string, object)>(("error", (object)ex.ToString())));
					EndSplitScreen();
					return false;
				}
			}
		}
		Log.Instance.Warn((ELogModule)35, (ELogAuthor)68, "[BattleLink]分屏播放资源无效", default(ReadOnlySpan<(string, object)>));
		return false;
	}

	private void PlaySplitScreenEffect()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		WorldEntity entity = SceneTeamModel.Instance.GetCurrentEntity.Entity;
		if (entity != null)
		{
			CharacterGameplayCueComponent component = ((Entity)entity).GetComponent<CharacterGameplayCueComponent>();
			if (component != null)
			{
				ScreenEffectCueHandle = component.AddCue(10010093L);
			}
		}
		float num = 0.3f * (float)TimeUtil.Instance.InverseMillisecond;
		Timer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			Timer = null;
			OnTimerEnd();
			PlaySplitScreenSeq();
		}), num, (Stat)null, (string)null, true, 1f);
	}

	private void OnTimerEnd()
	{
		WorldEntity worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
		if (worldEntity != null)
		{
			((Entity)worldEntity).GetComponent<CharacterGameplayCueComponent>()?.RemoveCueByHandle(ScreenEffectCueHandle);
		}
	}

	private void PlaySplitScreenSeq()
	{
		try
		{
			PlaySplitScreenSeqInternal();
		}
		catch (Exception ex)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink]播放分屏异常", new ReadOnlySpan<(string, object)>(("error", (object)ex.ToString())));
			EndSplitScreen();
		}
	}

	private void PlaySplitScreenSeqInternal()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Expected Obj, but got Unknown
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		BattleLinkModel instance = BattleLinkModel.Instance;
		OneOf<BP_SplitScreen_C, BP_SplitScreen_New_C> splitScreenMainBp = instance.GetSplitScreenMainBp();
		ULevelSequence splitScreenSeq = instance.GetSplitScreenSeq();
		if ((!instance.CheckInAnLink() || instance.HasPreloadedResources(instance.BattleLinkType)) && splitScreenMainBp.HasValue && ((UnrealObject)(AActor)splitScreenMainBp.GetValue()).IsValid() && splitScreenSeq != null && ((UnrealObject)splitScreenSeq).IsValid())
		{
			ALevelSequenceActor? levelSeqActor = LevelSeqActor;
			if (levelSeqActor != null && ((UnrealObject)levelSeqActor).IsValid())
			{
				AudioSystem.Instance.SetState("sp_rogue_link_vo_reuse_burst", "vo_reuse", true);
				instance.InitBeforeStart();
				instance.PlayRoleAnim();
				AudioSystem.Instance.SetState("game_rogue_link_state", "in_link", true);
				instance.PlayRoleLinkAudio();
				Rotator cameraRotator = CameraController.Instance.MainModel.CameraRotator;
				RecoverRotation = new FRotator(cameraRotator.Pitch, cameraRotator.Yaw, cameraRotator.Roll);
				CameraController.Instance.MainModel.SequenceCamera.PlayerComponent.SetBlendTime(0f, 0f);
				CameraController.Instance.MainModel.SequenceCamera.PlayerComponent.StopSequence();
				BP_CineCamera_C cineCamera = CameraModel.Instance.MainModel.SequenceCamera.DisplayComponent.CineCamera;
				FMovieSceneSequencePlaybackSettings playbackSettings = LevelSeqActor.PlaybackSettings;
				playbackSettings.bPauseAtEnd = instance.CheckInAnLink() && AnSequenceCameraHandoff != null;
				LevelSeqActor.PlaybackSettings = playbackSettings;
				LevelSeqActor.SetSequence(splitScreenSeq);
				BindingActors.Add((AActor)(object)cineCamera);
				LevelSeqActor.SetBindingByTag(SeqCameraTag, ref BindingActors, false, false);
				BindingActors.Empty(true);
				BindingActors.Add((AActor)splitScreenMainBp.GetValue());
				LevelSeqActor.SetBindingByTag(CharacterTag, ref BindingActors, false, false);
				BindingActors.Empty(true);
				CameraController.Instance.EnterCameraMode(ECustomCameraMode.Sequence, 0f, (EViewTargetBlendFunction)0);
				if (splitScreenMainBp.IsT1)
				{
					BP_SplitScreen_C asT = splitScreenMainBp.AsT1;
					((AActor)asT).SetActorHiddenInGame(false);
					asT.Start();
				}
				else
				{
					BP_SplitScreen_New_C asT2 = splitScreenMainBp.AsT2;
					((AActor)asT2).SetActorHiddenInGame(false);
					asT2.Start();
				}
				((FMulticastScriptDelegate)((UMovieSceneSequencePlayer)LevelSeqActor.SequencePlayer).OnFinished).Clear();
				((UMovieSceneSequencePlayer)LevelSeqActor.SequencePlayer).OnFinished.Add((Action)OnSequenceFinished);
				((UMovieSceneSequencePlayer)LevelSeqActor.SequencePlayer).Play();
				return;
			}
		}
		EndSplitScreen();
	}

	private void OnSequenceFinished()
	{
		if (BattleLinkModel.Instance.CheckInAnLink() && AnSequenceCameraHandoff != null)
		{
			EndSplitScreen(preserveVisualForHandoff: true);
		}
		else
		{
			EndSplitScreen();
		}
	}

	private void EndSplitScreen(bool preserveVisualForHandoff = false, bool applyBattleEffects = true)
	{
		try
		{
			if (Timer != null)
			{
				TimerSystem.Instance.Remove(Timer);
				Timer = null;
				OnTimerEnd();
			}
			if (preserveVisualForHandoff)
			{
				ALevelSequenceActor? levelSeqActor = LevelSeqActor;
				if (levelSeqActor != null)
				{
					ULevelSequencePlayer sequencePlayer = levelSeqActor.SequencePlayer;
					if (sequencePlayer != null)
					{
						((FMulticastScriptDelegate)((UMovieSceneSequencePlayer)sequencePlayer).OnFinished).Clear();
					}
				}
			}
			else
			{
				CleanupSplitScreenVisual();
			}
			AudioSystem.Instance.SetState("sp_rogue_link_vo_reuse_burst", "none", true);
		}
		finally
		{
			try
			{
				if (RecoverRotation.HasValue)
				{
					if (BattleLinkModel.Instance.CheckInAnLink() && AnSequenceCameraHandoff != null)
					{
						if (!preserveVisualForHandoff)
						{
							DetachSequenceCamera();
						}
						if (!BeginAnSequenceCameraHandoff())
						{
							try
							{
								CleanupSplitScreenVisual();
							}
							finally
							{
								RestoreCameraAfterLinkSplitScreen();
							}
						}
					}
					else
					{
						RestoreCameraAfterLinkSplitScreen();
					}
				}
			}
			finally
			{
				try
				{
					if (IsInLinkExplosion)
					{
						LinkExplosionEnd(applyBattleEffects);
					}
				}
				finally
				{
					bool flag = (IsPlayingSplitScreen = AnSequenceCameraHandoff?.Timer != null);
					if (!flag)
					{
						AnSequenceCameraHandoff = null;
					}
					try
					{
						BindingActors.Empty(true);
					}
					finally
					{
						if (!flag)
						{
							FinishBattleLinkType();
						}
					}
				}
			}
		}
	}

	private void CleanupSplitScreenVisual()
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			ALevelSequenceActor? levelSeqActor = LevelSeqActor;
			ULevelSequencePlayer val = ((levelSeqActor != null && ((UnrealObject)levelSeqActor).IsValid()) ? LevelSeqActor.SequencePlayer : null);
			if (val != null)
			{
				((FMulticastScriptDelegate)((UMovieSceneSequencePlayer)val).OnFinished).Clear();
			}
			if ((val != null && ((UMovieSceneSequencePlayer)val).IsPlaying()) || (val != null && ((UMovieSceneSequencePlayer)val).IsPaused()))
			{
				((UMovieSceneSequencePlayer)val).Stop();
			}
			ALevelSequenceActor? levelSeqActor2 = LevelSeqActor;
			if (levelSeqActor2 != null && ((UnrealObject)levelSeqActor2).IsValid())
			{
				FMovieSceneSequencePlaybackSettings playbackSettings = LevelSeqActor.PlaybackSettings;
				playbackSettings.bPauseAtEnd = false;
				LevelSeqActor.PlaybackSettings = playbackSettings;
			}
			OneOf<BP_SplitScreen_C, BP_SplitScreen_New_C> splitScreenMainBp = BattleLinkModel.Instance.GetSplitScreenMainBp();
			if (splitScreenMainBp.IsT1 && ((UnrealObject)splitScreenMainBp.AsT1).IsValid())
			{
				if (IsPlayingSplitScreen || !((AActor)splitScreenMainBp.AsT1).bHidden)
				{
					splitScreenMainBp.AsT1.End();
					((AActor)splitScreenMainBp.AsT1).SetActorHiddenInGame(true);
				}
			}
			else if (splitScreenMainBp.IsT2 && ((UnrealObject)splitScreenMainBp.AsT2).IsValid() && (IsPlayingSplitScreen || !((AActor)splitScreenMainBp.AsT2).bHidden))
			{
				splitScreenMainBp.AsT2.End();
				((AActor)splitScreenMainBp.AsT2).SetActorHiddenInGame(true);
			}
		}
		finally
		{
			IsPlayingSplitScreen = false;
		}
	}

	public void StopAnLink()
	{
		if (BattleLinkModel.Instance.CheckInAnLink())
		{
			ClearAnSequenceCameraHandoffTimer();
			AnSequenceCameraHandoff = null;
			EndSplitScreen();
		}
	}

	public void LinkExplosionStart()
	{
		UiTimeDilation.Instance.AddWaitSetTimeDilationTag("BattleLinkController.LinkExplosionStart");
		IsInLinkExplosion = true;
		VisibleId = BattleUiControl.Instance.SetBattleViewInvisible();
		GameModeController.Instance.SetTimeDilation(0f);
	}

	public void LinkExplosionEnd(bool applyBattleEffects = true)
	{
		try
		{
			UiTimeDilation.Instance.DeleteWaitSetTimeDilationTag("BattleLinkController.LinkExplosionStart");
			IsInLinkExplosion = false;
			if (VisibleId.HasValue)
			{
				BattleUiControl.Instance.SetBattleViewVisible(VisibleId.Value);
			}
		}
		finally
		{
			VisibleId = null;
			IsInLinkExplosion = false;
			GameModeController.Instance.SetTimeDilation(1f);
		}
		if (applyBattleEffects)
		{
			if (BattleLinkModel.Instance.BattleLinkType != EBattlleLinkType.Normal)
			{
				_ = 1;
				return;
			}
			BattleLinkModel.Instance.ResetLinkSkillStatus();
			ApplyLinkBurstEffects();
		}
	}

	private void ApplyLinkBurstEffects()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (!MessageId.HasValue)
		{
			return;
		}
		long value = MessageId.Value;
		WorldEntity entity = SceneTeamModel.Instance.GetCurrentEntity.Entity;
		CharacterBuffComponent component = ((Entity)entity).GetComponent<CharacterBuffComponent>();
		IReadOnlyList<long> readOnlyList = null;
		IReadOnlyList<long> readOnlyList2 = null;
		if (BattleLinkModel.Instance.CheckInDreamLink())
		{
			readOnlyList = ConfigCommonParamById.GetLong54ArrayConfig("LinkBrustBuffs");
			readOnlyList2 = ConfigCommonParamById.GetLong54ArrayConfig("LinkBrustBullets");
		}
		else
		{
			Nullable linkConfig = BattleLinkModel.Instance.GetLinkConfig();
			if (linkConfig.HasValue)
			{
				LinkData valueOrDefault = linkConfig.GetValueOrDefault();
				readOnlyList = valueOrDefault.BuffIdsInBrust();
				readOnlyList2 = valueOrDefault.BulletIdsInBrust();
			}
		}
		if (readOnlyList != null)
		{
			foreach (long item in readOnlyList)
			{
				component.AddBuff(item, new AddBuffParam
				{
					InstigatorId = component.CreatureDataId,
					Reason = "Link爆发结束增加buff",
					PreMessageId = value
				});
				if (CurrentLinkBurstBuffs == null)
				{
					CurrentLinkBurstBuffs = new List<long>();
				}
				CurrentLinkBurstBuffs.Add(item);
			}
		}
		if (readOnlyList2 != null)
		{
			foreach (long item2 in readOnlyList2)
			{
				BulletController.Instance.CreateBulletCustomTarget((Entity?)(object)entity, item2.ToString(), null, new BulletController.BulletCreateParams(), value);
			}
		}
		EventSystem.Instance.Emit(EEventName.OnLinkExplosionEndAddBuff);
	}

	private void ClearLinkBurstBuffs()
	{
		if (CurrentLinkBurstBuffs == null || CurrentLinkBurstBuffs.Count == 0)
		{
			EventSystem.Instance.Emit(EEventName.OnLinkExplosionEndClearBuff);
			return;
		}
		WorldEntity? worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
		CharacterBuffComponent characterBuffComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<CharacterBuffComponent>() : null);
		if (characterBuffComponent != null)
		{
			foreach (long currentLinkBurstBuff in CurrentLinkBurstBuffs)
			{
				characterBuffComponent.RemoveBuff(currentLinkBurstBuff, -1, "离开Link爆发状态移除buff");
			}
		}
		CurrentLinkBurstBuffs.Clear();
		EventSystem.Instance.Emit(EEventName.OnLinkExplosionEndClearBuff);
	}

	public void SetPlayerUltraSkillEnable(bool enable)
	{
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		object obj;
		if (baseCharacter == null)
		{
			obj = null;
		}
		else
		{
			CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
			obj = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity.GetComponent<BaseTagComponent>() : null);
		}
		BaseTagComponent baseTagComponent = (BaseTagComponent)obj;
		if (baseTagComponent != null)
		{
			if (enable)
			{
				baseTagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止大招"]);
			}
			else
			{
				baseTagComponent.AddTag(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止大招"]);
			}
		}
	}

	public void ShowLinkButton(bool isShow, bool isGm = false)
	{
		(UiManager.Instance.GetViewByName(EUiViewName.BattleView) as BattleView)?.ShowLinkButton(isShow);
		if (isGm)
		{
			BattleLinkModel.Instance.SetNewLinkGmTest(isShow);
			UnbindEvents();
			BindEvents();
		}
	}

	public void RefreshAliveRoleIdList()
	{
		List<int> teamRoleConfigIdList = SceneTeamModel.Instance.GetTeamRoleConfigIdList(onlyMyRole: false, getBaseRoleId: true);
		List<SceneTeamItem> teamItems = SceneTeamModel.Instance.GetTeamItems();
		List<int> list = new List<int>();
		foreach (SceneTeamItem item in teamItems)
		{
			int baseRoleId = RoleConfig.Instance.GetBaseRoleId(item.GetConfigId);
			if (baseRoleId != 0 && item.IsDead())
			{
				list.Add(baseRoleId);
			}
		}
		List<int> list2 = new List<int>();
		foreach (int item2 in teamRoleConfigIdList)
		{
			if (!list.Contains(item2))
			{
				list2.Add(item2);
			}
		}
		teamRoleConfigIdList = list2;
		BattleLinkModel.Instance.SetRoleIdList(teamRoleConfigIdList);
		BattleLinkModel.Instance.ResetMainBp();
	}

	public bool GetIsInLinkExplosion()
	{
		return IsInLinkExplosion;
	}

	public bool CheckPreloadComplete(int linkResourceId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable linkPreloadConfig = BattleLinkConfig.Instance.GetLinkPreloadConfig(linkResourceId);
		if (!linkPreloadConfig.HasValue)
		{
			return false;
		}
		LinkPreload value = linkPreloadConfig.Value;
		int linkPreloadType = value.LinkPreloadType;
		return BattleLinkModel.Instance.CheckPreloadComplete(linkResourceId, linkPreloadType switch
		{
			0 => EBattlleLinkType.Normal, 
			1 => EBattlleLinkType.AnimNotify, 
			_ => EBattlleLinkType.Max, 
		});
	}

	public void NotifyResourceComplete(int linkResourceId)
	{
		EventSystem.Instance.Emit(EEventName.OnBattleLinkResourceStateChanged, linkResourceId, p2: true);
	}

	public void UnloadResources(string source)
	{
		BattleLinkModel instance = BattleLinkModel.Instance;
		if (!instance.BeginUnloadPreloadedResources(out var configId))
		{
			return;
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Source", source);
		buffer[1] = ("LinkResourceId", configId);
		instance2.Info((ELogModule)35, (ELogAuthor)18, "[BattleLinkRes][BattleLinkController][UnloadResources]开始卸载 BattleLink 资源", (ReadOnlySpan<(string, object)>)buffer);
		try
		{
			EventSystem.Instance.Emit(EEventName.OnBattleLinkResourceStateChanged, configId, p2: false);
			if (IsPlayingSplitScreen || IsInLinkExplosion || AnSequenceCameraHandoff != null || instance.CheckInAnLink() || instance.GetLinkStatus() == ELinkStatus.Link || instance.GetLinkStatus() == ELinkStatus.Explosion || instance.GetNewLinkStatus() == ENewLinkStatus.Burst)
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("source", source);
				buffer2[1] = ("linkResourceId", configId);
				instance3.Error((ELogModule)35, (ELogAuthor)18, "[BattleLinkRes][BattleLinkController][UnloadResources]Link过程中出现资源卸载请求，将强制结束Link后卸载资源", (ReadOnlySpan<(string, object)>)buffer2);
				ClearAnSequenceCameraHandoffTimer();
				AnSequenceCameraHandoff = null;
				StopLink();
				try
				{
					EndSplitScreen(preserveVisualForHandoff: false, applyBattleEffects: false);
					return;
				}
				finally
				{
					instance.ForceStopLinkForResourceUnload();
					SetMessageId(null);
					RestoreLinkAudio();
					ClearLinkBurstBuffs();
				}
			}
			StopAnLink();
			CancelAnSequenceCameraHandoff();
		}
		finally
		{
			instance.FinishUnloadPreloadedResources();
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("Source", source);
			buffer3[1] = ("LinkResourceId", configId);
			instance4.Info((ELogModule)35, (ELogAuthor)18, "[BattleLinkRes][BattleLinkController][UnloadResources]Link资源卸载完成", (ReadOnlySpan<(string, object)>)buffer3);
		}
	}

	public bool TryPrepareAnSequenceCameraHandoff(bool prepareForPlayback = false)
	{
		if (!BattleLinkModel.Instance.CheckInAnLink())
		{
			return true;
		}
		AnSequenceCameraHandoffState anSequenceCameraHandoff = AnSequenceCameraHandoff;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("prepareForPlayback", prepareForPlayback);
		buffer[1] = ("isWaiting", anSequenceCameraHandoff?.Timer != null);
		buffer[2] = ("isPlayingSplitScreen", IsPlayingSplitScreen);
		instance.Info((ELogModule)35, (ELogAuthor)18, "[BattleLink][BattleLinkHandoff]检查特写接管", (ReadOnlySpan<(string, object)>)buffer);
		if (anSequenceCameraHandoff?.Timer != null)
		{
			if (prepareForPlayback)
			{
				try
				{
					CleanupSplitScreenVisual();
					ClearAnSequenceCameraHandoffTimer();
				}
				catch (Exception ex)
				{
					Log.Instance.Error((ELogModule)35, (ELogAuthor)18, "[BattleLink][BattleLinkHandoff]后序特写接管前清理AN分屏异常", new ReadOnlySpan<(string, object)>(("error", (object)ex.ToString())));
					try
					{
						ClearAnSequenceCameraHandoffTimer();
					}
					finally
					{
						AnSequenceCameraHandoff = null;
						try
						{
							if (RecoverRotation.HasValue)
							{
								RestoreCameraAfterLinkSplitScreen();
							}
						}
						finally
						{
							FinishBattleLinkType();
						}
					}
					return false;
				}
			}
			return true;
		}
		if (!IsPlayingSplitScreen || anSequenceCameraHandoff == null)
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)18, "[BattleLink][BattleLinkHandoff]拒绝特写接管: 分屏状态或交接配置不满足", new ReadOnlySpan<(string, object)>(("isPlayingSplitScreen", (object)IsPlayingSplitScreen)));
			return false;
		}
		try
		{
			EndSplitScreen();
			if (prepareForPlayback)
			{
				CleanupSplitScreenVisual();
				ClearAnSequenceCameraHandoffTimer();
			}
		}
		catch (Exception ex2)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)18, "[BattleLink][BattleLinkHandoff]后序特写打断AN分屏异常", new ReadOnlySpan<(string, object)>(("error", (object)ex2.ToString())));
			try
			{
				ClearAnSequenceCameraHandoffTimer();
			}
			finally
			{
				AnSequenceCameraHandoff = null;
				try
				{
					if (RecoverRotation.HasValue)
					{
						RestoreCameraAfterLinkSplitScreen();
					}
				}
				finally
				{
					FinishBattleLinkType();
				}
			}
			return false;
		}
		return true;
	}

	public void FinishAnSequenceCameraHandoff(bool sequenceStarted)
	{
		if (AnSequenceCameraHandoff == null)
		{
			return;
		}
		Log.Instance.Info((ELogModule)35, (ELogAuthor)18, "[BattleLink][BattleLinkHandoff]特写启动结果", new ReadOnlySpan<(string, object)>(("sequenceStarted", (object)sequenceStarted)));
		ClearAnSequenceCameraHandoffTimer();
		AnSequenceCameraHandoff = null;
		try
		{
			if (sequenceStarted)
			{
				RecoverRotation = null;
			}
			else
			{
				RestoreCameraAfterLinkSplitScreen();
			}
		}
		finally
		{
			FinishBattleLinkType();
		}
	}

	private bool BeginAnSequenceCameraHandoff()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		AnSequenceCameraHandoffState handoff = AnSequenceCameraHandoff;
		if (handoff == null)
		{
			return false;
		}
		try
		{
			ClearAnSequenceCameraHandoffTimer();
			handoff.Timer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				handoff.Timer = null;
				if (AnSequenceCameraHandoff != handoff)
				{
					return;
				}
				Log.Instance.Info((ELogModule)35, (ELogAuthor)18, "[BattleLink][BattleLinkHandoff]等待特写超时，恢复战斗相机", new ReadOnlySpan<(string, object)>(("timeoutMs", (object)handoff.TimeoutMs)));
				try
				{
					CleanupSplitScreenVisual();
				}
				finally
				{
					AnSequenceCameraHandoff = null;
					try
					{
						RestoreCameraAfterLinkSplitScreen();
					}
					finally
					{
						FinishBattleLinkType();
					}
				}
			}), handoff.TimeoutMs, (Stat)null, (string)null, true, 1f);
			if (handoff.Timer != null)
			{
				return true;
			}
			Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink]AN相机交接等待定时器创建失败", new ReadOnlySpan<(string, object)>(("timeoutMs", (object)handoff.TimeoutMs)));
		}
		catch (Exception ex)
		{
			handoff.Timer = null;
			Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink]AN相机交接等待定时器创建异常", new ReadOnlySpan<(string, object)>(("error", (object)ex.ToString())));
		}
		return false;
	}

	private void CancelAnSequenceCameraHandoff()
	{
		bool flag = BattleLinkModel.Instance.CheckInAnLink();
		bool flag2 = AnSequenceCameraHandoff?.Timer != null;
		try
		{
			ClearAnSequenceCameraHandoffTimer();
			if (flag2)
			{
				try
				{
					CleanupSplitScreenVisual();
					return;
				}
				finally
				{
					AnSequenceCameraHandoff = null;
					RestoreCameraAfterLinkSplitScreen();
				}
			}
			AnSequenceCameraHandoff = null;
		}
		finally
		{
			if (flag)
			{
				FinishBattleLinkType();
			}
		}
	}

	private void ClearAnSequenceCameraHandoffTimer()
	{
		AnSequenceCameraHandoffState anSequenceCameraHandoff = AnSequenceCameraHandoff;
		if (anSequenceCameraHandoff?.Timer != null)
		{
			TimerSystem.Instance.Remove(anSequenceCameraHandoff.Timer);
			anSequenceCameraHandoff.Timer = null;
		}
	}

	private void RestoreCameraAfterLinkSplitScreen()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		Nullable recoverRotation = RecoverRotation;
		RecoverRotation = null;
		DetachSequenceCamera();
		CameraController.Instance.ExitCameraMode(ECustomCameraMode.Sequence, 0f, (EViewTargetBlendFunction)0);
		if (recoverRotation.HasValue)
		{
			CameraController.Instance.MainModel.FightCamera?.LogicComponent?.SetRotation(recoverRotation.Value);
		}
	}

	private static void DetachSequenceCamera()
	{
		BP_CineCamera_C bP_CineCamera_C = CameraModel.Instance.MainModel.SequenceCamera?.DisplayComponent?.CineCamera;
		if (bP_CineCamera_C != null && ((UnrealObject)bP_CineCamera_C).IsValid() && ((AActor)bP_CineCamera_C).GetAttachParentActor() != null)
		{
			((AActor)bP_CineCamera_C).K2_DetachFromActor((EDetachmentRule)0, (EDetachmentRule)0, (EDetachmentRule)0);
		}
	}

	public void SetMessageId(long? msgId)
	{
		MessageId = msgId;
	}

	public long? GetMessageId()
	{
		return MessageId;
	}

	private void HandleRemovePreloadLinkResourceNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RemovePreloadLinkResourceNotify val = (RemovePreloadLinkResourceNotify)msg;
		Log.Instance.Info((ELogModule)35, (ELogAuthor)18, "[BattleLinkRes]收到服务器通知卸载Link资源", new ReadOnlySpan<(string, object)>(("LinkResourceId", (object)val.LinkResourceId)));
		try
		{
			UnloadResources("LevelEventRemovePreloadResource");
			Log.Instance.Info((ELogModule)35, (ELogAuthor)18, "[BattleLinkRes][BattleLinkController][HandleRemovePreloadLinkResourceNotify]资源卸载完成", default(ReadOnlySpan<(string, object)>));
		}
		catch (Exception ex)
		{
			Log.Instance.Info((ELogModule)35, (ELogAuthor)18, "[BattleLinkRes][BattleLinkController][HandleRemovePreloadLinkResourceNotify]资源卸载失败", new ReadOnlySpan<(string, object)>(("error", (object)ex.ToString())));
		}
	}

	private static void HandleLinkingStateNotify(IMessage? msg, CallbackStatus? callbackStatus)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		LinkingStateNotify notify = (LinkingStateNotify)msg;
		BattleLinkModel.Instance.HandleLinkingStateNotify(notify);
	}

	private static void HandleLinkExitNotify(IMessage? msg, CallbackStatus? callbackStatus)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		LinkExitNotify notify = (LinkExitNotify)msg;
		BattleLinkModel.Instance.HandleLinkExitNotify(notify);
		Instance.OnExitLinkBurst();
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void OnNewLinkStateNotify(Entity? entity, NewLinkNotify notify, CombatCommon? combatCommon = null)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected I4, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Invalid comparison between Unknown and I4
		long value = ((combatCommon != null) ? combatCommon.MessageId : 0);
		if (entity != null && ((ObjectBase)entity).Valid)
		{
			Instance.SetMessageId(value);
			BattleLinkModel.Instance.HandleNewLinkStateNotify(notify, combatCommon);
			EventSystem.Instance.Emit(EEventName.OnNewLinkStatusChanged, (ENewLinkStatus)notify.Current);
			if ((int)notify.Current == 4)
			{
				EventSystem.Instance.Emit(EEventName.OnBattleLinkStatusChanged, ELinkStatus.Explosion);
			}
			else
			{
				EventSystem.Instance.Emit(EEventName.OnBattleLinkStatusChanged, ELinkStatus.None);
			}
		}
	}

	public void OnExitLinkBurst()
	{
		RestoreLinkAudio();
		ClearLinkBurstBuffs();
	}

	private void RestoreLinkAudio()
	{
		AudioSystem.Instance.SetState("game_rogue_link_state", "not_in_link", true);
	}

	private void FinishBattleLinkType()
	{
		BattleLinkModel instance = BattleLinkModel.Instance;
		try
		{
			if (instance.BattleLinkType == EBattlleLinkType.AnimNotify)
			{
				RestoreLinkAudio();
			}
		}
		finally
		{
			instance.ResetBattleLinkType();
		}
	}

	public void RequestNewLinkBurst()
	{
		if (!MessageId.HasValue)
		{
			return;
		}
		WorldEntity worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
		if (worldEntity != null)
		{
			long value = MessageId.Value;
			CombatNet.Instance.Send((EPushMessageId)28706, (Entity)(object)worldEntity, (IMessage)(object)NewLinkBurstPush.Create(), value);
			if (RoleIdQueue != null)
			{
				BattleLinkModel.Instance.SetRoleIdList(RoleIdQueue);
				BattleLinkModel.Instance.ResetMainBp();
			}
			else
			{
				RefreshAliveRoleIdList();
			}
			TryPlaySplitScreen();
		}
	}

	[AsyncStateMachine(typeof(_003CNewLinkBurstTest_003Ed__78))]
	public UniTask NewLinkBurstTest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewLinkBurstTest_003Ed__78 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewLinkBurstTest_003Ed__78>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPreloadRes_003Ed__79))]
	public UniTask<bool> PreloadRes(int id)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadRes_003Ed__79 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.id = id;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadRes_003Ed__79>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool PlayAnLinkBurst(List<int> roleIds, string seqPath, int roleCount, bool enableSequenceCameraHandoff, float sequenceCameraHandoffTimeoutMs)
	{
		BattleLinkModel instance = BattleLinkModel.Instance;
		if (IsPlayingSplitScreen || instance.CheckInAnLink() || AnSequenceCameraHandoff?.Timer != null)
		{
			return false;
		}
		if (instance.CheckInDreamLink() || instance.GetNewLinkStatus() != ENewLinkStatus.None || (!enableSequenceCameraHandoff && CameraController.Instance.IsSequenceCameraInCinematic()))
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)68, "[BattleLink]当前协议Link或特写镜头不允许AN分屏", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		try
		{
			if (!instance.PrepareAnLink(roleIds, seqPath, roleCount))
			{
				return false;
			}
			SetMessageId(null);
			InitSequenceActor();
			ALevelSequenceActor? levelSeqActor = LevelSeqActor;
			if (levelSeqActor == null || !((UnrealObject)levelSeqActor).IsValid())
			{
				Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink]AN创建SequenceActor失败", default(ReadOnlySpan<(string, object)>));
				return false;
			}
			instance.ResetMainBp();
			AnSequenceCameraHandoff = null;
			if (enableSequenceCameraHandoff)
			{
				AnSequenceCameraHandoff = new AnSequenceCameraHandoffState(sequenceCameraHandoffTimeoutMs);
			}
			bool flag = StartSplitScreen();
			if (!flag)
			{
				CancelAnSequenceCameraHandoff();
			}
			return flag;
		}
		catch (Exception ex)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink]AN分屏准备失败", new ReadOnlySpan<(string, object)>(("error", (object)ex.ToString())));
			try
			{
				EndSplitScreen();
			}
			finally
			{
				CancelAnSequenceCameraHandoff();
			}
			return false;
		}
		finally
		{
			if (!IsPlayingSplitScreen && instance.CheckInAnLink())
			{
				FinishBattleLinkType();
			}
		}
	}

	public static BattleLinkController GetOrCreateInstance()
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
		_Instance = new BattleLinkController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BattleLinkController()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		SeqCameraTag = new FName("SequenceCamera");
		CharacterTag = new FName("Character");
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
