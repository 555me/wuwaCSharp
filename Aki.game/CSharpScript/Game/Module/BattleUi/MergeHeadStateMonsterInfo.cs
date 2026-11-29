using System;
using Aki.Protocol;

namespace CSharpScript.Game.Module.BattleUi;

public class MergeHeadStateMonsterInfo
{
	public int Id;

	public int PbDataId;

	public EntityHandle? EntityHandle;

	public bool IsDead;

	public float BaseLife;

	public BaseAttributeComponent? AttributeComponent;

	public ITagTask? FightTagListenTask;

	public bool HasFightTag;

	public float Hp;

	public float HpMax;

	public bool AddListener()
	{
		if (FightTagListenTask != null || AttributeComponent != null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "合并怪物血条重复添加进战监听", new ReadOnlySpan<(string, object)>(("entityId", (object)EntityHandle.Id)));
			RemoveListener();
		}
		BaseTagComponent component = ((Entity)EntityHandle.Entity).GetComponent<BaseTagComponent>();
		if (component == null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "合并怪物血条监听的实体不存在tagComponent", new ReadOnlySpan<(string, object)>(("entityId", (object)EntityHandle.Id)));
			return false;
		}
		AttributeComponent = ((Entity)EntityHandle.Entity).GetComponent<BaseAttributeComponent>();
		if (AttributeComponent == null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "合并怪物血条监听的实体不存在AttributeComponent", new ReadOnlySpan<(string, object)>(("entityId", (object)EntityHandle.Id)));
			return false;
		}
		FightTagListenTask = component.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"], OnFightTagChanged);
		HasFightTag = component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"]);
		BaseAttributeComponent? attributeComponent = AttributeComponent;
		attributeComponent.AddListener((EAttributeType)3, OnHealthChanged);
		attributeComponent.AddListener((EAttributeType)2, OnHealthMaxChanged);
		return true;
	}

	public void RemoveListener()
	{
		if (FightTagListenTask != null)
		{
			FightTagListenTask.EndTask();
			FightTagListenTask = null;
		}
		if (AttributeComponent != null)
		{
			BaseAttributeComponent? attributeComponent = AttributeComponent;
			attributeComponent.RemoveListener((EAttributeType)3, OnHealthChanged);
			attributeComponent.RemoveListener((EAttributeType)2, OnHealthMaxChanged);
			AttributeComponent = null;
		}
	}

	private void OnFightTagChanged(int tagId, bool bTagExists)
	{
		if (HasFightTag != bTagExists)
		{
			HasFightTag = bTagExists;
			BattleUiModel.Instance.MergeHeadStateData.OnMonsterFightTagChange(Id, bTagExists);
		}
	}

	private void OnHealthChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		float hp = Hp;
		Hp = newValue;
		if (!(HpMax <= 0f))
		{
			float hpChange = (Hp - hp) / HpMax * BaseLife;
			BattleUiModel.Instance.MergeHeadStateData.OnMonsterHealthChange(Id, hpChange);
		}
	}

	private void OnHealthMaxChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		float hpMax = HpMax;
		HpMax = newValue;
		float num = 0f;
		if (hpMax > 0f)
		{
			num = Hp / hpMax;
		}
		float num2 = 0f;
		if (HpMax > 0f)
		{
			num2 = Hp / HpMax;
		}
		float hpChange = (num2 - num) * BaseLife;
		BattleUiModel.Instance.MergeHeadStateData.OnMonsterHealthChange(Id, hpChange);
	}
}
