using System;
using Aki.Protocol;

namespace CSharpScript.Game.Module.BattleUi;

public class TowerMergeHeadStateMonsterInfo
{
	public int MonsterInfoId;

	public long CreatureDataId;

	public EntityHandle? EntityHandle;

	public BaseAttributeComponent? AttributeComponent;

	public float Hp;

	public float HpMax;

	public bool AddListener()
	{
		if (AttributeComponent != null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "[Tower合并怪物血条]重复添加监听", new ReadOnlySpan<(string, object)>(("entityId", (object)EntityHandle.Id)));
			RemoveListener();
		}
		AttributeComponent = ((Entity)EntityHandle.Entity).GetComponent<BaseAttributeComponent>();
		if (AttributeComponent == null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "[Tower合并怪物血条]监听的实体不存在AttributeComponent", new ReadOnlySpan<(string, object)>(("entityId", (object)EntityHandle.Id)));
			return false;
		}
		AttributeComponent.AddListener((EAttributeType)3, OnHealthChanged);
		AttributeComponent.AddListener((EAttributeType)2, OnHealthMaxChanged);
		return true;
	}

	public void RemoveListener()
	{
		if (AttributeComponent != null)
		{
			AttributeComponent.RemoveListener((EAttributeType)3, OnHealthChanged);
			AttributeComponent.RemoveListener((EAttributeType)2, OnHealthMaxChanged);
			AttributeComponent = null;
		}
	}

	private void OnHealthChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		if (Hp != newValue)
		{
			Hp = newValue;
			BattleUiModel.Instance.TowerMergeHeadStateData.OnMonsterHpChanged(MonsterInfoId);
		}
	}

	private void OnHealthMaxChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		if (HpMax != newValue)
		{
			HpMax = newValue;
			BattleUiModel.Instance.TowerMergeHeadStateData.OnMonsterHpChanged(MonsterInfoId);
		}
	}
}
