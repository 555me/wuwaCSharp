using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Data.Entity.Enum;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Pawn.Component;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public abstract class BossStateViewBase : BattleEntityChildView
{
	private const float PERCENT_RATE = 100f;

	private int? BufferAnimLengthInternal;

	private IReadOnlyList<IReadOnlyList<int>>? HardnessPercentStageList;

	protected EAttributeType HardnessAttributeId;

	protected EAttributeType MaxHardnessAttributeId;

	protected IBossStateViewConfig? BossStateViewConfig;

	protected bool HasHiddenTag;

	protected bool HasFallDownTag;

	protected bool HasFightTag;

	protected bool HasScanTag;

	protected bool OnlyShowInBattleState;

	private Action<BossStateViewBase>? CheckValidCallback;

	protected int? BarBufferAnimLength => BufferAnimLengthInternal;

	public override void Initialize(object? param = null)
	{
		base.Initialize(param);
		BattleUiConfig instance = BattleUiConfig.Instance;
		BufferAnimLengthInternal = instance.GetBufferAnimationSpeed();
		HardnessPercentStageList = instance.GetHardnessPercentList();
		RefreshHiddenTagState();
		RefreshHidden();
	}

	public void SetCheckValidCallback(Action<BossStateViewBase> cb)
	{
		CheckValidCallback = cb;
	}

	protected bool CheckEntityValid()
	{
		Entity entity = GetEntity();
		if (!entity || !((ObjectBase)entity).Valid || !CharacterModel.Instance.IsValid(((ObjectBase)entity).Id) || entity.GetComponent<CreatureDataComponent>().GetRemoveState())
		{
			CheckValidCallback?.Invoke(this);
			return false;
		}
		return true;
	}

	protected override void OnActivate()
	{
		BossStateViewConfig = GetMonsterConfig();
		IBossStateViewConfig? bossStateViewConfig = BossStateViewConfig;
		OnlyShowInBattleState = ((bossStateViewConfig != null) ? bossStateViewConfig.OnlyShowInBattleState : ((bool?)null)) == true;
		RefreshHiddenTagState();
		RefreshHidden();
		RefreshHardnessAttributeId();
	}

	protected override void OnDeactivate()
	{
		BossStateViewConfig = null;
		BufferAnimLengthInternal = null;
		HardnessPercentStageList = null;
	}

	protected override bool DestroyOverride()
	{
		base.DestroyOverride();
		BattleUiControl.Instance.Pool.RecycleHeadStateView(GetResourceId(), (AActor)(object)RootActor, resetParent: true);
		RootActor = null;
		RootItem = null;
		return true;
	}

	protected override void AddEntityEvents(Entity entity)
	{
		EventSystem.Instance.AddWithTarget((object)entity, EEventName.CharShieldChange, (Delegate)new Action<float>(OnShieldChanged));
		EventSystem.Instance.AddWithTarget((object)entity, EEventName.CharBeHitTimeScale, (Delegate)new Action<float, ETimeScaleSourceType>(OnTimeScale));
		ListenForTagSignificantChanged(entity, GameplayTagDefine.EGameplayTagId["怪物.common.状态标识.瘫痪易伤"], OnVulnerabilityActivated);
		ListenForTagSignificantChanged(entity, GameplayTagDefine.EGameplayTagId["功能.功能制作.白条隐藏"], OnHardnessHideChanged);
		ListenForTagSignificantChanged(entity, GameplayTagDefine.EGameplayTagId["功能.逻辑状态标识.隐藏状态条"], OnHiddenTagChanged);
		ListenForTagSignificantChanged(entity, GameplayTagDefine.EGameplayTagId["怪物.common.状态标识.瘫痪中"], OnFallDownTagChanged);
		ListenForTagSignificantChanged(entity, GameplayTagDefine.EGameplayTagId["功能.功能制作.白条生效"], OnHardnessActivated);
		ListenForTagSignificantChanged(entity, GameplayTagDefine.EGameplayTagId["功能.功能制作.狂暴生效"], OnRageActivated);
		ListenForTagSignificantChanged(entity, GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"], OnFightTagChanged);
		ListenForTagSignificantChanged(entity, GameplayTagDefine.EGameplayTagId["角色.BaseRole.技能通用标识.扫描感应中"], OnScanTagChanged);
		ListenForAttributeChanged(entity, (EAttributeType)79, OnHardnessChanged);
		ListenForAttributeChanged(entity, (EAttributeType)128, OnHardnessChanged);
		ListenForAttributeChanged(entity, (EAttributeType)127, OnHardnessChanged);
		ListenForAttributeChanged(entity, (EAttributeType)1, OnLevelChanged);
		ListenForAttributeChanged(entity, (EAttributeType)3, OnBossHeathChanged);
		ListenForAttributeChanged(entity, (EAttributeType)2, OnBossMaxHealthChanged);
	}

	protected override void RemoveEntityEvents(Entity entity)
	{
		base.RemoveEntityEvents(entity);
		EventSystem.Instance.RemoveWithTarget((object)entity, EEventName.CharShieldChange, (Delegate)new Action<float>(OnShieldChanged));
		EventSystem.Instance.RemoveWithTarget((object)entity, EEventName.CharBeHitTimeScale, (Delegate)new Action<float, ETimeScaleSourceType>(OnTimeScale));
	}

	public virtual void UpdateStyle(IDoubleViewBossStateViewStyle? bossStateViewStyle = null)
	{
	}

	public virtual void Tick(float delta)
	{
	}

	public virtual void ChangeBuff(in GameplayCue cue, bool isAdd, int handleId, int entityId = 0)
	{
	}

	public virtual void HideBossName(bool bVisible)
	{
	}

	protected virtual void OnBossHeathChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
	}

	private void OnShieldChanged(float shield)
	{
		if (IsValid())
		{
			OnBossShieldChanged(shield);
		}
	}

	private void OnTimeScale(float timeScale, ETimeScaleSourceType sourceType)
	{
		if (IsValid())
		{
			OnBossTimeScaleChange(timeScale);
		}
	}

	public virtual void OnLanguageChange()
	{
		if (IsValid())
		{
			OnBossLanguageChange();
		}
	}

	private void OnHardnessHideChanged(int tagId, bool bTagExists)
	{
		OnBossHardnessActivated(bTagExists);
	}

	private void OnHiddenTagChanged(int tagId, bool bTagExists)
	{
		HasHiddenTag = bTagExists;
		RefreshHidden();
	}

	private void OnFallDownTagChanged(int tagId, bool bTagExists)
	{
		HasFallDownTag = bTagExists;
		OnFallDownVisibleChanged(bTagExists);
	}

	private void OnHardnessActivated(int tagId, bool bTagExists)
	{
		OnHardnessAttributeChanged();
	}

	private void OnRageActivated(int tagId, bool bTagExists)
	{
		OnHardnessAttributeChanged();
	}

	private void OnFightTagChanged(int tagId, bool bTagExists)
	{
		HasFightTag = bTagExists;
		RefreshHidden();
		if (bTagExists)
		{
			OnFightOrScanTagActivated();
		}
	}

	private void OnScanTagChanged(int tagId, bool bTagExists)
	{
		HasScanTag = bTagExists;
		if (bTagExists)
		{
			OnFightOrScanTagActivated();
		}
	}

	protected virtual void OnFightOrScanTagActivated()
	{
	}

	protected void OnHardnessAttributeChanged()
	{
		RefreshHardnessAttributeId();
		OnBossStateChange();
	}

	protected void RefreshHardnessAttributeId()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (GetEntity().GetComponent<BaseTagComponent>().HasTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.狂暴生效"]))
		{
			HardnessAttributeId = (EAttributeType)128;
			MaxHardnessAttributeId = (EAttributeType)127;
		}
		else
		{
			HardnessAttributeId = (EAttributeType)79;
			MaxHardnessAttributeId = (EAttributeType)78;
		}
	}

	protected virtual void OnBossStateChange()
	{
	}

	private void OnHardnessChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		OnBossHardnessChanged(newValue);
	}

	public virtual void OnBossMaxHealthChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
	}

	protected virtual void OnVulnerabilityActivated(int tagId, bool bTagExists)
	{
	}

	protected virtual void OnLevelChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
	}

	public virtual void OnBossShieldChanged(float shield)
	{
	}

	public virtual void OnFallDownVisibleChanged(bool showFallDown)
	{
	}

	public virtual void OnBossTimeScaleChange(float timeScale)
	{
	}

	protected virtual void OnBossHardnessActivated(bool bIsAdd)
	{
	}

	protected virtual void OnBossHardnessChanged(float hardness)
	{
	}

	protected virtual void OnBossLanguageChange()
	{
	}

	protected void RefreshHiddenTagState()
	{
		Entity? entity = GetEntity();
		BaseTagComponent baseTagComponent = ((entity != null) ? entity.GetComponent<BaseTagComponent>() : null);
		HasHiddenTag = baseTagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["功能.逻辑状态标识.隐藏状态条"]) ?? false;
		HasFallDownTag = baseTagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["怪物.common.状态标识.瘫痪中"]) ?? false;
		HasFightTag = baseTagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"]) ?? false;
		HasScanTag = baseTagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["角色.BaseRole.技能通用标识.扫描感应中"]) ?? false;
	}

	public void RefreshHidden()
	{
		if (!IsValid())
		{
			Hide();
		}
		else if (HasHiddenTag || (OnlyShowInBattleState && !HasFightTag))
		{
			Hide();
		}
		else
		{
			Show();
		}
	}

	public AkiClient.Game.Aki.Data.Entity.Enum.EBossStateViewType? GetBossStateViewState()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (!IsValid())
		{
			return null;
		}
		CreatureDataComponent component = GetEntity().GetComponent<CreatureDataComponent>();
		if (component == null)
		{
			return null;
		}
		MonsterComponent? monsterComponent = component.GetMonsterComponent();
		Nullable val;
		if (monsterComponent == null)
		{
			val = null;
		}
		else
		{
			IBossStateViewConfig bossViewConfig = monsterComponent.BossViewConfig;
			val = ((bossViewConfig != null) ? new Nullable(bossViewConfig.BossStateViewType) : ((Nullable)null));
		}
		return ((AkiClient.Game.Aki.Data.Entity.Enum.EBossStateViewType?)val).GetValueOrDefault();
	}

	protected int GetHardnessStrength(float percent)
	{
		float num = percent * 100f;
		foreach (IReadOnlyList<int> hardnessPercentStage in HardnessPercentStageList)
		{
			int num2 = hardnessPercentStage[0];
			if (num >= (float)num2)
			{
				return hardnessPercentStage[1];
			}
		}
		return 0;
	}

	protected virtual (float hpPercent, float shieldPercent) GetHpAndShieldPercent()
	{
		if (!IsValid())
		{
			return (hpPercent: 0f, shieldPercent: 0f);
		}
		float currentAttributeValueById = GetCurrentAttributeValueById((EAttributeType)3);
		float currentAttributeValueById2 = GetCurrentAttributeValueById((EAttributeType)2);
		float bossShield = GetBossShield();
		float item = currentAttributeValueById / currentAttributeValueById2;
		float item2 = 1f;
		if (bossShield <= currentAttributeValueById2)
		{
			item2 = bossShield / currentAttributeValueById2;
		}
		return (hpPercent: item, shieldPercent: item2);
	}

	protected BaseAttributeComponent GetAttributeComponent()
	{
		return GetEntity().CheckGetComponent<BaseAttributeComponent>();
	}

	protected float GetCurrentAttributeValueById(EAttributeType attributeId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return GetAttributeComponent().GetCurrentValue(attributeId);
	}

	protected float GetBossShield()
	{
		if (!IsValid())
		{
			return 0f;
		}
		return GetEntity().CheckGetComponent<CharacterShieldComponent>().ShieldTotal;
	}

	protected IBossStateViewConfig? GetMonsterConfig()
	{
		if (!IsValid())
		{
			return null;
		}
		CreatureDataComponent component = GetEntity().GetComponent<CreatureDataComponent>();
		if (component == null)
		{
			return null;
		}
		MonsterComponent? monsterComponent = component.GetMonsterComponent();
		if (monsterComponent == null)
		{
			return null;
		}
		return monsterComponent.BossViewConfig;
	}

	protected BaseInfoComponent? GetBaseInfo()
	{
		if (!IsValid())
		{
			return null;
		}
		return GetEntity().GetComponent<CreatureDataComponent>()?.GetBaseInfo();
	}

	protected CreatureDataComponent? GetCreatureDataComp()
	{
		if (!IsValid())
		{
			return null;
		}
		return GetEntity().GetComponent<CreatureDataComponent>();
	}

	protected AttributeComponent? GetAttributeInfo()
	{
		if (!IsValid())
		{
			return null;
		}
		return GetEntity().GetComponent<CreatureDataComponent>()?.GetAttributeComponent();
	}

	protected virtual string GetResourceId()
	{
		return "UiItem_BossState_Prefab";
	}

	public virtual void HideWithAnim()
	{
		Hide();
	}
}
