using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Module.InstanceDungeon;

public class UiInteractRouletteData
{
	private double OpenTime;

	private double CloseTime;

	public int OldRound;

	public int NewRound;

	public bool IsStart;

	public long UseSkillId;

	public double DurationTime => CloseTime - OpenTime;

	public void TriggerOpen()
	{
		Reset();
		IsStart = true;
		OpenTime = Time.Instance.ServerTimeStamp;
		OldRound = GetWaveCount();
		UseSkillId = GetUseSkillId();
	}

	public void TriggerClose()
	{
		CloseTime = Time.Instance.ServerTimeStamp;
		NewRound = GetWaveCount();
		IsStart = false;
	}

	public void Reset()
	{
		OpenTime = 0.0;
		CloseTime = 0.0;
		OldRound = 0;
		NewRound = 0;
		UseSkillId = 0L;
		IsStart = false;
	}

	private int GetWaveCount()
	{
		InstanceDungeonInfo instanceDungeonInfo = InstanceDungeonModel.Instance.GetInstanceDungeonInfo();
		if (instanceDungeonInfo?.Tree == null)
		{
			return 0;
		}
		VarDefinePb treeVarByKey = instanceDungeonInfo.Tree.GetTreeVarByKey(EGradingSystemVarTypeExtensions.ToEnumString((EGradingSystemVarType)2));
		if (treeVarByKey == null)
		{
			return 0;
		}
		return (int)MathUtils.Instance.LongToNumber(treeVarByKey.Int);
	}

	private long GetUseSkillId()
	{
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		object obj;
		if (getCurrentEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseSkillComponent>() : null);
		}
		BaseSkillComponent baseSkillComponent = (BaseSkillComponent)obj;
		if (baseSkillComponent?.CurrentSkill == null)
		{
			return 0L;
		}
		return baseSkillComponent.CurrentSkill.SkillId;
	}
}
