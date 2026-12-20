using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Character.Input.Enum;
using AkiClient.Game.Aki.Character.Input.Structures;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.LevelEntityAbility;
using CSharpScript.Game.LevelGamePlay.Jellyfish.FollowShooter;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow.Jellyfish;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.RemoveWait;
using CSharpScript.Game.World.RemoveWait;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow.Processor;

public class JellyfishFollowShooterProcessor(IFollowShooterConfig? config) : FollowShooterProcessorBase(config)
{
	[StaticVariableRuleIgnore]
	private static readonly int VictoryStateTag = GameplayTagDefine.EGameplayTagId["辅助机.水母.胜利状态"];

	private int? DisappearToken;

	protected float ResetRange;

	protected float ShineRadius = 500f;

	protected List<long> CueIdList = new List<long>();

	protected LevelEntityAbilityContainer? AbilityContainer;

	protected HashSet<EJellyfishFollowShooterAbilityType> LastAbilitySet = new HashSet<EJellyfishFollowShooterAbilityType>();

	private bool HasHandledExplorePress;

	protected override void OnInit(LevelEntityAbilityContainer abilityContainer)
	{
		IFollowShooterConfig? config = Config;
		IFollowShooterJellyFishConfig val = (IFollowShooterJellyFishConfig)(object)((config is IFollowShooterJellyFishConfig) ? config : null);
		ResetRange = ((val != null) ? val.ResetRange : ((float?)null)).GetValueOrDefault();
		ShineRadius = ((val != null) ? val.ShineRadius : ((float?)null)) ?? 500f;
		if (((val != null) ? val.ShineEffects : null) != null)
		{
			foreach (int shineEffect in val.ShineEffects)
			{
				CueIdList.Add(shineEffect);
			}
		}
		AbilityContainer = abilityContainer;
		abilityContainer.AddAbility(ELevelEntityAbilityType.JellyfishChangeVisionBtnView);
		abilityContainer.AddAbility(ELevelEntityAbilityType.JellyfishSenseDistanceBack);
		abilityContainer.AddAbility(ELevelEntityAbilityType.JellyfishInteractMachine);
		abilityContainer.AddAbility(ELevelEntityAbilityType.JellyfishBarrierRipple);
		RegisterDisappearWaitTask();
	}

	protected override void OnProcess()
	{
		WorldEntity? entity = EntityHandle.Entity;
		int entityId = ((entity != null) ? ((Entity)entity).GetComponent<CreatureDataComponent>() : null)?.SummonCfgId ?? 0;
		foreach (EJellyfishFollowShooterAbilityType item in JellyfishFollowShooterModel.Instance.GetAbilitySetBySummonId(entityId))
		{
			AddAbility(item);
		}
		EventSystem.Instance.AddWithTarget(EntityHandle, EEventName.JellyfishFollowShooterAbilityChanged, OnJellyfishFollowShooterAbilityChanged);
	}

	protected override void OnUnProcess()
	{
		foreach (EJellyfishFollowShooterAbilityType item in NoLinq.ToList<EJellyfishFollowShooterAbilityType>((IEnumerable<EJellyfishFollowShooterAbilityType>)LastAbilitySet))
		{
			RemoveAbility(item);
		}
		EventSystem.Instance.RemoveWithTarget(EntityHandle, EEventName.JellyfishFollowShooterAbilityChanged, OnJellyfishFollowShooterAbilityChanged);
	}

	private string? GetMontagePath(EFollowShooterMontageType montageType)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		IFollowShooterConfig? config = Config;
		IFollowShooterConfig? obj = ((config is IFollowShooterJellyFishConfig) ? config : null);
		List<IFollowShooterMontage> list = ((obj != null) ? ((IFollowShooterJellyFishConfig)obj).MontageList : null);
		if (list == null)
		{
			return null;
		}
		foreach (IFollowShooterMontage item in list)
		{
			if (item.Name == montageType)
			{
				return item.Path;
			}
		}
		return null;
	}

	private void PlayBornMontage()
	{
		WorldEntity? entity = EntityHandle.Entity;
		BaseAnimationComponent baseAnimationComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseAnimationComponent>() : null);
		string montagePath = GetMontagePath((EFollowShooterMontageType)0);
		if (entity == null || baseAnimationComponent == null || string.IsNullOrEmpty(montagePath))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", EntityHandle.Id);
			buffer[1] = ("MontageType", (object)(EFollowShooterMontageType)0);
			instance.Error((ELogModule)48, (ELogAuthor)10, "[JellyfishFollowShooterProcessor] 播放显示动画失败，动画组件或蒙太奇配置缺失", (ReadOnlySpan<(string, object)>)buffer);
		}
		else if (baseAnimationComponent.MontageManager.PlayMontage(new IPlayMontageParam
		{
			MontagePath = montagePath
		}) < 0)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("EntityId", EntityHandle.Id);
			buffer2[1] = ("MontagePath", montagePath);
			instance2.Error((ELogModule)48, (ELogAuthor)10, "[JellyfishFollowShooterProcessor] 显示动画播放请求失败", (ReadOnlySpan<(string, object)>)buffer2);
		}
	}

	private void RegisterDisappearWaitTask()
	{
		WorldEntity entity = EntityHandle.Entity;
		BaseTagComponent tagComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
		string montagePath = GetMontagePath((EFollowShooterMontageType)1);
		if (entity == null || tagComponent == null || string.IsNullOrEmpty(montagePath))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", EntityHandle.Id);
			buffer[1] = ("MontageType", (object)(EFollowShooterMontageType)1);
			instance.Error((ELogModule)48, (ELogAuthor)10, "[JellyfishFollowShooterProcessor] 注册销毁动画失败，组件或蒙太奇配置缺失", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		DisappearToken = EntityRemoveWaitManager.RegisterTask(((ObjectBase)entity).Id, new CharacterMontageRemoveWaitTask(montagePath, 10000, playOnActivate: true, (IEntityRemoveWaitContext _) => (!tagComponent.HasTag(VictoryStateTag)) ? EEntityRemoveWaitTaskActivationResult.Activate : EEntityRemoveWaitTaskActivationResult.Wait));
		if (!DisappearToken.HasValue)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("EntityId", EntityHandle.Id);
			buffer2[1] = ("MontagePath", montagePath);
			instance2.Error((ELogModule)48, (ELogAuthor)10, "[JellyfishFollowShooterProcessor] 注册销毁动画移除等待Task失败", (ReadOnlySpan<(string, object)>)buffer2);
		}
	}

	protected override void OnClear()
	{
		HasHandledExplorePress = false;
		WorldEntity entity = EntityHandle.Entity;
		if (entity != null)
		{
			JellyfishFollowShooterController.Instance.TryStartMoveToTargetPoint((Entity)(object)entity, moveToTargetPoint: false);
			if (DisappearToken.HasValue)
			{
				EntityRemoveWaitManager.UnregisterTask(((ObjectBase)entity).Id, DisappearToken.Value);
			}
		}
		JellyfishFollowShooterModel.Instance.SetIsInLeave(isInLeave: false);
	}

	private void OnJellyfishFollowShooterAbilityChanged()
	{
		foreach (EJellyfishFollowShooterAbilityType item in NoLinq.ToList<EJellyfishFollowShooterAbilityType>((IEnumerable<EJellyfishFollowShooterAbilityType>)LastAbilitySet))
		{
			RemoveAbility(item);
		}
		WorldEntity? entity = EntityHandle.Entity;
		int entityId = ((entity != null) ? ((Entity)entity).GetComponent<CreatureDataComponent>() : null)?.SummonCfgId ?? 0;
		foreach (EJellyfishFollowShooterAbilityType item2 in JellyfishFollowShooterModel.Instance.GetAbilitySetBySummonId(entityId))
		{
			AddAbility(item2);
		}
	}

	private void AddAbility(EJellyfishFollowShooterAbilityType abilityType)
	{
		ELevelEntityAbilityType? jellyfishFollowShooterAbilityType = JellyfishFollowDefine.GetJellyfishFollowShooterAbilityType(abilityType);
		if (jellyfishFollowShooterAbilityType.HasValue)
		{
			AbilityContainer?.AddAbility(jellyfishFollowShooterAbilityType.Value);
			LastAbilitySet.Add(abilityType);
		}
	}

	private void RemoveAbility(EJellyfishFollowShooterAbilityType abilityType)
	{
		ELevelEntityAbilityType? jellyfishFollowShooterAbilityType = JellyfishFollowDefine.GetJellyfishFollowShooterAbilityType(abilityType);
		if (jellyfishFollowShooterAbilityType.HasValue)
		{
			AbilityContainer?.RemoveAbility(jellyfishFollowShooterAbilityType.Value);
			LastAbilitySet.Remove(abilityType);
		}
	}

	public override SInputCommand? HandlePress(CSharpScript.Game.Input.EInputAction action, float time)
	{
		if (action != CSharpScript.Game.Input.EInputAction.幻象1)
		{
			return null;
		}
		HasHandledExplorePress = true;
		JellyfishFollowShooterController.Instance.HandleJellyfishActionPress((Entity)(object)EntityHandle.Entity);
		return null;
	}

	public override SInputCommand? HandleRelease(CSharpScript.Game.Input.EInputAction action, float time)
	{
		if (action == CSharpScript.Game.Input.EInputAction.幻象1)
		{
			HasHandledExplorePress = false;
		}
		return null;
	}

	public override bool IsNeedInput(CSharpScript.Game.Input.EInputAction action, EInputState state)
	{
		if (action == CSharpScript.Game.Input.EInputAction.幻象1 && state == EInputState.Release && HasHandledExplorePress)
		{
			return true;
		}
		if (!JellyfishFollowShooterController.Instance.HasBestInteractPoint())
		{
			return false;
		}
		return true;
	}

	protected override void OnFollowShooterEnabled()
	{
		base.OnFollowShooterEnabled();
		PlayBornMontage();
	}

	protected override void OnFollowShooterDisabled(int delayDisappearMillisecond)
	{
		WorldEntity entity = EntityHandle.Entity;
		if (entity != null)
		{
			JellyfishFollowShooterController.Instance.TryStartMoveToTargetPoint((Entity)(object)entity, moveToTargetPoint: false);
		}
		if (!EntityRemoveWaitManager.IsEntityWaitingForRemoval(EntityHandle.Id))
		{
			base.OnFollowShooterDisabled(delayDisappearMillisecond);
		}
	}

	public float GetResetRange()
	{
		return ResetRange;
	}

	public float GetShineRadius()
	{
		return ShineRadius;
	}

	public List<long> GetCueIdList()
	{
		return CueIdList;
	}
}
