using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefenseUi.HeadState;

public class TowerDefenseHeadStateManager
{
	private readonly Dictionary<int, TowerDefenseHeadStateData> HeadStateMap = new Dictionary<int, TowerDefenseHeadStateData>();

	private readonly List<TowerDefenseHeadStateData> CreateList = new List<TowerDefenseHeadStateData>();

	private readonly List<TowerDefenseHeadStateData> ModifyHpList = new List<TowerDefenseHeadStateData>();

	private readonly List<TowerDefenseHeadStateData> DestroyList = new List<TowerDefenseHeadStateData>();

	private readonly List<TowerDefenseHeadStateData> SortList = new List<TowerDefenseHeadStateData>();

	private UCurveFloat? ScaleCurve;

	private double MaxDistanceSquared;

	private double MinDistanceSquared;

	private TowerDefenseHeadStateDynamicBatchView? DynamicBatchView;

	public void Init()
	{
		MaxDistanceSquared = ConfigCommonParamById.GetIntConfig("TowerDefenseHeadStateShowMaxDistance").Value;
		MinDistanceSquared = ConfigCommonParamById.GetIntConfig("TowerDefenseHeadStateShowMinDistance").Value;
	}

	public void OnWorldDone()
	{
		LoadDynamicBatchView();
	}

	public void LoadDynamicBatchView()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		DynamicBatchView = new TowerDefenseHeadStateDynamicBatchView();
		UniTaskExtensions.Forget(DynamicBatchView.CreateThenShowByResourceIdAsync("UiItem_TowerDefenseHPDynamicBatch", UiLayer.Instance.WorldSpaceUiRootItem, usePool: true));
	}

	public void AddEntity(int entityId, Vector position, int maxHp, int hp, int shield)
	{
		if (!HeadStateMap.ContainsKey(entityId))
		{
			TowerDefenseHeadStateData towerDefenseHeadStateData = new TowerDefenseHeadStateData();
			towerDefenseHeadStateData.EntityId = entityId;
			towerDefenseHeadStateData.UpdatePosition(position);
			towerDefenseHeadStateData.UpdateHp(hp, maxHp, shield);
			HeadStateMap[entityId] = towerDefenseHeadStateData;
			CreateList.Add(towerDefenseHeadStateData);
			ModifyHpList.Add(towerDefenseHeadStateData);
		}
	}

	public void HandleMsg(int entityId, Vector position, int maxHp, int hp, int shield)
	{
		if (!HeadStateMap.TryGetValue(entityId, out TowerDefenseHeadStateData value))
		{
			AddEntity(entityId, position, maxHp, hp, shield);
			return;
		}
		value.UpdatePosition(position);
		if (value.UpdateHp(hp, maxHp, shield))
		{
			ModifyHpList.Add(value);
		}
	}

	public void RemoveEntity(int entityId)
	{
		if (HeadStateMap.Remove(entityId, out TowerDefenseHeadStateData value))
		{
			DestroyList.Add(value);
		}
	}

	public void Tick(float delta)
	{
		foreach (TowerDefenseHeadStateData create in CreateList)
		{
			create.ScaleCurve = GetScaleCurve();
		}
		CreateList.Clear();
		foreach (TowerDefenseHeadStateData modifyHp in ModifyHpList)
		{
			modifyHp.RefreshHpAndShield();
		}
		ModifyHpList.Clear();
		SortList.Clear();
		Vector cameraLocation = CameraController.Instance.MainModel.CameraLocation;
		foreach (TowerDefenseHeadStateData value in HeadStateMap.Values)
		{
			value.RefreshDistance(cameraLocation);
			if (value.DistanceSquared < MaxDistanceSquared && value.DistanceSquared > MinDistanceSquared)
			{
				value.SetVisible(visible: true);
				value.Tick(delta);
				SortList.Add(value);
			}
			else
			{
				value.SetVisible(visible: false);
			}
		}
		foreach (TowerDefenseHeadStateData destroy in DestroyList)
		{
			destroy.Destroy();
		}
		DestroyList.Clear();
		TowerDefenseHeadStateDynamicBatchView? dynamicBatchView = DynamicBatchView;
		if (dynamicBatchView == null || !dynamicBatchView.GetIsEnable())
		{
			return;
		}
		DynamicBatchView.ClearDynamicBatchMesh();
		if (SortList.Count > 0)
		{
			SortList.Sort((TowerDefenseHeadStateData a, TowerDefenseHeadStateData b) => b.DistanceSquared.CompareTo(a.DistanceSquared));
			int num = 15;
			for (int num2 = Math.Max(SortList.Count - num, 0); num2 < SortList.Count; num2++)
			{
				DynamicBatchView.AddToDynamicBatchMesh(SortList[num2]);
			}
			SortList.Clear();
		}
	}

	public UCurveFloat GetScaleCurve()
	{
		if (ScaleCurve == null)
		{
			string stringConfig = ConfigCommonParamById.GetStringConfig("HeadStateScaleCurvePath");
			ScaleCurve = ResourceSystem.Instance.Load<UCurveFloat>(stringConfig, "Ui.TrapDefenseUi");
		}
		return ScaleCurve;
	}

	public void Clear()
	{
		CreateList.Clear();
		ModifyHpList.Clear();
		foreach (TowerDefenseHeadStateData value in HeadStateMap.Values)
		{
			value.Destroy();
		}
		HeadStateMap.Clear();
		foreach (TowerDefenseHeadStateData destroy in DestroyList)
		{
			destroy.Destroy();
		}
		DestroyList.Clear();
		ScaleCurve = null;
		DynamicBatchView?.Destroy();
		DynamicBatchView = null;
	}
}
