using System;
using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.QuickTimeAction.Condition;

public class LazyConditionBase
{
	protected BaseTagComponent? TagComp;

	protected BaseAttributeComponent? AttributeComp;

	protected Entity? Entity;

	private readonly List<ITagTask> TagTaskList = new List<ITagTask>();

	private readonly List<AttributeListenerHandle> AttributeListenerHandles = new List<AttributeListenerHandle>();

	private readonly List<InputListenerHandle> InputListenerHandles = new List<InputListenerHandle>();

	private readonly Dictionary<ELazyConditionEventName, int> EntityEventToIndexMap = new Dictionary<ELazyConditionEventName, int>();

	private readonly List<CfgLazyConditionBase> LazyConditionList = new List<CfgLazyConditionBase>();

	protected string ConditionFormula = string.Empty;

	protected int ConditionPayloadId;

	private readonly TLazyConditionResultCallback? ResultCallback;

	protected readonly List<bool> ConditionResultList = new List<bool>();

	protected bool CurrentResult;

	protected ConditionArray? BooleanListSolver;

	public LazyConditionBase(TLazyConditionResultCallback callback)
	{
		if (callback == null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)97, "LazyCondition 缺少回调参数", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			ResultCallback = callback;
		}
	}

	public void SetParam(BaseTagComponent tagComp, BaseAttributeComponent attributeComp)
	{
		TagComp = tagComp;
		AttributeComp = attributeComp;
	}

	public void SetParamWithEntity(Entity? entity = null)
	{
		if (entity != null)
		{
			Entity = entity;
			TagComp = entity.GetComponent<BaseTagComponent>();
			AttributeComp = entity.GetComponent<BaseAttributeComponent>();
		}
	}

	public void SetCondition(CfgLazyConditionGroup? inCondition = null, bool immediatelyCheck = true)
	{
		if (ResultCallback == null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)97, "LazyCondition 缺少回调", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Clear();
		if (inCondition == null)
		{
			return;
		}
		ConditionFormula = inCondition.ConditionFormula;
		if (ConditionFormula == "" && inCondition.ConditionGroup.Count > 1)
		{
			ConditionFormula = "0";
			for (int i = 1; i < inCondition.ConditionGroup.Count; i++)
			{
				ConditionFormula = ConditionFormula + "||" + i;
			}
		}
		ConditionPayloadId = inCondition.PayloadId;
		foreach (CfgLazyConditionBase item in inCondition.ConditionGroup)
		{
			LazyConditionList.Add(item);
		}
		ConditionResultList.Clear();
		for (int j = 0; j < LazyConditionList.Count; j++)
		{
			ConditionResultList.Add(item: false);
		}
		for (int k = 0; k < LazyConditionList.Count; k++)
		{
			int idx = k;
			CfgLazyConditionBase condition = LazyConditionList[k];
			if (condition.ConditionType == ELazyConditionType.标签检测)
			{
				if (TagComp == null)
				{
					Log.Instance.Error((ELogModule)35, (ELogAuthor)97, "LazyCondition 缺少TagComp", default(ReadOnlySpan<(string, object)>));
					continue;
				}
				IEnumerable<int> tagIds = ((CfgLazyConditionForTag)condition).TagToCheck;
				foreach (int item2 in tagIds)
				{
					ITagTask tagTask = TagComp.ListenForTagAddOrRemove(item2, (int tagId, bool tagExists) =>
					{
						ConditionTag(idx, (CfgLazyConditionForTag)condition, tagIds);
					});
					if (tagTask != null)
					{
						TagTaskList.Add(tagTask);
					}
				}
			}
			else if (condition.ConditionType == ELazyConditionType.属性检测)
			{
				CfgLazyConditionForAttribute attributeCondition = (CfgLazyConditionForAttribute)condition;
				if (AttributeComp == null)
				{
					Log.Instance.Error((ELogModule)35, (ELogAuthor)97, "LazyCondition 缺少AttributeComp", default(ReadOnlySpan<(string, object)>));
					continue;
				}
				if (attributeCondition.AttributeId1 == 0)
				{
					Log.Instance.Error((ELogModule)35, (ELogAuthor)97, "LazyCondition 属性1的id不能配0", default(ReadOnlySpan<(string, object)>));
					continue;
				}
				Action<EAttributeType, float, float> callback = (EAttributeType attribute, float newValue, float oldValue) =>
				{
					ConditionAttribute(idx, attributeCondition);
				};
				AttributeComp.AddListener((EAttributeType)attributeCondition.AttributeId1, callback);
				AttributeListenerHandles.Add(new AttributeListenerHandle(attributeCondition.AttributeId1, callback));
				if (attributeCondition.AttributeId2 > 0)
				{
					AttributeComp.AddListener((EAttributeType)attributeCondition.AttributeId2, callback);
					AttributeListenerHandles.Add(new AttributeListenerHandle(attributeCondition.AttributeId2, callback));
				}
			}
			else if (condition.ConditionType == ELazyConditionType.输入检测)
			{
				CfgLazyConditionForInput inputCondition = (CfgLazyConditionForInput)condition;
				if (string.IsNullOrEmpty(inputCondition.ActionName))
				{
					Log.Instance.Error((ELogModule)35, (ELogAuthor)97, "LazyCondition 缺少ActionName", default(ReadOnlySpan<(string, object)>));
					continue;
				}
				TInputHandle<InputDistributeDefine.EActionType> tInputHandle = (string actionName, InputDistributeDefine.EActionType actionType, InputIdentification _) =>
				{
					ConditionInput(idx, inputCondition, actionType);
				};
				InputDistributeController.Instance.BindActionIgnoreLimit(inputCondition.ActionName, tInputHandle);
				InputListenerHandles.Add(new InputListenerHandle(inputCondition.ActionName, tInputHandle));
			}
			else
			{
				if (condition.ConditionType != ELazyConditionType.事件变化)
				{
					continue;
				}
				CfgLazyConditionForEntityEvent cfgLazyConditionForEntityEvent = (CfgLazyConditionForEntityEvent)condition;
				if (Entity == null)
				{
					Log.Instance.Error((ELogModule)35, (ELogAuthor)97, "LazyCondition 缺少Entity", default(ReadOnlySpan<(string, object)>));
				}
				else if (!EntityEventToIndexMap.ContainsKey(cfgLazyConditionForEntityEvent.EventName))
				{
					EntityEventToIndexMap[cfgLazyConditionForEntityEvent.EventName] = idx;
					if (cfgLazyConditionForEntityEvent.EventName == ELazyConditionEventName.角色死亡)
					{
						EventSystem.Instance.AddWithTarget(Entity, EEventName.CharOnRoleDeadTargetSelf, OnRoleDead);
					}
					else if (cfgLazyConditionForEntityEvent.EventName == ELazyConditionEventName.当前技能结束)
					{
						EventSystem.Instance.AddWithTarget<int, int>(Entity, EEventName.OnSkillEnd, OnCharSkillEnd);
					}
					else if (cfgLazyConditionForEntityEvent.EventName == ELazyConditionEventName.相机模式变更)
					{
						EventSystem.Instance.Add<ECustomCameraMode, ECustomCameraMode?, string>(EEventName.CameraModeChanged, OnCameraModeChanged);
					}
				}
			}
		}
		if (immediatelyCheck)
		{
			ForceCheckOnce();
		}
	}

	public void ForceCheckOnce()
	{
		if (ResultCallback == null)
		{
			return;
		}
		for (int i = 0; i < LazyConditionList.Count; i++)
		{
			CfgLazyConditionBase cfgLazyConditionBase = LazyConditionList[i];
			if (cfgLazyConditionBase.ConditionType == ELazyConditionType.标签检测)
			{
				ConditionTag(i, (CfgLazyConditionForTag)cfgLazyConditionBase, ((CfgLazyConditionForTag)cfgLazyConditionBase).TagToCheck);
			}
			else if (cfgLazyConditionBase.ConditionType == ELazyConditionType.属性检测)
			{
				ConditionAttribute(i, (CfgLazyConditionForAttribute)cfgLazyConditionBase);
			}
			else if (cfgLazyConditionBase.ConditionType == ELazyConditionType.输入检测)
			{
				ConditionInput(i, (CfgLazyConditionForInput)cfgLazyConditionBase, null);
			}
		}
		ResultCallback(CurrentResult, ConditionPayloadId);
	}

	protected void ConditionTag(int index, CfgLazyConditionForTag condition, IEnumerable<int> tagIds)
	{
		bool flag = (condition.AnyTag ? TagComp.HasAnyTag(tagIds) : TagComp.HasAllTag(tagIds));
		bool value = (condition.Reverse ? (!flag) : flag);
		ConditionResultList[index] = value;
		UpdateResult();
	}

	protected void ConditionAttribute(int index, CfgLazyConditionForAttribute condition)
	{
		float currentValue = AttributeComp.GetCurrentValue((EAttributeType)condition.AttributeId1);
		float num = ((condition.AttributeId2 > 0) ? AttributeComp.GetCurrentValue((EAttributeType)condition.AttributeId2) : 0f);
		bool flag = SkillBehaviorMisc.Compare(condition.ComparisonLogic, currentValue, (float)condition.Value + num * (float)condition.AttributeRate * 0.0001f, condition.RangeL, condition.RangeR);
		bool value = (condition.Reverse ? (!flag) : flag);
		ConditionResultList[index] = value;
		UpdateResult();
	}

	protected void ConditionInput(int index, CfgLazyConditionForInput condition, InputDistributeDefine.EActionType? actionType)
	{
		bool flag = false;
		switch (condition.KeyMatchType)
		{
		case ELazyConditionKeyMatchType.按下按键:
			flag = actionType == InputDistributeDefine.EActionType.Press;
			break;
		case ELazyConditionKeyMatchType.抬起按键:
			flag = actionType == InputDistributeDefine.EActionType.Release;
			break;
		case ELazyConditionKeyMatchType.已按键:
			flag = InputDistributeModel.Instance?.IsActionInPress(condition.ActionName) ?? false;
			break;
		case ELazyConditionKeyMatchType.没按键:
			flag = !(InputDistributeModel.Instance?.IsActionInPress(condition.ActionName) ?? false);
			break;
		}
		bool value = (condition.Reverse ? (!flag) : flag);
		ConditionResultList[index] = value;
		UpdateResult();
	}

	protected void ConditionCheckEvent(int index)
	{
		bool value = true;
		ConditionResultList[index] = value;
		UpdateResult();
	}

	private void OnRoleDead()
	{
		ResultCallback?.Invoke(met: false, ConditionPayloadId);
	}

	private void OnCharSkillEnd(int entityId, int skillId)
	{
		if (EntityEventToIndexMap.TryGetValue(ELazyConditionEventName.当前技能结束, out var value))
		{
			ConditionCheckEvent(value);
		}
	}

	private void OnCameraModeChanged(ECustomCameraMode newMode, ECustomCameraMode? oldMode, string cameraName)
	{
		if (!(cameraName != "MainCamera") && EntityEventToIndexMap.TryGetValue(ELazyConditionEventName.相机模式变更, out var value))
		{
			ConditionCheckEvent(value);
		}
	}

	private bool CalcResult()
	{
		if (!string.IsNullOrEmpty(ConditionFormula))
		{
			if (BooleanListSolver == null)
			{
				try
				{
					ILogicalStructure structure = new Parser(ConditionFormula).Parse();
					BooleanListSolver = new ConditionArray(ConditionResultList.ToArray(), structure);
				}
				catch (Exception e)
				{
					CombatLog instance = CombatLog.Instance;
					BaseTagComponent? tagComp = TagComp;
					instance.ErrorWithStack(CombatLog.EDebugModule.Control, (tagComp != null) ? ((EntityComponent)tagComp).Entity : null, "LazyConditionBase 激活条件公式解析异常", e, ("formula", (object)ConditionFormula));
					return false;
				}
				return BooleanListSolver.Evaluate();
			}
			return BooleanListSolver.EvaluateByConditions(ConditionResultList.ToArray());
		}
		if (ConditionResultList.Count > 0)
		{
			return ConditionResultList[0];
		}
		return false;
	}

	protected void UpdateResult()
	{
		bool flag = CalcResult();
		if (CurrentResult != flag)
		{
			CurrentResult = flag;
			ResultCallback?.Invoke(CurrentResult, ConditionPayloadId);
		}
	}

	public void Clear()
	{
		foreach (ITagTask tagTask in TagTaskList)
		{
			tagTask.EndTask();
		}
		TagTaskList.Clear();
		if (AttributeComp != null)
		{
			foreach (AttributeListenerHandle attributeListenerHandle in AttributeListenerHandles)
			{
				AttributeComp.RemoveListener((EAttributeType)attributeListenerHandle.Id, attributeListenerHandle.Callback);
			}
			AttributeListenerHandles.Clear();
		}
		foreach (InputListenerHandle inputListenerHandle in InputListenerHandles)
		{
			InputDistributeController.Instance.UnBindActionIgnoreLimit(inputListenerHandle.ActionName, inputListenerHandle.Callback);
		}
		InputListenerHandles.Clear();
		if (Entity != null)
		{
			if (EventSystem.Instance.HasWithTarget(Entity, EEventName.CharOnRoleDeadTargetSelf, OnRoleDead))
			{
				EventSystem.Instance.RemoveWithTarget(Entity, EEventName.CharOnRoleDeadTargetSelf, OnRoleDead);
			}
			if (EventSystem.Instance.HasWithTarget((object)Entity, EEventName.OnSkillEnd, (Delegate)new Action<int, int>(OnCharSkillEnd)))
			{
				EventSystem.Instance.RemoveWithTarget((object)Entity, EEventName.OnSkillEnd, (Delegate)new Action<int, int>(OnCharSkillEnd));
			}
		}
		if (EventSystem.Instance.Has(EEventName.CameraModeChanged, (Delegate)new Action<ECustomCameraMode, ECustomCameraMode?, string>(OnCameraModeChanged)))
		{
			EventSystem.Instance.Remove(EEventName.CameraModeChanged, (Delegate)new Action<ECustomCameraMode, ECustomCameraMode?, string>(OnCameraModeChanged));
		}
		EntityEventToIndexMap.Clear();
		BooleanListSolver = null;
		LazyConditionList.Clear();
		ConditionResultList.Clear();
	}
}
