using System.Collections.Generic;
using CSharpScript.Core.Common;

public class WorldTeamPlayerFightInfo
{
	private readonly int PlayerIdInternal;

	private string NameInternal;

	private int CurRoleIdInternal;

	private List<WorldTeamRoleInfo> RoleInfosInternal;

	private readonly string ThirdPartyIdInternal;

	private readonly string ThirdPartyOnlineNameInternal;

	public int PlayerId => PlayerIdInternal;

	public int CurRoleId
	{
		get
		{
			return CurRoleIdInternal;
		}
		set
		{
			CurRoleIdInternal = value;
		}
	}

	public List<WorldTeamRoleInfo> RoleInfos
	{
		get
		{
			return RoleInfosInternal;
		}
		set
		{
			RoleInfosInternal = value;
		}
	}

	public string Name
	{
		get
		{
			return NameInternal;
		}
		set
		{
			NameInternal = value;
		}
	}

	public string ThirdPartyOnlineName => ThirdPartyOnlineNameInternal;

	public string ThirdPartyId => ThirdPartyIdInternal;

	public WorldTeamPlayerFightInfo(string name, int playerId, int curRoleId, string playStationOnlineName, string playStationAccountId, string xboxUserId, string xboxOnlineName, List<WorldTeamRoleInfo> roleInfos)
	{
		NameInternal = name;
		PlayerIdInternal = playerId;
		RoleInfosInternal = roleInfos;
		CurRoleIdInternal = curRoleId;
		if (Info.Instance.IsPs5Platform())
		{
			ThirdPartyIdInternal = playStationAccountId;
			ThirdPartyOnlineNameInternal = playStationOnlineName;
		}
		else
		{
			ThirdPartyIdInternal = xboxUserId;
			ThirdPartyOnlineNameInternal = xboxOnlineName;
		}
	}

	public WorldTeamRoleInfo? GetRoleInfoByConfigId(int configId)
	{
		foreach (WorldTeamRoleInfo item in RoleInfosInternal)
		{
			if (item.RoleId == configId)
			{
				return item;
			}
		}
		return null;
	}
}
