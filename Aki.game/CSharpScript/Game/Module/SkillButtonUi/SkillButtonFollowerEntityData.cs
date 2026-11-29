using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.Module.SkillButtonUi.Custom;

namespace CSharpScript.Game.Module.SkillButtonUi;

public class SkillButtonFollowerEntityData : SkillButtonEntityDataBase
{
	public bool IsEnable;

	public int PbDataId;

	public IReadOnlyList<SkillFollowerButton>? SkillButtonConfigList;

	public SkillButtonMapping<int>? NotOccupyTagSkillButtonMapping = new SkillButtonMapping<int>();

	private TimerHandle? NextTickTimerId;

	private bool SkillButtonDataRefresh;

	private ESkillButtonRefreshReason SkillButtonDataRefreshReason = ESkillButtonRefreshReason.None;

	public void Init(EntityHandle entityHandle, bool bEnable)
	{
		EntityHandle = entityHandle;
		WorldEntity entity = entityHandle.Entity;
		IsCurEntity = bEnable;
		IsEnable = bEnable;
		CreatureDataComponent component = ((Entity)entity).GetComponent<CreatureDataComponent>();
		PbDataId = component.GetPbDataId();
		AttributeComponent = ((Entity)entity).GetComponent<BaseAttributeComponent>();
		GameplayTagComponent = ((Entity)entity).GetComponent<BaseTagComponent>();
		SkillComponent = ((Entity)entity).GetComponent<CharacterSkillComponent>();
		SkillButtonConfig instance = SkillButtonConfig.Instance;
		SkillButtonConfigList = instance.GetAllSkillFollowerButtonConfig(PbDataId);
		NewAllSkillButtonData();
		AddEntityEvents();
		if (IsEnable)
		{
			RefreshAllSkillButton();
		}
	}

	public void SetEnable(bool bEnable)
	{
		IsEnable = bEnable;
		IsCurEntity = bEnable;
		RefreshAllSkillButton();
	}

	public void RefreshAllSkillButton()
	{
		if (SkillButtonDataMap == null)
		{
			return;
		}
		EnableNextTick();
		foreach (SkillButtonData value in SkillButtonDataMap.Values)
		{
			SkillIdChanged.Add(value);
		}
	}

	public override void Clear()
	{
		base.Clear();
		ClearAllEvent();
		NotOccupyTagSkillButtonMapping = null;
		EntityHandle = null;
		PbDataId = 0;
		AttributeComponent = null;
		GameplayTagComponent = null;
		SkillComponent = null;
		SkillButtonConfigList = null;
	}

	private void NewAllSkillButtonData()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (PbDataId <= 0)
		{
			return;
		}
		IReadOnlyList<SkillFollowerButton> skillButtonConfigList = SkillButtonConfigList;
		if (skillButtonConfigList == null)
		{
			return;
		}
		foreach (SkillFollowerButton item in skillButtonConfigList)
		{
			SkillFollowerButton current = item;
			int buttonType = current.ButtonType;
			SkillButtonData skillButtonData = new SkillButtonData();
			SkillButtonDataMap[buttonType] = skillButtonData;
			InitSkillButtonData(skillButtonData, current);
		}
	}

	private void InitSkillButtonData(SkillButtonData skillButtonData, SkillFollowerButton config)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		skillButtonData.Refresh(EntityHandle, OneOf<SkillButton, SkillCommonButton, SkillFollowerButton, SkillVehicleButton>.op_Implicit(config), ESkillButtonConfigType.Follower);
		AttributeIdSkillButtonMapping.AddSingle(skillButtonData.AttributeId, skillButtonData);
		AttributeIdSkillButtonMapping.AddSingle(skillButtonData.MaxAttributeId, skillButtonData);
		foreach (int key in skillButtonData.AttributeIdTagMap.Keys)
		{
			AttributeIdTagSkillButtonMapping.AddSingle(key, skillButtonData);
		}
		DisableTagSkillButtonMapping.Add(skillButtonData.GetDisableTagIds(), skillButtonData);
		DisableSkillIdTagSkillButtonMapping.Add(skillButtonData.GetDisableSkillIdTagIds().Keys, skillButtonData);
		NotOccupyTagSkillButtonMapping.Add(skillButtonData.GetNotOccupyTagIds(), skillButtonData);
		DynamicEffectTagSkillButtonMapping.Add(skillButtonData.DynamicEffectTagIdMap.Keys, skillButtonData);
		SkillIconTagSkillButtonMapping.Add(skillButtonData.SkillIconTagIds, skillButtonData);
		foreach (int key2 in skillButtonData.SkillIdTagMap.Keys)
		{
			SkillIdTagSkillButtonMapping.AddSingle(key2, skillButtonData);
		}
		foreach (SkillButtonCustomHandleBase customHandle in skillButtonData.CustomHandleList)
		{
			if (customHandle.TagIds.Count > 0)
			{
				CustomHandleSkillButtonMapping.Add(customHandle.TagIds, skillButtonData);
			}
		}
	}

	private void AddEntityEvents()
	{
		ListenEntityTag();
		ListenEntityAttribute();
	}

	private void ListenEntityTag()
	{
		if (PbDataId <= 0)
		{
			return;
		}
		foreach (SkillButtonData value in SkillButtonDataMap.Values)
		{
			if (value.GetEntityHandle() == null)
			{
				continue;
			}
			foreach (int key in value.AttributeIdTagMap.Keys)
			{
				ListenForTagSignificantChangedWithTag(key, OnAttributeIdTagChanged);
			}
			foreach (int disableTagId in value.GetDisableTagIds())
			{
				ListenForTagSignificantChangedWithTag(disableTagId, OnDisableTagChanged);
			}
			foreach (int key2 in value.GetDisableSkillIdTagIds().Keys)
			{
				ListenForTagSignificantChangedWithTag(key2, OnDisableSkillIdTagChanged);
			}
			foreach (int notOccupyTagId in value.GetNotOccupyTagIds())
			{
				ListenForTagSignificantChangedWithTag(notOccupyTagId, OnNotOccupyTagChanged);
			}
			foreach (int key3 in value.SkillIdTagMap.Keys)
			{
				ListenForTagSignificantChangedWithTag(key3, OnSkillTagChanged);
			}
			int[] skillIconTagIds = value.SkillIconTagIds;
			foreach (int tag in skillIconTagIds)
			{
				ListenForTagSignificantChangedWithTag(tag, OnSkillIconTagChanged);
			}
			foreach (int key4 in value.DynamicEffectTagIdMap.Keys)
			{
				ListenForTagSignificantChangedWithTag(key4, OnDynamicEffectTagChanged);
			}
			foreach (SkillButtonCustomHandleBase customHandle in value.CustomHandleList)
			{
				foreach (int tagId in customHandle.TagIds)
				{
					ListenForTagAnyCountChanged(tagId, OnCustomTagCountChanged);
				}
			}
		}
	}

	private void ListenEntityAttribute()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		foreach (SkillButtonData value in SkillButtonDataMap.Values)
		{
			if (value.GetEntityHandle() != null)
			{
				EAttributeType attributeId = value.AttributeId;
				EAttributeType maxAttributeId = value.MaxAttributeId;
				if ((int)attributeId > 0 && (int)maxAttributeId > 0)
				{
					ListenForAttributeChanged(attributeId, OnAttributeChanged);
					ListenForAttributeChanged(maxAttributeId, OnAttributeChanged);
				}
			}
		}
	}

	protected override void EnableNextTick()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		if (NextTickTimerId == null)
		{
			NextTickTimerId = TimerSystem.Instance.Next((TTimerAction)NextTick, SkillButtonEntityDataBase.NextTickStat, (string)null);
		}
	}

	private void ClearNextTick()
	{
		if (NextTickTimerId != null)
		{
			if (TimerSystem.Instance.Has(NextTickTimerId))
			{
				TimerSystem.Instance.Remove(NextTickTimerId);
			}
			NextTickTimerId = null;
			EnableChanged.Clear();
			VisibleChanged.Clear();
			SkillIdChanged.Clear();
			SkillIconChanged.Clear();
			DynamicEffectChanged.Clear();
			SkillCdChanged.Clear();
			AttributeChanged.Clear();
		}
	}

	private void NextTick(float _)
	{
		NextTickTimerId = null;
		foreach (SkillButtonData item in EnableChanged)
		{
			EventSystem.Instance.Emit(EEventName.OnSkillButtonEnableRefresh, item.GetButtonType(), -1);
		}
		EnableChanged.Clear();
		foreach (SkillButtonData item2 in VisibleChanged)
		{
			EventSystem.Instance.Emit(EEventName.OnSkillButtonVisibleRefresh, item2.GetButtonType());
		}
		VisibleChanged.Clear();
		foreach (SkillButtonData item3 in SkillIdChanged)
		{
			EventSystem.Instance.Emit(EEventName.OnSkillButtonSkillIdRefresh, item3.GetButtonType());
		}
		SkillIdChanged.Clear();
		foreach (SkillButtonData item4 in SkillIconChanged)
		{
			EventSystem.Instance.Emit(EEventName.OnSkillButtonIconPathRefresh, item4.GetButtonType());
		}
		SkillIconChanged.Clear();
		foreach (SkillButtonData item5 in DynamicEffectChanged)
		{
			EventSystem.Instance.Emit(EEventName.OnSkillButtonDynamicEffectRefresh, item5.GetButtonType());
		}
		DynamicEffectChanged.Clear();
		foreach (var (skillButtonData, p, p2) in CustomHdChanged)
		{
			EventSystem.Instance.Emit(EEventName.OnSkillButtonCustomRefresh, skillButtonData.GetButtonType(), p, p2);
		}
		CustomHdChanged.Clear();
		foreach (SkillButtonData item6 in SkillCdChanged)
		{
			EventSystem.Instance.Emit(EEventName.OnSkillButtonCdRefresh, item6.GetButtonType());
		}
		SkillCdChanged.Clear();
		foreach (SkillButtonData item7 in AttributeChanged)
		{
			EventSystem.Instance.Emit(EEventName.OnSkillButtonAttributeRefresh, item7.GetButtonType());
		}
		AttributeChanged.Clear();
		if (SkillButtonDataRefresh)
		{
			EventSystem.Instance.Emit(EEventName.OnSkillButtonDataRefresh, SkillButtonDataRefreshReason);
			SkillButtonDataRefresh = false;
		}
	}

	public void RefreshSkillButtonData(ESkillButtonRefreshReason refreshReason)
	{
		if (SkillButtonDataRefresh)
		{
			if (refreshReason < SkillButtonDataRefreshReason)
			{
				SkillButtonDataRefreshReason = refreshReason;
			}
		}
		else
		{
			SkillButtonDataRefresh = true;
			SkillButtonDataRefreshReason = refreshReason;
			EnableNextTick();
		}
	}

	private void OnAttributeIdTagChanged(int tagId, bool tagExist)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Invalid comparison between Unknown and I4
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		HashSet<SkillButtonData> hashSet = AttributeIdTagSkillButtonMapping.Get(tagId);
		if (hashSet == null)
		{
			return;
		}
		foreach (SkillButtonData item in hashSet)
		{
			EAttributeType attributeId = item.AttributeId;
			EAttributeType maxAttributeId = item.MaxAttributeId;
			item.RefreshAttributeId();
			EAttributeType attributeId2 = item.AttributeId;
			EAttributeType maxAttributeId2 = item.MaxAttributeId;
			if (attributeId == attributeId2 && maxAttributeId == maxAttributeId2)
			{
				continue;
			}
			item.RefreshFrameSpriteColor();
			AttributeIdSkillButtonMapping.RemoveSingle(attributeId, item);
			AttributeIdSkillButtonMapping.RemoveSingle(maxAttributeId, item);
			if ((int)attributeId2 > 0)
			{
				AttributeIdSkillButtonMapping.AddSingle(attributeId2, item);
				AttributeIdSkillButtonMapping.AddSingle(maxAttributeId2, item);
				if (!AttributeChangedCallbackMap.ContainsKey(attributeId2))
				{
					ListenForAttributeChanged(attributeId2, OnAttributeChanged);
				}
				if (!AttributeChangedCallbackMap.ContainsKey(maxAttributeId2))
				{
					ListenForAttributeChanged(maxAttributeId2, OnAttributeChanged);
				}
			}
			bool flag = item.IsEnable();
			item.RefreshIsEnable();
			AttributeChanged.Add(item);
			bool flag2 = item.IsEnable();
			if (flag != flag2)
			{
				EnableChanged.Add(item);
			}
			EnableNextTick();
		}
	}

	private void OnDisableTagChanged(int tagId, bool tagExist)
	{
		HashSet<SkillButtonData> skillButtonDataByDisableTag = GetSkillButtonDataByDisableTag(tagId);
		if (skillButtonDataByDisableTag == null)
		{
			return;
		}
		foreach (SkillButtonData item in skillButtonDataByDisableTag)
		{
			bool flag = false;
			bool flag2 = item.IsEnable();
			if (flag2 == tagExist)
			{
				if (tagExist)
				{
					item.SetEnable(bEnable: false, ESkillButtonDisableReason.DisableTag);
					flag = true;
				}
				else
				{
					item.RefreshIsEnable();
					flag = item.IsEnable() != flag2;
				}
				if (IsEnable & flag)
				{
					EnableChanged.Add(item);
					EnableNextTick();
				}
			}
		}
	}

	private void OnDisableSkillIdTagChanged(int tagId, bool tagExist)
	{
		HashSet<SkillButtonData> skillButtonDataByDisableSkillIdTag = GetSkillButtonDataByDisableSkillIdTag(tagId);
		if (skillButtonDataByDisableSkillIdTag == null)
		{
			return;
		}
		foreach (SkillButtonData item in skillButtonDataByDisableSkillIdTag)
		{
			bool flag = false;
			bool flag2 = item.IsEnable();
			if (flag2 != tagExist)
			{
				continue;
			}
			if (tagExist)
			{
				int? num = item.GetSkillId();
				if (num.HasValue && num != 0 && item.GetDisableSkillIdTagIds().TryGetValue(tagId, out HashSet<int> value) && value.Contains(num.Value))
				{
					item.SetEnable(bEnable: false, ESkillButtonDisableReason.DisableSkillIdTag);
					flag = true;
				}
			}
			else
			{
				item.RefreshIsEnable();
				flag = item.IsEnable() != flag2;
			}
			if (IsEnable & flag)
			{
				EnableChanged.Add(item);
				EnableNextTick();
			}
		}
	}

	private void OnNotOccupyTagChanged(int tagId, bool tagExist)
	{
		HashSet<SkillButtonData> hashSet = NotOccupyTagSkillButtonMapping.Get(tagId);
		if (hashSet == null)
		{
			return;
		}
		foreach (SkillButtonData item in hashSet)
		{
			bool flag = false;
			bool flag2 = item.IsOccupy();
			if (flag2 == tagExist)
			{
				if (tagExist)
				{
					item.SetNotOccupy();
					flag = true;
				}
				else
				{
					item.RefreshIsOccupy();
					flag = item.IsOccupy() != flag2;
				}
				if (flag)
				{
					SkillIdChanged.Add(item);
					EnableNextTick();
				}
			}
		}
	}

	private void OnSkillTagChanged(int tagId, bool tagExist)
	{
		HashSet<SkillButtonData> skillButtonDataBySkillIdTag = GetSkillButtonDataBySkillIdTag(tagId);
		if (skillButtonDataBySkillIdTag == null)
		{
			return;
		}
		foreach (SkillButtonData item in skillButtonDataBySkillIdTag)
		{
			int? num = item.GetSkillId();
			if (tagExist)
			{
				item.RefreshSkillIdByTag(tagId);
			}
			else
			{
				item.RefreshSkillId();
			}
			if (num != new int?(item.GetSkillId()))
			{
				item.RefreshSkillTexturePath();
				item.RefreshIsEnable();
				if (IsEnable)
				{
					SkillIdChanged.Add(item);
					EnableNextTick();
				}
			}
		}
	}

	private void OnSkillIconTagChanged(int tagId, bool tagExist)
	{
		HashSet<SkillButtonData> skillButtonDataBySkillIconTag = GetSkillButtonDataBySkillIconTag(tagId);
		if (skillButtonDataBySkillIconTag == null)
		{
			return;
		}
		foreach (SkillButtonData item in skillButtonDataBySkillIconTag)
		{
			string skillTexturePath = item.GetSkillTexturePath();
			if (tagExist)
			{
				item.RefreshSkillTexturePathBySkillIconTag(tagId);
			}
			else
			{
				item.RefreshSkillTexturePath();
			}
			if (IsEnable)
			{
				string skillTexturePath2 = item.GetSkillTexturePath();
				if (skillTexturePath != skillTexturePath2)
				{
					SkillIconChanged.Add(item);
					EnableNextTick();
				}
			}
		}
	}

	private void OnDynamicEffectTagChanged(int tagId, bool tagExist)
	{
		HashSet<SkillButtonData> skillButtonDataByDynamicEffectTag = GetSkillButtonDataByDynamicEffectTag(tagId);
		if (skillButtonDataByDynamicEffectTag == null)
		{
			return;
		}
		foreach (SkillButtonData item in skillButtonDataByDynamicEffectTag)
		{
			item.RefreshDynamicEffect();
			if (IsEnable)
			{
				DynamicEffectChanged.Add(item);
				EnableNextTick();
			}
		}
	}

	private void OnCustomTagCountChanged(int count, int tagId, int exactTagId, int oldCount)
	{
		HashSet<SkillButtonData> hashSet = CustomHandleSkillButtonMapping?.Get(tagId);
		if (hashSet == null)
		{
			return;
		}
		foreach (SkillButtonData item in hashSet)
		{
			foreach (SkillButtonCustomHandleBase customHandle in item.CustomHandleList)
			{
				customHandle.RefreshByTagChanged();
				CheckCustomHdModify(customHandle, item);
			}
		}
	}

	private void OnAttributeChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		RefreshSkillButtonEnableByAttributeId(attributeId);
		HashSet<SkillButtonData> skillButtonDataByAttributeId = GetSkillButtonDataByAttributeId(attributeId);
		if (skillButtonDataByAttributeId == null)
		{
			return;
		}
		foreach (SkillButtonData item in skillButtonDataByAttributeId)
		{
			AttributeChanged.Add(item);
		}
		EnableNextTick();
	}

	public void RefreshSkillButtonEnableByAttributeId(EAttributeType attributeId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		HashSet<SkillButtonData> skillButtonDataByAttributeId = GetSkillButtonDataByAttributeId(attributeId);
		if (skillButtonDataByAttributeId == null)
		{
			return;
		}
		foreach (SkillButtonData item in skillButtonDataByAttributeId)
		{
			bool flag = item.IsEnable();
			item.RefreshIsEnable();
			bool flag2 = item.IsEnable();
			if (flag != flag2)
			{
				EnableChanged.Add(item);
				EnableNextTick();
			}
		}
	}

	public void RefreshEnableByInputEvent(EInputAction inputAction, bool enable)
	{
		foreach (SkillButtonData value in SkillButtonDataMap.Values)
		{
			if (value.GetActionType() != inputAction)
			{
				continue;
			}
			bool flag = value.IsEnable();
			value.RefreshIsEnable();
			if (IsEnable)
			{
				bool flag2 = value.IsEnable();
				if (flag != flag2)
				{
					EnableChanged.Add(value);
					EnableNextTick();
				}
			}
		}
	}

	public void RefreshVisibleByInputEvent(EInputAction inputAction, bool visible)
	{
		foreach (SkillButtonData value in SkillButtonDataMap.Values)
		{
			if (value.GetActionType() != inputAction)
			{
				continue;
			}
			bool flag = value.IsVisible();
			if (!visible)
			{
				value.SetInvisible();
			}
			else
			{
				value.RefreshIsVisible();
			}
			if (IsEnable)
			{
				bool flag2 = value.IsVisible();
				if (flag != flag2)
				{
					VisibleChanged.Add(value);
					EnableNextTick();
				}
			}
		}
	}

	public void RefreshEnableByButtonType(ESkillButtonType buttonType)
	{
		SkillButtonData skillButtonDataByButton = GetSkillButtonDataByButton(buttonType);
		if (skillButtonDataByButton == null)
		{
			return;
		}
		bool flag = skillButtonDataByButton.IsEnable();
		skillButtonDataByButton.RefreshIsEnable();
		if (IsEnable)
		{
			bool flag2 = skillButtonDataByButton.IsEnable();
			if (flag != flag2)
			{
				EnableChanged.Add(skillButtonDataByButton);
				EnableNextTick();
			}
		}
	}

	public void RefreshVisibleByButtonType(ESkillButtonType buttonType)
	{
		SkillButtonData skillButtonDataByButton = GetSkillButtonDataByButton(buttonType);
		if (skillButtonDataByButton == null)
		{
			return;
		}
		bool flag = skillButtonDataByButton.IsVisible();
		skillButtonDataByButton.RefreshIsVisible();
		if (IsEnable)
		{
			bool flag2 = skillButtonDataByButton.IsVisible();
			if (flag != flag2)
			{
				VisibleChanged.Add(skillButtonDataByButton);
				EnableNextTick();
			}
		}
	}

	public void RefreshSkillTexturePath(ESkillButtonType buttonType)
	{
		SkillButtonData skillButtonDataByButton = GetSkillButtonDataByButton(buttonType);
		if (skillButtonDataByButton != null)
		{
			string skillTexturePath = skillButtonDataByButton.GetSkillTexturePath();
			skillButtonDataByButton.RefreshSkillTexturePath();
			if (IsEnable && skillTexturePath != skillButtonDataByButton.GetSkillTexturePath())
			{
				SkillIconChanged.Add(skillButtonDataByButton);
				EnableNextTick();
			}
		}
	}

	public void RefreshSkillCd(int skillId)
	{
		foreach (SkillButtonData value in SkillButtonDataMap.Values)
		{
			if (value.GetSkillId() == skillId)
			{
				value.RefreshIsEnable();
				if (IsEnable && value.IsOccupy())
				{
					SkillCdChanged.Add(value);
					EnableNextTick();
				}
			}
		}
	}

	private void ClearAllEvent()
	{
		ClearNextTick();
	}

	public BehaviorButtonData? GetBehaviorButtonDataByButton(int buttonType)
	{
		return null;
	}
}
