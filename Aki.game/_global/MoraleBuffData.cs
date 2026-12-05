using Aki.Config;
using CSharpScript.Game.Module.Battle;

public class MoraleBuffData
{
	public int Id;

	public MoraleLvPower Config;

	public bool IsSelect;

	public int StartStageLv;

	public int EndStageLv;

	public int Index;

	public static MoraleBuffData Create(MoraleLvPower cfg)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		MoraleBuffData moraleBuffData = new MoraleBuffData(cfg);
		moraleBuffData.Init();
		return moraleBuffData;
	}

	private MoraleBuffData(MoraleLvPower cfg)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Id = cfg.Id;
		Config = cfg;
	}

	private void Init()
	{
		EndStageLv = Config.LvStage;
	}

	public void SetStartStageLv(int lv)
	{
		StartStageLv = lv;
	}

	public void SetIndex(int index)
	{
		Index = index;
	}

	public EMoraleBuffState GetActiveState()
	{
		int lvStage = Config.LvStage;
		int moraleLevel = MoraleBattleModel.Instance.GetMoraleLevel();
		if (moraleLevel >= lvStage)
		{
			return EMoraleBuffState.Active;
		}
		int tempMoraleLevel = MoraleBattleModel.Instance.GetTempMoraleLevel();
		if (moraleLevel + tempMoraleLevel >= lvStage)
		{
			return EMoraleBuffState.TempActive;
		}
		return EMoraleBuffState.NotActive;
	}

	public bool IsActive()
	{
		return GetActiveState() == EMoraleBuffState.Active;
	}

	public bool IsTempActive()
	{
		return GetActiveState() == EMoraleBuffState.TempActive;
	}

	public bool IsNotActive()
	{
		return GetActiveState() == EMoraleBuffState.NotActive;
	}

	public bool IsActiveOrTempActive()
	{
		EMoraleBuffState activeState = GetActiveState();
		if (activeState != EMoraleBuffState.Active)
		{
			return activeState == EMoraleBuffState.TempActive;
		}
		return true;
	}

	public void SetSelectState(bool isSelect)
	{
		IsSelect = isSelect;
	}
}
