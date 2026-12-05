using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol.Summon;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;

[Model(0)]
public class ComboTeachingModel : ModelBase
{
	private long UseSkillIdInternal;

	private float UseSkillTimeInternal;

	private bool PreNextAttrInternal;

	private bool NextAttrInternal;

	private int CurrentNodeIndexInternal;

	private long NextAttrSkillIdInternal;

	private readonly List<long> AddBuffListInternal = new List<long>();

	private readonly List<string> AddTagListInternal = new List<string>();

	private int RecoveryComboIdInternal;

	private bool IsEmitInternal;

	private bool IsCloseInternal;

	private float BeforeJumpTimeInternal;

	private bool InitStartInternal;

	private static ComboTeachingModel? _Instance;

	public float BeforeJumpTime
	{
		get
		{
			return BeforeJumpTimeInternal;
		}
		set
		{
			BeforeJumpTimeInternal = value;
		}
	}

	public bool IsClose
	{
		get
		{
			return IsCloseInternal;
		}
		set
		{
			IsCloseInternal = value;
		}
	}

	public bool IsEmit
	{
		get
		{
			return IsEmitInternal;
		}
		set
		{
			IsEmitInternal = value;
		}
	}

	public int RecoveryComboId
	{
		get
		{
			return RecoveryComboIdInternal;
		}
		set
		{
			RecoveryComboIdInternal = value;
		}
	}

	public List<long> AddBuffList => AddBuffListInternal;

	public List<string> AddTagList => AddTagListInternal;

	public long NextAttrSkillId
	{
		get
		{
			return NextAttrSkillIdInternal;
		}
		set
		{
			NextAttrSkillIdInternal = value;
		}
	}

	public long UseSkillId
	{
		get
		{
			return UseSkillIdInternal;
		}
		set
		{
			UseSkillIdInternal = value;
		}
	}

	public float UseSkillTime
	{
		get
		{
			return UseSkillTimeInternal;
		}
		set
		{
			UseSkillTimeInternal = value;
		}
	}

	public bool PreNextAttr
	{
		get
		{
			return PreNextAttrInternal;
		}
		set
		{
			PreNextAttrInternal = value;
		}
	}

	public bool NextAttr
	{
		get
		{
			return NextAttrInternal;
		}
		set
		{
			PreNextAttrInternal = NextAttrInternal;
			NextAttrInternal = value;
		}
	}

	public int CurrentNodeIndex
	{
		get
		{
			return CurrentNodeIndexInternal;
		}
		set
		{
			CurrentNodeIndexInternal = value;
			EventSystem.Instance.Emit(EEventName.ComboTeachingIndexUpdate);
		}
	}

	public bool InitStart
	{
		get
		{
			bool initStartInternal = InitStartInternal;
			InitStartInternal = false;
			return initStartInternal;
		}
		set
		{
			InitStartInternal = value;
		}
	}

	public static ComboTeachingModel Instance => _Instance;

	public void RefreshComboList(int comboId)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		CurrentNodeIndex = 0;
		Nullable comboTeachingConfig = ComboTeachingConfig.Instance.GetComboTeachingConfig(comboId);
		int entityIdNoBlueprint = Global.BaseCharacter.GetEntityIdNoBlueprint();
		Entity val = EntitySystem.Instance.Get(entityIdNoBlueprint);
		BaseTagComponent baseTagComponent = ((val != null) ? val.GetComponent<BaseTagComponent>() : null);
		CharacterBuffComponent characterBuffComponent = ((val != null) ? val.GetComponent<CharacterBuffComponent>() : null);
		foreach (string addTag in AddTagList)
		{
			baseTagComponent?.RemoveTag(GameplayTagUtils.GetTagIdByName(addTag));
		}
		AddTagList.Clear();
		ComboTeaching value;
		foreach (KeyValuePair<string, List<string>> item in ComboTeachingDefine.banKeyMap)
		{
			value = comboTeachingConfig.Value;
			if (Array.IndexOf(value.InputEnums(), item.Key) < 0)
			{
				AddTagList.AddRange(item.Value);
			}
		}
		foreach (string addTag2 in AddTagList)
		{
			int tagIdByName = GameplayTagUtils.GetTagIdByName(addTag2);
			if (baseTagComponent != null && !baseTagComponent.HasTag(tagIdByName))
			{
				baseTagComponent?.AddTag(tagIdByName);
			}
		}
		foreach (long addBuff in AddBuffList)
		{
			if (characterBuffComponent != null && characterBuffComponent.GetBuffTotalStackById(addBuff) > 0)
			{
				characterBuffComponent?.RemoveBuff(addBuff, -1, "ComboTeachingView.RefreshComboList");
			}
		}
		AddBuffList.Clear();
		value = comboTeachingConfig.Value;
		foreach (long item2 in value.AddBuffIDIter())
		{
			AddBuffList.Add(item2);
		}
		foreach (long addBuff2 in AddBuffList)
		{
			characterBuffComponent?.AddBuff(addBuff2, new AddBuffParam
			{
				InstigatorId = (characterBuffComponent?.CreatureDataId ?? 0),
				Reason = "CombatTeachingView.RefreshComboList"
			});
		}
		value = comboTeachingConfig.Value;
		foreach (int item3 in value.GuideIDIter())
		{
			GuideController.Instance.TryStartGuide(item3);
		}
	}

	public void OnComboListEnd()
	{
		if (Global.BaseCharacter == null)
		{
			AddBuffList.Clear();
			AddTagList.Clear();
			return;
		}
		int entityIdNoBlueprint = Global.BaseCharacter.GetEntityIdNoBlueprint();
		Entity val = EntitySystem.Instance.Get(entityIdNoBlueprint);
		BaseTagComponent baseTagComponent = ((val != null) ? val.GetComponent<BaseTagComponent>() : null);
		foreach (string addTag in AddTagList)
		{
			baseTagComponent?.RemoveTag(GameplayTagUtils.GetTagIdByName(addTag));
		}
		AddTagList.Clear();
		CharacterBuffComponent characterBuffComponent = ((val != null) ? val.GetComponent<CharacterBuffComponent>() : null);
		foreach (long addBuff in AddBuffList)
		{
			if (characterBuffComponent != null && characterBuffComponent.GetBuffTotalStackById(addBuff) > 0)
			{
				characterBuffComponent?.RemoveBuff(addBuff, -1, "ComboTeachingView.OnBeforeDestroy");
			}
		}
		AddBuffList.Clear();
	}

	public IComboTeachingInfo CreateComboNodeInfo(int index, ComboTeaching comboConfig)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		ComboTeachingCondition value = ComboTeachingConfig.Instance.GetComboTeachingConditionConfig(comboConfig.CommandID()[index]).Value;
		BaseCheckCondition successChecker = ComboTeachingController.Instance.GetSuccessChecker(value.CompleteCondition, value.CompleteParam);
		List<BaseCheckCondition> list = new List<BaseCheckCondition>();
		List<BaseCheckCondition> list2 = new List<BaseCheckCondition>();
		for (int i = 0; i < value.FailedCondition().Length; i++)
		{
			int type = value.FailedCondition()[i];
			string conditionString = ((value.FailedParamLength > i) ? value.FailedParam()[i] : "");
			BaseCheckCondition failChecker = ComboTeachingController.Instance.GetFailChecker(type, conditionString);
			switch (failChecker.Type)
			{
			case EComboTeachingCheckType.Event:
				list2.Add(failChecker);
				break;
			case EComboTeachingCheckType.Update:
				list.Add(failChecker);
				break;
			}
		}
		bool num = index >= comboConfig.KeyIDLength || string.IsNullOrEmpty(comboConfig.KeyID(index));
		ComboTeachingInfo comboTeachingInfo = new ComboTeachingInfo
		{
			Index = index,
			Config = comboConfig,
			HoldTotalTime = 0f,
			SuccessCondition = successChecker,
			FailUpdateCondition = list,
			FailEventCondition = list2,
			IsEmit = false,
			IsHoldAction = false,
			IsShowTag = false,
			ActionInfo = "",
			NeedTickSummon = true,
			SuccessDelay = value.CompleteDelay,
			FailDelay = value.FailDelay
		};
		if (num)
		{
			return comboTeachingInfo;
		}
		string text = comboConfig.KeyID(index).Split(';')[0];
		bool flag = text.Contains('#');
		bool isShowTag = comboConfig.IconTagTextLength > index && comboConfig.IconTagText(index) != "";
		float holdTotalTime = (flag ? float.Parse(text.Split('#')[1]) : 0f);
		comboTeachingInfo.IsHoldAction = flag;
		comboTeachingInfo.IsShowTag = isShowTag;
		comboTeachingInfo.HoldTotalTime = holdTotalTime;
		comboTeachingInfo.ActionInfo = (flag ? text.Split('#')[0] : text);
		return comboTeachingInfo;
	}

	public void ResetComboConfig()
	{
		UseSkillId = 0L;
		UseSkillTime = 0f;
		NextAttr = false;
		PreNextAttr = false;
	}

	public bool CheckFailCondition(IComboTeachingInfo data, EComboTeachingFailCondition condition)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		ComboTeaching config = data.Config;
		int index = data.Index;
		ComboTeachingCondition value = ComboTeachingConfig.Instance.GetComboTeachingConditionConfig(config.CommandID()[index]).Value;
		return Array.IndexOf(value.FailedCondition(), (int)condition) >= 0;
	}

	public void OnCurIndexChanged(IComboTeachingInfo data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		ComboTeaching config = data.Config;
		int index = data.Index;
		ComboTeachingCondition value = ComboTeachingConfig.Instance.GetComboTeachingConditionConfig(config.CommandID()[index]).Value;
		if (value.RemoveBuff().Length == 0 && value.RemoveBullet().Length == 0)
		{
			_ = value.SummonPos;
		}
		string text = "";
		foreach (BaseCheckCondition item in data.FailUpdateCondition)
		{
			text += $"{(EComboTeachingFailCondition)item.GetConditionType()}={item.OriginString};";
		}
		string text2 = "";
		foreach (BaseCheckCondition item2 in data.FailEventCondition)
		{
			text2 += $"{(EComboTeachingFailCondition)item2.GetConditionType()}={item2.OriginString};";
		}
		int entityIdNoBlueprint = Global.BaseCharacter.GetEntityIdNoBlueprint();
		Entity val = EntitySystem.Instance.Get(entityIdNoBlueprint);
		if (value.RemoveBuff().Length != 0)
		{
			CharacterBuffComponent characterBuffComponent = ((val != null) ? val.GetComponent<CharacterBuffComponent>() : null);
			int[] array = value.RemoveBuff();
			foreach (int num in array)
			{
				if (characterBuffComponent != null && characterBuffComponent.GetBuffTotalStackById(num) > 0)
				{
					characterBuffComponent?.RemoveBuff(num, -1, "ComboTeachingView.OnNodeStart");
				}
			}
		}
		if (value.RemoveBullet().Length != 0)
		{
			OrderedDictionary<int, BulletEntity> bulletEntityMap = BulletModel.Instance.GetBulletEntityMap();
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			foreach (KeyValuePair<int, BulletEntity> item3 in bulletEntityMap)
			{
				dictionary[item3.Value.GetBulletInfo().BulletRowName] = ((ObjectBase)item3.Value).Id;
			}
			string[] array2 = value.RemoveBullet();
			foreach (string text3 in array2)
			{
				string text4 = "";
				bool summonChild = false;
				if (text3.Contains(';'))
				{
					string[] array3 = text3.Split(';');
					text4 = array3[0];
					summonChild = bool.Parse(array3[1]);
				}
				else
				{
					text4 = text3;
				}
				if (dictionary.TryGetValue(text4, out var value2))
				{
					BulletController.Instance.DestroyBullet(value2, summonChild);
				}
			}
		}
		if (value.SummonPos != 0 && data.NeedTickSummon)
		{
			CheckSummonBuffAdd(data);
		}
		else
		{
			data.NeedTickSummon = false;
		}
	}

	public void CheckSummonBuffAdd(IComboTeachingInfo data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		ComboTeaching config = data.Config;
		int index = data.Index;
		ComboTeachingCondition value = ComboTeachingConfig.Instance.GetComboTeachingConditionConfig(config.CommandID()[index]).Value;
		int summonPos = value.SummonPos;
		if (summonPos == 0)
		{
			data.NeedTickSummon = false;
			return;
		}
		EntityHandle summonedEntityByOwnerId = PhantomUtil.GetSummonedEntityByOwnerId(Global.BaseCharacter.GetEntityIdNoBlueprint(), (ESummonType)2, summonPos);
		if (summonedEntityByOwnerId == null)
		{
			return;
		}
		WorldEntity? entity = summonedEntityByOwnerId.Entity;
		CharacterBuffComponent characterBuffComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterBuffComponent>() : null);
		if (characterBuffComponent != null)
		{
			int[] array = value.SummonRemoveBuff();
			foreach (int num in array)
			{
				characterBuffComponent.RemoveBuff(num, -1, "ComboTeachingView.SummonRemoveBuff");
			}
			array = value.SummonAddBuff();
			foreach (int num2 in array)
			{
				characterBuffComponent.AddBuff(num2, new AddBuffParam
				{
					InstigatorId = characterBuffComponent.CreatureDataId,
					Reason = "CombatTeachingView.SummonAddBuff"
				});
			}
		}
		data.NeedTickSummon = false;
	}

	public static ComboTeachingModel GetOrCreateInstance()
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
		_Instance = new ComboTeachingModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ComboTeachingModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
