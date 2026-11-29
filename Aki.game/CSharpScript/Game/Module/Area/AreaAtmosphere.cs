using System;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Module.Area;

public class AreaAtmosphere
{
	private AreaAtmosphereActorInfo? CurActorInfo;

	private AreaAtmosphereActorInfo? LastActorInfo;

	public AreaAtmosphere()
	{
		Init();
	}

	private void Init()
	{
		AddEventListener();
	}

	public void Destroy()
	{
		RemoveEventListener();
		ClearActorInfo();
	}

	private void ClearActorInfo()
	{
		if (CurActorInfo != null)
		{
			CurActorInfo.Clear();
			CurActorInfo = null;
		}
		if (LastActorInfo != null)
		{
			LastActorInfo.Clear();
			LastActorInfo = null;
		}
	}

	public void OnTick(float delta)
	{
		UpdateBlendWeight(CurActorInfo, delta);
		UpdateBlendWeight(LastActorInfo, delta);
	}

	private void UpdateBlendWeight(AreaAtmosphereActorInfo? actorInfo, float delta)
	{
		if (actorInfo == null || !actorInfo.IsLoadCompleted || actorInfo.CurBlendWeight == actorInfo.TargetBlendWeight)
		{
			return;
		}
		float curBlendWeight = actorInfo.CurBlendWeight;
		if (actorInfo.ChangeSpeed == 0f)
		{
			actorInfo.CurBlendWeight = actorInfo.TargetBlendWeight;
		}
		else
		{
			if (!(delta > 0f))
			{
				return;
			}
			if (actorInfo.TargetBlendWeight > actorInfo.CurBlendWeight)
			{
				actorInfo.CurBlendWeight += delta * actorInfo.ChangeSpeed;
				actorInfo.CurBlendWeight = Math.Min(actorInfo.CurBlendWeight, actorInfo.TargetBlendWeight);
			}
			else
			{
				actorInfo.CurBlendWeight -= delta * actorInfo.ChangeSpeed;
				actorInfo.CurBlendWeight = Math.Max(actorInfo.CurBlendWeight, actorInfo.TargetBlendWeight);
			}
		}
		((UPostProcessComponent)actorInfo.KuroPostProcessComponent).BlendWeight = actorInfo.CurBlendWeight;
		if (curBlendWeight == 0f && actorInfo.CurBlendWeight > 0f)
		{
			((UPostProcessComponent)actorInfo.KuroPostProcessComponent).bEnabled = true;
		}
		if (curBlendWeight > 0f && actorInfo.CurBlendWeight == 0f)
		{
			((UPostProcessComponent)actorInfo.KuroPostProcessComponent).bEnabled = false;
		}
	}

	private void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.ClearWorld, (Action)OnClearWorld);
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add<int?, int>(EEventName.ChangeArea, OnChangeAreaEvent);
	}

	private void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.ClearWorld, (Action)OnClearWorld);
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.ChangeArea, (Delegate)new Action<int?, int>(OnChangeAreaEvent));
	}

	private void OnClearWorld()
	{
		ClearActorInfo();
	}

	private void OnWorldDone()
	{
		OnChangeArea(null, null);
	}

	private void OnChangeAreaEvent(int? preAreaId, int curAreaId)
	{
		OnChangeArea(preAreaId, curAreaId);
	}

	private void OnChangeArea(int? preAreaId, int? curAreaId)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		if (CurActorInfo != null)
		{
			CurActorInfo.TargetBlendWeight = 0f;
		}
		Nullable areaInfo = AreaModel.Instance.AreaInfo;
		if (!areaInfo.HasValue)
		{
			return;
		}
		Area value = areaInfo.Value;
		int atmosphereId = value.AtmosphereId;
		if (atmosphereId == 0)
		{
			value = areaInfo.Value;
			if (value.Father == 0)
			{
				return;
			}
			AreaConfig instance = AreaConfig.Instance;
			value = areaInfo.Value;
			Nullable areaInfo2 = instance.GetAreaInfo(value.Father);
			if (!areaInfo2.HasValue)
			{
				return;
			}
			value = areaInfo2.Value;
			if (value.AtmosphereId == 0)
			{
				return;
			}
			value = areaInfo2.Value;
			atmosphereId = value.AtmosphereId;
		}
		Nullable areaAtmosphereInfo = AreaConfig.Instance.GetAreaAtmosphereInfo(atmosphereId);
		if (!areaAtmosphereInfo.HasValue)
		{
			return;
		}
		if (CurActorInfo == null)
		{
			CurActorInfo = new AreaAtmosphereActorInfo();
			UpdateCurAreaAtmosphereInfo(areaAtmosphereInfo.Value);
			CreateAtmosphereActor();
			return;
		}
		AreaAtmosphereInfo value2 = CurActorInfo.AreaAtmosphereInfo.Value;
		int id = value2.Id;
		value2 = areaAtmosphereInfo.Value;
		if (id == value2.Id)
		{
			CurActorInfo.TargetBlendWeight = 1f;
			UpdateBlendWeight(CurActorInfo, 0f);
			UpdateCurActorTransform();
			return;
		}
		if (LastActorInfo == null)
		{
			LastActorInfo = CurActorInfo;
			CurActorInfo = new AreaAtmosphereActorInfo();
			UpdateCurAreaAtmosphereInfo(areaAtmosphereInfo.Value);
			CreateAtmosphereActor();
			return;
		}
		AreaAtmosphereActorInfo lastActorInfo = LastActorInfo;
		LastActorInfo = CurActorInfo;
		CurActorInfo = lastActorInfo;
		value2 = CurActorInfo.AreaAtmosphereInfo.Value;
		int id2 = value2.Id;
		value2 = areaAtmosphereInfo.Value;
		if (id2 == value2.Id)
		{
			CurActorInfo.TargetBlendWeight = 1f;
			UpdateBlendWeight(CurActorInfo, 0f);
			UpdateCurActorTransform();
		}
		else
		{
			UpdateCurAreaAtmosphereInfo(areaAtmosphereInfo.Value);
			UpdateAtmosphereActor();
		}
	}

	private void UpdateCurAreaAtmosphereInfo(AreaAtmosphereInfo areaAtmosphereInfo)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		CurActorInfo.AreaAtmosphereInfo = areaAtmosphereInfo;
		if (areaAtmosphereInfo.FadeTime > 0)
		{
			CurActorInfo.ChangeSpeed = 1f / (float)(areaAtmosphereInfo.FadeTime * TimeUtil.Instance.InverseMillisecond);
		}
		else
		{
			CurActorInfo.ChangeSpeed = 0f;
		}
	}

	private void UpdateCurActorTransform()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (CurActorInfo != null)
		{
			AActor? actor = CurActorInfo.Actor;
			if (actor != null && ((UnrealObject)actor).IsValid() && Global.BaseCharacter != null)
			{
				FHitResult val = new FHitResult();
				CurActorInfo.Actor.D_K2_SetActorLocation(((AActor)Global.BaseCharacter).D_K2_GetActorLocation(), false, ref val, true);
			}
		}
	}

	private void CreateAtmosphereActor()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = null;
		val = ((Global.BaseCharacter == null) ? new Nullable(new FTransformDouble()) : new Nullable(((AActor)Global.BaseCharacter).D_GetTransform()));
		AActor val2 = ActorSystem.Instance.Get(AActor.StaticClass(), val.Value, (AActor)null, true);
		UActorComponent val3 = val2.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroPostProcessComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName));
		UKuroPostProcessComponent val4 = (UKuroPostProcessComponent)(object)((val3 is UKuroPostProcessComponent) ? val3 : null);
		((UPostProcessComponent)val4).bUnbound = true;
		((UPostProcessComponent)val4).BlendWeight = 0f;
		((UPostProcessComponent)val4).bEnabled = false;
		CurActorInfo.Actor = val2;
		CurActorInfo.KuroPostProcessComponent = val4;
		CurActorInfo.TargetBlendWeight = 1f;
		CurActorInfo.CurBlendWeight = 0f;
		CurActorInfo.IsLoadCompleted = false;
		LoadDaAsset();
	}

	private void UpdateAtmosphereActor()
	{
		UKuroPostProcessComponent? kuroPostProcessComponent = CurActorInfo.KuroPostProcessComponent;
		CurActorInfo.TargetBlendWeight = 1f;
		CurActorInfo.CurBlendWeight = 0f;
		CurActorInfo.IsLoadCompleted = false;
		kuroPostProcessComponent.PPTODDataAsset = null;
		kuroPostProcessComponent.WeatherDataAsset = null;
		((UPostProcessComponent)kuroPostProcessComponent).BlendWeight = 0f;
		((UPostProcessComponent)kuroPostProcessComponent).bEnabled = false;
		UpdateCurActorTransform();
		LoadDaAsset();
	}

	private void LoadDaAsset()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		Nullable areaAtmosphereInfo = CurActorInfo.AreaAtmosphereInfo;
		UKuroPostProcessComponent kuroPostProcessComponent = CurActorInfo.KuroPostProcessComponent;
		AreaAtmosphereInfo value = areaAtmosphereInfo.Value;
		if (value.IsTOD)
		{
			ResourceSystem instance = ResourceSystem.Instance;
			value = areaAtmosphereInfo.Value;
			instance.LoadAsync<UKuroTODData>(value.DAPath, (Action<UKuroTODData, string>)((UKuroTODData? dataAsset, string _) =>
			{
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0027: Unknown result type (might be due to invalid IL or missing references)
				//IL_0035: Unknown result type (might be due to invalid IL or missing references)
				//IL_003a: Unknown result type (might be due to invalid IL or missing references)
				//IL_006e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0073: Unknown result type (might be due to invalid IL or missing references)
				if (dataAsset != null && ((UnrealObject)dataAsset).IsValid())
				{
					AreaAtmosphereInfo value2 = CurActorInfo.AreaAtmosphereInfo.Value;
					int id = value2.Id;
					value2 = areaAtmosphereInfo.Value;
					if (id == value2.Id)
					{
						CurActorInfo.IsLoadCompleted = true;
						kuroPostProcessComponent.PPTODDataAsset = dataAsset;
						UKuroPostProcessComponent val = kuroPostProcessComponent;
						value2 = areaAtmosphereInfo.Value;
						((UPostProcessComponent)val).SetPriority((float)value2.Priority);
						UpdateBlendWeight(CurActorInfo, 0f);
					}
				}
			}), 100, "js_undefined");
			return;
		}
		ResourceSystem instance2 = ResourceSystem.Instance;
		value = areaAtmosphereInfo.Value;
		instance2.LoadAsync<UKuroWeatherDataAsset>(value.DAPath, (Action<UKuroWeatherDataAsset, string>)((UKuroWeatherDataAsset? dataAsset, string _) =>
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			if (dataAsset != null && ((UnrealObject)dataAsset).IsValid())
			{
				AreaAtmosphereInfo value2 = CurActorInfo.AreaAtmosphereInfo.Value;
				int id = value2.Id;
				value2 = areaAtmosphereInfo.Value;
				if (id == value2.Id)
				{
					CurActorInfo.IsLoadCompleted = true;
					kuroPostProcessComponent.WeatherDataAsset = dataAsset;
					UKuroPostProcessComponent val = kuroPostProcessComponent;
					value2 = areaAtmosphereInfo.Value;
					((UPostProcessComponent)val).SetPriority((float)value2.Priority);
					UpdateBlendWeight(CurActorInfo, 0f);
				}
			}
		}), 100, "js_undefined");
	}
}
