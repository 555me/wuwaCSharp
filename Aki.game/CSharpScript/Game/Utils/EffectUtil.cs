using System;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.NewWorld.Pawn.Component;
using UnrealEngine;

namespace CSharpScript.Game.Utils;

public class EffectUtil
{
	public static string GetEffectPath(string effectId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		EffectConfig value = ConfigEffectConfigById.GetConfig(effectId, true).Value;
		return value.Path;
	}

	public static int? SpawnUiEffect(string effectId, string reason, Nullable transform = null, EffectContext? context = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		FTransformDouble valueOrDefault = transform.GetValueOrDefault();
		if (!transform.HasValue)
		{
			valueOrDefault = new FTransformDouble();
			transform = valueOrDefault;
		}
		string effectPath = GetEffectPath(effectId);
		return EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, in transform, effectPath, reason, null, EEffectType.UiScene3D);
	}

	public static string GetPreviewReplaceEffectPath(string oldPath)
	{
		return oldPath;
	}

	public static void RefreshAdditionTimeScale(int effect, PawnTimeScaleComponent timeScaleComp)
	{
		if (timeScaleComp != null && ((EntityComponent)timeScaleComp).Valid)
		{
			ForeverTimeScale topForeverTimeScaleConfig = timeScaleComp.GetTopForeverTimeScaleConfig(ESourceEffectGroup.LogicAndView);
			if (topForeverTimeScaleConfig != null)
			{
				EffectSystem.Instance.SetAdditionTimeScale(topForeverTimeScaleConfig.SourceType, effect, topForeverTimeScaleConfig.TimeDilation);
			}
		}
	}

	public static void SetEffectTimeScale(int effect, PawnTimeScaleComponent timeScaleComp, float entityTimeDilation, ETimeScaleType timeScaleType = ETimeScaleType.FollowEntity)
	{
		float freezeTimeScale = timeScaleComp.FreezeTimeScale;
		EffectSystem.Instance.SetTimeScale(effect, freezeTimeScale * entityTimeDilation, ignoreGlobalTimeScale: true);
		if (timeScaleType == ETimeScaleType.FollowEntity)
		{
			RefreshAdditionTimeScale(effect, timeScaleComp);
			return;
		}
		float timeScale = CharacterModel.Instance?.InverseSelfCenteredTimeDilation ?? 1f;
		EffectSystem.Instance.SetAdditionTimeScale(ETimeScaleSourceType.SelfCentered, effect, timeScale);
	}

	public static void SetAdditionalEffectTimeScaleByEntity(EntityHandle entityHandle, int effectId)
	{
		if (entityHandle != null && entityHandle.Valid)
		{
			PawnTimeScaleComponent component = ((Entity)entityHandle.Entity).GetComponent<PawnTimeScaleComponent>();
			if (component != null && ((EntityComponent)component).Valid)
			{
				SetEffectTimeScale(effectId, component, ((Entity)entityHandle.Entity).TimeDilation);
			}
		}
	}

	public static void ListenForeverTimeScale(int effect, PawnTimeScaleComponent timeScaleComp)
	{
		Entity entity = ((EntityComponent)timeScaleComp).Entity;
		EventSystem.Instance.AddWithTarget<ETimeScaleSourceType, float, int>(entity, EEventName.OnForeverTimeDilationAdd, OnSelfCenteredChanged);
		EventSystem.Instance.AddWithTarget<ETimeScaleSourceType, float, int>(entity, EEventName.OnForeverTimeDilationRemove, OnSelfCenteredChanged);
		EffectSystem.Instance.AddFinishCallback(effect, (int finishedHandle) =>
		{
			if (((ObjectBase)entity).Valid)
			{
				EventSystem.Instance.RemoveWithTarget<ETimeScaleSourceType, float, int>(entity, EEventName.OnForeverTimeDilationAdd, OnSelfCenteredChanged);
				EventSystem.Instance.RemoveWithTarget<ETimeScaleSourceType, float, int>(entity, EEventName.OnForeverTimeDilationRemove, OnSelfCenteredChanged);
			}
		});
		void OnSelfCenteredChanged(ETimeScaleSourceType type, float timeScale, int priority)
		{
			if (EffectSystem.Instance.IsValid(effect))
			{
				RefreshAdditionTimeScale(effect, timeScaleComp);
			}
		}
	}
}
