using System.Collections.Generic;
using Aki.Protocol;

public class SpecialSkillBuling(CharacterSpecialSkillComponent specialSkillComponent) : SpecialSkillBase(specialSkillComponent)
{
	private enum ESlotEnergyType
	{
		Empty,
		EnergyA,
		EnergyB,
		Max
	}

	private const int SLOT_COUNT = 4;

	private const int SLOT_BITS = 2;

	private const int SLOT_MASK = 3;

	private const EAttributeType slotSpecialEnergyType = (EAttributeType)62;

	private Entity? EntityRef;

	private BaseAttributeComponent? AttributeComponent;

	private RoleTagComponent? TagComponent;

	private CharacterActorComponent? ActorComponent;

	private readonly List<int> SpecialEnergyTypeList = new List<int>();

	private Dictionary<int, int>? SpecialEnergyTagMap;

	private bool IsAddAttributeListener;

	private int? CurrentTag;

	private readonly List<int> UiTagList = new List<int>();

	public override void OnStart()
	{
		EntityRef = ((EntityComponent)SpecialSkillComponent).Entity;
		AttributeComponent = EntityRef.GetComponent<BaseAttributeComponent>();
		TagComponent = EntityRef.GetComponent<RoleTagComponent>();
		ActorComponent = EntityRef.CheckGetComponent<CharacterActorComponent>();
		InitSpecialEnergy();
		CharacterActorComponent? actorComponent = ActorComponent;
		if (actorComponent != null && actorComponent.IsRoleAndCtrlByMe)
		{
			if (AttributeComponent != null)
			{
				AttributeComponent.AddListener((EAttributeType)62, OnAttributeChanged);
				IsAddAttributeListener = true;
			}
			InitSlotEnergyTags();
			SetSpecialEnergyTag();
		}
	}

	public override void OnEnd()
	{
		if (IsAddAttributeListener)
		{
			AttributeComponent?.RemoveListener((EAttributeType)62, OnAttributeChanged);
		}
	}

	private void InitSpecialEnergy()
	{
		SpecialEnergyTypeList.Clear();
		UiTagList.Clear();
		int num = (int)(AttributeComponent?.GetCurrentValue((EAttributeType)62) ?? 0f);
		for (int i = 0; i < 4; i++)
		{
			int num2 = (4 - i - 1) * 2;
			int num3 = (num & (3 << num2)) >> num2;
			UiTagList.Add(0);
			if (num3 > 0)
			{
				SpecialEnergyTypeList.Add(num3);
				int uiTag = GetUiTag(i, num3);
				if (uiTag != 0)
				{
					TagComponent?.AddTag(uiTag);
				}
				UiTagList[i] = uiTag;
			}
		}
	}

	public void ModifySlotSpecialEnergy(int[] numberParams)
	{
		int? num = ((numberParams.Length > 1) ? new int?(numberParams[1]) : ((int?)null));
		if (!num.HasValue || !CharacterAttributeTypes.specialEnergyIds.Contains((EAttributeType)num.Value))
		{
			return;
		}
		int? num2 = ((numberParams.Length > 2) ? new int?(numberParams[2]) : ((int?)null));
		if (num2.HasValue && num2.Value >= 0 && num2.Value < 3)
		{
			if (num2.Value == 0)
			{
				int removeNum = ((numberParams.Length <= 3) ? 1 : numberParams[3]);
				RemoveSlotSpecialEnergy(num.Value, removeNum);
			}
			else
			{
				AddSlotSpecialEnergy(num.Value, num2.Value);
			}
		}
	}

	public void AddSlotSpecialEnergy(int attributeId, int energyType)
	{
		if (SpecialEnergyTypeList.Count == 4)
		{
			SpecialEnergyTypeList.RemoveAt(0);
		}
		SpecialEnergyTypeList.Add(energyType);
		SetSpecialEnergyTag();
		SaveSpecialEnergy();
	}

	public void RemoveSlotSpecialEnergy(int attributeId, int removeNum = 1)
	{
		for (int i = 0; i < removeNum; i++)
		{
			if (SpecialEnergyTypeList.Count > 0)
			{
				SpecialEnergyTypeList.RemoveAt(SpecialEnergyTypeList.Count - 1);
			}
		}
		SetSpecialEnergyTag();
		SaveSpecialEnergy();
	}

	private void SaveSpecialEnergy()
	{
		int num = 0;
		foreach (int specialEnergyType in SpecialEnergyTypeList)
		{
			num <<= 2;
			num += specialEnergyType;
		}
		AttributeComponent?.SetBaseValue((EAttributeType)62, num);
	}

	public int GetSpecialEnergyType(int index)
	{
		if (index < 0 || index >= SpecialEnergyTypeList.Count)
		{
			return 0;
		}
		return SpecialEnergyTypeList[index];
	}

	private void OnAttributeChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		if (newValue == 0f && SpecialEnergyTypeList.Count != 0)
		{
			SpecialEnergyTypeList.Clear();
		}
	}

	private void InitSlotEnergyTags()
	{
		if (SpecialEnergyTagMap == null)
		{
			SpecialEnergyTagMap = new Dictionary<int, int>();
			int key = 6;
			SpecialEnergyTagMap[key] = GameplayTagDefine.EGameplayTagId["角色.BulingMd10011.卦象.结算准备.1AB"];
			int key2 = 9;
			SpecialEnergyTagMap[key2] = GameplayTagDefine.EGameplayTagId["角色.BulingMd10011.卦象.结算准备.2BA"];
			int key3 = 5;
			SpecialEnergyTagMap[key3] = GameplayTagDefine.EGameplayTagId["角色.BulingMd10011.卦象.结算准备.3AA"];
			int key4 = 10;
			SpecialEnergyTagMap[key4] = GameplayTagDefine.EGameplayTagId["角色.BulingMd10011.卦象.结算准备.4BB"];
			int key5 = 1;
			SpecialEnergyTagMap[key5] = GameplayTagDefine.EGameplayTagId["角色.BulingMd10011.卦象.结算准备.5A"];
			int key6 = 2;
			SpecialEnergyTagMap[key6] = GameplayTagDefine.EGameplayTagId["角色.BulingMd10011.卦象.结算准备.6B"];
			int key7 = 0;
			SpecialEnergyTagMap[key7] = GameplayTagDefine.EGameplayTagId["角色.BulingMd10011.卦象.结算准备.空"];
		}
	}

	private int? GetSpecialEnergyTag()
	{
		if (SpecialEnergyTypeList.Count == 0)
		{
			return SpecialEnergyTagMap?.GetValueOrDefault(0);
		}
		if (SpecialEnergyTypeList.Count == 1)
		{
			return SpecialEnergyTagMap?.GetValueOrDefault(SpecialEnergyTypeList[0]);
		}
		int num = SpecialEnergyTypeList.Count - 1;
		int index = num - 1;
		int key = (SpecialEnergyTypeList[index] << 2) + SpecialEnergyTypeList[num];
		return SpecialEnergyTagMap?.GetValueOrDefault(key);
	}

	private void SetSpecialEnergyTag()
	{
		int? specialEnergyTag = GetSpecialEnergyTag();
		if ((!specialEnergyTag.HasValue && CurrentTag.HasValue) || specialEnergyTag.HasValue)
		{
			TagComponent?.RemoveTag(CurrentTag);
			CurrentTag = null;
		}
		if (specialEnergyTag.HasValue)
		{
			TagComponent?.AddTag(specialEnergyTag.Value);
			CurrentTag = specialEnergyTag.Value;
		}
		for (int i = 0; i < 4; i++)
		{
			int num = UiTagList[i];
			int uiTag = GetUiTag(i, (i < SpecialEnergyTypeList.Count) ? SpecialEnergyTypeList[i] : 0);
			if (num == 0 || num != uiTag)
			{
				if (num != 0)
				{
					TagComponent?.RemoveTag(num);
				}
				if (uiTag != 0)
				{
					TagComponent?.AddTag(uiTag);
				}
				UiTagList[i] = uiTag;
			}
		}
	}

	private int GetUiTag(int index, int energyType)
	{
		switch (energyType)
		{
		case 1:
			switch (index)
			{
			case 0:
				return GameplayTagDefine.EGameplayTagId["角色.BulingMd10011.卦象.UI标识.A1"];
			case 1:
				return GameplayTagDefine.EGameplayTagId["角色.BulingMd10011.卦象.UI标识.A2"];
			case 2:
				return GameplayTagDefine.EGameplayTagId["角色.BulingMd10011.卦象.UI标识.A3"];
			case 3:
				return GameplayTagDefine.EGameplayTagId["角色.BulingMd10011.卦象.UI标识.A4"];
			}
			break;
		case 2:
			switch (index)
			{
			case 0:
				return GameplayTagDefine.EGameplayTagId["角色.BulingMd10011.卦象.UI标识.B1"];
			case 1:
				return GameplayTagDefine.EGameplayTagId["角色.BulingMd10011.卦象.UI标识.B2"];
			case 2:
				return GameplayTagDefine.EGameplayTagId["角色.BulingMd10011.卦象.UI标识.B3"];
			case 3:
				return GameplayTagDefine.EGameplayTagId["角色.BulingMd10011.卦象.UI标识.B4"];
			}
			break;
		}
		return 0;
	}
}
