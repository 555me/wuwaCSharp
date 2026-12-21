using System;
using System.Collections.Generic;
using Aki.Game.NewWorld.Player.Component;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Character.Input.Enum;
using AkiClient.Game.Aki.Character.Input.Structures;
using AkiClient.Game.Aki.Character.Vision;
using AkiClient.Game.Aki.Data.Fight.Struct;
using CSharpScript.Core.Common;
using CSharpScript.Game;
using CSharpScript.Game.Input;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.NewWorld.Character.Common.Component.Explore;
using CSharpScript.Game.NewWorld.Character.Role.Component;
using UnrealEngine;

public class InputFunctionVisionSkill1 : IStaticVariableResetter
{
	public interface IExploreDeriveResult
	{
		bool Derived { get; set; }

		int SkillId { get; set; }

		Action? OnRejected { get; set; }
	}

	public class ExploreDeriveResult : IExploreDeriveResult
	{
		public required bool Derived { get; set; }

		public required int SkillId { get; set; }

		public Action? OnRejected { get; set; }
	}

	private sealed class VisionSkill1Precheck
	{
		public bool Passed;

		public SInputCommand? DirectCommand;

		public TsBaseCharacter Character;

		public Entity Entity;

		public BaseTagComponent TagComp;

		public SInputCommand? BelowDeriveCommand;
	}

	private static MotorFunctionDisableHandler? MotorcycleDisableChain;

	private static MechaFunctionDisableHandler? MechaDisableChain;

	private const float SOAR_HEIGHT_LIMIT = 650f;

	[StaticVariableRuleIgnore]
	private static readonly FVectorDouble SoarLandDetectOffset;

	private const int ROLE_ID_CALBRENA = 1208;

	private const string PROFILE_KEY = "SoarEnterDetect";

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector;

	static InputFunctionVisionSkill1()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		SoarLandDetectOffset = new FVectorDouble(1100.0, 0.0, -500.0);
		TmpVector = Vector.Create();
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		MotorcycleDisableChain = new MotorFunctionDisableHandler();
		MotorcycleDisableChain.SetNext(new CharacterResponseInputDisableHandler()).SetNext(new PositionStateDisableHandler()).SetNext(new TagDisableHandler())
			.SetNext(new EntityDisableHandler())
			.SetNext(new OnlineDisableHandler());
		MechaDisableChain = new MechaFunctionDisableHandler();
		MechaDisableChain.SetNext(new MechaActionChangeRoleDisableHandler()).SetNext(new MechaActionTagDisableHandler()).SetNext(new MechaActionSpaceDisableHandler())
			.SetNext(new MechaActionBubbleDisableHandler());
	}

	public static void ResetStaticDefaultValue()
	{
		MotorcycleDisableChain = null;
		MechaDisableChain = null;
	}

	public static bool CanEnterMechaForPreInteract(Entity entity)
	{
		if (MechaDisableChain != null)
		{
			return !MechaDisableChain.Stop(new InputFunctionContext(entity, 800077));
		}
		return false;
	}

	public static bool CanUseMechaSkillPreInteract(Entity entity, int skillId)
	{
		if (MechaDisableChain != null)
		{
			return !MechaDisableChain.Stop(new InputFunctionContext(entity, skillId));
		}
		return false;
	}

	private static bool VisionSkill1TraceDetectHasGround(Entity entity)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent component = entity.GetComponent<CharacterActorComponent>();
		if (component == null)
		{
			return false;
		}
		UTraceSphereElement actorTrace = TraceElementModel.Instance.GetActorTrace();
		((UTraceBaseElement)actorTrace).WorldContextObject = (UObject)(object)component.Actor;
		actorTrace.Radius = component.ScaledRadius;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)component.FloorLocation);
		Vector tmpVector = TmpVector;
		FTransformDouble actorTransform = component.ActorTransform;
		FVectorDouble val = actorTransform.TransformVectorNoScale(ref SoarLandDetectOffset);
		tmpVector.FromUeVector(ref val);
		TmpVector.AdditionEqual(component.FloorLocation);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)TmpVector);
		((UTraceBaseElement)actorTrace).ActorsToIgnore.Empty(true);
		return TraceElementCommon.Instance.ShapeTrace((UShapeComponent)(object)((ACharacter)component.Actor).CapsuleComponent, (UTraceBaseElement)(object)actorTrace, "SoarEnterDetect", "SoarEnterDetect");
	}

	private static bool IsFollowerDisable(BaseTagComponent tagComp)
	{
		return tagComp.HasAnyTag((IEnumerable<int>)new int[6]
		{
			GameplayTagDefine.EGameplayTagId["功能.功能制作.瞄准模式.瞄准蓄力"],
			GameplayTagDefine.EGameplayTagId["功能.功能制作.瞄准模式.瞄准射击"],
			GameplayTagDefine.EGameplayTagId["功能.功能制作.瞄准模式.瞄准键进入"],
			GameplayTagDefine.EGameplayTagId["功能.功能制作.瞄准模式.通用瞄准进入"],
			GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中.全身动作"],
			GameplayTagDefine.EGameplayTagId["行为状态.动作状态.受击"]
		});
	}

	private static IExploreDeriveResult? TryNormalRoleHook(TsBaseCharacter character, Entity entity, BaseTagComponent tagComp)
	{
		int pbDataId = character.CharacterActorComponent.CreatureData.GetPbDataId();
		if (RoleConfig.Instance.GetBaseRoleId(pbDataId) == 1208 && tagComp.HasTag(GameplayTagDefine.EGameplayTagId["功能.通用镜头.第一人称镜头"]))
		{
			return new ExploreDeriveResult
			{
				Derived = true,
				SkillId = 1208713
			};
		}
		if (tagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.风筝钩索可用"]))
		{
			return new ExploreDeriveResult
			{
				Derived = true,
				SkillId = 210130
			};
		}
		if (tagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.移动钩锁可用"]))
		{
			return new ExploreDeriveResult
			{
				Derived = true,
				SkillId = 100024
			};
		}
		if (tagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.摩托弹射机关可用"]))
		{
			return new ExploreDeriveResult
			{
				Derived = true,
				SkillId = 800017
			};
		}
		RoleSceneInteractComponent component = entity.GetComponent<RoleSceneInteractComponent>();
		if (component != null && component.CanActivateFixHook())
		{
			if (tagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.定点钩锁切换"]))
			{
				return new ExploreDeriveResult
				{
					Derived = true,
					SkillId = 100021
				};
			}
			return new ExploreDeriveResult
			{
				Derived = true,
				SkillId = 100020
			};
		}
		if (tagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.定点钩索"]))
		{
			return new ExploreDeriveResult
			{
				Derived = true,
				SkillId = 0
			};
		}
		if (tagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.禁用自由钩锁"]))
		{
			return new ExploreDeriveResult
			{
				Derived = false,
				SkillId = 0,
				OnRejected = () =>
				{
					GenericPromptController.Instance.ShowPromptByCode("ExploreToolsDisable011007");
				}
			};
		}
		if (tagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.定点钩索可用"]))
		{
			return new ExploreDeriveResult
			{
				Derived = true,
				SkillId = 0
			};
		}
		return null;
	}

	private static IExploreDeriveResult TryMechaHook(Entity entity)
	{
		bool valueOrDefault = entity.GetComponent<BaseExploreComponent>()?.FocusTarget?.IsBurrowHook() == true;
		return new ExploreDeriveResult
		{
			Derived = true,
			SkillId = (valueOrDefault ? 71014502 : 71014501)
		};
	}

	private static IExploreDeriveResult TryExploreDerive(TsBaseCharacter character, Entity entity, BaseTagComponent tagComp, int exploreToolId, int skillId)
	{
		if (RouletteController.Instance.TryGetVehicleAreaUnavailableName(exploreToolId, out string vehicleName))
		{
			return new ExploreDeriveResult
			{
				Derived = false,
				SkillId = 0,
				OnRejected = () =>
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("WheelMechaTips002", vehicleName);
				}
			};
		}
		switch (skillId)
		{
		case 210001:
		{
			CreatureDataComponent component = entity.GetComponent<CreatureDataComponent>();
			IExploreDeriveResult exploreDeriveResult = ((component != null && component.IsMecha()) ? TryMechaHook(entity) : TryNormalRoleHook(character, entity, tagComp));
			if (exploreDeriveResult != null)
			{
				return exploreDeriveResult;
			}
			break;
		}
		case 2100081:
			if (tagComp.HasAnyTag((IEnumerable<int>)new int[5]
			{
				GameplayTagDefine.EGameplayTagId["行为状态.位置状态.空中"],
				GameplayTagDefine.EGameplayTagId["行为状态.位置状态.水中"],
				GameplayTagDefine.EGameplayTagId["行为状态.位置状态.攀爬"],
				GameplayTagDefine.EGameplayTagId["战斗状态.技能限制.禁止声骸展示技能"],
				GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.禁用声骸显像"]
			}))
			{
				return new ExploreDeriveResult
				{
					Derived = false,
					SkillId = 0
				};
			}
			break;
		case 210003:
			if (tagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.拉取巨物可用"]))
			{
				return new ExploreDeriveResult
				{
					Derived = true,
					SkillId = 2100031
				};
			}
			if (tagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.拉取雕像可用"]))
			{
				return new ExploreDeriveResult
				{
					Derived = true,
					SkillId = 2100033
				};
			}
			if (tagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.攀爬"]) || !tagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.控物可用"]))
			{
				return new ExploreDeriveResult
				{
					Derived = false,
					SkillId = 0
				};
			}
			break;
		case 210020:
			if (tagComp.HasTag(GameplayTagDefine.EGameplayTagId["辅助机.通用射击"]))
			{
				break;
			}
			if (tagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.禁用辅助机"]) || tagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.BUFF通用标识.禁止瞄准模式"]))
			{
				return new ExploreDeriveResult
				{
					Derived = false,
					SkillId = 0,
					OnRejected = () =>
					{
						GenericPromptController.Instance.ShowPromptByCode("ExploreToolsShooterDisable");
					}
				};
			}
			if (IsFollowerDisable(tagComp))
			{
				return new ExploreDeriveResult
				{
					Derived = false,
					SkillId = 0
				};
			}
			break;
		case 210030:
		{
			if (tagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.翱翔内置CD"]))
			{
				return new ExploreDeriveResult
				{
					Derived = false,
					SkillId = 0
				};
			}
			if (tagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.XA"]))
			{
				return new ExploreDeriveResult
				{
					Derived = false,
					SkillId = 0,
					OnRejected = () =>
					{
						//IL_000d: Unknown result type (might be due to invalid IL or missing references)
						character.KuroSetMovementMode(new SetMovementModeInfo
						{
							Mode = (EMovementMode)3,
							Context = "[visionSkill1Function]"
						});
					}
				};
			}
			(bool, string)? tuple = entity.GetComponent<CharacterGlideComponent>()?.CheckSoarAllowed();
			if (!tuple.HasValue || !tuple.GetValueOrDefault().Item1)
			{
				return new ExploreDeriveResult
				{
					Derived = false,
					SkillId = 0,
					OnRejected = () =>
					{
						ScrollingTipsController.Instance.ShowTipsByTextId("Flying_Tip_002");
					}
				};
			}
			if (tagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"]))
			{
				return new ExploreDeriveResult
				{
					Derived = false,
					SkillId = 0,
					OnRejected = () =>
					{
						ScrollingTipsController.Instance.ShowTipsByTextId("Flying_Tip_002");
					}
				};
			}
			ECharPositionState? eCharPositionState = entity.GetComponent<BaseUnifiedStateComponent>()?.PositionState;
			if (eCharPositionState == ECharPositionState.Air)
			{
				float? num = entity.GetComponent<BaseMoveComponent>()?.GetHeightAboveGround(650f);
				if ((!num.HasValue || num < 650f) && VisionSkill1TraceDetectHasGround(entity))
				{
					return new ExploreDeriveResult
					{
						Derived = false,
						SkillId = 0,
						OnRejected = () =>
						{
							ScrollingTipsController.Instance.ShowTipsByTextId("Flying_Tip");
						}
					};
				}
				break;
			}
			if (eCharPositionState == ECharPositionState.Ground)
			{
				return new ExploreDeriveResult
				{
					Derived = false,
					SkillId = 210031
				};
			}
			return new ExploreDeriveResult
			{
				Derived = false,
				SkillId = 0,
				OnRejected = () =>
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("Flying_Tip_002");
				}
			};
		}
		case 800001:
		case 800002:
		case 800003:
			if (MotorcycleDisableChain == null || MotorcycleDisableChain.Stop(new InputFunctionContext(entity, skillId)))
			{
				return new ExploreDeriveResult
				{
					Derived = false,
					SkillId = 0,
					OnRejected = () =>
					{
						ScrollingTipsController.Instance.ShowTipsByTextId("Flying_Tip_002");
					}
				};
			}
			break;
		default:
			if (exploreToolId == 121001)
			{
				if (!tagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.AimisiMd10011.状态.主控机甲"]) || tagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.AimisiMd10011.状态.低冲刺能量"]))
				{
					return new ExploreDeriveResult
					{
						Derived = false,
						SkillId = 0
					};
				}
			}
			else
			{
				if (skillId != 800071 && skillId != 800076 && skillId != 800078 && skillId != 800048 && skillId != 800083)
				{
					break;
				}
				InputFunctionContext context = new InputFunctionContext(entity, skillId);
				if (MechaDisableChain == null || MechaDisableChain.Stop(context))
				{
					return new ExploreDeriveResult
					{
						Derived = false,
						SkillId = 0,
						OnRejected = () =>
						{
							ScrollingTipsController.Instance.ShowTipsByTextId(context.OutTips ?? "Flying_Tip_002");
						}
					};
				}
			}
			break;
		}
		return new ExploreDeriveResult
		{
			Derived = false,
			SkillId = skillId
		};
	}

	private static VisionSkill1Precheck RunVisionSkill1Precheck(TsBaseCharacter? character = null)
	{
		VisionSkill1Precheck visionSkill1Precheck = new VisionSkill1Precheck();
		TsBaseCharacter tsBaseCharacter = character ?? Global.BaseCharacter;
		if (tsBaseCharacter == null)
		{
			return visionSkill1Precheck;
		}
		CharacterActorComponent? characterActorComponent = tsBaseCharacter.CharacterActorComponent;
		Entity val = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
		if (val == null)
		{
			return visionSkill1Precheck;
		}
		BaseTagComponent component = val.GetComponent<BaseTagComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return visionSkill1Precheck;
		}
		BaseMoveComponent component2 = val.GetComponent<BaseMoveComponent>();
		if (component2 == null || !component2.CanResponseInput() || component.HasTag(GameplayTagDefine.EGameplayTagId["角色.BaseRole.技能通用标识.幻象变身中"]))
		{
			return visionSkill1Precheck;
		}
		InputFunctionCommon.IInputCommandTransformResult inputCommandTransformResult = InputFunctionCommon.CreateInputCommandFromDataTable(((ObjectBase)val).Id, AkiClient.Game.Aki.Character.Input.Enum.EInputAction.幻象1, EInputState.Press);
		if (inputCommandTransformResult != null)
		{
			SInputCommandTransform transformData = inputCommandTransformResult.TransformData;
			if (transformData != null && !transformData.PriorityBelowExploreDerive)
			{
				visionSkill1Precheck.Passed = true;
				visionSkill1Precheck.DirectCommand = inputCommandTransformResult.Command;
				return visionSkill1Precheck;
			}
		}
		visionSkill1Precheck.Passed = true;
		visionSkill1Precheck.Character = tsBaseCharacter;
		visionSkill1Precheck.Entity = val;
		visionSkill1Precheck.TagComp = component;
		visionSkill1Precheck.BelowDeriveCommand = ((inputCommandTransformResult != null && inputCommandTransformResult.TransformData.PriorityBelowExploreDerive) ? inputCommandTransformResult.Command : null);
		return visionSkill1Precheck;
	}

	private static SInputCommand? VisionSkill1Function(float time, TsBaseCharacter? character = null)
	{
		VisionSkill1Precheck visionSkill1Precheck = RunVisionSkill1Precheck(character);
		if (!visionSkill1Precheck.Passed)
		{
			return null;
		}
		if (!((UnrealScriptStructProxy)(object)visionSkill1Precheck.DirectCommand != (UnrealScriptStructProxy)null))
		{
			return VisionSkill1Derive(visionSkill1Precheck);
		}
		return visionSkill1Precheck.DirectCommand;
	}

	private static SInputCommand? VisionSkill1Derive(VisionSkill1Precheck pre)
	{
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		TsBaseCharacter character = pre.Character;
		Entity entity = pre.Entity;
		BaseTagComponent tagComp = pre.TagComp;
		SInputCommand belowDeriveCommand = pre.BelowDeriveCommand;
		if (tagComp.HasTag(GameplayTagDefine.EGameplayTagId["关卡.道具.怨鸟泽.水龙卷buff"]))
		{
			CharacterMoveComponent component = entity.GetComponent<CharacterMoveComponent>();
			if (component != null && component.IsOnGroundOrOnWater())
			{
				return InputFunctionCommon.CreateSkillCommand(entity, 210014);
			}
		}
		else
		{
			if (tagComp.HasTag(GameplayTagDefine.EGameplayTagId["关卡.时停状态.可使用时停"]))
			{
				if (tagComp.HasTag(GameplayTagDefine.EGameplayTagId["关卡.时停状态.进入时停"]))
				{
					return InputFunctionCommon.CreateSkillCommand(entity, 210024);
				}
				return InputFunctionCommon.CreateSkillCommand(entity, 210023);
			}
			if (tagComp.HasTag(GameplayTagDefine.EGameplayTagId["辅助机.通用标签.幻象1召唤"]))
			{
				if (IsFollowerDisable(tagComp))
				{
					return null;
				}
				return InputFunctionCommon.CreateSkillCommand(entity, 210020);
			}
		}
		int currentExploreSkillId = RouletteModel.Instance.CurrentExploreSkillId;
		if (currentExploreSkillId == 0)
		{
			return belowDeriveCommand;
		}
		int skillId = 0;
		SVisionData visionData = PhantomUtil.GetVisionData(currentExploreSkillId);
		if ((UnrealScriptStructProxy)(object)visionData != (UnrealScriptStructProxy)null && visionData.类型 == TEnumAsByte<EVisionType>.op_Implicit(EVisionType.探索))
		{
			skillId = visionData.技能ID;
		}
		IExploreDeriveResult exploreDeriveResult = TryExploreDerive(character, entity, tagComp, currentExploreSkillId, skillId);
		skillId = exploreDeriveResult.SkillId;
		if (!exploreDeriveResult.Derived)
		{
			if ((UnrealScriptStructProxy)(object)belowDeriveCommand != (UnrealScriptStructProxy)null)
			{
				return belowDeriveCommand;
			}
			exploreDeriveResult.OnRejected?.Invoke();
		}
		if (skillId != 0)
		{
			if (ExploreSkillFlagModel.Instance.GetExploreSkillFlagEnable((EExploreSkillType)skillId))
			{
				CharacterExploreComponent component2 = entity.GetComponent<CharacterExploreComponent>();
				RouletteModel.Instance.TrySendExploreToolGeneralUseLogData(currentExploreSkillId, skillId, (component2?.FocusTarget?.EntityConfigId).GetValueOrDefault());
				return InputFunctionCommon.CreateSkillCommand(entity, skillId);
			}
			GenericPromptController.Instance.ShowPromptByCode(EMapExploreToolCheckTipId.TempTeleporterPlacementBanned.ToEnumString());
		}
		return null;
	}

	private static SInputCommand? VisionSkill1InputFunction(float time)
	{
		VisionSkill1Precheck visionSkill1Precheck = RunVisionSkill1Precheck();
		if (!visionSkill1Precheck.Passed)
		{
			return null;
		}
		if ((UnrealScriptStructProxy)(object)visionSkill1Precheck.DirectCommand != (UnrealScriptStructProxy)null)
		{
			return visionSkill1Precheck.DirectCommand;
		}
		SInputCommand sInputCommand = TryCreateSceneInteractHookCommand();
		if (!((UnrealScriptStructProxy)(object)sInputCommand != (UnrealScriptStructProxy)null))
		{
			return VisionSkill1Derive(visionSkill1Precheck);
		}
		return sInputCommand;
	}

	private static SInputCommand? TryCreateSceneInteractHookCommand()
	{
		int playerId = CreatureModel.Instance.GetPlayerId();
		WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(playerId);
		if (playerEntity == null)
		{
			return null;
		}
		return ((Entity)playerEntity).GetComponent<PlayerSceneInteractComponent>()?.CreateSceneInteractCommand(CSharpScript.Game.Input.EInputAction.幻象1);
	}

	public static SInputCommand? VisionSkill1OnPress(float time)
	{
		if (Info.Instance.IsInTouch())
		{
			return null;
		}
		return VisionSkill1InputFunction(time);
	}

	public static SInputCommand? VisionSkill1OnRelease(float time)
	{
		if (!Info.Instance.IsInTouch())
		{
			return null;
		}
		if (UiBlueprintFunctionLibrary.IsLongPressExploreButton())
		{
			return null;
		}
		return VisionSkill1InputFunction(time);
	}

	public static int? GetVisionSkill1SkillId(TsBaseCharacter? character = null)
	{
		SInputCommand sInputCommand = VisionSkill1Function(0f, character);
		if ((UnrealScriptStructProxy)(object)sInputCommand != (UnrealScriptStructProxy)null)
		{
			return sInputCommand.IntValue;
		}
		return null;
	}
}
