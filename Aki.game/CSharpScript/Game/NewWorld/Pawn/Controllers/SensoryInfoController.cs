using System;
using System.Collections.Generic;
using CSharpScript.Game.NewWorld.Pawn.SensoryInfo;

namespace CSharpScript.Game.NewWorld.Pawn.Controllers;

[Controller(0)]
public class SensoryInfoController
{
	private int Uid;

	public int SensoryInfoType;

	public double MaxSensoryRange;

	private readonly Dictionary<int, BaseSensoryInfo> SensoryList = new Dictionary<int, BaseSensoryInfo>();

	public void Tick(float delta)
	{
		if ((SensoryInfoType & 2) == 0)
		{
			return;
		}
		foreach (KeyValuePair<int, BaseSensoryInfo> sensory in SensoryList)
		{
			if (sensory.Value.CheckInRange())
			{
				sensory.Value.Tick(delta);
			}
		}
	}

	public void HandleEntities(EntityHandle[] handles, Vector actorLocation, int curEntityId)
	{
		foreach (KeyValuePair<int, BaseSensoryInfo> sensory in SensoryList)
		{
			sensory.Value.ClearCacheList();
		}
		foreach (EntityHandle entityHandle in handles)
		{
			int id = entityHandle.Id;
			WorldEntity? entity = entityHandle.Entity;
			BaseActorComponent baseActorComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
			if (entityHandle == null)
			{
				continue;
			}
			WorldEntity? entity2 = entityHandle.Entity;
			if (entity2 == null || !((Entity)entity2).Active || baseActorComponent == null || id == curEntityId)
			{
				continue;
			}
			double num = Vector.Distance(baseActorComponent.ActorLocationProxy, actorLocation);
			foreach (KeyValuePair<int, BaseSensoryInfo> sensory2 in SensoryList)
			{
				if (!(num > sensory2.Value.SensoryRange) && sensory2.Value.CheckEntity((Entity)(object)entityHandle.Entity))
				{
					sensory2.Value.EnterRange((Entity)(object)entityHandle.Entity);
				}
			}
		}
		foreach (KeyValuePair<int, BaseSensoryInfo> sensory3 in SensoryList)
		{
			sensory3.Value.ExitRange();
		}
	}

	public int AddSensoryInfo(BaseSensoryInfo sensoryParam)
	{
		SensoryInfoType |= (int)sensoryParam.SensoryInfoType;
		MaxSensoryRange = Math.Max(MaxSensoryRange, sensoryParam.SensoryRange);
		int num = ++Uid;
		SensoryList[num] = sensoryParam;
		return num;
	}

	public bool RemoveSensoryInfo(int key)
	{
		if (!SensoryList.ContainsKey(key))
		{
			return false;
		}
		SensoryList.Remove(key);
		UpdateInfoType();
		UpdateSensoryRange();
		return true;
	}

	public void UpdateInfoType()
	{
		SensoryInfoType = 0;
		foreach (KeyValuePair<int, BaseSensoryInfo> sensory in SensoryList)
		{
			SensoryInfoType |= (int)sensory.Value.SensoryInfoType;
		}
	}

	public void UpdateSensoryRange()
	{
		MaxSensoryRange = 0.0;
		foreach (KeyValuePair<int, BaseSensoryInfo> sensory in SensoryList)
		{
			MaxSensoryRange = Math.Max(MaxSensoryRange, sensory.Value.SensoryRange);
		}
	}

	public void Clear()
	{
		Uid = 0;
		SensoryInfoType = 0;
		MaxSensoryRange = 0.0;
		foreach (KeyValuePair<int, BaseSensoryInfo> sensory in SensoryList)
		{
			sensory.Value.Clear();
		}
		SensoryList.Clear();
	}
}
