using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class HeadIconEnergyBarBase : UiPanelBase
{
	public BattleUiRoleData? RoleData;

	protected Nullable Config;

	protected bool PlayIncreaseEffect;

	protected int VisibleState;

	protected HeadIconEnergyBarPercentMachine PercentMachine = new HeadIconEnergyBarPercentMachine();

	protected EAttributeType AttributeId;

	protected EAttributeType MaxAttributeId;

	protected BaseAttributeComponent? AttributeComponent;

	protected BaseTagComponent? TagComponent;

	protected Dictionary<int, ITagTask>? TagTaskMap;

	protected Dictionary<int, ITagTask>? TagCountTaskMap;

	protected BattleUiTweenAnimPlayer? TweenAnimPlayer;

	private readonly Dictionary<EAttributeType, Action<EAttributeType, float, float>> AttributeChangedCallbackMap = new Dictionary<EAttributeType, Action<EAttributeType, float, float>>();

	protected bool HasAttribute
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			return (int)AttributeId > 0;
		}
	}

	public void SetVisible(bool bVisible, int type = 0)
	{
		bool visible = GetVisible();
		VisibleState = VisibleStateUtil.SetVisible(VisibleState, bVisible, type);
		bool visible2 = GetVisible();
		if (visible != visible2 || GetActive() != visible2)
		{
			SetActive(bVisible);
		}
	}

	public bool GetVisible()
	{
		return VisibleStateUtil.GetVisible(VisibleState);
	}

	public void InitData(BattleUiRoleData roleData, HeadIconEnergyBar config)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		RoleData = roleData;
		Config = config;
		PlayIncreaseEffect = config.PlayIncreaseEffect;
		AttributeComponent = RoleData.AttributeComponent;
		TagComponent = RoleData.GameplayTagComponent;
		AttributeId = (EAttributeType)config.AttributeId;
		MaxAttributeId = CharacterAttributeTypes.attributeIdsWithMax.GetValueOrDefault(AttributeId, (EAttributeType)0);
		OnInitData();
	}

	protected virtual void OnInitData()
	{
	}

	public void InitByPath(UUIItem parentItem, string prefabPath)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		CreateByPathAsync(prefabPath, parentItem);
	}

	public void ChangeParent(UUIItem parentItem)
	{
		if (ParentUiItem != parentItem)
		{
			ParentUiItem = parentItem;
			GetOriginalItem().SetUIParent(parentItem, true);
		}
	}

	public virtual void Tick(float delta)
	{
		if (IsShowOrShowing && PercentMachine.Update(delta))
		{
			OnBarPercentChanged();
		}
	}

	protected override void OnStart()
	{
		base.OnStart();
		PercentMachine.Init(GetTargetAttributePercent(), 0f, 400f, TargetPercentChanged);
	}

	protected override void OnBeforeShow()
	{
		AddEvents();
		if (GetTargetAttributePercent() != PercentMachine.GetTargetPercent())
		{
			PercentMachine.SetTargetPercent(GetTargetAttributePercent());
			OnBarPercentChanged();
		}
	}

	protected void TargetPercentChanged(float newPercent, float oldPercent)
	{
		OnTargetPercentChanged();
	}

	protected override void OnBeforeHide()
	{
		RemoveEvents();
	}

	protected override void OnBeforeDestroy()
	{
		ClearAllAttributeChangedCallback();
		ClearAllTagListeners();
		ClearAllTweenAnim();
	}

	protected virtual void AddEvents()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (HasAttribute)
		{
			ListenForAttributeChanged(AttributeId, AttributeChanged);
			ListenForAttributeChanged(MaxAttributeId, MaxAttributeChanged);
		}
	}

	protected virtual void RemoveEvents()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		RemoveListenAttributeChanged(AttributeId, AttributeChanged);
		RemoveListenAttributeChanged(MaxAttributeId, MaxAttributeChanged);
	}

	private void AttributeChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		OnAttributeChanged();
	}

	private void MaxAttributeChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		OnMaxAttributeChanged();
	}

	protected virtual void OnAttributeChanged()
	{
		PercentMachine.SetTargetPercent(GetTargetAttributePercent());
		OnBarPercentChanged();
	}

	protected virtual void OnMaxAttributeChanged()
	{
		PercentMachine.SetTargetPercent(GetTargetAttributePercent());
		OnBarPercentChanged();
	}

	protected virtual void OnTargetPercentChanged()
	{
	}

	protected virtual void OnBarPercentChanged()
	{
	}

	protected float GetTargetAttributePercent()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (!HasAttribute)
		{
			return 0f;
		}
		double num = AttributeComponent.GetCurrentValue(AttributeId);
		double num2 = AttributeComponent.GetCurrentValue(MaxAttributeId);
		float result = 0f;
		if (num2 > 0.0)
		{
			result = (float)(num / num2);
		}
		return result;
	}

	protected void ListenForAttributeChanged(EAttributeType attributeId, Action<EAttributeType, float, float> onAttributeChanged)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		BaseAttributeComponent baseAttributeComponent = RoleData?.AttributeComponent;
		if (baseAttributeComponent != null)
		{
			baseAttributeComponent.AddListener(attributeId, onAttributeChanged);
			AttributeChangedCallbackMap[attributeId] = onAttributeChanged;
		}
	}

	protected void RemoveListenAttributeChanged(EAttributeType attributeId, Action<EAttributeType, float, float> onAttributeChanged)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		BaseAttributeComponent attributeComponent = AttributeComponent;
		if (attributeComponent != null)
		{
			attributeComponent.RemoveListener(attributeId, onAttributeChanged);
			AttributeChangedCallbackMap.Remove(attributeId);
		}
	}

	private void ClearAllAttributeChangedCallback()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		BaseAttributeComponent attributeComponent = AttributeComponent;
		if (attributeComponent == null)
		{
			return;
		}
		foreach (var (attrId, callback) in AttributeChangedCallbackMap)
		{
			attributeComponent.RemoveListener(attrId, callback);
		}
		AttributeChangedCallbackMap.Clear();
	}

	protected void ListenForTagAddOrRemoveChanged(int tagId, BaseTagComponent.TTagSwitchedCallback onTagChange)
	{
		BaseTagComponent tagComponent = TagComponent;
		if (tagComponent != null)
		{
			ITagTask value = tagComponent.ListenForTagAddOrRemove(tagId, onTagChange);
			if (TagTaskMap == null)
			{
				TagTaskMap = new Dictionary<int, ITagTask>();
			}
			TagTaskMap[tagId] = value;
		}
	}

	protected void RemoveListenTagAddOrRemove(int tagId)
	{
		Dictionary<int, ITagTask>? tagTaskMap = TagTaskMap;
		if (tagTaskMap != null && tagTaskMap.Remove(tagId, out ITagTask value))
		{
			value.EndTask();
		}
	}

	protected void ListenForTagCountChanged(int tagId, BaseTagComponent.TTagChangedCallback onTagCountChange)
	{
		BaseTagComponent tagComponent = TagComponent;
		if (tagComponent != null)
		{
			ITagTask value = tagComponent.ListenForTagAnyCountChanged(tagId, onTagCountChange);
			if (TagCountTaskMap == null)
			{
				TagCountTaskMap = new Dictionary<int, ITagTask>();
			}
			TagCountTaskMap[tagId] = value;
		}
	}

	protected void RemoveListenTagCountChanged(int tagId)
	{
		Dictionary<int, ITagTask>? tagCountTaskMap = TagCountTaskMap;
		if (tagCountTaskMap != null && tagCountTaskMap.Remove(tagId, out ITagTask value))
		{
			value.EndTask();
		}
	}

	private void ClearAllTagListeners()
	{
		if (TagTaskMap != null)
		{
			foreach (ITagTask value in TagTaskMap.Values)
			{
				value.EndTask();
			}
			TagTaskMap.Clear();
		}
		if (TagCountTaskMap == null)
		{
			return;
		}
		foreach (ITagTask value2 in TagCountTaskMap.Values)
		{
			value2.EndTask();
		}
		TagCountTaskMap.Clear();
	}

	protected void InitTweenAnim(int componentType)
	{
		if (TweenAnimPlayer == null)
		{
			TweenAnimPlayer = new BattleUiTweenAnimPlayer();
		}
		TweenAnimPlayer.InitTweenAnim(componentType, GetItem(componentType));
	}

	protected void PlayTweenAnim(int componentType)
	{
		TweenAnimPlayer?.PlayTweenAnim(componentType);
	}

	protected void StopTweenAnim(int componentType)
	{
		TweenAnimPlayer?.StopTweenAnim(componentType);
	}

	protected void ClearAllTweenAnim()
	{
		TweenAnimPlayer?.Clear();
	}
}
