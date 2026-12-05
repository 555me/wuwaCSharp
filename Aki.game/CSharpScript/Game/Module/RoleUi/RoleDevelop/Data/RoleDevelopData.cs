namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.Data;

public class RoleDevelopData
{
	private int Id;

	private RoleDevelopRoleBaseData? DevelopRoleData;

	private RoleDevelopProjectBaseData? DevelopProjectData;

	public RoleDevelopData(int id)
	{
		Id = id;
	}

	public int GetId()
	{
		return Id;
	}

	public RoleDevelopRoleBaseData GetDevelopRoleData()
	{
		bool flag = RoleDevelopUtil.IsProspectRole(Id);
		ERoleDevelopRoleType eRoleDevelopRoleType = (flag ? ERoleDevelopRoleType.Prospect : ERoleDevelopRoleType.Normal);
		if (DevelopRoleData != null && DevelopRoleData.GetRoleType() == eRoleDevelopRoleType)
		{
			return DevelopRoleData;
		}
		DevelopRoleData = (flag ? ((RoleDevelopRoleBaseData)new RoleDevelopRoleProspectData(Id)) : ((RoleDevelopRoleBaseData)new RoleDevelopRoleData(Id)));
		return DevelopRoleData;
	}

	public RoleDevelopProjectBaseData GetProjectData()
	{
		bool flag = RoleDevelopUtil.IsProspectRole(Id);
		ERoleDevelopRoleType eRoleDevelopRoleType = (flag ? ERoleDevelopRoleType.Prospect : ERoleDevelopRoleType.Normal);
		if (DevelopProjectData != null && DevelopProjectData.GetRoleType() == eRoleDevelopRoleType)
		{
			return DevelopProjectData;
		}
		RoleDevelopRoleBaseData developRoleData = GetDevelopRoleData();
		DevelopProjectData = (flag ? ((RoleDevelopProjectBaseData)new RoleDevelopProjectProspectData(Id, developRoleData)) : ((RoleDevelopProjectBaseData)new RoleDevelopProjectData(Id, developRoleData)));
		return DevelopProjectData;
	}

	public ERoleDevelopHotRoleTag GetHotRoleTag()
	{
		if (!RoleDevelopUtil.IsHotRoleDevelopValid(Id))
		{
			return ERoleDevelopHotRoleTag.None;
		}
		int typeId = RoleDevConfig.Instance.GetRoleDevProsListConfig(Id).TypeId;
		if (typeId == 1 && RoleDevelopUtil.IsRoleInProspectTime(Id))
		{
			return ERoleDevelopHotRoleTag.Forecast;
		}
		if (typeId == 2 && RoleDevelopUtil.IsRoleInProspectTime(Id))
		{
			return ERoleDevelopHotRoleTag.Rerun;
		}
		if (typeId == 3 && RoleDevelopUtil.IsRoleInProspectTime(Id))
		{
			return ERoleDevelopHotRoleTag.Rerun;
		}
		if (RoleDevelopUtil.GetHotRoleGachaId(Id, checkValid: true).HasValue)
		{
			return ERoleDevelopHotRoleTag.Summon;
		}
		return ERoleDevelopHotRoleTag.None;
	}
}
