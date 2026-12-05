using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Data.NPC.SimpleNpcFlow;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Module.Plot.Flow;
using UnrealEngine;

public class SimpleNpcMultiplyLogic : IStaticVariableResetter
{
	private const float DEFAULT_WAIT_TIME = 3f;

	private const float DEFAULT_LOOP_TIME = 10f;

	private static int Instance;

	private SimpleNpcFlowComponent_C? FlowComponent;

	private List<bool> CurrentWorldStateFlow = new List<bool>();

	private List<SimpleNpcFlowData> FlowConfigListResult = new List<SimpleNpcFlowData>();

	private readonly int InstanceId;

	private SimpleNpcFlowData? TempFlowData;

	private List<ITalkItem> TempTalkItems = new List<ITalkItem>();

	private int TempFlowIndex;

	private float WaitTimeRemain;

	private bool IsExecuteFlowEnd = true;

	public bool IsPause = true;

	public bool IsPlaying => !IsExecuteFlowEnd;

	static SimpleNpcMultiplyLogic()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public SimpleNpcMultiplyLogic(SimpleNpcFlowComponent_C flowComponent)
	{
		FlowComponent = flowComponent;
		InstanceId = ++Instance;
		FlowConfigListResult = new List<SimpleNpcFlowData>();
	}

	public void StartFlow()
	{
		IsPause = false;
		InitFlowDisplayState();
		HandlePlayFlow();
	}

	private void HandlePlayFlow()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		FlowConfigListResult.Clear();
		SimpleNpcFlowData simpleNpcFlowData = null;
		TArray<SimpleNpcFlowData> flowList = FlowComponent.FlowList;
		int i = 0;
		for (int num = flowList.Num(); i < num; i++)
		{
			SimpleNpcFlowData simpleNpcFlowData2 = flowList.Get(i);
			if (!CurrentWorldStateFlow[i])
			{
				continue;
			}
			if (TEnumAsByte<ESimpleNpcFlowCheckType>.op_Implicit(simpleNpcFlowData2.CheckType) == 9)
			{
				if (SimpleNpcFlowConditionChecker.CheckFirstEnter(InstanceId))
				{
					FlowConfigListResult.Add(simpleNpcFlowData2);
					simpleNpcFlowData = simpleNpcFlowData2;
					SimpleNpcFlowConditionChecker.SetFirstEnter(InstanceId);
					break;
				}
			}
			else if (SimpleNpcFlowConditionChecker.CheckCondition(simpleNpcFlowData2))
			{
				FlowConfigListResult.Add(simpleNpcFlowData2);
			}
		}
		if ((UnrealScriptStructProxy)(object)simpleNpcFlowData != (UnrealScriptStructProxy)null)
		{
			ExecuteTargetFlow(simpleNpcFlowData);
			return;
		}
		SimpleNpcFlowData randomArrayItem = ObjectUtils.GetRandomArrayItem<SimpleNpcFlowData>((IList<SimpleNpcFlowData>)FlowConfigListResult);
		if ((UnrealScriptStructProxy)(object)randomArrayItem != (UnrealScriptStructProxy)null)
		{
			ExecuteTargetFlow(randomArrayItem);
		}
	}

	private void InitFlowDisplayState()
	{
		if (CurrentWorldStateFlow.Count < FlowComponent.FlowList.Num())
		{
			FilterFlowWorldState();
		}
	}

	public void FilterFlowWorldState()
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		int num = FlowComponent.FlowList.Num();
		CurrentWorldStateFlow.EnsureCapacity(num);
		while (CurrentWorldStateFlow.Count < num)
		{
			CurrentWorldStateFlow.Add(item: true);
		}
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		for (int i = 0; i < num; i++)
		{
			TMap<TEnumAsByte<ESimpleNpcWorldState>, int> worldStateMap = FlowComponent.FlowList.Get(i).WorldState.WorldStateMap;
			if (worldStateMap.Num() == 1 && worldStateMap.IsValidIndex(0))
			{
				int key = TEnumAsByte<ESimpleNpcWorldState>.op_Implicit(worldStateMap.GetKey(0));
				if (!dictionary.TryGetValue(key, out var value))
				{
					value = (dictionary[key] = new List<int>());
				}
				value.Add(i);
			}
		}
		List<int> list2 = new List<int>();
		for (int j = 0; j < num; j++)
		{
			list2.Add(CheckFlowWorldState(j));
		}
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		foreach (KeyValuePair<int, List<int>> item in dictionary)
		{
			int key2 = item.Key;
			dictionary2[key2] = -1;
			int num2 = dictionary2[key2];
			foreach (int item2 in item.Value)
			{
				if (list2[item2] >= 0 && (num2 < 0 || num2 > list2[item2]))
				{
					dictionary2[key2] = list2[item2];
				}
			}
		}
		for (int k = 0; k < num; k++)
		{
			TMap<TEnumAsByte<ESimpleNpcWorldState>, int> worldStateMap2 = FlowComponent.FlowList.Get(k).WorldState.WorldStateMap;
			if (worldStateMap2.Num() == 0)
			{
				CurrentWorldStateFlow[k] = true;
			}
			else if (worldStateMap2.Num() == 1)
			{
				int num3 = TEnumAsByte<ESimpleNpcWorldState>.op_Implicit(worldStateMap2.GetKey(0));
				int? valueOrNull = DictionaryExtension.GetValueOrNull<int, int>((IReadOnlyDictionary<int, int>)dictionary2, num3);
				int num4 = list2[k];
				if (valueOrNull.HasValue && valueOrNull >= 0 && num4 == valueOrNull)
				{
					CurrentWorldStateFlow[k] = true;
				}
				else
				{
					CurrentWorldStateFlow[k] = false;
				}
			}
			else
			{
				CurrentWorldStateFlow[k] = list2[k] == 0;
			}
		}
	}

	private int CheckFlowWorldState(int index)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		SimpleNpcFlowData simpleNpcFlowData = FlowComponent.FlowList.Get(index);
		TMap<TEnumAsByte<ESimpleNpcWorldState>, int> worldStateMap = simpleNpcFlowData.WorldState.WorldStateMap;
		if (worldStateMap.Num() == 0)
		{
			return 0;
		}
		if (worldStateMap.Num() == 1)
		{
			TEnumAsByte<ESimpleNpcWorldState> key = worldStateMap.GetKey(0);
			string worldStateEnum = GetWorldStateEnum(TEnumAsByte<ESimpleNpcWorldState>.op_Implicit(key));
			if (worldStateEnum == null)
			{
				return -1;
			}
			OneOf<bool, string, double> worldState = WorldModel.Instance.GetWorldState(worldStateEnum);
			if (!worldState.HasValue)
			{
				return -1;
			}
			int num = worldStateMap.Get(key);
			return (int)worldState.AsT3 - num;
		}
		bool meetAllConditions = simpleNpcFlowData.WorldState.MeetAllConditions;
		bool flag = meetAllConditions;
		Enumerator<TEnumAsByte<ESimpleNpcWorldState>, int> enumerator = worldStateMap.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				enumerator.Current.Deconstruct(out var key2, out var value);
				TEnumAsByte<ESimpleNpcWorldState> val = key2;
				int num2 = value;
				string worldStateEnum2 = GetWorldStateEnum(TEnumAsByte<ESimpleNpcWorldState>.op_Implicit(val));
				int? num3 = null;
				if (worldStateEnum2 != null)
				{
					num3 = (int)WorldModel.Instance.GetWorldState(worldStateEnum2).AsT3;
				}
				if (num3.HasValue)
				{
					int num5;
					if (!meetAllConditions)
					{
						if (!flag)
						{
							int? num4 = num3;
							value = num2;
							num5 = ((num4 >= value) ? 1 : 0);
						}
						else
						{
							num5 = 1;
						}
					}
					else if (flag)
					{
						int? num4 = num3;
						value = num2;
						num5 = ((num4 >= value) ? 1 : 0);
					}
					else
					{
						num5 = 0;
					}
					flag = (byte)num5 != 0;
				}
				else
				{
					flag = !meetAllConditions && flag;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		if (!flag)
		{
			return -1;
		}
		return 0;
	}

	private void ExecuteTargetFlow(SimpleNpcFlowData flowConfig)
	{
		TempFlowData = flowConfig;
		ShowTalk randomFlow = FlowConfig.Instance.GetRandomFlow(flowConfig.FlowListName, int.Parse(flowConfig.FlowSubTitle), null);
		if (randomFlow != null)
		{
			TempTalkItems = randomFlow.TalkItems;
			HandleFlowAction(0);
		}
		else
		{
			HandleFlowEnd();
		}
	}

	private void HandleFlowAction(int index)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		TempFlowIndex = index;
		if (TempTalkItems.Count > index)
		{
			ITalkItem val = TempTalkItems[index];
			TArray<TsSimpleNpc> npcList = FlowComponent.NpcList;
			if (npcList.Num() < 2)
			{
				bool flag = false;
				if (((UActorComponent)FlowComponent).GetOwner() is TsSimpleNpc npc)
				{
					flag = ExecuteNpcFlow(npc, val);
				}
				if (flag)
				{
					IsExecuteFlowEnd = false;
					WaitTimeRemain = GetWaitTime(val);
				}
				else
				{
					HandleFlowAction(index + 1);
				}
				return;
			}
			int num = -1;
			num = ((TEnumAsByte<ESimpleNpcFlowIndex>.op_Implicit(TempFlowData.Pawn) != 0) ? (TEnumAsByte<ESimpleNpcFlowIndex>.op_Implicit(TempFlowData.Pawn) - 1) : SimpleNpcFlowConditionChecker.GetFlowActorIndex(val.WhoId.Value));
			if (num == -1)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Id", val.WhoId);
				buffer[1] = ("Name", ((UActorComponent)FlowComponent).GetOwner());
				instance.Error((ELogModule)33, (ELogAuthor)30, "请选择指定的演出目标ID", (ReadOnlySpan<(string, object)>)buffer);
				HandleFlowAction(index + 1);
			}
			else if (npcList.Num() <= num)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("Index", num);
				buffer2[1] = ("Name", ((UActorComponent)FlowComponent).GetOwner());
				instance2.Error((ELogModule)33, (ELogAuthor)30, "找不到演出目标", (ReadOnlySpan<(string, object)>)buffer2);
				HandleFlowAction(index + 1);
			}
			else
			{
				TsSimpleNpc npc2 = npcList.Get(num);
				if (ExecuteNpcFlow(npc2, val))
				{
					IsExecuteFlowEnd = false;
					WaitTimeRemain = GetWaitTime(val);
				}
				else
				{
					HandleFlowAction(index + 1);
				}
			}
		}
		else
		{
			HandleFlowEnd();
		}
	}

	private bool ExecuteNpcFlow(TsSimpleNpc npc, ITalkItem config)
	{
		bool result = false;
		string flowText = GetFlowText(config.TidTalk);
		if (flowText != null)
		{
			result = true;
			float waitTime = GetWaitTime(config, 0.05f);
			npc.ShowDialog(flowText, waitTime);
		}
		if (config.Montage != null && npc.TryPlayMontage(config.Montage.ActionMontage.Path))
		{
			result = true;
		}
		return result;
	}

	private string? GetFlowText(string textId)
	{
		if (!string.IsNullOrEmpty(textId))
		{
			return ConfigMultiTextLang.GetLocalTextNew(textId, (string)null);
		}
		return null;
	}

	private float GetWaitTime(ITalkItem config, float offset = 0f)
	{
		float num = config.WaitTime.GetValueOrDefault();
		if (num == 0f)
		{
			num = 3f;
		}
		return num + offset;
	}

	private void HandleFlowEnd()
	{
		IsExecuteFlowEnd = true;
		float waitTimeRemain = 10f;
		if ((UnrealScriptStructProxy)(object)TempFlowData != (UnrealScriptStructProxy)null)
		{
			waitTimeRemain = TempFlowData.LoopTime;
		}
		WaitTimeRemain = waitTimeRemain;
	}

	public void Tick(float deltaSeconds)
	{
		if (!(WaitTimeRemain > 0f))
		{
			return;
		}
		WaitTimeRemain -= deltaSeconds;
		if (!(WaitTimeRemain <= 0f))
		{
			return;
		}
		if (IsExecuteFlowEnd)
		{
			if (!IsPause)
			{
				HandlePlayFlow();
			}
		}
		else
		{
			HandleFlowAction(TempFlowIndex + 1);
		}
	}

	public void StopFlow()
	{
		IsExecuteFlowEnd = true;
		WaitTimeRemain = 0f;
		TArray<TsSimpleNpc> val = FlowComponent?.NpcList;
		if (val != null && val.Num() > 2)
		{
			int i = 0;
			for (int num = val.Num(); i < num; i++)
			{
				TsSimpleNpc tsSimpleNpc = val.Get(i);
				tsSimpleNpc.HideDialog();
				tsSimpleNpc.StopMontage();
			}
		}
		else if (((UActorComponent)FlowComponent).GetOwner() is TsSimpleNpc tsSimpleNpc2)
		{
			tsSimpleNpc2.HideDialog();
			tsSimpleNpc2.StopMontage();
		}
	}

	public string? GetWorldStateEnum(ESimpleNpcWorldState inState)
	{
		switch (inState)
		{
		case ESimpleNpcWorldState.DefaultState:
			return "DefaultState";
		case ESimpleNpcWorldState.FirstState:
		case ESimpleNpcWorldState.State:
			return "NpcWorldState";
		default:
			return null;
		}
	}

	public static void CreateStaticDefaultValue()
	{
		Instance = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		Instance = 0;
	}
}
