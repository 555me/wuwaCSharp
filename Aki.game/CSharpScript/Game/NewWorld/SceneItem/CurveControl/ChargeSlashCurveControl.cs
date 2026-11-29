using System;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.NewWorld.Common.Component;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.CurveControl;

public class ChargeSlashCurveControl : CurveControlBase
{
	private SceneItemActorComponent? ActorComp;

	private LevelTagComponent? TagComp;

	private readonly Vector StartLoc = Vector.Create();

	private float RiseHeight;

	private UCurveFloat? RiseCurve;

	private bool StartRaiseMaterial;

	private bool StopRaiseMaterial;

	private bool StartRebornMaterial;

	protected override void OnInit(CurveControlComponent config)
	{
		Entity? entity = Entity;
		ActorComp = ((entity != null) ? entity.GetComponent<SceneItemActorComponent>() : null);
		Entity? entity2 = Entity;
		TagComp = ((entity2 != null) ? entity2.GetComponent<LevelTagComponent>() : null);
		IChargeSlashControl chargeSlashConfig = config.CurveControlConfig;
		if (chargeSlashConfig == null)
		{
			return;
		}
		RiseHeight = chargeSlashConfig.UpHeight;
		if (string.IsNullOrEmpty(chargeSlashConfig.UpCurvePath))
		{
			return;
		}
		ResourceSystem.Instance.LoadAsync<UCurveFloat>(chargeSlashConfig.UpCurvePath, (Action<UCurveFloat, string>)((UCurveFloat? obj, string _) =>
		{
			if (obj != null)
			{
				RiseCurve = obj;
			}
			else
			{
				Log.Instance.Error((ELogModule)274, (ELogAuthor)32, "[ChargeSlashCurveControl.OnInit] RiseCurve Load Failed", new ReadOnlySpan<(string, object)>(("Path", (object)chargeSlashConfig.UpCurvePath)));
			}
		}), 100, "js_undefined");
	}

	protected override void OnStart()
	{
		StartLoc.DeepCopy(ActorComp.ActorLocationProxy);
		StartRaiseMaterial = false;
		StopRaiseMaterial = false;
		StartRebornMaterial = false;
	}

	protected override void TickStartStage()
	{
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		if (RiseCurve == null)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
			instance.Error((ELogModule)274, (ELogAuthor)32, "[ChargeSlashCurveControl.TickStartStage] RiseCurve is null", new ReadOnlySpan<(string, object)>(in reference));
			return;
		}
		if (!StartRaiseMaterial)
		{
			StartRaiseMaterial = true;
			LevelTagComponent? tagComp = TagComp;
			if (tagComp != null && tagComp.HasTag(CurveControlDefine.RebornPerformanceTagId))
			{
				TagComp?.RemoveTag(CurveControlDefine.RebornPerformanceTagId);
			}
			TagComp?.AddTag(CurveControlDefine.RaisePerformanceTagId);
		}
		float num = CurTime / StartTime;
		float floatValue = RiseCurve.GetFloatValue(num);
		Vector val = Vector.Create();
		val.DeepCopy(StartLoc);
		val.Z += (double)(floatValue * RiseHeight);
		ActorComp.SetActorLocation(val.ToUeVector(false), "ChargeSlashCurveControl.StartStage");
	}

	protected override void TickEndStage()
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (CurTime > StartTime + LoopTime && !StopRaiseMaterial)
		{
			StopRaiseMaterial = true;
			TagComp?.RemoveTag(CurveControlDefine.RaisePerformanceTagId);
		}
		else if (CurTime > StartTime + LoopTime + 800f && !StartRebornMaterial)
		{
			StartRebornMaterial = true;
			ActorComp?.SetActorLocation(StartLoc.ToUeVector(false), "ChargeSlashCurveControl.EndStage");
			TagComp?.AddTag(CurveControlDefine.RebornPerformanceTagId);
		}
	}
}
