using System;
using Aki.Protocol;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class MonsterNpcAttackHeadStateData : HeadStateData
{
	private ITagTask? SlowChargeListenTask;

	private ITagTask? FastChargeListenTask;

	private ITagTask? AttackReadyListenTask;

	private ITagTask? AttackBeginListenTask;

	private ITagTask? AttackEndListenTask;

	private ITagTask? AttackBrokenListenTask;

	private Action<EAttributeType, float, float>? OnSpecialEnergy4ChangedCallback;

	private Action<int, bool>? OnSlowChargeStateChangedCallback;

	private Action<int, bool>? OnFastChargeStateChangedCallback;

	private Action<int, bool>? OnAttackReadyStateChangedCallback;

	private Action<int, bool>? OnAttackBeginStateChangedCallback;

	private Action<int, bool>? OnAttackEndStateChangedCallback;

	private Action<int, bool>? OnAttackBrokenStateChangedCallback;

	public override void UnBindAllCallback()
	{
		base.UnBindAllCallback();
		OnSpecialEnergy4ChangedCallback = null;
		OnSlowChargeStateChangedCallback = null;
		OnFastChargeStateChangedCallback = null;
		OnAttackReadyStateChangedCallback = null;
		OnAttackBeginStateChangedCallback = null;
		OnAttackEndStateChangedCallback = null;
		OnAttackBrokenStateChangedCallback = null;
	}

	protected override void AddEntityEvents()
	{
		base.AddEntityEvents();
		Entity? entity = Entity;
		BaseAttributeComponent baseAttributeComponent = ((entity != null) ? entity.GetComponent<BaseAttributeComponent>() : null);
		if (baseAttributeComponent != null && ((EntityComponent)baseAttributeComponent).Valid)
		{
			baseAttributeComponent.AddListener((EAttributeType)68, OnSpecialEnergy4Changed, "SpecialEnergy4.MonsterNpcAttackHeadState");
			baseAttributeComponent.AddListener((EAttributeType)67, OnSpecialEnergy4Changed, "SpecialEnergy4Max.HeadState");
		}
		Entity? entity2 = Entity;
		BaseTagComponent baseTagComponent = ((entity2 != null) ? entity2.GetComponent<BaseTagComponent>() : null);
		if (baseTagComponent != null && ((EntityComponent)baseTagComponent).Valid)
		{
			SlowChargeListenTask = baseTagComponent.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["怪物.角色怪.未出手状态_慢充"], OnSlowChargeStateChanged);
			FastChargeListenTask = baseTagComponent.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["怪物.角色怪.未出手状态_快充"], OnFastChargeStateChanged);
			AttackReadyListenTask = baseTagComponent.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["怪物.角色怪.准备状态"], OnAttackReadyStateChanged);
			AttackBeginListenTask = baseTagComponent.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["怪物.角色怪.出手状态"], OnAttackBeginStateChanged);
			AttackEndListenTask = baseTagComponent.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["怪物.角色怪.出手状态退出_弱"], OnAttackEndStateChanged);
			AttackBrokenListenTask = baseTagComponent.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["怪物.角色怪.出手状态退出_强"], OnAttackBrokenStateChanged);
		}
	}

	protected override void RemoveEntityEvents()
	{
		base.RemoveEntityEvents();
		Entity? entity = Entity;
		BaseAttributeComponent baseAttributeComponent = ((entity != null) ? entity.GetComponent<BaseAttributeComponent>() : null);
		if (baseAttributeComponent != null && ((EntityComponent)baseAttributeComponent).Valid)
		{
			baseAttributeComponent.RemoveListener((EAttributeType)68, OnSpecialEnergy4Changed);
			baseAttributeComponent.RemoveListener((EAttributeType)67, OnSpecialEnergy4Changed);
		}
		FastChargeListenTask?.EndTask();
		FastChargeListenTask = null;
		SlowChargeListenTask?.EndTask();
		SlowChargeListenTask = null;
		AttackReadyListenTask?.EndTask();
		AttackReadyListenTask = null;
		AttackBeginListenTask?.EndTask();
		AttackBeginListenTask = null;
		AttackEndListenTask?.EndTask();
		AttackEndListenTask = null;
		AttackBrokenListenTask?.EndTask();
		AttackBrokenListenTask = null;
	}

	public void BindOnSpecialEnergy4Changed(Action<EAttributeType, float, float> callback)
	{
		OnSpecialEnergy4ChangedCallback = callback;
	}

	public void BindOnSlowChargeStateChanged(Action<int, bool> callback)
	{
		OnSlowChargeStateChangedCallback = callback;
	}

	public void BindOnFastChargeStateChanged(Action<int, bool> callback)
	{
		OnFastChargeStateChangedCallback = callback;
	}

	public void BindOnAttackReadyStateChanged(Action<int, bool> callback)
	{
		OnAttackReadyStateChangedCallback = callback;
	}

	public void BindOnAttackBeginStateChanged(Action<int, bool> callback)
	{
		OnAttackBeginStateChangedCallback = callback;
	}

	public void BindOnAttackEndStateChanged(Action<int, bool> callback)
	{
		OnAttackEndStateChangedCallback = callback;
	}

	public void BindOnAttackBrokenStateChanged(Action<int, bool> callback)
	{
		OnAttackBrokenStateChangedCallback = callback;
	}

	private void OnSpecialEnergy4Changed(EAttributeType attributeId, float newValue, float oldValue)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		OnSpecialEnergy4ChangedCallback?.Invoke(attributeId, newValue, oldValue);
	}

	private void OnSlowChargeStateChanged(int tagId, bool bTagExists)
	{
		OnSlowChargeStateChangedCallback?.Invoke(tagId, bTagExists);
	}

	private void OnFastChargeStateChanged(int tagId, bool bTagExists)
	{
		OnFastChargeStateChangedCallback?.Invoke(tagId, bTagExists);
	}

	private void OnAttackReadyStateChanged(int tagId, bool bTagExists)
	{
		OnAttackReadyStateChangedCallback?.Invoke(tagId, bTagExists);
	}

	private void OnAttackBeginStateChanged(int tagId, bool bTagExists)
	{
		OnAttackBeginStateChangedCallback?.Invoke(tagId, bTagExists);
	}

	private void OnAttackEndStateChanged(int tagId, bool bTagExists)
	{
		OnAttackEndStateChangedCallback?.Invoke(tagId, bTagExists);
	}

	private void OnAttackBrokenStateChanged(int tagId, bool bTagExists)
	{
		OnAttackBrokenStateChangedCallback?.Invoke(tagId, bTagExists);
	}
}
