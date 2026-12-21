using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Module.SkillButtonUi.Custom;

namespace CSharpScript.Game.Module.SkillButtonUi;

public class SkillButtonEntityDataBase
{
	[StaticVariableRuleIgnore]
	protected static readonly Stat NextTickStat = Stat.Create("SkillButtonEntityDataNextTick", "", "");

	public bool IsCurEntity;

	public EntityHandle? EntityHandle;

	public BaseTagComponent? GameplayTagComponent;

	public BaseAttributeComponent? AttributeComponent;

	public CharacterSkillComponent? SkillComponent;

	public Dictionary<int, SkillButtonData>? SkillButtonDataMap = new Dictionary<int, SkillButtonData>();

	public SkillButtonMapping<EAttributeType>? AttributeIdSkillButtonMapping = new SkillButtonMapping<EAttributeType>();

	public SkillButtonMapping<int>? AttributeIdTagSkillButtonMapping = new SkillButtonMapping<int>();

	public SkillButtonMapping<int>? DisableTagSkillButtonMapping = new SkillButtonMapping<int>();

	public SkillButtonMapping<int>? DisableSkillIdTagSkillButtonMapping = new SkillButtonMapping<int>();

	public SkillButtonMapping<int>? DynamicEffectTagSkillButtonMapping = new SkillButtonMapping<int>();

	public SkillButtonMapping<int>? SkillIconTagSkillButtonMapping = new SkillButtonMapping<int>();

	public SkillButtonMapping<int>? SkillIdTagSkillButtonMapping = new SkillButtonMapping<int>();

	public SkillButtonMapping<int>? CustomHandleSkillButtonMapping = new SkillButtonMapping<int>();

	protected Dictionary<EAttributeType, Action<EAttributeType, float, float>>? AttributeChangedCallbackMap = new Dictionary<EAttributeType, Action<EAttributeType, float, float>>();

	protected readonly Dictionary<int, HashSet<Action<int, bool>>> TagCallbackMap = new Dictionary<int, HashSet<Action<int, bool>>>();

	protected HashSet<ITagTask>? TagSignificantChangedWithTagTasks = new HashSet<ITagTask>();

	protected readonly HashSet<SkillButtonData> EnableChanged = new HashSet<SkillButtonData>();

	protected readonly HashSet<SkillButtonData> VisibleChanged = new HashSet<SkillButtonData>();

	protected readonly HashSet<SkillButtonData> SkillIdChanged = new HashSet<SkillButtonData>();

	protected readonly HashSet<SkillButtonData> SkillIconChanged = new HashSet<SkillButtonData>();

	protected readonly HashSet<SkillButtonData> DynamicEffectChanged = new HashSet<SkillButtonData>();

	protected readonly HashSet<(SkillButtonData, int, int)> CustomHdChanged = new HashSet<(SkillButtonData, int, int)>();

	protected readonly HashSet<SkillButtonData> SkillCdChanged = new HashSet<SkillButtonData>();

	protected readonly HashSet<SkillButtonData> AttributeChanged = new HashSet<SkillButtonData>();

	protected readonly HashSet<SkillButtonData> LongPressChanged = new HashSet<SkillButtonData>();

	protected readonly HashSet<SkillButtonData> EnableSlideControlChanged = new HashSet<SkillButtonData>();

	public virtual void Clear()
	{
		ClearAllTagSignificantChangedWithTagTasks();
		ClearAllAttributeChanged();
		GameplayTagComponent = null;
		foreach (SkillButtonData value in SkillButtonDataMap.Values)
		{
			value.Reset();
		}
		SkillButtonDataMap = null;
		AttributeIdSkillButtonMapping = null;
		AttributeIdTagSkillButtonMapping = null;
		DisableTagSkillButtonMapping = null;
		DisableSkillIdTagSkillButtonMapping = null;
		DynamicEffectTagSkillButtonMapping = null;
		SkillIconTagSkillButtonMapping = null;
		SkillIdTagSkillButtonMapping = null;
		CustomHandleSkillButtonMapping = null;
		AttributeChangedCallbackMap = null;
	}

	protected void ListenForTagSignificantChangedWithTag(int tag, Action<int, bool> callback)
	{
		if (tag == 0)
		{
			return;
		}
		if (!TagCallbackMap.TryGetValue(tag, out HashSet<Action<int, bool>> value))
		{
			value = new HashSet<Action<int, bool>>();
			value.Add(callback);
			TagCallbackMap[tag] = value;
		}
		else
		{
			if (value.Contains(callback))
			{
				return;
			}
			value.Add(callback);
		}
		ITagTask tagTask = GameplayTagComponent.ListenForTagAddOrRemove(tag, callback.Invoke);
		if (tagTask != null)
		{
			TagSignificantChangedWithTagTasks.Add(tagTask);
		}
	}

	protected void ListenForTagAnyCountChanged(int tagId, Action<int, int, int, int> callback, bool checkExistImmediately = false)
	{
		if (tagId == 0)
		{
			return;
		}
		ITagTask tagTask = GameplayTagComponent.ListenForTagAnyCountChanged(tagId, callback.Invoke);
		if (tagTask != null)
		{
			TagSignificantChangedWithTagTasks.Add(tagTask);
		}
		if (checkExistImmediately)
		{
			int tagCount = GameplayTagComponent.GetTagCount(tagId);
			if (tagCount > 0)
			{
				callback(tagCount, tagId, tagId, 0);
			}
		}
	}

	protected void ClearAllTagSignificantChangedWithTagTasks()
	{
		foreach (ITagTask tagSignificantChangedWithTagTask in TagSignificantChangedWithTagTasks)
		{
			tagSignificantChangedWithTagTask?.EndTask();
		}
		TagSignificantChangedWithTagTasks.Clear();
		TagCallbackMap.Clear();
	}

	protected void CheckCustomHdModify(SkillButtonCustomHandleBase customHd, SkillButtonData skillButtonData)
	{
		if (!IsCurEntity)
		{
			if (customHd.CustomSkillIconNameModifyMark || customHd.CustomSkillTexturePathModifyMark)
			{
				skillButtonData.RefreshSkillTexturePath();
			}
			if (customHd.EnableModifyMark || customHd.CustomSkillTexturePathModifyMark)
			{
				skillButtonData.RefreshIsEnable();
			}
			customHd.ClearModifyMark();
			return;
		}
		if (customHd.SkillCdModifyMark)
		{
			SkillCdChanged.Add(skillButtonData);
			EnableNextTick();
		}
		if (customHd.CustomSkillIconNameModifyMark || customHd.CustomSkillTexturePathModifyMark)
		{
			skillButtonData.RefreshSkillTexturePath();
			SkillIconChanged.Add(skillButtonData);
			EnableNextTick();
		}
		if (customHd.EnableModifyMark || customHd.CustomSkillTexturePathModifyMark)
		{
			bool flag = skillButtonData.IsEnable();
			skillButtonData.RefreshIsEnable();
			if (flag != skillButtonData.IsEnable())
			{
				EnableChanged.Add(skillButtonData);
				EnableNextTick();
			}
		}
		if (customHd.CustomHdModifyMark)
		{
			customHd.CustomHdModifyMark = false;
			CustomHdChanged.Add((skillButtonData, customHd.CustomHdMarkFrom, 0));
			EnableNextTick();
		}
		if (customHd.EnableSlideControlModifyMark)
		{
			EnableSlideControlChanged.Add(skillButtonData);
			EnableNextTick();
		}
		customHd.ClearModifyMark();
	}

	protected virtual void EnableNextTick()
	{
	}

	protected void ListenForAttributeChanged(EAttributeType attributeId, Action<EAttributeType, float, float> onAttributeChanged)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (!AttributeChangedCallbackMap.ContainsKey(attributeId))
		{
			AttributeComponent?.AddListener(attributeId, onAttributeChanged, "SkillButtonUiController");
			AttributeChangedCallbackMap[attributeId] = onAttributeChanged;
		}
	}

	protected void ClearAllAttributeChanged()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<EAttributeType, Action<EAttributeType, float, float>> item in AttributeChangedCallbackMap)
		{
			AttributeComponent?.RemoveListener(item.Key, item.Value);
		}
	}

	public SkillButtonData? GetSkillButtonDataByButton(ESkillButtonType buttonType)
	{
		if (!SkillButtonDataMap.TryGetValue((int)buttonType, out SkillButtonData value))
		{
			return null;
		}
		return value;
	}

	public SkillButtonData? GetSkillButtonDataBySkillId(int skillId)
	{
		foreach (SkillButtonData value in SkillButtonDataMap.Values)
		{
			if (value.GetSkillId() == skillId)
			{
				return value;
			}
		}
		return null;
	}

	public HashSet<SkillButtonData>? GetSkillButtonDataByAttributeId(EAttributeType attributeId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return AttributeIdSkillButtonMapping.Get(attributeId);
	}

	public HashSet<SkillButtonData>? GetSkillButtonDataByDisableTag(int tagId)
	{
		return DisableTagSkillButtonMapping.Get(tagId);
	}

	public HashSet<SkillButtonData>? GetSkillButtonDataByDisableSkillIdTag(int tagId)
	{
		return DisableSkillIdTagSkillButtonMapping.Get(tagId);
	}

	public HashSet<SkillButtonData>? GetSkillButtonDataBySkillIdTag(int tagId)
	{
		return SkillIdTagSkillButtonMapping.Get(tagId);
	}

	public HashSet<SkillButtonData>? GetSkillButtonDataBySkillIconTag(int tag)
	{
		return SkillIconTagSkillButtonMapping.Get(tag);
	}

	public HashSet<SkillButtonData>? GetSkillButtonDataByDynamicEffectTag(int tag)
	{
		return DynamicEffectTagSkillButtonMapping.Get(tag);
	}
}
