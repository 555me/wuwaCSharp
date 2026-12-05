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
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNewLinkBurstTest_003Ed__57 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleLinkController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleLinkController battleLinkController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0092;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0119;
				}
				if (!battleLinkController.IsLinkTesting)
				{
					battleLinkController.IsLinkTesting = true;
					battleLinkController.InitSequenceActor();
					if (battleLinkController.RoleIdQueue != null)
					{
						val = battleLinkController.PreloadRes(1).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CNewLinkBurstTest_003Ed__57>(ref val, ref this);
							return;
						}
						goto IL_0092;
					}
					battleLinkController.RefreshAliveRoleIdList();
					val = BattleLinkModel.Instance.PreloadRes().Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CNewLinkBurstTest_003Ed__57>(ref val, ref this);
						return;
					}
					goto IL_0119;
				}
				goto end_IL_000e;
				IL_0121:
				battleLinkController.TryPlaySplitScreen();
				battleLinkController.IsLinkTesting = false;
				goto end_IL_000e;
				IL_0092:
				val.GetResult();
				BattleLinkModel.Instance.SetRoleIdList(battleLinkController.RoleIdQueue);
				BattleLinkModel.Instance.ResetMainBp();
				goto IL_0121;
				IL_0119:
				val.GetResult();
				goto IL_0121;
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
	private struct _003CPreloadRes_003Ed__58 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int id;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					BattleLinkModel.Instance.SetPreloadConfigId(id);
					val = BattleLinkModel.Instance.PreloadRes().Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPreloadRes_003Ed__58>(ref val, ref this);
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
				result = true;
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

	private bool IsLinkTesting;

	private static BattleLinkController? _Instance;

	public static BattleLinkController Instance => _Instance;

	protected override bool OnInit()
	{
		Net.Instance.Register((ENotifyMessageId)27470, (Action<IMessage, CallbackStatus>)HandleLinkingStateNotify);
		Net.Instance.Register((ENotifyMessageId)16547, (Action<IMessage, CallbackStatus>)HandleLinkExitNotify);
		return true;
	}

	protected override bool OnClear()
	{
		Net.Instance.UnRegister((ENotifyMessageId)27470);
		Net.Instance.UnRegister((ENotifyMessageId)16547);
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
		IsPlayingSplitScreen = false;
		if (LevelSeqActor != null)
		{
			ULevelSequencePlayer sequencePlayer = LevelSeqActor.SequencePlayer;
			if (sequencePlayer != null && ((UMovieSceneSequencePlayer)sequencePlayer).IsPlaying())
			{
				ULevelSequencePlayer sequencePlayer2 = LevelSeqActor.SequencePlayer;
				if (sequencePlayer2 != null)
				{
					((UMovieSceneSequencePlayer)sequencePlayer2).Stop();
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
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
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
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected Obj, but got Unknown
		if (IsPlayingSplitScreen || !BattleLinkModel.Instance.CheckSplitScreenRes() || LevelSeqActor == null)
		{
			return;
		}
		IsPlayingSplitScreen = true;
		BattleLinkModel.Instance.PlayRoleAnim(isPreload: true);
		if (BattleLinkModel.Instance.GetSplitScreenMainBp().IsT2)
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
		WorldEntity entity = SceneTeamModel.Instance.GetCurrentEntity.Entity;
		if (entity != null)
		{
			((Entity)entity).GetComponent<CharacterGameplayCueComponent>()?.RemoveCueByHandle(ScreenEffectCueHandle);
		}
	}

	private void PlaySplitScreenSeq()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Expected Obj, but got Unknown
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		BattleLinkModel instance = BattleLinkModel.Instance;
		OneOf<BP_SplitScreen_C, BP_SplitScreen_New_C> splitScreenMainBp = instance.GetSplitScreenMainBp();
		ULevelSequence splitScreenSeq = instance.GetSplitScreenSeq();
		if (!splitScreenMainBp.HasValue || splitScreenSeq == null || LevelSeqActor == null)
		{
			LinkExplosionEnd();
			return;
		}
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
	}

	private void OnSequenceFinished()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		IsPlayingSplitScreen = false;
		AudioSystem.Instance.SetState("sp_rogue_link_vo_reuse_burst", "none", true);
		OneOf<BP_SplitScreen_C, BP_SplitScreen_New_C> splitScreenMainBp = BattleLinkModel.Instance.GetSplitScreenMainBp();
		if (splitScreenMainBp.HasValue)
		{
			if (splitScreenMainBp.IsT1)
			{
				BP_SplitScreen_C asT = splitScreenMainBp.AsT1;
				asT.End();
				((AActor)asT).SetActorHiddenInGame(true);
			}
			else
			{
				BP_SplitScreen_New_C asT2 = splitScreenMainBp.AsT2;
				asT2.End();
				((AActor)asT2).SetActorHiddenInGame(true);
			}
		}
		BP_CineCamera_C cineCamera = CameraModel.Instance.MainModel.SequenceCamera.DisplayComponent.CineCamera;
		if (((AActor)cineCamera).GetAttachParentActor() != null)
		{
			((AActor)cineCamera).K2_DetachFromActor((EDetachmentRule)0, (EDetachmentRule)0, (EDetachmentRule)0);
		}
		CameraController.Instance.ExitCameraMode(ECustomCameraMode.Sequence, 0f, (EViewTargetBlendFunction)0);
		if (RecoverRotation.HasValue)
		{
			CameraController.Instance.MainModel.FightCamera.LogicComponent.SetRotation(RecoverRotation.Value);
			RecoverRotation = null;
		}
		LinkExplosionEnd();
	}

	public void LinkExplosionStart()
	{
		UiTimeDilation.Instance.AddWaitSetTimeDilationTag("BattleLinkController.LinkExplosionStart");
		IsInLinkExplosion = true;
		VisibleId = BattleUiControl.Instance.SetBattleViewInvisible();
		GameModeController.Instance.SetTimeDilation(0f);
	}

	public void LinkExplosionEnd()
	{
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		UiTimeDilation.Instance.DeleteWaitSetTimeDilationTag("BattleLinkController.LinkExplosionStart");
		IsInLinkExplosion = false;
		if (VisibleId.HasValue)
		{
			BattleUiControl.Instance.SetBattleViewVisible(VisibleId.Value);
		}
		VisibleId = null;
		GameModeController.Instance.SetTimeDilation(1f);
		BattleLinkModel.Instance.ResetLinkSkillStatus();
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
		if (readOnlyList2 == null)
		{
			return;
		}
		foreach (long item2 in readOnlyList2)
		{
			BulletController.Instance.CreateBulletCustomTarget((Entity?)(object)entity, item2.ToString(), null, new BulletController.BulletCreateParams(), value);
		}
	}

	private void ClearLinkBurstBuffs()
	{
		if (CurrentLinkBurstBuffs == null || CurrentLinkBurstBuffs.Count == 0)
		{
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

	public void SetMessageId(long? msgId)
	{
		MessageId = msgId;
	}

	public long? GetMessageId()
	{
		return MessageId;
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
		AudioSystem.Instance.SetState("game_rogue_link_state", "not_in_link", true);
		ClearLinkBurstBuffs();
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
			CombatNet.Instance.Send((EPushMessageId)28450, (Entity)(object)worldEntity, (IMessage)(object)NewLinkBurstPush.Create(), value);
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

	[AsyncStateMachine(typeof(_003CNewLinkBurstTest_003Ed__57))]
	public UniTask NewLinkBurstTest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewLinkBurstTest_003Ed__57 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewLinkBurstTest_003Ed__57>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPreloadRes_003Ed__58))]
	public UniTask<bool> PreloadRes(int id)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadRes_003Ed__58 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.id = id;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadRes_003Ed__58>(ref obj);
		return obj._003C_003Et__builder.Task;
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
