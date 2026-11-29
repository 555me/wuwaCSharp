using Aki.Protocol;

namespace CSharpScript.Game.Module.InstanceDungeon.Define;

public class PrewarFormationData
{
	private int PlayerId;

	private int ConfigId;

	private int SkinId;

	private int Level;

	private bool IsReady;

	private int OnlineNumber = -1;

	private int Life;

	private int MaxLife = 1;

	private int Index;

	private int MultiSkillBranchId;

	public int GetPlayerId()
	{
		return PlayerId;
	}

	public void SetPlayerId(int value)
	{
		PlayerId = value;
	}

	public int GetConfigId()
	{
		return ConfigId;
	}

	public void SetConfigId(int value)
	{
		ConfigId = value;
	}

	public int GetSkinId()
	{
		return SkinId;
	}

	public void SetSkinId(int value)
	{
		SkinId = value;
	}

	public bool IsEmpty()
	{
		return ConfigId == 0;
	}

	public bool IsLeader()
	{
		int playerId = PlayerId;
		MatchTeamInfo? matchTeamInfo = InstanceDungeonModel.Instance.GetMatchTeamInfo();
		return playerId == ((matchTeamInfo != null) ? new int?(matchTeamInfo.HostId) : ((int?)null));
	}

	public bool IsSelf()
	{
		return PlayerId == CreatureModel.Instance.GetPlayerId();
	}

	public int GetLevel()
	{
		return Level;
	}

	public void SetLevel(int value)
	{
		Level = value;
	}

	public bool GetIsReady()
	{
		return IsReady;
	}

	public void SetIsReady(bool value)
	{
		IsReady = value;
	}

	public string GetPlayerName()
	{
		return InstanceDungeonModel.Instance.GetMatchTeamName(PlayerId) ?? "";
	}

	public string GetPlayerOnlineId()
	{
		return InstanceDungeonModel.Instance.GetMatchTeamOnlineId(PlayerId) ?? "";
	}

	public void SetOnlineNumber(int onlineNumber)
	{
		OnlineNumber = onlineNumber;
	}

	public int GetOnlineNumber()
	{
		return OnlineNumber;
	}

	public int GetLife()
	{
		return Life;
	}

	public void SetLife(int value)
	{
		Life = value;
	}

	public int GetMaxLife()
	{
		return MaxLife;
	}

	public void SetMaxLife(int value)
	{
		MaxLife = value;
	}

	public int GetIndex()
	{
		return Index;
	}

	public void SetIndex(int value)
	{
		Index = value;
	}

	public int GetMultiSkillBranchId()
	{
		return MultiSkillBranchId;
	}

	public void SetMultiSkillBranchId(int value)
	{
		MultiSkillBranchId = value;
	}
}
