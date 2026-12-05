using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.BattleUi;

public class InputContinuously
{
	private bool LastState;

	private bool StartEnter;

	private float CurrentTime;

	private float AccumulationTime;

	public float InAirTime;

	public float InDelayExitTime;

	private float Duration;

	public float AutoGlideTime;

	public float DelayExitTime;

	private int[]? BuffList;

	private int[]? TagList;

	private readonly BaseTagComponent? TagComp;

	private readonly BaseBuffComponent? BuffComp;

	public InputContinuously(BaseTagComponent tagComp, BaseBuffComponent buffComp)
	{
		TagComp = tagComp;
		BuffComp = buffComp;
	}

	public void InitConfig()
	{
		Duration = ConfigCommonParamById.GetIntConfig("ConstantSprintEnterTime").Value;
		AutoGlideTime = ConfigCommonParamById.GetIntConfig("ConstantSprintAutoGlideTime").Value;
		DelayExitTime = ConfigCommonParamById.GetIntConfig("ConstantSprintSpecialStateOffset").Value;
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("ConstantSprintListeningBuffStopList");
		IReadOnlyList<string> stringArrayConfig = ConfigCommonParamById.GetStringArrayConfig("ConstantSprintListeningTagStopList");
		if (intArrayConfig != null && intArrayConfig.Count > 0)
		{
			BuffList = new int[intArrayConfig.Count];
			for (int i = 0; i < intArrayConfig.Count; i++)
			{
				BuffList[i] = intArrayConfig[i];
			}
		}
		if (stringArrayConfig != null && stringArrayConfig.Count > 0)
		{
			TagList = new int[stringArrayConfig.Count];
			for (int j = 0; j < stringArrayConfig.Count; j++)
			{
				int tagIdByName = GameplayTagUtils.GetTagIdByName(stringArrayConfig[j]);
				TagList[j] = tagIdByName;
			}
		}
	}

	public bool GetAutoMovingState()
	{
		BattleUiFormationData? formationData = BattleUiModel.Instance.FormationData;
		bool flag = formationData != null && formationData.AutoMovingSettingEnable && CheckTagAndBuff();
		if (LastState && !flag)
		{
			ResetAutoMovingState("不满足默认奔跑条件");
		}
		return flag;
	}

	public bool CheckTagAndBuff()
	{
		BaseTagComponent? tagComp = TagComp;
		if (tagComp == null || !tagComp.HasTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.保持持续奔跑"]))
		{
			return false;
		}
		return CheckForbiddenTagAndBuff();
	}

	public void SetAutoMovingState(bool value, bool start = false)
	{
		StartEnter = start;
		LastState = value;
		UpdateAutoMovingTag(value);
	}

	public void AddTimeAccumulation(float delta)
	{
		if (!CheckForbiddenTagAndBuff())
		{
			ClearTimeAccumulation();
			return;
		}
		CurrentTime += delta;
		AccumulationTime += delta;
	}

	public void ClearTimeAccumulation()
	{
		CurrentTime = 0f;
		AccumulationTime = 0f;
	}

	public void ResetAutoMovingState(string? context = null)
	{
		ClearTimeAccumulation();
		SetAutoMovingState(value: false);
		string.IsNullOrEmpty(context);
	}

	public void DeepCopy(InputContinuously other)
	{
		CurrentTime = other.CurrentTime;
		AccumulationTime = other.AccumulationTime;
		InAirTime = other.InAirTime;
		SetAutoMovingState(other.GetAutoMovingState());
	}

	public bool IsStartEnter()
	{
		return StartEnter;
	}

	public void ClearStartEnter()
	{
		StartEnter = false;
	}

	public bool CheckTimeDuration()
	{
		return AccumulationTime > Duration;
	}

	public float GetCurrentTime()
	{
		return CurrentTime;
	}

	public float GetDuration()
	{
		return Duration;
	}

	private bool CheckForbiddenTagAndBuff()
	{
		if (BuffList != null && BuffList.Length != 0)
		{
			for (int i = 0; i < BuffList.Length; i++)
			{
				int num = BuffList[i];
				BaseBuffComponent? buffComp = BuffComp;
				if (buffComp != null && buffComp.HasBuff(num))
				{
					return false;
				}
			}
		}
		if (TagList != null && TagList.Length != 0)
		{
			for (int j = 0; j < TagList.Length; j++)
			{
				int tagId = TagList[j];
				BaseTagComponent? tagComp = TagComp;
				if (tagComp != null && tagComp.HasTag(tagId))
				{
					return false;
				}
			}
		}
		return true;
	}

	private void UpdateAutoMovingTag(bool value)
	{
		if (value)
		{
			BaseTagComponent? tagComp = TagComp;
			if (tagComp == null || !tagComp.HasTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.保持持续奔跑"]))
			{
				TagComp?.AddTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.保持持续奔跑"]);
			}
		}
		if (!value)
		{
			BaseTagComponent? tagComp2 = TagComp;
			if (tagComp2 != null && tagComp2.HasTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.保持持续奔跑"]))
			{
				TagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.保持持续奔跑"]);
			}
		}
	}
}
