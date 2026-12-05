using System.Collections.Generic;
using Aki.Config;

public class RoleFavorActionClassifyData : RoleFavorClassifyDataBase
{
	public EFavorActionType TypeParam = EFavorActionType.IdleAction;

	public RoleFavorActionClassifyData(string titleTableId, int roleId, EFavorActionType typeParam)
		: base(titleTableId, roleId)
	{
		TypeParam = typeParam;
	}

	protected override EFavorTabType GetFavorTabType()
	{
		return EFavorTabType.Action;
	}

	protected override void InitContentDataList()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		ContentDataList.Clear();
		RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(RoleId);
		if (roleInstanceById == null)
		{
			return;
		}
		int roleSkinId = roleInstanceById.GetRoleSkinId();
		IReadOnlyList<Motion> roleMotionByRoleSkinId = MotionConfig.Instance.GetRoleMotionByRoleSkinId(roleSkinId);
		if (roleMotionByRoleSkinId == null || roleMotionByRoleSkinId.Count == 0)
		{
			return;
		}
		List<Motion> list = new List<Motion>(roleMotionByRoleSkinId);
		list.Sort((Motion a, Motion b) => (a.Sort != b.Sort) ? a.Sort.CompareTo(b.Sort) : a.Id.CompareTo(b.Id));
		foreach (Motion item in list)
		{
			ContentDataList.Add(CreateActionContentData(item));
		}
	}

	private RoleFavorActionContentData CreateActionContentData(Motion config)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return new RoleFavorActionContentData(RoleId, TypeParam, config);
	}
}
