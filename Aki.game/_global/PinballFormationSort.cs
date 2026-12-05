using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball;
using CSharpScript.Game.Module.RoleUi;

public class PinballFormationSort : CommonSort<EPinballFormation>
{
	private int SortQuality(object a, object b, bool isAscending, params object[] parameters)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		int num = (int)a;
		int num2 = (int)b;
		int selectRoleFormationNumber = PinballModel.Instance.GetSelectRoleFormationNumber(num);
		int selectRoleFormationNumber2 = PinballModel.Instance.GetSelectRoleFormationNumber(num2);
		bool flag = selectRoleFormationNumber != 0;
		bool flag2 = selectRoleFormationNumber2 != 0;
		if (flag | flag2)
		{
			if (flag != flag2)
			{
				int num3 = (flag ? 1 : 0);
				return (flag2 ? 1 : 0) - num3;
			}
			return selectRoleFormationNumber - selectRoleFormationNumber2;
		}
		int num4 = (PinballModel.Instance.IsRecommendRole(num) ? 1 : 0);
		int num5 = (PinballModel.Instance.IsRecommendRole(num2) ? 1 : 0);
		if (num4 != num5)
		{
			return (num4 - num5) * (isAscending ? 1 : (-1));
		}
		PinballRoleConfig value = PinballConfig.Instance.GetPinballRoleConfigById(num).Value;
		int roleId = value.RoleId;
		RoleInfo value2 = RoleConfig.Instance.GetRoleConfig(roleId).Value;
		int qualityId = value2.QualityId;
		value = PinballConfig.Instance.GetPinballRoleConfigById(num2).Value;
		int roleId2 = value.RoleId;
		value2 = RoleConfig.Instance.GetRoleConfig(roleId2).Value;
		int qualityId2 = value2.QualityId;
		if (qualityId != qualityId2)
		{
			return (qualityId - qualityId2) * (isAscending ? 1 : (-1));
		}
		int roleLevel = PinballModel.Instance.GetRoleLevel(num);
		int roleLevel2 = PinballModel.Instance.GetRoleLevel(num2);
		if (roleLevel != roleLevel2)
		{
			return (roleLevel2 - roleLevel) * (isAscending ? 1 : (-1));
		}
		return (num - num2) * (isAscending ? 1 : (-1));
	}

	protected override void OnInitSortMap()
	{
		SortMap[EPinballFormation.Quality] = SortQuality;
	}
}
