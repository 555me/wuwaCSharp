using System;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class SpecialSkillXinyuehu : SpecialSkillMorphBase
{
	private const float SPEED_REDUCE_ANGLE_THRESHOLD = 60f;

	private const float SPEED_REDUCE_MIN_RATIO = 0.3f;

	private const float SPEED_REDUCE_INTERP_SPEED = 5f;

	private const long MORPH_RING_CUE_ID = 1311200001L;

	private CharacterInputComponent? InputComp;

	private bool MoveInputEnabled = true;

	private CharacterUnifiedStateComponent? StateComp;

	private CharacterAnimationComponent? CharAnimComp;

	private bool FoxMoveActive;

	private float SpeedRatioByAngle = 1f;

	private bool HasSpeedReductionOverride;

	private ITagTask? MorphFoxTagListener;

	private ITagTask? TurnTagListener;

	protected override string MorphBuffsConfigKey => "XinyuehuMorphBuffs";

	protected override string MorphCueIdConfigKey => "XinyuehuMorphCues";

	protected override string ResetMorphSkillsConfigKey => "XinyuehuResetMorphSkills";

	protected override string NotResetMorphSkillsConfigKey => "XinyuehuNotResetMorphSkills";

	protected override string ChangeRoleResetMorphTagsConfigKey => "XinyuehuChangeRoleResetMorphTags";

	public override void OnStart()
	{
		base.OnStart();
		Entity ownerEntity = GetOwnerEntity();
		InputComp = ownerEntity.GetComponent<CharacterInputComponent>();
		StateComp = ownerEntity.GetComponent<CharacterUnifiedStateComponent>();
		CharAnimComp = ownerEntity.GetComponent<CharacterAnimationComponent>();
		MorphFoxTagListener = TagComp?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.R2T1XinMd10011.状态标记.变身狐狸"], OnMorphFoxTagChanged);
		RegisterCodeFunction(CodeFunctionAnimalFoxGetInputForwardAngle.FunctionName, new CodeFunctionAnimalFoxGetInputForwardAngle(this));
		BaseTagComponent? tagComp = TagComp;
		if (tagComp != null && tagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1XinMd10011.状态标记.变身狐狸"]))
		{
			EnterFoxMovement();
		}
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null && actorComp.IsRoleAndCtrlByMe)
		{
			EventSystem.Instance.AddWithTarget<int>(((EntityComponent)SpecialSkillComponent).Entity, EEventName.OnBeforeBeCaughtWithTarget, OnBeforeBeCaught);
		}
	}

	public override void OnActivate()
	{
		base.OnActivate();
		if (FoxMoveActive)
		{
			RefreshMovementState();
		}
	}

	public override void OnEnable()
	{
		base.OnEnable();
		MoveInputEnabled = true;
		if (FoxMoveActive)
		{
			RefreshMovementState();
		}
	}

	public override void OnDisable()
	{
		MoveInputEnabled = false;
		if (FoxMoveActive)
		{
			InputComp?.SetInputAngleRanges(null);
		}
		base.OnDisable();
	}

	public override void OnEnd()
	{
		MoveInputEnabled = false;
		ExitFoxMovement();
		TagComp?.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["角色.R2T1XinMd10011.状态标记.变身狐狸"], OnMorphFoxTagChanged);
		MorphFoxTagListener?.EndTask();
		MorphFoxTagListener = null;
		if (EventSystem.Instance.HasWithTarget<int>(((EntityComponent)SpecialSkillComponent).Entity, EEventName.OnBeforeBeCaughtWithTarget, OnBeforeBeCaught))
		{
			EventSystem.Instance.RemoveWithTarget<int>(((EntityComponent)SpecialSkillComponent).Entity, EEventName.OnBeforeBeCaughtWithTarget, OnBeforeBeCaught);
		}
		base.OnEnd();
	}

	public override void OnTick(float delta)
	{
		base.OnTick(delta);
		if (FoxMoveActive)
		{
			TickSpeedReduceByAngle();
		}
	}

	protected override void OnBeforeResetMorph()
	{
		CharacterMorphComponent? morphComp = MorphComp;
		if (morphComp != null && morphComp.GetMorphType() == EMorphType.变身形态 && CueComp?.GetCueByCueId(1311200001L) is GameplayCueEffect gameplayCueEffect)
		{
			gameplayCueEffect.IsForceRecycle = true;
		}
	}

	protected override string GetSubMeshConfigKey(EMorphType morphType)
	{
		return morphType switch
		{
			EMorphType.默认形态 => "XinyuehuMorph0SubMeshList", 
			EMorphType.变身形态 => "XinyuehuMorph1SubMeshList", 
			_ => "", 
		};
	}

	private void OnBeforeBeCaught(int catcherId)
	{
		CharacterMorphComponent? morphComp = MorphComp;
		if (morphComp != null && morphComp.GetMorphType() == EMorphType.变身形态2)
		{
			ResetMorph();
		}
	}

	private void OnMorphFoxTagChanged(int tagId, bool tagExist)
	{
		if (tagExist)
		{
			EnterFoxMovement();
		}
		else
		{
			ExitFoxMovement();
		}
	}

	private void EnterFoxMovement()
	{
		if (!FoxMoveActive)
		{
			FoxMoveActive = true;
			EventSystem.Instance.Add<bool, bool, bool>(EEventName.OnChangeWalkOrRun, OnWalkRunChanged);
			RegisterFoxMovementTagListeners();
			RefreshMovementState();
		}
	}

	private void ExitFoxMovement()
	{
		if (FoxMoveActive)
		{
			FoxMoveActive = false;
			InputComp?.SetInputAngleRanges(null);
			EventSystem.Instance.Remove<bool, bool, bool>(EEventName.OnChangeWalkOrRun, OnWalkRunChanged);
			UnregisterFoxMovementTagListeners();
			TagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.移动模式.走"]);
			TagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.移动模式.跑"]);
			ResetSpeedReduction();
		}
	}

	private void TickSpeedReduceByAngle()
	{
		if (ActorComp?.MoveComp == null)
		{
			return;
		}
		Vector val = ((InputComp != null) ? InputComp.GetWorldMoveDirectionCache() : ActorComp.InputDirectProxy);
		if (!val.IsNearlyZero(9.999999747378752E-05))
		{
			CharacterAnimationComponent? charAnimComp = CharAnimComp;
			if (charAnimComp != null)
			{
				UAnimInstance? mainAnimInstance = charAnimComp.MainAnimInstance;
				if (((mainAnimInstance != null) ? new bool?(mainAnimInstance.HasKuroRootMotionAnim()) : ((bool?)null)) == true)
				{
					goto IL_007e;
				}
			}
			Vector actorForwardProxy = ActorComp.ActorForwardProxy;
			Vector val2 = ActorComp.MoveComp.GravityUp ?? Vector.UpVectorProxy;
			float num = Math.Abs((float)MathUtils.Instance.SignedAngleOnPlaneDeg((IVector)(object)actorForwardProxy, (IVector)(object)val, (IVector)(object)val2));
			float num2 = 0f;
			if (num <= 60f)
			{
				num2 = 1f;
			}
			else
			{
				float num3 = (num - 60f) / 120f;
				num2 = 1f - 0.7f * MathUtils.Instance.Clamp(num3, 0f, 1f);
			}
			if (num2 < SpeedRatioByAngle)
			{
				SpeedRatioByAngle = num2;
			}
			else
			{
				SpeedRatioByAngle = (float)MathUtils.Instance.InterpTo((double)SpeedRatioByAngle, (double)num2, (double)Time.Instance.DeltaTimeSeconds, 5.0);
			}
			if (SpeedRatioByAngle >= 1f)
			{
				ResetSpeedReduction();
				return;
			}
			float? baseSpeed = GetBaseSpeed();
			if (!baseSpeed.HasValue)
			{
				ResetSpeedReduction();
				return;
			}
			HasSpeedReductionOverride = true;
			ActorComp.MoveComp.SetOverrideMaxSpeed(baseSpeed.Value * SpeedRatioByAngle);
			return;
		}
		goto IL_007e;
		IL_007e:
		ResetSpeedReduction();
	}

	private void ResetSpeedReduction()
	{
		SpeedRatioByAngle = 1f;
		BaseMoveComponent baseMoveComponent = ActorComp?.MoveComp;
		if (baseMoveComponent == null || !HasSpeedReductionOverride)
		{
			HasSpeedReductionOverride = false;
			return;
		}
		HasSpeedReductionOverride = false;
		baseMoveComponent.ResetOverrideMaxSpeed();
		baseMoveComponent.ResetMaxSpeed(StateComp?.MoveState);
	}

	private float? GetBaseSpeed()
	{
		SMovementSetting sMovementSetting = ActorComp?.MoveComp?.CurrentMovementSettings;
		if ((UnrealScriptStructProxy)(object)sMovementSetting == (UnrealScriptStructProxy)null || StateComp == null)
		{
			return null;
		}
		return StateComp.MoveState switch
		{
			ECharMoveState.Walk => (float?)sMovementSetting.WalkSpeed, 
			ECharMoveState.Sprint => sMovementSetting.SprintSpeed, 
			_ => sMovementSetting.RunSpeed, 
		};
	}

	private void RefreshMovementState()
	{
		if (!FoxMoveActive)
		{
			return;
		}
		bool flag = StateComp?.IsWalkMode ?? false;
		if (flag)
		{
			TagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.移动模式.跑"]);
			BaseTagComponent? tagComp = TagComp;
			if (tagComp == null || !tagComp.HasTag(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.移动模式.走"]))
			{
				TagComp?.AddTag(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.移动模式.走"]);
			}
		}
		else
		{
			TagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.移动模式.走"]);
			BaseTagComponent? tagComp2 = TagComp;
			if (tagComp2 == null || !tagComp2.HasTag(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.移动模式.跑"]))
			{
				TagComp?.AddTag(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.移动模式.跑"]);
			}
		}
		if (MoveInputEnabled && InputComp != null && ActorComp?.MoveComp != null)
		{
			BaseTagComponent? tagComp3 = TagComp;
			if (tagComp3 != null && tagComp3.HasTag(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.状态.转身中"]))
			{
				InputComp.SetInputAngleRanges(null);
			}
			else if (!flag)
			{
				ActorComp.MoveComp.ResetTurnRate();
				InputComp.SetInputAngleRanges(new InputAngleRange[2]
				{
					new InputAngleRange
					{
						PassRangeStart = 210f,
						PassRangeEnd = 150f,
						ClampRangeStart = 285f,
						ClampRangeEnd = 75f
					},
					new InputAngleRange
					{
						PassRangeStart = 150f,
						PassRangeEnd = 210f,
						ClampRangeStart = 160f,
						ClampRangeEnd = 200f
					}
				});
			}
			else
			{
				InputComp.SetInputAngleRanges(new InputAngleRange[1]
				{
					new InputAngleRange
					{
						PassRangeStart = 0f,
						PassRangeEnd = 360f,
						ClampRangeStart = 285f,
						ClampRangeEnd = 75f
					}
				});
			}
		}
	}

	private void RefreshMovementStateTagCallback(int tagId, bool tagExist)
	{
		RefreshMovementState();
	}

	private void OnWalkRunChanged(bool lastIsWalk, bool isWalk, bool showUi)
	{
		RefreshMovementState();
	}

	private void RegisterFoxMovementTagListeners()
	{
		TurnTagListener = TagComp?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.状态.转身中"], RefreshMovementStateTagCallback);
	}

	private void UnregisterFoxMovementTagListeners()
	{
		TagComp?.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.状态.转身中"], RefreshMovementStateTagCallback);
		TurnTagListener?.EndTask();
		TurnTagListener = null;
	}

	public SpecialSkillXinyuehu(CharacterSpecialSkillComponent specialSkillComponent)
		: base(specialSkillComponent)
	{
	}
}
