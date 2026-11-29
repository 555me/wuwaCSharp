using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Advice;

[Model(0)]
public class AdviceModel : ModelBase
{
	public Dictionary<int, int> CurrentSentenceWordMap = new Dictionary<int, int>();

	public Dictionary<int, int> CurrentPreSentenceWordMap = new Dictionary<int, int>();

	public int CurrentPreSelectWordId;

	public int CurrentSelectWordId;

	public int CurrentPreSelectSentenceIndex;

	public int CurrentConjunctionId;

	public EChangeWordType CurrentChangeWordType;

	public ELineMode CurrentLineModel;

	public int CurrentSentenceSelectIndex;

	private int CurrentRandomSecondLineId;

	public int PreSelectSortTypeId;

	public int PreSelectSortWordId;

	public int CurrentSelectSortWordId;

	public int CurrentSelectSortTypeId;

	public Dictionary<int, int> CurrentWordMap = new Dictionary<int, int>();

	public int CurrentSelectWordIndex;

	public int PreSelectExpressionId;

	public int CurrentExpressionId;

	public int CurrentSelectRoleId;

	public int PreSelectRoleId;

	public int CurrentSelectMotionId;

	public int PreSelectMotionId;

	public int PreSelectAdviceItemId;

	public long? AdviceViewShowId;

	private readonly HashSet<long> UpVoteIds = new HashSet<long>();

	private readonly Dictionary<long, AdviceData> AdviceDataMap = new Dictionary<long, AdviceData>();

	private AdviceData[]? AdviceArray;

	private bool DataMapChangeDirty;

	private int CurrentInteractEntityId;

	private AdviceEntityData? CurrentEntityAdviceData;

	private bool AdviceShowSetting;

	private readonly List<AdviceMotionActor> AdviceMotionActorStack = new List<AdviceMotionActor>();

	private readonly Dictionary<int, AdviceMotionActor> PlayingAdviceMotionEntities = new Dictionary<int, AdviceMotionActor>();

	private AdviceCreateActor? AdviceCreateActorField;

	private static AdviceModel? _Instance;

	public static AdviceModel Instance => _Instance;

	public AdviceCreateActor GetAdviceCreateActor()
	{
		if (AdviceCreateActorField == null)
		{
			AdviceCreateActorField = new AdviceCreateActor();
			AdviceCreateActorField.Init();
		}
		AdviceCreateActorField.RefreshPosition();
		return AdviceCreateActorField;
	}

	public void OnAdviceCreateActorDestroy()
	{
		AdviceCreateActorField = null;
	}

	public AdviceMotionActor GetAdviceMotionActor(int entityId)
	{
		if (PlayingAdviceMotionEntities.TryGetValue(entityId, out AdviceMotionActor value))
		{
			return value;
		}
		AdviceMotionActor adviceMotionActor = null;
		if (AdviceMotionActorStack.Count > 0)
		{
			int index = AdviceMotionActorStack.Count - 1;
			adviceMotionActor = AdviceMotionActorStack[index];
			AdviceMotionActorStack.RemoveAt(index);
		}
		if (adviceMotionActor == null)
		{
			return new AdviceMotionActor();
		}
		return adviceMotionActor;
	}

	public void AddPlayingMotionEntity(int entityId, AdviceMotionActor actor)
	{
		PlayingAdviceMotionEntities[entityId] = actor;
	}

	public void RemovePlayingMotionEntity(int entityId)
	{
		PlayingAdviceMotionEntities.Remove(entityId);
	}

	public void RecycleMotionActor(AdviceMotionActor actor)
	{
		AdviceMotionActorStack.Add(actor);
	}

	public void RemoveMotionActor(AdviceMotionActor actor)
	{
		AdviceMotionActorStack.Remove(actor);
	}

	public void PhraseAdviceData(AdviceResponse response)
	{
		UpVoteIds.Clear();
		if (response.UpVoteIds != null)
		{
			foreach (long upVoteId in response.UpVoteIds)
			{
				long item = MathUtils.Instance.LongToBigInt(upVoteId);
				UpVoteIds.Add(item);
			}
		}
		AdviceDataMap.Clear();
		if (response.Advices != null)
		{
			foreach (PbAdvice advice in response.Advices)
			{
				AdviceData adviceData = new AdviceData();
				adviceData.Phrase(advice);
				long? adviceBigId = adviceData.GetAdviceBigId();
				if (adviceBigId.HasValue)
				{
					AdviceDataMap[adviceBigId.Value] = adviceData;
				}
			}
		}
		DataMapChangeDirty = true;
		EventSystem.Instance.Emit(EEventName.OnReceiveAdviceData);
	}

	public void PhraseAdviceCreateData(AdviceCreateResponse response)
	{
		AdviceData adviceData = new AdviceData();
		adviceData.Phrase(response.Advice);
		long? adviceBigId = adviceData.GetAdviceBigId();
		if (adviceBigId.HasValue)
		{
			AdviceDataMap[adviceBigId.Value] = adviceData;
		}
		DataMapChangeDirty = true;
		EventSystem.Instance.Emit(EEventName.OnCreateAdviceSuccess);
	}

	public void OnAdviceUpdateNotify(AdviceUpdateNotify response)
	{
		UpVoteIds.Clear();
		if (response.UpVoteIds != null)
		{
			foreach (long upVoteId in response.UpVoteIds)
			{
				long item = MathUtils.Instance.LongToBigInt(upVoteId);
				UpVoteIds.Add(item);
			}
		}
		EventSystem.Instance.Emit(EEventName.OnAdviceVoteNotify);
	}

	public void ResetVoteIds()
	{
		UpVoteIds.Clear();
		EventSystem.Instance.Emit(EEventName.OnAdviceVoteNotify);
	}

	public void OnRequestVote(long id, PbAdviceVoteType type)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		UpVoteIds.Remove(id);
		if ((int)type == 0)
		{
			UpVoteIds.Add(id);
		}
		EventSystem.Instance.Emit(EEventName.OnAdviceVoteNotify);
	}

	public void OnAdviceVoteUpdate(long id, AdviceVoteUpdateNotify notify)
	{
		if (AdviceDataMap.TryGetValue(id, out AdviceData value))
		{
			value.PhraseUpDownData(notify.UpVote);
		}
	}

	public void OnModifyAdvice(long id, AdviceContentData[] adviceContent)
	{
		if (AdviceDataMap.TryGetValue(id, out AdviceData value))
		{
			value.PhraseData(new List<AdviceContentData>(adviceContent));
		}
		DataMapChangeDirty = true;
		EventSystem.Instance.Emit(EEventName.OnModifyAdviceSuccess, id);
	}

	public void OnDeleteAdvice(long id)
	{
		AdviceDataMap.Remove(id);
		DataMapChangeDirty = true;
		EventSystem.Instance.Emit(EEventName.OnDeleteAdviceSuccess);
	}

	public AdviceData[]? GetAdviceArray()
	{
		if (DataMapChangeDirty)
		{
			List<AdviceData> list = new List<AdviceData>();
			foreach (AdviceData value in AdviceDataMap.Values)
			{
				list.Add(value);
			}
			AdviceArray = list.ToArray();
			DataMapChangeDirty = false;
		}
		return AdviceArray;
	}

	public long[] GetUpVoteIds()
	{
		List<long> list = new List<long>();
		foreach (long upVoteId in UpVoteIds)
		{
			list.Add(upVoteId);
		}
		return list.ToArray();
	}

	public bool GetIfCanCreateAdvice(ELineMode mode)
	{
		Dictionary<int, int> currentSentenceWordMap = CurrentSentenceWordMap;
		int currentConjunctionId = CurrentConjunctionId;
		Dictionary<int, int> currentWordMap = CurrentWordMap;
		foreach (KeyValuePair<int, int> item in currentSentenceWordMap)
		{
			int key = item.Key;
			int value = item.Value;
			if ((mode != ELineMode.SingleLine || key != 1) && value > 0 && (!currentWordMap.TryGetValue(key, out var value2) || value2 <= 0))
			{
				return false;
			}
		}
		if (mode == ELineMode.MutiLine && currentConjunctionId <= 0)
		{
			return false;
		}
		return true;
	}

	public void SetCurrentEntityId(int entityId)
	{
		CurrentInteractEntityId = entityId;
		CurrentEntityAdviceData = null;
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val != null)
		{
			CreatureDataComponent component = val.GetComponent<CreatureDataComponent>();
			if (component != null)
			{
				CurrentEntityAdviceData = component.GetAdviceInfo();
			}
		}
	}

	public AdviceEntityData? GetCurrentEntityAdviceData()
	{
		return CurrentEntityAdviceData;
	}

	public int GetCurrentEntityId()
	{
		return CurrentInteractEntityId;
	}

	public void ResetWordData()
	{
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		CurrentWordMap.Clear();
		CurrentSentenceWordMap.Clear();
		CurrentConjunctionId = 0;
		CurrentSelectMotionId = 0;
		CurrentSelectSortWordId = 0;
		CurrentSelectSortTypeId = 0;
		CurrentSelectWordIndex = 0;
		CurrentExpressionId = 0;
		CurrentSelectRoleId = 0;
		CurrentLineModel = ELineMode.SingleLine;
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		int? num;
		if (getCurrentEntity == null)
		{
			num = null;
		}
		else
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			num = ((entity == null) ? ((int?)null) : ((Entity)entity).GetComponent<CreatureDataComponent>()?.GetRoleId());
		}
		int? num2 = num;
		PreSelectRoleId = num2.GetValueOrDefault();
		CurrentSelectMotionId = 0;
		PreSelectMotionId = AdviceConfig.Instance.GetAdviceMotionDefaultConfigId();
		IReadOnlyList<AdviceSentence> adviceSentenceConfigs = AdviceConfig.Instance.GetAdviceSentenceConfigs();
		int index = (int)MathUtils.Instance.GetRandomRange(0.0, (double)(adviceSentenceConfigs.Count - 1));
		Dictionary<int, int> currentSentenceWordMap = CurrentSentenceWordMap;
		AdviceSentence val = adviceSentenceConfigs[index];
		currentSentenceWordMap[0] = val.Id;
		RandomSecondSentenceWord();
	}

	public void SetAdviceShowSetting(bool state)
	{
		AdviceShowSetting = state;
		EventSystem.Instance.Emit(EEventName.RefreshMenuSetting, EFunction.ADVICESETTING);
	}

	public bool GetAdviceShowSetting()
	{
		return AdviceShowSetting;
	}

	public bool GetCreateAdvicePreConditionState()
	{
		bool result = true;
		if (!CheckIfSystemOpen())
		{
			return false;
		}
		if (GameModeController.Instance.IsInInstance())
		{
			return false;
		}
		if (!CreatureModel.Instance.IsMyWorld())
		{
			return false;
		}
		if (!AdviceController.Instance.CheckIfStandAndInValidActor())
		{
			return false;
		}
		BaseTagComponent component = ((Entity)SceneTeamModel.Instance.GetCurrentEntity.Entity).GetComponent<BaseTagComponent>();
		if (component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"]))
		{
			return false;
		}
		if (!component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.站立"]))
		{
			return false;
		}
		return result;
	}

	public bool GetCreateConditionState()
	{
		if (AdviceController.Instance.CheckBehindAdviceActor())
		{
			return false;
		}
		if (AdviceController.Instance.CheckInInValidArea())
		{
			return false;
		}
		if (CheckIfMaxAdvice())
		{
			return false;
		}
		return true;
	}

	public bool CheckIfMaxAdvice()
	{
		int valueOrDefault = ConfigCommonParamById.GetIntConfig("AdviceCreateLimit").GetValueOrDefault();
		if (Instance.GetAdviceArray() != null && Instance.GetAdviceArray().Length >= valueOrDefault)
		{
			return true;
		}
		return false;
	}

	public string GetCreatePreConditionFailText()
	{
		if (GameModeController.Instance.IsInInstance())
		{
			return "CannotPutAdviceInInstanceDungeon";
		}
		if (!CheckIfSystemOpen())
		{
			return "FunctionDisable";
		}
		if (!CreatureModel.Instance.IsMyWorld())
		{
			return "CannotPutAdviceWhenInOtherWorld";
		}
		if (!AdviceController.Instance.CheckIfStandAndInValidActor())
		{
			return "CurrentStateCannotPutAdvice";
		}
		BaseTagComponent component = ((Entity)SceneTeamModel.Instance.GetCurrentEntity.Entity).GetComponent<BaseTagComponent>();
		if (component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"]))
		{
			return "AdviceCannotOpenOnBattle";
		}
		if (!component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.站立"]))
		{
			return "AdviceJustCanPutWhenStand";
		}
		return "CurrentStateCannotPutAdvice";
	}

	public string GetCreateConditionFailText()
	{
		if (AdviceController.Instance.CheckBehindAdviceActor())
		{
			return "AdviceTooClose";
		}
		if (AdviceController.Instance.CheckInInValidArea())
		{
			return "AdviceAreaCannotPut";
		}
		int valueOrDefault = ConfigCommonParamById.GetIntConfig("AdviceCreateLimit").GetValueOrDefault();
		if (Instance.GetAdviceArray() != null && Instance.GetAdviceArray().Length >= valueOrDefault)
		{
			return "OverCreateAdviceMax";
		}
		return "CurrentStateCannotPutAdvice";
	}

	private bool CheckIfSystemOpen()
	{
		if (FunctionModel.Instance.IsOpen(EFunctionType.Advice) && FunctionModel.Instance.IsOpen(EFunctionType.AdvicePut))
		{
			return true;
		}
		return false;
	}

	public void OnChangeSentence(int sentenceKey)
	{
		Instance.CurrentWordMap[sentenceKey] = 0;
		EventSystem.Instance.Emit(EEventName.OnSelectAdviceWord);
	}

	public AdviceMotionSelectData[] GetMotionSelectData()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		List<AdviceMotionSelectData> list = new List<AdviceMotionSelectData>();
		int preSelectRoleId = Instance.PreSelectRoleId;
		AdviceMotionSelectData item = new AdviceMotionSelectData(AdviceConfig.Instance.GetAdviceMotionDefaultConfigId());
		list.Add(item);
		if (preSelectRoleId > 0)
		{
			foreach (Motion item3 in MotionConfig.Instance.GetMotionConfigsByRoleId(preSelectRoleId))
			{
				Motion current = item3;
				AdviceMotionSelectData item2 = new AdviceMotionSelectData(current.Id);
				list.Add(item2);
			}
		}
		return list.ToArray();
	}

	public AdviceSelectItemData[] GetAdviceSelectData(ELineMode selectModel)
	{
		List<AdviceSelectItemData> list = new List<AdviceSelectItemData>();
		if (selectModel == ELineMode.SingleLine)
		{
			AdviceSelectItemData item = new AdviceSelectItemData(EAdviceSelectItemEnum.SelectWord1);
			list.Add(item);
		}
		else
		{
			AdviceSelectItemData item2 = new AdviceSelectItemData(EAdviceSelectItemEnum.SelectWord1);
			list.Add(item2);
			AdviceSelectItemData item3 = new AdviceSelectItemData(EAdviceSelectItemEnum.Conjunction);
			list.Add(item3);
			AdviceSelectItemData item4 = new AdviceSelectItemData(EAdviceSelectItemEnum.SelectWord2);
			list.Add(item4);
		}
		AdviceSelectItemData item5 = new AdviceSelectItemData(EAdviceSelectItemEnum.AddExpression);
		list.Add(item5);
		AdviceSelectItemData item6 = new AdviceSelectItemData(EAdviceSelectItemEnum.CutLine);
		list.Add(item6);
		AdviceSelectItemData item7 = new AdviceSelectItemData(EAdviceSelectItemEnum.ChangeWordBtn);
		list.Add(item7);
		AdviceSelectItemData item8 = new AdviceSelectItemData(EAdviceSelectItemEnum.AddOrDecreaseBtn);
		list.Add(item8);
		return list.ToArray();
	}

	public void RandomSecondSentenceWord()
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<AdviceSentence> adviceSentenceConfigs = AdviceConfig.Instance.GetAdviceSentenceConfigs();
		int num = (int)MathUtils.Instance.GetRandomRange(0.0, (double)(adviceSentenceConfigs.Count - 1));
		int num2 = Instance.CurrentSentenceWordMap[0];
		while (num == num2)
		{
			num = (int)MathUtils.Instance.GetRandomRange(0.0, (double)(adviceSentenceConfigs.Count - 1));
		}
		CurrentRandomSecondLineId = num;
		Dictionary<int, int> currentSentenceWordMap = Instance.CurrentSentenceWordMap;
		AdviceSentence val = adviceSentenceConfigs[CurrentRandomSecondLineId];
		currentSentenceWordMap[1] = val.Id;
	}

	public string GetFirstLineText()
	{
		List<AdviceContentData> list = new List<AdviceContentData>();
		AdviceContentData adviceContentData = new AdviceContentData();
		adviceContentData.SetData(CurrentSentenceWordMap[0], CurrentWordMap[0], (PbAdviceContentType)0);
		list.Add(adviceContentData);
		AdviceData adviceData = new AdviceData();
		adviceData.PhraseShowText(new List<AdviceContentData>(list), 0L);
		return adviceData.GetAdviceShowText();
	}

	public string GetSecondLineText()
	{
		List<AdviceContentData> list = new List<AdviceContentData>();
		AdviceContentData adviceContentData = new AdviceContentData();
		adviceContentData.SetData(CurrentConjunctionId, 0, (PbAdviceContentType)1);
		list.Add(adviceContentData);
		AdviceContentData adviceContentData2 = new AdviceContentData();
		adviceContentData2.SetData(CurrentSentenceWordMap[1], CurrentWordMap[1], (PbAdviceContentType)0);
		list.Add(adviceContentData2);
		AdviceData adviceData = new AdviceData();
		adviceData.PhraseShowText(new List<AdviceContentData>(list), 1L);
		return adviceData.GetAdviceShowText();
	}

	public string GetCurrentShowText()
	{
		List<AdviceContentData> list = new List<AdviceContentData>();
		if (CurrentLineModel == ELineMode.SingleLine)
		{
			AdviceContentData adviceContentData = new AdviceContentData();
			adviceContentData.SetData(CurrentSentenceWordMap[0], CurrentWordMap[0], (PbAdviceContentType)0);
			list.Add(adviceContentData);
		}
		else
		{
			AdviceContentData adviceContentData2 = new AdviceContentData();
			adviceContentData2.SetData(CurrentSentenceWordMap[0], CurrentWordMap[0], (PbAdviceContentType)0);
			list.Add(adviceContentData2);
			AdviceContentData adviceContentData3 = new AdviceContentData();
			adviceContentData3.SetData(CurrentConjunctionId, 0, (PbAdviceContentType)1);
			list.Add(adviceContentData3);
			AdviceContentData adviceContentData4 = new AdviceContentData();
			adviceContentData4.SetData(CurrentSentenceWordMap[1], CurrentWordMap[1], (PbAdviceContentType)0);
			list.Add(adviceContentData4);
		}
		AdviceData adviceData = new AdviceData();
		adviceData.PhraseShowText(new List<AdviceContentData>(list), 0L);
		return adviceData.GetAdviceShowText();
	}

	public AdviceContentData[] GetCreateAdviceContent()
	{
		List<AdviceContentData> list = new List<AdviceContentData>();
		AdviceModel instance = Instance;
		Dictionary<int, int> currentSentenceWordMap = instance.CurrentSentenceWordMap;
		int currentConjunctionId = instance.CurrentConjunctionId;
		Dictionary<int, int> currentWordMap = instance.CurrentWordMap;
		int num = 0;
		foreach (KeyValuePair<int, int> item in currentSentenceWordMap)
		{
			int key = item.Key;
			int value = item.Value;
			if (value > 0 && (CurrentLineModel != ELineMode.SingleLine || key != 1))
			{
				int num2 = currentWordMap[key];
				if (num2 > 0)
				{
					num++;
					AdviceContentData adviceContentData = new AdviceContentData();
					adviceContentData.SetData(value, num2, (PbAdviceContentType)0);
					list.Add(adviceContentData);
				}
				if (num == 1 && CurrentLineModel != ELineMode.SingleLine && currentConjunctionId > 0)
				{
					AdviceContentData adviceContentData2 = new AdviceContentData();
					adviceContentData2.SetData(currentConjunctionId, 0, (PbAdviceContentType)1);
					list.Add(adviceContentData2);
				}
			}
		}
		if (instance.CurrentExpressionId > 0)
		{
			AdviceContentData adviceContentData3 = new AdviceContentData();
			adviceContentData3.SetData(instance.CurrentExpressionId, 0, (PbAdviceContentType)2);
			list.Add(adviceContentData3);
		}
		if (instance.CurrentSelectMotionId > 0)
		{
			AdviceContentData adviceContentData4 = new AdviceContentData();
			adviceContentData4.SetData(instance.CurrentSelectMotionId, 0, (PbAdviceContentType)3);
			list.Add(adviceContentData4);
		}
		return list.ToArray();
	}

	public static AdviceModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new AdviceModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AdviceModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
