using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.BattleUi;

public class BattleUiMergeHeadStateData
{
	private int IncId;

	public Dictionary<int, MergeHeadStateInfo> InfoMap = new Dictionary<int, MergeHeadStateInfo>();

	public Dictionary<int, MergeHeadStateMonsterInfo> ListenMonsterAddMap = new Dictionary<int, MergeHeadStateMonsterInfo>();

	public Dictionary<int, MergeHeadStateMonsterInfo> ListenMonsterRemoveMap = new Dictionary<int, MergeHeadStateMonsterInfo>();

	public void Init()
	{
	}

	public void OnLeaveLevel()
	{
		if (ListenMonsterRemoveMap.Count <= 0)
		{
			return;
		}
		foreach (MergeHeadStateMonsterInfo value in ListenMonsterRemoveMap.Values)
		{
			value.EntityHandle = null;
			RemoveMonsterListener(value);
			MergeHeadStateInfo valueOrDefault = InfoMap.GetValueOrDefault(value.Id);
			if (valueOrDefault == null)
			{
				Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "合并怪物血条移除实体时InfoId错误", new ReadOnlySpan<(string, object)>(("id", (object)value.Id)));
				return;
			}
			if (value.HasFightTag)
			{
				value.HasFightTag = false;
				valueOrDefault.IsVisible = false;
			}
		}
		ListenMonsterRemoveMap.Clear();
	}

	public void Clear()
	{
		foreach (MergeHeadStateInfo value in InfoMap.Values)
		{
			DeleteMergeHeadStateInfo(value);
		}
		InfoMap.Clear();
		ListenMonsterAddMap.Clear();
		ListenMonsterRemoveMap.Clear();
	}

	public void UpdateProgress(long treeId, int nodeId, MonsterCreatorProgress? monsterCreator, string? monsterGroupName, IMonsterMergedHpBarSettings? monsterMergedHpBarSettings = null)
	{
		if (monsterCreator == null)
		{
			return;
		}
		foreach (MergeHeadStateInfo value in InfoMap.Values)
		{
			if (value.TreeId == treeId && value.NodeId == nodeId)
			{
				UpdateMergeHeadStateInfo(value, monsterCreator);
				return;
			}
		}
		CreateMergeHeadStateInfo(treeId, nodeId, monsterCreator, monsterGroupName, monsterMergedHpBarSettings);
	}

	public void RemoveTree(long treeId)
	{
		foreach (MergeHeadStateInfo value in InfoMap.Values)
		{
			if (value.TreeId == treeId)
			{
				DeleteMergeHeadStateInfo(value);
			}
		}
	}

	public void RemoveNode(long treeId, int nodeId)
	{
		foreach (MergeHeadStateInfo value in InfoMap.Values)
		{
			if (value.TreeId == treeId && value.NodeId == nodeId)
			{
				DeleteMergeHeadStateInfo(value);
				break;
			}
		}
	}

	public void OnAddEntity(EntityHandle handle)
	{
		if (ListenMonsterAddMap.Count <= 0)
		{
			return;
		}
		int pbDataIdByEntity = CreatureModel.Instance.GetPbDataIdByEntity(handle);
		MergeHeadStateMonsterInfo valueOrDefault = ListenMonsterAddMap.GetValueOrDefault(pbDataIdByEntity);
		if (valueOrDefault == null)
		{
			return;
		}
		ListenMonsterAddMap.Remove(pbDataIdByEntity);
		valueOrDefault.EntityHandle = handle;
		AddMonsterListener(valueOrDefault);
		MergeHeadStateInfo valueOrDefault2 = InfoMap.GetValueOrDefault(valueOrDefault.Id);
		if (valueOrDefault2 == null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "合并怪物血条添加实体时InfoId错误", new ReadOnlySpan<(string, object)>(("id", (object)valueOrDefault.Id)));
			return;
		}
		bool flag = false;
		if (valueOrDefault.AttributeComponent != null)
		{
			float currentValue = valueOrDefault.AttributeComponent.GetCurrentValue((EAttributeType)3);
			float currentValue2 = valueOrDefault.AttributeComponent.GetCurrentValue((EAttributeType)2);
			if (currentValue != valueOrDefault.Hp || currentValue2 != valueOrDefault.HpMax)
			{
				float num = 0f;
				if (valueOrDefault.HpMax > 0f)
				{
					num = valueOrDefault.Hp / valueOrDefault.HpMax;
				}
				float num2 = 0f;
				if (currentValue2 > 0f)
				{
					num2 = currentValue / currentValue2;
				}
				valueOrDefault2.TotalHp += (int)((num2 - num) * valueOrDefault.BaseLife);
				valueOrDefault.Hp = currentValue;
				valueOrDefault.HpMax = currentValue2;
				flag = true;
			}
		}
		if (valueOrDefault2.IsVisible)
		{
			if (flag)
			{
				DispatchHealthChangeEvent(valueOrDefault2);
			}
		}
		else if (valueOrDefault.HasFightTag)
		{
			valueOrDefault2.IsVisible = true;
			DispatchVisibleChangeEvent(valueOrDefault2);
		}
	}

	public void OnRemoveEntity(EntityHandle handle)
	{
		if (ListenMonsterRemoveMap.Count <= 0)
		{
			return;
		}
		MergeHeadStateMonsterInfo valueOrDefault = ListenMonsterRemoveMap.GetValueOrDefault(handle.Id);
		if (valueOrDefault != null)
		{
			ListenMonsterRemoveMap.Remove(handle.Id);
			valueOrDefault.EntityHandle = null;
			RemoveMonsterListener(valueOrDefault);
			MergeHeadStateInfo valueOrDefault2 = InfoMap.GetValueOrDefault(valueOrDefault.Id);
			if (valueOrDefault2 == null)
			{
				Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "合并怪物血条移除实体时InfoId错误", new ReadOnlySpan<(string, object)>(("id", (object)valueOrDefault.Id)));
			}
			else if (valueOrDefault.HasFightTag)
			{
				valueOrDefault.HasFightTag = false;
				UpdateVisible(valueOrDefault2, dispatchEvent: true);
			}
		}
	}

	private void CreateMergeHeadStateInfo(long treeId, int nodeId, MonsterCreatorProgress monsterCreator, string? monsterGroupName, IMonsterMergedHpBarSettings? monsterMergedHpBarSettings)
	{
		MergeHeadStateInfo mergeHeadStateInfo = new MergeHeadStateInfo();
		IncId++;
		mergeHeadStateInfo.Id = IncId;
		mergeHeadStateInfo.TreeId = treeId;
		mergeHeadStateInfo.NodeId = nodeId;
		mergeHeadStateInfo.MonsterGroupName = monsterGroupName ?? string.Empty;
		mergeHeadStateInfo.MonsterMergedHpBarSettings = monsterMergedHpBarSettings;
		foreach (MonsterCreatorProgressSlot slot in monsterCreator.Slots)
		{
			foreach (SceneMonsterCreatedMonsterInfo item in slot.MonsterInfo)
			{
				MergeHeadStateMonsterInfo mergeHeadStateMonsterInfo = new MergeHeadStateMonsterInfo();
				mergeHeadStateMonsterInfo.Id = mergeHeadStateInfo.Id;
				mergeHeadStateMonsterInfo.PbDataId = item.EntityConfigId;
				mergeHeadStateMonsterInfo.IsDead = item.State == 2;
				mergeHeadStateMonsterInfo.BaseLife = (int)item.BaseLife;
				mergeHeadStateMonsterInfo.EntityHandle = CreatureModel.Instance.GetEntityByPbDataId(mergeHeadStateMonsterInfo.PbDataId);
				EntityHandle? entityHandle = mergeHeadStateMonsterInfo.EntityHandle;
				if (entityHandle != null && entityHandle.Valid)
				{
					AddMonsterListener(mergeHeadStateMonsterInfo);
					if (mergeHeadStateMonsterInfo.AttributeComponent != null)
					{
						mergeHeadStateMonsterInfo.Hp = mergeHeadStateMonsterInfo.AttributeComponent.GetCurrentValue((EAttributeType)3);
						mergeHeadStateMonsterInfo.HpMax = mergeHeadStateMonsterInfo.AttributeComponent.GetCurrentValue((EAttributeType)2);
					}
				}
				else
				{
					if (!mergeHeadStateMonsterInfo.IsDead)
					{
						ListenMonsterAddMap[mergeHeadStateMonsterInfo.PbDataId] = mergeHeadStateMonsterInfo;
						mergeHeadStateMonsterInfo.Hp = mergeHeadStateMonsterInfo.BaseLife;
					}
					else
					{
						mergeHeadStateMonsterInfo.Hp = 0f;
					}
					mergeHeadStateMonsterInfo.HpMax = mergeHeadStateMonsterInfo.BaseLife;
				}
				mergeHeadStateInfo.MonsterInfos[mergeHeadStateMonsterInfo.PbDataId] = mergeHeadStateMonsterInfo;
			}
		}
		foreach (MergeHeadStateMonsterInfo value in mergeHeadStateInfo.MonsterInfos.Values)
		{
			if (value.HpMax > 0f)
			{
				mergeHeadStateInfo.TotalHp += (int)((double)value.Hp / (double)value.HpMax * (double)value.BaseLife);
			}
			mergeHeadStateInfo.TotalHpMax += value.BaseLife;
		}
		UpdateVisible(mergeHeadStateInfo, dispatchEvent: false);
		InfoMap[mergeHeadStateInfo.Id] = mergeHeadStateInfo;
		if (mergeHeadStateInfo.IsVisible)
		{
			DispatchVisibleChangeEvent(mergeHeadStateInfo);
		}
	}

	private void UpdateMergeHeadStateInfo(MergeHeadStateInfo info, MonsterCreatorProgress monsterCreator)
	{
		foreach (MonsterCreatorProgressSlot slot in monsterCreator.Slots)
		{
			foreach (SceneMonsterCreatedMonsterInfo item in slot.MonsterInfo)
			{
				MergeHeadStateMonsterInfo valueOrDefault = info.MonsterInfos.GetValueOrDefault(item.EntityConfigId);
				if (valueOrDefault == null)
				{
					Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "合并怪物血条更新怪物数据时与缓存对不上", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					if (valueOrDefault.IsDead)
					{
						continue;
					}
					valueOrDefault.IsDead = item.State == 2;
					if (!valueOrDefault.IsDead)
					{
						continue;
					}
					RemoveMonsterListener(valueOrDefault);
					if (valueOrDefault.Hp != 0f || valueOrDefault.HpMax != valueOrDefault.BaseLife)
					{
						if (valueOrDefault.HpMax > 0f)
						{
							info.TotalHp -= (int)((double)valueOrDefault.Hp / (double)valueOrDefault.HpMax * (double)valueOrDefault.BaseLife);
						}
						valueOrDefault.Hp = 0f;
						valueOrDefault.HpMax = valueOrDefault.BaseLife;
						DispatchHealthChangeEvent(info);
					}
				}
			}
		}
	}

	private void DeleteMergeHeadStateInfo(MergeHeadStateInfo info)
	{
		foreach (MergeHeadStateMonsterInfo value in info.MonsterInfos.Values)
		{
			value.RemoveListener();
			if (value.EntityHandle != null)
			{
				ListenMonsterRemoveMap.Remove(value.EntityHandle.Id);
			}
			else
			{
				ListenMonsterAddMap.Remove(value.PbDataId);
			}
		}
		if (info.IsVisible)
		{
			info.IsVisible = false;
			DispatchVisibleChangeEvent(info);
		}
		InfoMap.Remove(info.Id);
	}

	private void AddMonsterListener(MergeHeadStateMonsterInfo monsterInfo)
	{
		if (monsterInfo.AddListener())
		{
			ListenMonsterRemoveMap[monsterInfo.EntityHandle.Id] = monsterInfo;
		}
	}

	private void RemoveMonsterListener(MergeHeadStateMonsterInfo monsterInfo)
	{
		monsterInfo.RemoveListener();
		if (!monsterInfo.IsDead)
		{
			ListenMonsterAddMap[monsterInfo.PbDataId] = monsterInfo;
		}
	}

	public void OnMonsterFightTagChange(int id, bool hasFightTag)
	{
		MergeHeadStateInfo valueOrDefault = InfoMap.GetValueOrDefault(id);
		if (valueOrDefault == null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "合并怪物血条更新进战时InfoId错误", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		else if (valueOrDefault.IsVisible != hasFightTag)
		{
			if (hasFightTag)
			{
				valueOrDefault.IsVisible = true;
				DispatchVisibleChangeEvent(valueOrDefault);
			}
			else
			{
				UpdateVisible(valueOrDefault, dispatchEvent: true);
			}
		}
	}

	public void UpdateVisible(MergeHeadStateInfo info, bool dispatchEvent)
	{
		bool flag = false;
		foreach (MergeHeadStateMonsterInfo value in info.MonsterInfos.Values)
		{
			if (value.HasFightTag)
			{
				flag = true;
				break;
			}
		}
		if (info.IsVisible != flag)
		{
			info.IsVisible = flag;
			if (dispatchEvent)
			{
				DispatchVisibleChangeEvent(info);
			}
		}
	}

	private void DispatchVisibleChangeEvent(MergeHeadStateInfo info)
	{
		EventSystem.Instance.Emit(EEventName.BattleUiMergeHeadStateVisibleChanged, info);
	}

	public void OnMonsterHealthChange(int id, float hpChange)
	{
		MergeHeadStateInfo valueOrDefault = InfoMap.GetValueOrDefault(id);
		if (valueOrDefault == null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "合并怪物血条更新血量时InfoId错误", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return;
		}
		valueOrDefault.TotalHp += hpChange;
		DispatchHealthChangeEvent(valueOrDefault);
	}

	private void DispatchHealthChangeEvent(MergeHeadStateInfo info)
	{
		EventSystem.Instance.Emit(EEventName.BattleUiMergeHeadStateHealthChanged, info);
	}
}
