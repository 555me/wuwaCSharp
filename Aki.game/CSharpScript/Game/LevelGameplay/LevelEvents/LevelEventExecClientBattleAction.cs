using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;
using CSharpScript.Game.NewWorld.Character.Common.Component.Explore;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using CSharpScript.Game.NewWorld.Common.Component;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventExecClientBattleAction : LevelEventBase, IStaticVariableResetter
{
	private const int HOOK_VISION_ID = 1001;

	private const int MOTORCYCLE_LOG_REPORT_SKILL_ID = 10001002;

	private const int SKILL_ID_MECH_EXECUTE = 800074;

	private static Action? OnChangeSelectedExploreId;

	static LevelEventExecClientBattleAction()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public LevelEventExecClientBattleAction(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Invalid comparison between Unknown and I4
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Invalid comparison between Unknown and I4
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Invalid comparison between Unknown and I4
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Invalid comparison between Unknown and I4
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Invalid comparison between Unknown and I4
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Invalid comparison between Unknown and I4
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Invalid comparison between Unknown and I4
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Invalid comparison between Unknown and I4
		ExecClientBattleAction val = (ExecClientBattleAction)(object)((inParams is ExecClientBattleAction) ? inParams : null);
		if (val == null)
		{
			FinishExecute(value: false);
			return;
		}
		IExecClientBattleActionType clientBattleOption = val.ClientBattleOption;
		IClientSendTagEventToControlCharacter val2 = (IClientSendTagEventToControlCharacter)(object)((clientBattleOption is IClientSendTagEventToControlCharacter) ? clientBattleOption : null);
		if (val2 != null)
		{
			if ((int)((IExecClientBattleActionType)val2).Type == 0)
			{
				HandleSendTagEvent(val2, () =>
				{
					FinishExecute(value: true);
				}, () =>
				{
					FinishExecute(value: false);
				});
				return;
			}
		}
		else
		{
			ITriggerHookPointSkill val3 = (ITriggerHookPointSkill)(object)((clientBattleOption is ITriggerHookPointSkill) ? clientBattleOption : null);
			if (val3 != null)
			{
				if ((int)((IExecClientBattleActionType)val3).Type == 1)
				{
					HandleHookPointSkill(val3, () =>
					{
						FinishExecute(value: true);
					}, () =>
					{
						FinishExecute(value: false);
						Log.Instance.Error((ELogModule)122, (ELogAuthor)80, "[LevelEventExecClientBattleAction] HandleHookPointSkill执行失败", new ReadOnlySpan<(string, object)>(("ActionGuid", (object)ActionGuid)));
					});
					return;
				}
			}
			else
			{
				ITriggerMotorSkill val4 = (ITriggerMotorSkill)(object)((clientBattleOption is ITriggerMotorSkill) ? clientBattleOption : null);
				if (val4 != null)
				{
					if ((int)((IExecClientBattleActionType)val4).Type == 2)
					{
						HandleMotorSkill(val4, () =>
						{
							FinishExecute(value: true);
						}, () =>
						{
							FinishExecute(value: false);
							Log.Instance.Error((ELogModule)122, (ELogAuthor)80, "[LevelEventExecClientBattleAction] HandleMotorSkill执行失败", new ReadOnlySpan<(string, object)>(("ActionGuid", (object)ActionGuid)));
						}, context);
						return;
					}
				}
				else
				{
					IFollowShooterSkillSkill val5 = (IFollowShooterSkillSkill)(object)((clientBattleOption is IFollowShooterSkillSkill) ? clientBattleOption : null);
					if (val5 != null)
					{
						if ((int)((IExecClientBattleActionType)val5).Type == 3)
						{
							HandleFollowShooterSkill(val5, () =>
							{
								FinishExecute(value: true);
							}, () =>
							{
								FinishExecute(value: false);
							});
							return;
						}
					}
					else
					{
						IClientGroupAiCommunicate val6 = (IClientGroupAiCommunicate)(object)((clientBattleOption is IClientGroupAiCommunicate) ? clientBattleOption : null);
						if (val6 != null)
						{
							if ((int)((IExecClientBattleActionType)val6).Type == 4)
							{
								HandleGroupAiCommunicate(val6, () =>
								{
									FinishExecute(value: true);
								}, () =>
								{
									FinishExecute(value: false);
								});
								return;
							}
						}
						else
						{
							IMonsterNpcInteract val7 = (IMonsterNpcInteract)(object)((clientBattleOption is IMonsterNpcInteract) ? clientBattleOption : null);
							if (val7 != null)
							{
								if ((int)((IExecClientBattleActionType)val7).Type == 6)
								{
									HandleMonsterNpcInteract(val7, () =>
									{
										FinishExecute(value: true);
									}, () =>
									{
										FinishExecute(value: false);
									});
									return;
								}
							}
							else
							{
								IChangeAnimalEmotionBubble val8 = (IChangeAnimalEmotionBubble)(object)((clientBattleOption is IChangeAnimalEmotionBubble) ? clientBattleOption : null);
								if (val8 != null)
								{
									if ((int)((IExecClientBattleActionType)val8).Type == 5)
									{
										HandleChangeAnimalEmotionBubble(val8, () =>
										{
											FinishExecute(value: true);
										}, () =>
										{
											FinishExecute(value: false);
										});
										return;
									}
								}
								else
								{
									IRoboSoldierSpecialTriggerHookSkill val9 = (IRoboSoldierSpecialTriggerHookSkill)(object)((clientBattleOption is IRoboSoldierSpecialTriggerHookSkill) ? clientBattleOption : null);
									if (val9 != null)
									{
										if ((int)((IExecClientBattleActionType)val9).Type == 7)
										{
											HandleRobotSpecialHookSkill(val9, () =>
											{
												FinishExecute(value: true);
											}, () =>
											{
												FinishExecute(value: false);
												Log.Instance.Error((ELogModule)122, (ELogAuthor)80, "[LevelEventExecClientBattleAction] HandleRoboSoldierSpecialHookSkill执行失败", new ReadOnlySpan<(string, object)>(("ActionGuid", (object)ActionGuid)));
											});
											return;
										}
									}
									else
									{
										IClientSetMonsterMoveWithSpline val10 = (IClientSetMonsterMoveWithSpline)(object)((clientBattleOption is IClientSetMonsterMoveWithSpline) ? clientBattleOption : null);
										if (val10 != null)
										{
											if ((int)((IExecClientBattleActionType)val10).Type == 8)
											{
												HandleSetMonsterMoveWithSpline(val10, () =>
												{
													FinishExecute(value: true);
												}, () =>
												{
													FinishExecute(value: false);
												});
												return;
											}
										}
										else
										{
											IMechExecute val11 = (IMechExecute)(object)((clientBattleOption is IMechExecute) ? clientBattleOption : null);
											if (val11 != null && (int)((IExecClientBattleActionType)val11).Type == 9)
											{
												HandleMechExecute(val11, () =>
												{
													FinishExecute(value: true);
												}, () =>
												{
													FinishExecute(value: false);
												});
												return;
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		FinishExecute(value: false);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("ActionGuid", ActionGuid);
		buffer[1] = ("ActionType", val.ClientBattleOption.Type);
		instance.Error((ELogModule)122, (ELogAuthor)114, "[LevelEventExecClientBattleAction] 尝试执行未定义的行为", (ReadOnlySpan<(string, object)>)buffer);
	}

	public static void HandleSetMonsterMoveWithSpline(IClientSetMonsterMoveWithSpline param, Action? onSuccess = null, Action? onFailure = null)
	{
		List<IMonsterMoveSplineConfig> moveSplineConfigs = param.MoveSplineConfigs;
		if (moveSplineConfigs == null)
		{
			Log.Instance.Warn((ELogModule)122, (ELogAuthor)104, "客户端怪物样条移动未配置移动列表", default(ReadOnlySpan<(string, object)>));
			onFailure?.Invoke();
			return;
		}
		bool flag = true;
		foreach (IMonsterMoveSplineConfig item in moveSplineConfigs)
		{
			if (item == null)
			{
				Log.Instance.Warn((ELogModule)122, (ELogAuthor)104, "客户端怪物样条移动配置为空", default(ReadOnlySpan<(string, object)>));
				flag = false;
			}
			else if (!LevelGeneralCommons.StartMonsterMoveWithSpline(item.TargetEntityId, item.SplineEntityId, item.IsStrict == true))
			{
				flag = false;
			}
		}
		if (!flag)
		{
			onFailure?.Invoke();
		}
		else
		{
			onSuccess?.Invoke();
		}
	}

	public static void HandleChangeAnimalEmotionBubble(IChangeAnimalEmotionBubble param, Action? onSuccess = null, Action? onFailure = null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)((IExecClientBattleActionType)param).Type == 5 && param.AnimalEntityIds != null)
		{
			foreach (int animalEntityId in param.AnimalEntityIds)
			{
				EntityHandle? entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(animalEntityId);
				object obj;
				if (entityByPbDataId == null)
				{
					obj = null;
				}
				else
				{
					WorldEntity? entity = entityByPbDataId.Entity;
					obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterEmotionBubbleComponent>() : null);
				}
				((CharacterEmotionBubbleComponent)obj)?.UpdateAnimalEmotionPair(param.MontagePath, param.EmotionName);
			}
		}
		onSuccess?.Invoke();
	}

	public static void HandleMonsterNpcInteract(IMonsterNpcInteract param, Action? onSuccess = null, Action? onFailure = null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Invalid comparison between Unknown and I4
		if ((int)((IExecClientBattleActionType)param).Type == 6 && (int)((IMonsterNpcInteractConfigBase)param.Config).Type == 0)
		{
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(param.Config.HookEntityId);
			object obj;
			if (entityByPbDataId == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = entityByPbDataId.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<GrapplingHookPointComponent>() : null);
			}
			GrapplingHookPointComponent grapplingHookPointComponent = (GrapplingHookPointComponent)obj;
			if (grapplingHookPointComponent == null)
			{
				onFailure?.Invoke();
				return;
			}
			Nullable hookInteractType = grapplingHookPointComponent.GetHookInteractType();
			EntityHandle entityByPbDataId2 = CreatureModel.Instance.GetEntityByPbDataId(param.MonsterNpcEntityId);
			if (!hookInteractType.HasValue)
			{
				goto IL_0140;
			}
			EHookInteractType valueOrDefault = hookInteractType.GetValueOrDefault();
			if ((int)valueOrDefault != 0)
			{
				if ((int)valueOrDefault != 3)
				{
					goto IL_0140;
				}
				object obj2;
				if (entityByPbDataId2 == null)
				{
					obj2 = null;
				}
				else
				{
					WorldEntity? entity2 = entityByPbDataId2.Entity;
					obj2 = ((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterKiteComponent>() : null);
				}
				((CharacterKiteComponent)obj2)?.EnterKiteOnlyMonster(grapplingHookPointComponent, onSuccess, onFailure);
			}
			else
			{
				object obj3;
				if (entityByPbDataId2 == null)
				{
					obj3 = null;
				}
				else
				{
					WorldEntity? entity3 = entityByPbDataId2.Entity;
					obj3 = ((entity3 != null) ? ((Entity)entity3).GetComponent<BaseExploreComponent>() : null);
				}
				BaseExploreComponent baseExploreComponent = (BaseExploreComponent)obj3;
				if (baseExploreComponent != null)
				{
					baseExploreComponent.InteractingTarget = grapplingHookPointComponent;
					baseExploreComponent.ForceLockTarget(grapplingHookPointComponent, "LevelEventExecClientBattleAction");
				}
				object obj4;
				if (entityByPbDataId2 == null)
				{
					obj4 = null;
				}
				else
				{
					WorldEntity? entity4 = entityByPbDataId2.Entity;
					obj4 = ((entity4 != null) ? ((Entity)entity4).GetComponent<CharacterSkillComponent>() : null);
				}
				((BaseSkillComponent)obj4)?.BeginSkill(210001, (ISkillParam?)new SkillParam
				{
					Reason = "HandleMonsterNpcInteract行为触发怪物定点钩索",
					Target = (Entity?)(object)entityByPbDataId?.Entity
				});
			}
		}
		goto IL_0149;
		IL_0149:
		onSuccess?.Invoke();
		return;
		IL_0140:
		onFailure?.Invoke();
		goto IL_0149;
	}

	public static void HandleGroupAiCommunicate(IClientGroupAiCommunicate param, Action? onSuccess = null, Action? onFailure = null)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Invalid comparison between Unknown and I4
		if ((int)param.Option.Type == 0)
		{
			IGroupAiCommunicateMode option = param.Option;
			List<string> tags = ((IGroupAiCommunicateAddTag)((option is IGroupAiCommunicateAddTag) ? option : null)).Tags;
			if (tags != null && tags.Count > 0)
			{
				foreach (string item in tags)
				{
					int tagIdByName = GameplayTagUtils.GetTagIdByName(item);
					EventSystem.Instance.Emit(EEventName.OnGroupAiSyncTagAdded, param.GroupEntityId, tagIdByName);
				}
			}
		}
		else if ((int)param.Option.Type == 1)
		{
			IGroupAiCommunicateMode option2 = param.Option;
			List<string> tags2 = ((IGroupAiCommunicateRemoveTag)((option2 is IGroupAiCommunicateRemoveTag) ? option2 : null)).Tags;
			if (tags2 != null && tags2.Count > 0)
			{
				foreach (string item2 in tags2)
				{
					int tagIdByName2 = GameplayTagUtils.GetTagIdByName(item2);
					EventSystem.Instance.Emit(EEventName.OnGroupAiSyncTagRemoved, param.GroupEntityId, tagIdByName2);
				}
			}
		}
		onSuccess?.Invoke();
	}

	public static void HandleSendTagEvent(IClientSendTagEventToControlCharacter param, Action? onSuccess = null, Action? onFailure = null)
	{
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		List<string> eventTags = param.EventTags;
		if (eventTags == null || eventTags.Count == 0)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)32, "[LevelEventExecClientBattleAction.HandleSendTagEvent] Tag事件标签未配置", default(ReadOnlySpan<(string, object)>));
			onFailure?.Invoke();
			return;
		}
		Entity? obj = Global.BaseCharacter?.GetEntityNoBlueprint();
		CharacterAbilityComponent characterAbilityComponent = ((obj != null) ? obj.GetComponent<CharacterAbilityComponent>() : null);
		if (characterAbilityComponent == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)32, "[LevelEventExecClientBattleAction.HandleSendTagEvent] 角色未找到能力组件", default(ReadOnlySpan<(string, object)>));
			onFailure?.Invoke();
			return;
		}
		foreach (string item in eventTags)
		{
			Nullable gameplayTagByName = GameplayTagUtils.GetGameplayTagByName(item);
			if (!gameplayTagByName.HasValue)
			{
				Log.Instance.Error((ELogModule)122, (ELogAuthor)32, "[LevelEventExecClientBattleAction.HandleSendTagEvent] Tag事件标签未找到", new ReadOnlySpan<(string, object)>(("TagName", (object)item)));
				onFailure?.Invoke();
				return;
			}
			characterAbilityComponent.SendGameplayEventToActor(gameplayTagByName.Value);
		}
		onSuccess?.Invoke();
	}

	public static void HandleHookPointSkill(ITriggerHookPointSkill param, Action? onSuccess = null, Action? onFailure = null)
	{
		int hookEntityId = param.HookEntityId;
		EntityHandle? entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(hookEntityId);
		object obj;
		if (entityByPbDataId == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = entityByPbDataId.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<GrapplingHookPointComponent>() : null);
		}
		GrapplingHookPointComponent grapplingHookPointComponent = (GrapplingHookPointComponent)obj;
		int? assistCharacterId = param.AssistCharacterId;
		EntityHandle assistEntityHandle = SceneTeamModel.Instance.GetTrialRoleByGroupId(assistCharacterId.GetValueOrDefault());
		if (grapplingHookPointComponent == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)80, "[LevelEventExecClientBattleAction] 行为传入的实体未找到钩锁组件", new ReadOnlySpan<(string, object)>(("PbDataId", (object)hookEntityId)));
			onFailure?.Invoke();
			return;
		}
		BaseExploreComponent exploreComponent = CharacterExploreModel.Instance.GetActiveExploreComponent();
		EntityHandle entityHandle = assistEntityHandle;
		if (entityHandle != null && entityHandle.Valid)
		{
			exploreComponent = ((Entity)assistEntityHandle.Entity).GetComponent<BaseExploreComponent>() ?? exploreComponent;
		}
		if (exploreComponent == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)80, "[LevelEventExecClientBattleAction] 未找到已经激活的探索组件", default(ReadOnlySpan<(string, object)>));
			onFailure?.Invoke();
			return;
		}
		if (!exploreComponent.ForceLockTarget(grapplingHookPointComponent, "LevelEventExecClientBattleAction"))
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)80, "[LevelEventExecClientBattleAction] 与当前目标相同", new ReadOnlySpan<(string, object)>(("PbDataId", (object)hookEntityId)));
			onFailure?.Invoke();
			return;
		}
		if (OnChangeSelectedExploreId != null)
		{
			EventSystem.Instance.Remove(EEventName.OnChangeSelectedExploreId, OnChangeSelectedExploreId);
		}
		if (CharacterExploreModel.Instance.IsPlayerDrivingMotorcycle)
		{
			UseMotorHookSkill(onSuccess, onFailure);
		}
		else if (RouletteModel.Instance.CurrentExploreSkillId != 1001)
		{
			OnChangeSelectedExploreId = () =>
			{
				exploreComponent.HandleSkillIconLogic(isAdd: true, "LevelEventExecClientBattleAction锁定目标后切换到钩锁技能");
				UseHookSkill(onSuccess, onFailure, assistEntityHandle);
			};
			EventSystem.Instance.Add(EEventName.OnChangeSelectedExploreId, OnChangeSelectedExploreId);
		}
		else
		{
			UseHookSkill(onSuccess, onFailure, assistEntityHandle);
		}
	}

	public static void HandleRobotSpecialHookSkill(IRoboSoldierSpecialTriggerHookSkill param, Action? onSuccess = null, Action? onFailure = null)
	{
		int hookEntityId = param.HookEntityId;
		EntityHandle? entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(hookEntityId);
		object obj;
		if (entityByPbDataId == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = entityByPbDataId.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<GrapplingHookPointComponent>() : null);
		}
		GrapplingHookPointComponent grapplingHookPointComponent = (GrapplingHookPointComponent)obj;
		if (grapplingHookPointComponent == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)80, "[LevelEventExecClientBattleAction] 机兵钩锁特殊交互: 行为传入的实体未找到钩锁组件", new ReadOnlySpan<(string, object)>(("PbDataId", (object)hookEntityId)));
			onFailure?.Invoke();
			return;
		}
		BaseExploreComponent activeExploreComponent = CharacterExploreModel.Instance.GetActiveExploreComponent();
		if (activeExploreComponent == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)80, "[LevelEventExecClientBattleAction] 机兵钩锁特殊交互: 未找到已经激活的探索组件", default(ReadOnlySpan<(string, object)>));
			onFailure?.Invoke();
			return;
		}
		activeExploreComponent.ForceLockTarget(grapplingHookPointComponent, "LevelEventExecClientBattleAction.HandleRobotSpecialHookSkill");
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		object obj2;
		if (baseCharacter == null)
		{
			obj2 = null;
		}
		else
		{
			CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
			if (characterActorComponent == null)
			{
				obj2 = null;
			}
			else
			{
				Entity entity2 = ((EntityComponent)characterActorComponent).Entity;
				obj2 = ((entity2 != null) ? entity2.GetComponent<CharacterInputComponent>() : null);
			}
		}
		CharacterInputComponent characterInputComponent = (CharacterInputComponent)obj2;
		if (characterInputComponent == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)80, "[LevelEventExecClientBattleAction] 机兵钩锁特殊交互: 玩家角色未找到CharacterInputComponent", default(ReadOnlySpan<(string, object)>));
			onFailure?.Invoke();
		}
		else
		{
			characterInputComponent.ForcePushPressEvent(EInputAction.幻象1, (float)Time.Instance.WorldTimeSeconds);
			onSuccess?.Invoke();
		}
	}

	public static void HandleMotorSkill(ITriggerMotorSkill param, Action? onSuccess = null, Action? onFailure = null, GeneralContext? context = null)
	{
		if (DoUseMotorSkill(param.MotorSkillId))
		{
			if (param.MotorSkillId == 10001002)
			{
				int pbDataIdByEntity = CreatureModel.Instance.GetPbDataIdByEntity(LevelGamePlayUtils.GetEntityHandle(null, context));
				if (pbDataIdByEntity != 0)
				{
					LevelPlayController.Instance.LogReportMotorcycleLevelPlay(pbDataIdByEntity, EMotorcycleLevelPlayType.JumpPlatform, true);
				}
			}
			onSuccess?.Invoke();
		}
		else
		{
			onFailure?.Invoke();
		}
	}

	private static void UseHookSkill(Action? onSuccess = null, Action? onFailure = null, EntityHandle? useEntityHandle = null)
	{
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected Obj, but got Unknown
		if (OnChangeSelectedExploreId != null && EventSystem.Instance.Has(EEventName.OnChangeSelectedExploreId, OnChangeSelectedExploreId))
		{
			EventSystem.Instance.Remove(EEventName.OnChangeSelectedExploreId, OnChangeSelectedExploreId);
			OnChangeSelectedExploreId = null;
		}
		TsBaseCharacter tsBaseCharacter = Global.BaseCharacter;
		EntityHandle? entityHandle = useEntityHandle;
		if (entityHandle != null && entityHandle.Valid)
		{
			tsBaseCharacter = ((Entity)useEntityHandle.Entity).GetComponent<CharacterActorComponent>()?.Actor ?? tsBaseCharacter;
		}
		int? skillId = InputFunctionVisionSkill1.GetVisionSkill1SkillId(tsBaseCharacter);
		if (!skillId.HasValue)
		{
			Log.Instance.Info((ELogModule)122, (ELogAuthor)49, "[LevelEventExecClientBattleAction.UseHookSkill] 技能释放失败，技能Id为空", default(ReadOnlySpan<(string, object)>));
			TsBaseCharacter? baseCharacter = Global.BaseCharacter;
			object obj;
			if (baseCharacter == null)
			{
				obj = null;
			}
			else
			{
				CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
				obj = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
			}
			Entity val = (Entity)obj;
			EntityHandle? entityHandle2 = useEntityHandle;
			if (entityHandle2 != null && entityHandle2.Valid)
			{
				val = (Entity)(object)useEntityHandle.Entity;
			}
			if (val != null)
			{
				val.CheckGetComponent<CharacterExploreComponent>()?.CancelLockTarget("LevelEventExecClientBattleAction.UseHookSkill", resetFocusTarget: false);
			}
			return;
		}
		TimerSystem.GameplayTimeInstance.Next((TTimerAction)((float _) =>
		{
			Entity entity = ((EntityComponent)Global.BaseCharacter.CharacterActorComponent).Entity;
			EntityHandle? entityHandle3 = useEntityHandle;
			if (entityHandle3 != null && entityHandle3.Valid)
			{
				entity = (Entity)(object)useEntityHandle.Entity;
			}
			CharacterSkillComponent characterSkillComponent = ((entity != null) ? entity.GetComponent<CharacterSkillComponent>() : null);
			bool flag = false;
			if (characterSkillComponent != null)
			{
				Skill? currentSkill = characterSkillComponent.CurrentSkill;
				if ((currentSkill != null) ? (currentSkill.SkillId != skillId) : skillId.HasValue)
				{
					flag = characterSkillComponent.BeginSkill(skillId.Value, new SkillParam
					{
						Reason = "ExecClientBattleAction行为触发"
					});
				}
			}
			if (!flag)
			{
				Log.Instance.Info((ELogModule)122, (ELogAuthor)32, "[LevelEventExecClientBattleAction.UseHookSkill] 技能释放失败", new ReadOnlySpan<(string, object)>(("SkillId", (object)skillId)));
				if (entity != null)
				{
					entity.CheckGetComponent<CharacterExploreComponent>()?.CancelLockTarget("LevelEventExecClientBattleAction.UseHookSkill", resetFocusTarget: false);
				}
			}
			onSuccess?.Invoke();
		}), (Stat)null, (string)null);
	}

	private static void UseMotorHookSkill(Action? onSuccess = null, Action? onFailure = null)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected Obj, but got Unknown
		if (OnChangeSelectedExploreId != null && EventSystem.Instance.Has(EEventName.OnChangeSelectedExploreId, OnChangeSelectedExploreId))
		{
			EventSystem.Instance.Remove(EEventName.OnChangeSelectedExploreId, OnChangeSelectedExploreId);
			OnChangeSelectedExploreId = null;
		}
		int? skillId = InputFunctionMotorcycle.GetVisionSkill1SkillId(isForce: true);
		if (!skillId.HasValue)
		{
			return;
		}
		TimerSystem.GameplayTimeInstance.Next((TTimerAction)((float _) =>
		{
			if (DoUseMotorSkill(skillId.Value))
			{
				onSuccess?.Invoke();
			}
			else
			{
				onFailure?.Invoke();
			}
		}), (Stat)null, (string)null);
	}

	private static bool DoUseMotorSkill(int skillId)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Invalid comparison between Unknown and I4
		CharacterActorComponent characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
		if (characterActorComponent == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)80, "LevelEventExecClientBattleAction释放摩托车技能失败, 玩家角色未找到CharacterActorComponent", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		CharacterDriveVehicleComponent component = ((EntityComponent)characterActorComponent).Entity.GetComponent<CharacterDriveVehicleComponent>();
		if (component != null)
		{
			Entity? vehicleEntity = component.VehicleEntity;
			if (vehicleEntity != null && ((ObjectBase)vehicleEntity).Valid)
			{
				if ((int)component.VehicleType.GetValueOrDefault() != 5)
				{
					Log.Instance.Error((ELogModule)122, (ELogAuthor)73, $"LevelEventExecClientBattleAction释放摩托车技能失败, EVehicleType{component.VehicleType}不是Motorcycle", default(ReadOnlySpan<(string, object)>));
					return false;
				}
				BaseSkillComponent component2 = component.VehicleEntity.GetComponent<BaseSkillComponent>();
				if (component2 == null)
				{
					Log.Instance.Error((ELogModule)122, (ELogAuthor)80, "LevelEventExecClientBattleAction释放摩托车技能失败, 玩家角色绑定的载具未找到BaseSkillComponent", default(ReadOnlySpan<(string, object)>));
					return false;
				}
				bool flag = false;
				if (component2 != null)
				{
					Skill? currentSkill = component2.CurrentSkill;
					if (currentSkill == null || currentSkill.SkillId != skillId)
					{
						flag = component2.BeginSkill(skillId, new SkillParam
						{
							Reason = "ExecClientBattleAction行为触发"
						});
					}
				}
				if (!flag)
				{
					Log.Instance.Info((ELogModule)122, (ELogAuthor)80, "LevelEventExecClientBattleAction释放摩托车技能失败", new ReadOnlySpan<(string, object)>(("SkillId", (object)skillId)));
					component.VehicleEntity.GetComponent<MotorcycleExploreComponent>()?.CancelLockTarget("LevelEventExecClientBattleAction.DoUseMotorSkill", resetFocusTarget: false);
				}
				return true;
			}
		}
		Log.Instance.Error((ELogModule)122, (ELogAuthor)80, "LevelEventExecClientBattleAction释放摩托车技能失败, 未找到载具实体", default(ReadOnlySpan<(string, object)>));
		return false;
	}

	public static void HandleFollowShooterSkill(IFollowShooterSkillSkill param, Action? onSuccess = null, Action? onFailure = null)
	{
		int skillId = param.SkillId;
		int playerId = CreatureModel.Instance.GetPlayerId();
		EntityHandle playerFollowShooter = FollowUtils.GetPlayerFollowShooter(playerId);
		if (playerFollowShooter == null || !playerFollowShooter.IsInit)
		{
			onFailure?.Invoke();
			return;
		}
		if (!FollowUtils.IsFollowShooterEnable(playerId))
		{
			onFailure?.Invoke();
			return;
		}
		WorldEntity? entity = playerFollowShooter.Entity;
		CharacterSkillComponent characterSkillComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterSkillComponent>() : null);
		if (characterSkillComponent == null)
		{
			onFailure?.Invoke();
			return;
		}
		Skill? currentSkill = characterSkillComponent.CurrentSkill;
		if ((currentSkill == null || currentSkill.SkillId != skillId) && characterSkillComponent.BeginSkill(skillId, new SkillParam
		{
			Reason = "ExecClientBattleAction行为触发"
		}))
		{
			onSuccess?.Invoke();
		}
		else
		{
			onFailure?.Invoke();
		}
	}

	public static void HandleMechExecute(IMechExecute param, Action? onSuccess = null, Action? onFailure = null)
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
			obj = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
		}
		Entity val = (Entity)obj;
		if (val == null || val.GetComponent<CreatureDataComponent>()?.IsMecha() != true)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("OwnerEntityId", ((ObjectBase)(val?)).Id);
			buffer[1] = ("TargetPbDataId", param.EntityId);
			instance.Warn((ELogModule)122, (ELogAuthor)101, "[LevelEventExecClientBattleAction] MechExecute: 当前施法者不是机甲", (ReadOnlySpan<(string, object)>)buffer);
			onFailure?.Invoke();
			return;
		}
		CharacterSkillComponent component = val.GetComponent<CharacterSkillComponent>();
		WorldEntity worldEntity = CreatureModel.Instance?.GetEntityByPbDataId(param.EntityId)?.Entity;
		if (component == null || !((EntityComponent)component).Valid || worldEntity == null || !((ObjectBase)worldEntity).Valid)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("EntityId", param.EntityId);
			buffer2[1] = ("SkillComponentValid", (component != null) ? new bool?(((EntityComponent)component).Valid) : ((bool?)null));
			buffer2[2] = ("TargetValid", (worldEntity != null) ? new bool?(((ObjectBase)worldEntity).Valid) : ((bool?)null));
			instance2.Error((ELogModule)122, (ELogAuthor)101, "[LevelEventExecClientBattleAction] MechExecute: 技能组件或目标实体无效", (ReadOnlySpan<(string, object)>)buffer2);
			onFailure?.Invoke();
		}
		else if (component.BeginSkill(800074, new SkillParam
		{
			Target = (Entity?)(object)worldEntity,
			Reason = "ExecClientBattleAction行为触发机甲处决"
		}))
		{
			onSuccess?.Invoke();
		}
		else
		{
			onFailure?.Invoke();
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		OnChangeSelectedExploreId = null;
	}
}
