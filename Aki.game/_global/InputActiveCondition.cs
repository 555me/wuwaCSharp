using System;
using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;

public class InputActiveCondition
{
	private readonly BaseTagComponent TagComp;

	private readonly BaseAttributeComponent AttributeComp;

	private readonly InputActiveResultCallback Callback;

	private readonly List<ITagTask> TagTaskList = new List<ITagTask>();

	private readonly List<AttributeListenerHandle> AttributeListenerHandles = new List<AttributeListenerHandle>();

	private string ConditionFormula = "";

	private readonly List<CfgInputActiveCondition> InputActiveConditionList = new List<CfgInputActiveCondition>();

	private bool[] ConditionResultArray = Array.Empty<bool>();

	private bool CurrentResult;

	private bool Inited;

	private ConditionArray BooleanListSolver;

	public InputActiveCondition(BaseTagComponent tagComp, BaseAttributeComponent attributeComp, InputActiveResultCallback callback)
	{
		if (tagComp == null || attributeComp == null || callback == null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)97, "InputActiveCondition 缺少参数", default(ReadOnlySpan<(string, object)>));
			return;
		}
		TagComp = tagComp;
		AttributeComp = attributeComp;
		Callback = callback;
		Inited = true;
	}

	public void SetActiveCondition(SInputActive? activeCondition)
	{
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Invalid comparison between Unknown and I4
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		if (!Inited)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)97, "InputActiveCondition 未正确初始化", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Clear();
		if ((UnrealScriptStructProxy)(object)activeCondition == (UnrealScriptStructProxy)null)
		{
			return;
		}
		ConditionFormula = activeCondition.InputActiveConditionFormula;
		TArray<SInputActiveCondition> inputActiveConditionGroup = activeCondition.InputActiveConditionGroup;
		for (int i = 0; i < inputActiveConditionGroup.Num(); i++)
		{
			InputActiveConditionList.Add(new CfgInputActiveCondition(inputActiveConditionGroup.Get(i)));
		}
		ConditionResultArray = new bool[InputActiveConditionList.Count];
		for (int j = 0; j < InputActiveConditionList.Count; j++)
		{
			int conditionIndex = j;
			CfgInputActiveCondition condition = InputActiveConditionList[conditionIndex];
			if (condition.ConditionType == EInputActiveConditionType.施法者标签检测)
			{
				IList<int> tagIds = condition.TagToCheck;
				foreach (int item2 in tagIds)
				{
					ITagTask item = TagComp.ListenForTagAddOrRemove(item2, (int tagId, bool tagExists) =>
					{
						ConditionTag(conditionIndex, condition, tagIds);
					});
					TagTaskList.Add(item);
				}
			}
			else
			{
				if (condition.ConditionType != EInputActiveConditionType.施法者属性检测)
				{
					continue;
				}
				if ((int)condition.AttributeId1 == 0)
				{
					Log.Instance.Error((ELogModule)35, (ELogAuthor)97, "InputActiveCondition 属性1的id不能配0", default(ReadOnlySpan<(string, object)>));
					continue;
				}
				Action<EAttributeType, float, float> callback = (EAttributeType attribute, float newValue, float oldValue) =>
				{
					ConditionAttribute(conditionIndex, condition);
				};
				AttributeComp.AddListener(condition.AttributeId1, callback);
				AttributeListenerHandles.Add(new AttributeListenerHandle(condition.AttributeId1, callback));
				if ((int)condition.AttributeId2 > 0)
				{
					AttributeComp.AddListener(condition.AttributeId2, callback);
					AttributeListenerHandles.Add(new AttributeListenerHandle(condition.AttributeId2, callback));
				}
			}
		}
		for (int num = 0; num < InputActiveConditionList.Count; num++)
		{
			CfgInputActiveCondition cfgInputActiveCondition = InputActiveConditionList[num];
			if (cfgInputActiveCondition.ConditionType == EInputActiveConditionType.施法者标签检测)
			{
				ConditionTag(num, cfgInputActiveCondition, cfgInputActiveCondition.TagToCheck);
			}
			else if (cfgInputActiveCondition.ConditionType == EInputActiveConditionType.施法者属性检测)
			{
				ConditionAttribute(num, cfgInputActiveCondition);
			}
		}
		Callback(CurrentResult);
	}

	public void Clear()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		foreach (ITagTask tagTask in TagTaskList)
		{
			tagTask.EndTask();
		}
		TagTaskList.Clear();
		if (AttributeComp != null)
		{
			foreach (AttributeListenerHandle attributeListenerHandle in AttributeListenerHandles)
			{
				AttributeComp.RemoveListener(attributeListenerHandle.Id, attributeListenerHandle.Callback);
			}
			AttributeListenerHandles.Clear();
		}
		InputActiveConditionList.Clear();
		Array.Clear(ConditionResultArray);
	}

	private void ConditionTag(int index, CfgInputActiveCondition condition, IList<int> tagIds)
	{
		bool flag = (condition.AnyTag ? TagComp.HasAnyTag(tagIds) : TagComp.HasAllTag(tagIds));
		bool flag2 = (condition.Reverse ? (!flag) : flag);
		ConditionResultArray[index] = flag2;
		UpdateResult();
	}

	private void ConditionAttribute(int index, CfgInputActiveCondition condition)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		float currentValue = AttributeComp.GetCurrentValue(condition.AttributeId1);
		float num = (((int)condition.AttributeId2 > 0) ? AttributeComp.GetCurrentValue(condition.AttributeId2) : 0f);
		bool flag = SkillBehaviorMisc.Compare(condition.ComparisonLogic, currentValue, condition.Value + num * (float)condition.AttributeRate * 0.0001f, condition.RangeL, condition.RangeR);
		bool flag2 = (condition.Reverse ? (!flag) : flag);
		ConditionResultArray[index] = flag2;
		UpdateResult();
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
					BooleanListSolver = new ConditionArray(ConditionResultArray, structure);
				}
				catch (Exception e)
				{
					CombatLog instance = CombatLog.Instance;
					BaseTagComponent tagComp = TagComp;
					instance.ErrorWithStack(CombatLog.EDebugModule.Control, (tagComp != null) ? ((EntityComponent)tagComp).Entity : null, "InputActiveCondition 输入激活条件公式解析异常", e, ("formula", (object)ConditionFormula));
					return false;
				}
				return BooleanListSolver.Evaluate();
			}
			return BooleanListSolver.EvaluateByConditions(ConditionResultArray);
		}
		if (ConditionResultArray.Length != 0)
		{
			return ConditionResultArray[0];
		}
		return false;
	}

	private void UpdateResult()
	{
		bool flag = CalcResult();
		if (CurrentResult != flag)
		{
			CurrentResult = flag;
			Callback(CurrentResult);
		}
	}
}
