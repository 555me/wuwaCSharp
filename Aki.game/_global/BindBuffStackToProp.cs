using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

public class BindBuffStackToProp(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	protected EPropSystemType PropSystem;

	protected int AttributeId;

	protected List<long> BuffIds = new List<long>();

	protected bool CleanBuffsOnRemoved = true;

	protected bool RefreshOnRevive = true;

	private bool ReviveListened;

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ == null || extraEffectParameters_.Length < 3)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)103, "BindBuffStackToProp 参数不足（至少需要 param0/param1/param2）", new ReadOnlySpan<(string, object)>(("buffId", (object)BuffId)));
			return;
		}
		PropSystem = (EPropSystemType)ParseIntOr(extraEffectParameters_, 0, 0);
		AttributeId = ParseIntOr(extraEffectParameters_, 1, 0);
		string[] array = ((extraEffectParameters_.Length > 2) ? (extraEffectParameters_[2] ?? "") : "").Split('#');
		BuffIds = new List<long>();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != "")
			{
				BuffIds.Add(long.Parse(array[i]));
			}
		}
		CleanBuffsOnRemoved = ParseIntOr(extraEffectParameters_, 3, 0) == 0;
		RefreshOnRevive = ParseIntOr(extraEffectParameters_, 4, 0) == 0;
	}

	private static int ParseIntOr(string[] baseParams, int index, int defaultValue)
	{
		if (index < baseParams.Length && !string.IsNullOrEmpty(baseParams[index]))
		{
			return int.Parse(baseParams[index]);
		}
		return defaultValue;
	}

	public override void OnCreated()
	{
		IBuffComponent? ownerBuffComponent = OwnerBuffComponent;
		if (ownerBuffComponent == null || !ownerBuffComponent.HasBuffAuthority() || BuffIds.Count == 0)
		{
			return;
		}
		if (PropSystem == EPropSystemType.Squad)
		{
			SquadPropComponent byEntity = SquadPropComponent.GetByEntity(OwnerEntity);
			if (byEntity == null)
			{
				Log.Instance.Warn((ELogModule)35, (ELogAuthor)103, "[BindBuffStackToProp] 小队属性组件缺失，未注册监听", new ReadOnlySpan<(string, object)>(("buffId", (object)BuffId)));
				return;
			}
			byEntity.AddListener((ESquadAttributeType)AttributeId, OnSquadAttributeChanged);
			AlignBuffs(byEntity.GetCurrentValue((ESquadAttributeType)AttributeId));
		}
		else
		{
			Entity? ownerEntity = OwnerEntity;
			BaseAttributeComponent baseAttributeComponent = ((ownerEntity != null) ? ownerEntity.CheckGetComponent<BaseAttributeComponent>() : null);
			if (baseAttributeComponent == null)
			{
				Log.Instance.Warn((ELogModule)35, (ELogAuthor)103, "[BindBuffStackToProp] 角色属性组件缺失，未注册监听", new ReadOnlySpan<(string, object)>(("buffId", (object)BuffId)));
				return;
			}
			baseAttributeComponent.AddListener((EAttributeType)AttributeId, OnCharacterAttributeChanged, "BindBuffStackToProp");
			AlignBuffs(baseAttributeComponent.GetCurrentValue((EAttributeType)AttributeId));
		}
		if (RefreshOnRevive && OwnerEntity != null)
		{
			BaseBuffComponent obj = OwnerBuffComponent as BaseBuffComponent;
			if (obj != null && obj.IsRoleBuffComponent())
			{
				EventSystem.Instance.AddWithTarget(OwnerEntity, EEventName.CharOnRevive, OnRevive);
				ReviveListened = true;
			}
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	public override void OnRemoved(bool bPremature)
	{
		IBuffComponent? ownerBuffComponent = OwnerBuffComponent;
		if (ownerBuffComponent != null && ownerBuffComponent.HasBuffAuthority() && BuffIds.Count != 0)
		{
			if (PropSystem == EPropSystemType.Squad)
			{
				SquadPropComponent.GetByEntity(OwnerEntity)?.RemoveListener((ESquadAttributeType)AttributeId, OnSquadAttributeChanged);
			}
			else
			{
				Entity? ownerEntity = OwnerEntity;
				((ownerEntity != null) ? ownerEntity.CheckGetComponent<BaseAttributeComponent>() : null)?.RemoveListener((EAttributeType)AttributeId, OnCharacterAttributeChanged);
			}
			if (ReviveListened && OwnerEntity != null)
			{
				EventSystem.Instance.RemoveWithTarget(OwnerEntity, EEventName.CharOnRevive, OnRevive);
				ReviveListened = false;
			}
			if (CleanBuffsOnRemoved)
			{
				AlignBuffs(0f);
			}
		}
	}

	private void OnSquadAttributeChanged(ESquadAttributeType attrId, float newValue, float oldValue)
	{
		AlignBuffs(newValue);
	}

	private void OnCharacterAttributeChanged(EAttributeType attrId, float newValue, float oldValue)
	{
		AlignBuffs(newValue);
	}

	private void OnRevive()
	{
		float? currentPropValue = GetCurrentPropValue();
		if (currentPropValue.HasValue)
		{
			AlignBuffs(currentPropValue.Value);
		}
	}

	protected float? GetCurrentPropValue()
	{
		switch (PropSystem)
		{
		case EPropSystemType.Squad:
			return SquadPropComponent.GetByEntity(OwnerEntity)?.GetCurrentValue((ESquadAttributeType)AttributeId);
		case EPropSystemType.Character:
		{
			Entity? ownerEntity = OwnerEntity;
			if (ownerEntity == null)
			{
				return null;
			}
			return ownerEntity.CheckGetComponent<BaseAttributeComponent>()?.GetCurrentValue((EAttributeType)AttributeId);
		}
		default:
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)103, "[BindBuffStackToProp] 未处理的属性系统类型", new ReadOnlySpan<(string, object)>(("propSystem", (object)PropSystem)));
			return null;
		}
	}

	protected void AlignBuffs(float propValue)
	{
		IBuffComponent ownerBuffComponent = OwnerBuffComponent;
		if (ownerBuffComponent == null || !ownerBuffComponent.HasBuffAuthority())
		{
			return;
		}
		int num = Math.Max(0, (int)Math.Floor(propValue));
		foreach (long buffId in BuffIds)
		{
			int? buffMaxStack = GetBuffMaxStack(buffId);
			int num2 = ((!buffMaxStack.HasValue) ? num : Math.Min(num, buffMaxStack.Value));
			BuffDefinition? buffDefinition = BuffController.Instance.GetBuffDefinition(buffId);
			int num3 = ((buffDefinition == null || buffDefinition.FormationPolicy != EBuffFormationPolicy.FormationBuff) ? null : (ownerBuffComponent as RoleBuffComponent)?.GetFormationBuffComp())?.GetFormationBuffTotalStackById(buffId) ?? ownerBuffComponent.GetBuffTotalStackById(buffId);
			if (num3 != num2)
			{
				if (num3 < num2)
				{
					AddStack(buffId, num2 - num3);
				}
				else
				{
					ownerBuffComponent.RemoveBuff(buffId, num3 - num2, "BindBuffStackToProp 对齐属性值减层");
				}
			}
		}
	}

	protected void AddStack(long buffId, int addCount)
	{
		IBuffComponent ownerBuffComponent = OwnerBuffComponent;
		if (ownerBuffComponent != null && addCount > 0)
		{
			ownerBuffComponent.AddIterativeBuff(buffId, Buff, addCount, isIterable: true, $"BindBuffStackToProp 对齐属性值补层（前置buffId={BuffId}）");
		}
	}

	protected int? GetBuffMaxStack(long buffId)
	{
		BuffDefinition buffDefinition = BuffController.Instance.GetBuffDefinition(buffId);
		if (buffDefinition == null || buffDefinition.StackLimitCount <= 0)
		{
			return null;
		}
		return buffDefinition.StackLimitCount;
	}

	public override string GetDebugEffectString()
	{
		string value = ((PropSystem == EPropSystemType.Squad) ? "小队共享属性" : "角色属性");
		string value2 = string.Join(",", BuffIds);
		return $"绑定buff层数到{value}[{AttributeId}] buffIds[{value2}] 移除时清理buff[{CleanBuffsOnRemoved}] 复活刷新[{RefreshOnRevive}]";
	}
}
