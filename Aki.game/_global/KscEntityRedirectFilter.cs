using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.KuroSimpleCombat;

public class KscEntityRedirectFilter : CreatureController.IEntityRedirectFilter, IStaticVariableResetter
{
	private static Dictionary<string, EntityComponentPb> ComponentDataMap;

	private readonly HashSet<long> FilteredEntities = new HashSet<long>();

	static KscEntityRedirectFilter()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		ComponentDataMap = new Dictionary<string, EntityComponentPb>();
	}

	public static void ResetStaticDefaultValue()
	{
		ComponentDataMap = null;
	}

	public bool TryCreateEntity(EntityPb entityData)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		ComponentDataMap.Clear();
		if (entityData.ComponentPbs != null)
		{
			foreach (EntityComponentPb componentPb in entityData.ComponentPbs)
			{
				ComponentOneofCase componentCase = componentPb.ComponentCase;
				ComponentDataMap[((object)componentCase/*cast due to constrained. prefix*/).ToString()] = componentPb;
			}
		}
		bool flag = ComponentDataMap.ContainsKey("SimpleCombatComponentPb");
		if (ComponentDataMap.TryGetValue("TrapDefenseComponentPb", out EntityComponentPb value))
		{
			object obj;
			if (value == null)
			{
				obj = null;
			}
			else
			{
				TrapDefenseComponentPb trapDefenseComponentPb = value.TrapDefenseComponentPb;
				if (trapDefenseComponentPb == null)
				{
					obj = null;
				}
				else
				{
					TrapDefenseAuxiliaryPbData auxiliaryPbData = trapDefenseComponentPb.AuxiliaryPbData;
					obj = ((auxiliaryPbData != null) ? auxiliaryPbData.ConfigIds : null);
				}
			}
			if (obj != null)
			{
				return false;
			}
		}
		if (flag)
		{
			FilteredEntities.Add(entityData.Id);
			if (!OnCreateEntity(entityData, ComponentDataMap))
			{
				KscLog.Error(KscLog.EModule.Common, (ELogAuthor)61, null, "创建KSC实体数据失败", ("CreatureDataId", (object)entityData.Id));
			}
		}
		ComponentDataMap.Clear();
		return flag;
	}

	public void InstantiateEntities()
	{
		OnInstantiateEntities();
	}

	public bool TryRemoveEntity(long creatureDataId)
	{
		if (FilteredEntities.Contains((int)creatureDataId))
		{
			FilteredEntities.Remove((int)creatureDataId);
			if (!OnRemoveEntity((int)creatureDataId))
			{
				KscLog.Error(KscLog.EModule.Common, (ELogAuthor)61, null, "移除KSC实体数据失败", ("CreatureDataId", (object)creatureDataId));
			}
			return true;
		}
		return false;
	}

	public virtual void Reset()
	{
		FilteredEntities.Clear();
	}

	protected virtual bool OnCreateEntity(EntityPb entityData, Dictionary<string, EntityComponentPb> componentDataMap)
	{
		return false;
	}

	protected virtual void OnInstantiateEntities()
	{
	}

	protected virtual bool OnRemoveEntity(int creatureDataId)
	{
		return false;
	}
}
