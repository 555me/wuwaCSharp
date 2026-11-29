using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.BattleUi;

public class BattleUiTowerMergeHeadStateData
{
	public TowerMergeHeadStateInfo? Info;

	private readonly Dictionary<long, TowerMergeHeadStateMonsterInfo> ListenMonsterAddMap = new Dictionary<long, TowerMergeHeadStateMonsterInfo>();

	private readonly Dictionary<int, TowerMergeHeadStateMonsterInfo> ListenMonsterRemoveMap = new Dictionary<int, TowerMergeHeadStateMonsterInfo>();

	public void Init()
	{
	}

	public void OnLeaveLevel()
	{
		Clear();
	}

	public void Clear()
	{
		if (Info != null)
		{
			foreach (TowerMergeHeadStateMonsterInfo value in Info.MonsterInfos.Values)
			{
				value.RemoveListener();
			}
			if (Info.IsVisible)
			{
				Info.IsVisible = false;
				EventSystem.Instance.Emit(EEventName.BattleUiTowerMergeHeadStateVisibleChanged, Info);
			}
		}
		Info = null;
		ListenMonsterAddMap.Clear();
		ListenMonsterRemoveMap.Clear();
	}

	public void UpdateTowerMonsterHpInfo(NewTowerMonsterHpInfoNotify notify)
	{
		UpdateProgress((IList<NewTowerMonsterHpInfo>)notify.MonsterHpInfos);
	}

	public void UpdateProgress(IList<NewTowerMonsterHpInfo> param)
	{
		if (param == null || param.Count <= 1)
		{
			Clear();
			return;
		}
		int waveConfigId = param[0].WaveConfigId;
		if (Info == null)
		{
			Info = new TowerMergeHeadStateInfo();
		}
		else if (Info.MainMonsterInfoId != waveConfigId)
		{
			Clear();
			Info = new TowerMergeHeadStateInfo();
		}
		Info.MainMonsterInfoId = waveConfigId;
		foreach (NewTowerMonsterHpInfo item in param)
		{
			if (!Info.MonsterInfos.TryGetValue(item.WaveConfigId, out TowerMergeHeadStateMonsterInfo value))
			{
				value = new TowerMergeHeadStateMonsterInfo
				{
					MonsterInfoId = item.WaveConfigId,
					CreatureDataId = item.IncId
				};
				value.Hp = ((value.CreatureDataId <= 0) ? 0 : MathUtils.Instance.LongToNumber(item.CurHp));
				value.HpMax = MathUtils.Instance.LongToNumber(item.MaxHp);
				Info.MonsterInfos[value.MonsterInfoId] = value;
				TryAttachListener(value);
			}
			else if (value.CreatureDataId != item.IncId)
			{
				value.RemoveListener();
				ListenMonsterAddMap.Remove(value.CreatureDataId);
				if (value.EntityHandle != null && value.EntityHandle.Id != 0)
				{
					ListenMonsterRemoveMap.Remove(value.EntityHandle.Id);
				}
				value.EntityHandle = null;
				value.CreatureDataId = item.IncId;
				value.Hp = ((value.CreatureDataId <= 0) ? 0 : MathUtils.Instance.LongToNumber(item.CurHp));
				value.HpMax = MathUtils.Instance.LongToNumber(item.MaxHp);
				TryAttachListener(value);
			}
			else if (value.AttributeComponent != null)
			{
				value.Hp = value.AttributeComponent.GetCurrentValue((EAttributeType)3);
				value.HpMax = value.AttributeComponent.GetCurrentValue((EAttributeType)2);
			}
			else
			{
				value.Hp = ((value.CreatureDataId <= 0) ? 0 : MathUtils.Instance.LongToNumber(item.CurHp));
				value.HpMax = MathUtils.Instance.LongToNumber(item.MaxHp);
			}
		}
		ReCalcTotalHp();
		DispatchHpChanged();
	}

	public void OnAddEntity(EntityHandle handle)
	{
		if (ListenMonsterAddMap.Count <= 0)
		{
			return;
		}
		long creatureDataId = CreatureModel.Instance.GetCreatureDataId(handle.Id);
		if (!ListenMonsterAddMap.TryGetValue(creatureDataId, out TowerMergeHeadStateMonsterInfo value))
		{
			return;
		}
		ListenMonsterAddMap.Remove(creatureDataId);
		value.EntityHandle = handle;
		AttachMonsterListener(value);
		if (value.AttributeComponent != null)
		{
			float currentValue = value.AttributeComponent.GetCurrentValue((EAttributeType)3);
			float currentValue2 = value.AttributeComponent.GetCurrentValue((EAttributeType)2);
			bool num = currentValue != value.Hp || currentValue2 != value.HpMax;
			value.Hp = currentValue;
			value.HpMax = currentValue2;
			if (num)
			{
				ReCalcTotalHp();
				DispatchHpChanged();
			}
		}
	}

	public void OnRemoveEntity(EntityHandle handle)
	{
		if (ListenMonsterRemoveMap.Count > 0 && ListenMonsterRemoveMap.TryGetValue(handle.Id, out TowerMergeHeadStateMonsterInfo value))
		{
			ListenMonsterRemoveMap.Remove(handle.Id);
			value.RemoveListener();
			value.EntityHandle = null;
			if (value.Hp > 0f)
			{
				ListenMonsterAddMap[value.CreatureDataId] = value;
			}
		}
	}

	public void OnMonsterHpChanged(int monsterInfoId)
	{
		if (Info != null)
		{
			if (!Info.MonsterInfos.TryGetValue(monsterInfoId, out TowerMergeHeadStateMonsterInfo _))
			{
				Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "[Tower合并怪物血条]更新血量时MonsterInfoId错误", new ReadOnlySpan<(string, object)>(("monsterInfoId", (object)monsterInfoId)));
				return;
			}
			ReCalcTotalHp();
			DispatchHpChanged();
		}
	}

	private void TryAttachListener(TowerMergeHeadStateMonsterInfo monsterInfo)
	{
		if (monsterInfo.CreatureDataId <= 0)
		{
			return;
		}
		EntityHandle entity = CreatureModel.Instance.GetEntity(monsterInfo.CreatureDataId);
		if (entity != null && entity.Valid)
		{
			monsterInfo.EntityHandle = entity;
			AttachMonsterListener(monsterInfo);
			if (monsterInfo.AttributeComponent != null)
			{
				monsterInfo.Hp = monsterInfo.AttributeComponent.GetCurrentValue((EAttributeType)3);
				monsterInfo.HpMax = monsterInfo.AttributeComponent.GetCurrentValue((EAttributeType)2);
			}
		}
		else if (monsterInfo.Hp > 0f)
		{
			ListenMonsterAddMap[monsterInfo.CreatureDataId] = monsterInfo;
		}
	}

	private void AttachMonsterListener(TowerMergeHeadStateMonsterInfo monsterInfo)
	{
		if (monsterInfo.AddListener())
		{
			ListenMonsterRemoveMap[monsterInfo.EntityHandle.Id] = monsterInfo;
		}
	}

	private void ReCalcTotalHp()
	{
		if (Info == null)
		{
			return;
		}
		float num = 0f;
		float num2 = 0f;
		foreach (TowerMergeHeadStateMonsterInfo value in Info.MonsterInfos.Values)
		{
			num += value.Hp;
			num2 += value.HpMax;
		}
		bool flag = num > 0f;
		Info.TotalHp = num;
		Info.TotalHpMax = num2;
		if (Info.IsVisible != flag)
		{
			Info.IsVisible = flag;
			EventSystem.Instance.Emit(EEventName.BattleUiTowerMergeHeadStateVisibleChanged, Info);
		}
		if (!flag)
		{
			Clear();
		}
	}

	private void DispatchHpChanged()
	{
		if (Info != null)
		{
			EventSystem.Instance.Emit(EEventName.BattleUiTowerMergeHeadStateMonsterHpChanged, Info);
		}
	}
}
