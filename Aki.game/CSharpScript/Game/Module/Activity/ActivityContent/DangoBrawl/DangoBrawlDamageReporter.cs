using System;
using Aki.Config;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlDamageReporter
{
	private readonly DangoBrawlBattleLogAggregator LogAgg = new DangoBrawlBattleLogAggregator();

	public DangoBrawlBattleLogAggregator GetLog()
	{
		return LogAgg;
	}

	public void Report(DangoBrawlDamageEvent evt)
	{
		DangoBrawlBattleManager battleManager = DangoBrawlModel.Instance.GetBattleManager();
		int fighterUid = (IsHealForLog(evt.Source) ? evt.TargetFighterUid : evt.SourceFighterUid);
		bool flag = battleManager?.GetIsSelfByFighterUid(fighterUid) ?? false;
		if (IsDamageForLog(evt.Source))
		{
			LogAgg.AddDamage(evt, flag);
			EventSystem.Instance.Emit(EEventName.OnDangoBrawlBattleLogChanged, flag, p2: false);
		}
		else if (IsHealForLog(evt.Source))
		{
			LogAgg.AddHeal(evt, flag);
			EventSystem.Instance.Emit(EEventName.OnDangoBrawlBattleLogChanged, flag, p2: true);
		}
		else
		{
			_ = evt.Source;
			_ = 5;
		}
		DispatchDamageText(evt);
		if (IsHitFlashSource(evt.Source))
		{
			battleManager?.PlayHitFlash(evt.TargetFighterUid);
		}
	}

	private static bool IsHitFlashSource(EDangoBrawlDamageSource src)
	{
		if (src == EDangoBrawlDamageSource.Weapon)
		{
			return true;
		}
		return false;
	}

	private void DispatchDamageText(DangoBrawlDamageEvent evt)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ResolveDamageShow(evt);
		if (!val.HasValue)
		{
			return;
		}
		DispatchDamageDA(evt.TargetFighterUid, val.Value);
		DangoBrawlDamageShow value = val.Value;
		int sceneDamageConfig = value.SceneDamageConfig;
		value = val.Value;
		int uIDamageConfig = value.UIDamageConfig;
		if (sceneDamageConfig == 0 && uIDamageConfig == 0)
		{
			return;
		}
		EDangoBrawlDamageSource source = evt.Source;
		bool flag = (uint)(source - 4) <= 3u;
		bool isCure = flag;
		if (sceneDamageConfig != 0)
		{
			DangoBrawlModel.Instance.GetBattleManager()?.ShowSceneDamageText(sceneDamageConfig, evt.TargetFighterUid, evt.Value, evt.IsCrit, isCure);
		}
		if (uIDamageConfig == 0 || !ShouldShowUiDamageText(evt.Source))
		{
			return;
		}
		if (evt.SourceItemUid == 0)
		{
			if (ShouldWarnMissingItemUid(evt.Source))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("source", evt.Source);
				buffer[1] = ("uiDamageConfigId", uIDamageConfig);
				buffer[2] = ("targetFighterUid", evt.TargetFighterUid);
				instance.Error((ELogModule)348, (ELogAuthor)78, "[DispatchDamageText] 配置了 UI 飘字(UIDamageConfig!=0) 但来源无道具 UID(SourceItemUid=0)", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.OnDangoBrawlDamageUiText, evt, uIDamageConfig);
		}
	}

	private static bool ShouldWarnMissingItemUid(EDangoBrawlDamageSource src)
	{
		return src switch
		{
			EDangoBrawlDamageSource.BuffGain => false, 
			EDangoBrawlDamageSource.Fatigue => false, 
			EDangoBrawlDamageSource.Reflect => false, 
			EDangoBrawlDamageSource.Lifesteal => false, 
			EDangoBrawlDamageSource.Shield => false, 
			_ => true, 
		};
	}

	private static bool ShouldShowUiDamageText(EDangoBrawlDamageSource src)
	{
		if (src == EDangoBrawlDamageSource.BuffTick)
		{
			return false;
		}
		return true;
	}

	public void ReportEffectShow(int ownerFighterUid, int effectId)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		if (effectId == 0)
		{
			return;
		}
		Nullable effectConfigById = DangoBrawlConfig.Instance.GetEffectConfigById(effectId);
		if (!effectConfigById.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ownerFighterUid", ownerFighterUid);
			buffer[1] = ("effectId", effectId);
			instance.Warn((ELogModule)348, (ELogAuthor)78, "[ReportEffectShow] Effect 配置查不到", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		DangoBrawlEffect value = effectConfigById.Value;
		if (value.ShowId != 0)
		{
			DangoBrawlConfig instance2 = DangoBrawlConfig.Instance;
			value = effectConfigById.Value;
			Nullable damageShowConfig = instance2.GetDamageShowConfig(value.ShowId);
			if (!damageShowConfig.HasValue)
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("ownerFighterUid", ownerFighterUid);
				buffer2[1] = ("effectId", effectId);
				instance3.Warn((ELogModule)348, (ELogAuthor)78, "[ReportEffectShow] DamageShow 配置查不到", (ReadOnlySpan<(string, object)>)buffer2);
			}
			else
			{
				DispatchDamageDA(ownerFighterUid, damageShowConfig.Value);
			}
		}
	}

	private void DispatchDamageDA(int targetFighterUid, DangoBrawlDamageShow showConfig)
	{
		string targetDA = showConfig.TargetDA;
		string oppositeDA = showConfig.OppositeDA;
		if (!string.IsNullOrEmpty(targetDA) || !string.IsNullOrEmpty(oppositeDA))
		{
			DangoBrawlModel.Instance.GetBattleManager()?.ShowDamageDA(targetFighterUid, targetDA, oppositeDA, showConfig.DAInternal);
		}
	}

	private Nullable ResolveDamageShow(DangoBrawlDamageEvent evt)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlConfig instance = DangoBrawlConfig.Instance;
		if (evt.ShowType != 0)
		{
			return instance.GetDamageShowConfig(evt.ShowType);
		}
		Nullable activityConfigById = instance.GetActivityConfigById(ActivityDangoBrawlController.Instance.MyActivityId);
		if (!activityConfigById.HasValue)
		{
			return null;
		}
		DangoBrawlActivity value;
		int num;
		switch (evt.Source)
		{
		case EDangoBrawlDamageSource.Heal:
			value = activityConfigById.Value;
			num = value.DamageTxtHeal;
			break;
		case EDangoBrawlDamageSource.Shield:
			value = activityConfigById.Value;
			num = value.DamageTxtShield;
			break;
		case EDangoBrawlDamageSource.Lifesteal:
			value = activityConfigById.Value;
			num = value.DamageTxtLifeSteal;
			break;
		default:
			value = activityConfigById.Value;
			num = value.DamageTxtNormal;
			break;
		}
		int num2 = num;
		if (num2 == 0)
		{
			return null;
		}
		return instance.GetDamageShowConfig(num2);
	}

	public void Reset()
	{
		LogAgg.Reset();
	}

	private static bool IsDamageForLog(EDangoBrawlDamageSource src)
	{
		return src switch
		{
			EDangoBrawlDamageSource.Weapon => true, 
			EDangoBrawlDamageSource.BuffTick => true, 
			EDangoBrawlDamageSource.BuffWeaponDamage => true, 
			EDangoBrawlDamageSource.Reflect => true, 
			_ => false, 
		};
	}

	private static bool IsHealForLog(EDangoBrawlDamageSource src)
	{
		return src switch
		{
			EDangoBrawlDamageSource.Heal => true, 
			EDangoBrawlDamageSource.Lifesteal => true, 
			_ => false, 
		};
	}
}
