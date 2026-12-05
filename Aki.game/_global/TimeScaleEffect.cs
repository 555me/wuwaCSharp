using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class TimeScaleEffect(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	protected int Priority;

	protected float Dilation;

	protected int CurveId = -1;

	protected UDataTable? CurveDt;

	protected bool Active = true;

	private List<int> TeamEntityIds = new List<int>();

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ != null)
		{
			if (extraEffectParameters_.Length != 0)
			{
				Priority = int.Parse(extraEffectParameters_[0]);
			}
			if (extraEffectParameters_.Length > 1)
			{
				Dilation = float.Parse(extraEffectParameters_[1]);
			}
			float num = float.Parse((extraEffectParameters_.Length > 3) ? extraEffectParameters_[3] : "-1");
			CurveId = ((Math.Abs(num % 1f) < 1.1754944E-38f) ? ((int)num) : (-1));
		}
	}

	public override void OnCreated()
	{
		AddTimeScaleByBuff();
	}

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	public override void OnRemoved(bool bPremature)
	{
		Active = false;
		RemoveTimeScaleByBuff();
		CurveDt = null;
	}

	public void StartTimeScaleEffect()
	{
		AddTimeScaleByBuff();
	}

	public void StopTimeScaleEffect()
	{
		RemoveTimeScaleByBuff();
	}

	private void AddTimeScaleByBuff()
	{
		if (CurveId != -1 && CurveDt == null)
		{
			ResourceSystem.Instance.LoadAsync<UDataTable>("/Game/Aki/Data/Fight/DT_BuffTimeScaleCurve.DT_BuffTimeScaleCurve", (Action<UDataTable, string>)((UDataTable? table, string _) =>
			{
				if (Active)
				{
					CurveDt = table;
					AddTimeScaleByBuffInner();
				}
			}), 100, "js_undefined");
		}
		else
		{
			AddTimeScaleByBuffInner();
		}
	}

	private void AddTimeScaleByBuffInner()
	{
		STimeScale sTimeScale = ((CurveDt != null) ? DataTableUtil.GetDataTableRow<STimeScale>(CurveDt, CurveId.ToString()) : null);
		Entity? exactOwnerEntity = ExactOwnerEntity;
		BaseBuffComponent baseBuffComponent = ((exactOwnerEntity != null) ? exactOwnerEntity.CheckGetComponent<BaseBuffComponent>() : null);
		foreach (BaseFrozenComponent item in baseBuffComponent?.GetTargetComponents<BaseFrozenComponent>(EComponent.BaseFrozenComponent) ?? new List<BaseFrozenComponent>())
		{
			item.AddTimeScaleByBuff(ActiveHandleId, Priority, Dilation, sTimeScale?.时间膨胀时长, sTimeScale?.时间膨胀变化曲线);
		}
		if (baseBuffComponent != null && baseBuffComponent.IsTeamBuffComponent())
		{
			TeamEntityIds = BaseBuffComponent.GetCurrentEntityIds();
			EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnChangeTeam);
		}
	}

	private void RemoveTimeScaleByBuff()
	{
		Entity? exactOwnerEntity = ExactOwnerEntity;
		BaseBuffComponent baseBuffComponent = ((exactOwnerEntity != null) ? exactOwnerEntity.CheckGetComponent<BaseBuffComponent>() : null);
		foreach (BaseFrozenComponent item in baseBuffComponent?.GetTargetComponents<BaseFrozenComponent>(EComponent.BaseFrozenComponent) ?? new List<BaseFrozenComponent>())
		{
			item.RemoveTimeScaleByBuff(ActiveHandleId);
		}
		if (baseBuffComponent != null && baseBuffComponent.IsTeamBuffComponent())
		{
			EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnChangeTeam);
		}
	}

	private void OnChangeTeam()
	{
		List<int> newOrRemoveTeamEntityIds = BaseBuffComponent.GetNewOrRemoveTeamEntityIds(TeamEntityIds);
		STimeScale sTimeScale = null;
		if (newOrRemoveTeamEntityIds.Count > 0)
		{
			sTimeScale = ((CurveDt != null) ? DataTableUtil.GetDataTableRow<STimeScale>(CurveDt, CurveId.ToString()) : null);
		}
		foreach (int item in newOrRemoveTeamEntityIds)
		{
			CharacterModel instance = CharacterModel.Instance;
			object obj;
			if (instance == null)
			{
				obj = null;
			}
			else
			{
				EntityHandle? handle = instance.GetHandle(item);
				if (handle == null)
				{
					obj = null;
				}
				else
				{
					WorldEntity? entity = handle.Entity;
					obj = ((entity != null) ? ((Entity)entity).CheckGetComponent<BaseFrozenComponent>() : null);
				}
			}
			((BaseFrozenComponent)obj)?.AddTimeScaleByBuff(ActiveHandleId, Priority, (double)Dilation, (double?)sTimeScale?.时间膨胀时长, sTimeScale?.时间膨胀变化曲线);
		}
		foreach (int newOrRemoveTeamEntityId in BaseBuffComponent.GetNewOrRemoveTeamEntityIds(TeamEntityIds, newEntity: false))
		{
			CharacterModel instance2 = CharacterModel.Instance;
			object obj2;
			if (instance2 == null)
			{
				obj2 = null;
			}
			else
			{
				EntityHandle? handle2 = instance2.GetHandle(newOrRemoveTeamEntityId);
				if (handle2 == null)
				{
					obj2 = null;
				}
				else
				{
					WorldEntity? entity2 = handle2.Entity;
					obj2 = ((entity2 != null) ? ((Entity)entity2).CheckGetComponent<BaseFrozenComponent>() : null);
				}
			}
			((BaseFrozenComponent)obj2)?.RemoveTimeScaleByBuff(ActiveHandleId);
		}
		TeamEntityIds = BaseBuffComponent.GetCurrentEntityIds();
	}

	public override string GetDebugEffectString()
	{
		Entity? exactOwnerEntity = ExactOwnerEntity;
		BaseBuffComponent baseBuffComponent = ((exactOwnerEntity != null) ? exactOwnerEntity.CheckGetComponent<BaseBuffComponent>() : null);
		if (CurveId != -1)
		{
			return $"{((baseBuffComponent != null && baseBuffComponent.IsTeamBuffComponent()) ? "编队buff" : "非编队buff")},设置时间膨胀(倍率{Dilation} 曲线{CurveId})";
		}
		return $"{((baseBuffComponent != null && baseBuffComponent.IsTeamBuffComponent()) ? "编队buff" : "非编队buff")},设置时间膨胀(倍率{Dilation})";
	}
}
