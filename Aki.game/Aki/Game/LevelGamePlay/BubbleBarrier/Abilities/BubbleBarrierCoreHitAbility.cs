using System;
using System.Collections.Generic;
using CSharpScript.Game.LevelEntityAbility;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.BubbleBarrier.Abilities;

internal sealed class BubbleBarrierCoreHitAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) : BubbleBarrierEffectAbilityBase(type, tickPhase, tickOrder, needTickActivate)
{
	private struct ScaleTrack
	{
		public UCurveFloat Curve;

		public float MinTime;

		public float MaxTime;

		public double StartTimestamp;
	}

	private readonly List<ScaleTrack> ScaleTracks = new List<ScaleTrack>();

	private float SettledScale = 1f;

	private int ScaleVersion;

	public override bool NeedTickInternal => true;

	protected override void OnEffectActivated()
	{
		Component.CoreHit += OnCoreHit;
		Component.CoreBurst += OnCoreBurst;
	}

	protected override void OnEffectDeactivated()
	{
		Component.CoreHit -= OnCoreHit;
		Component.CoreBurst -= OnCoreBurst;
		ResetScale();
	}

	private void OnCoreHit(FTransformDouble transform)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		SpawnEffect(((FSoftObjectPtr)Config.CoreHitEffect).ToAssetPathName(), transform);
		if (Component.RuntimeCoreChargeLevel >= Config.CoreChargeMax)
		{
			return;
		}
		UCurveFloat curve = Config.CoreHitScaleCurve;
		if (curve == null)
		{
			return;
		}
		int version = ScaleVersion;
		Schedule(Config.CoreHitScaleDelay * 1000f, () =>
		{
			if (version == ScaleVersion)
			{
				StartScale(curve);
			}
		});
	}

	private void OnCoreBurst(FTransformDouble transform)
	{
		ResetScale();
	}

	private void StartScale(UCurveFloat curve)
	{
		if (((UnrealObject)curve).IsValid())
		{
			float minTime = 0f;
			float maxTime = 0f;
			((UCurveBase)curve).GetTimeRange(ref minTime, ref maxTime);
			ScaleTracks.Add(new ScaleTrack
			{
				Curve = curve,
				MinTime = minTime,
				MaxTime = maxTime,
				StartTimestamp = TimerSystem.GameplayTimeInstance.Now
			});
			SetConstantTickRequested(((EntityComponent)Component).Entity, requested: true);
			ApplyScale(CalcScale(TimerSystem.GameplayTimeInstance.Now));
		}
	}

	public override void OnTick(Entity entity, float deltaMilliseconds)
	{
		if (ScaleTracks.Count == 0)
		{
			return;
		}
		double now = TimerSystem.GameplayTimeInstance.Now;
		for (int num = ScaleTracks.Count - 1; num >= 0; num--)
		{
			ScaleTrack track = ScaleTracks[num];
			if (!((UnrealObject)track.Curve).IsValid())
			{
				ScaleTracks.RemoveAt(num);
			}
			else if (track.MinTime + GetElapsedSeconds(in track, now) >= track.MaxTime)
			{
				SettledScale *= track.Curve.GetFloatValue(track.MaxTime);
				ScaleTracks.RemoveAt(num);
			}
		}
		ApplyScale(CalcScale(now));
		if (ScaleTracks.Count == 0)
		{
			SetConstantTickRequested(((EntityComponent)Component).Entity, requested: false);
		}
	}

	private static float GetElapsedSeconds(in ScaleTrack track, double now)
	{
		return (float)Math.Max(now - track.StartTimestamp, 0.0) / 1000f;
	}

	private float CalcScale(double now)
	{
		float num = SettledScale;
		foreach (ScaleTrack scaleTrack in ScaleTracks)
		{
			ScaleTrack track = scaleTrack;
			float num2 = Math.Min(track.MinTime + GetElapsedSeconds(in track, now), track.MaxTime);
			num *= track.Curve.GetFloatValue(num2);
		}
		return num;
	}

	private void ResetScale()
	{
		ScaleVersion++;
		bool num = ScaleTracks.Count > 0 || SettledScale != 1f;
		bool flag = ScaleTracks.Count > 0;
		ScaleTracks.Clear();
		SettledScale = 1f;
		if (num)
		{
			ApplyScale(1f);
		}
		if (flag && Component != null)
		{
			SetConstantTickRequested(((EntityComponent)Component).Entity, requested: false);
		}
	}

	private void ApplyScale(float scale)
	{
		if (Component == null)
		{
			return;
		}
		BubbleWorld runtimeWorld = Component.RuntimeWorld;
		int coreSlot = runtimeWorld.CoreSlot;
		if (coreSlot >= 0)
		{
			int num = runtimeWorld.RenderHandle[coreSlot];
			if (num != -1)
			{
				Renderer.SetBubbleScale(num, Math.Max(scale, 0f));
			}
		}
	}
}
