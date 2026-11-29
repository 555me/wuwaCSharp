using System.Collections.Generic;

public abstract class RoleFavorClassifyDataBase
{
	protected int RoleId;

	public string TitleTableId = "";

	protected List<RoleFavorContentDataBase> ContentDataList = new List<RoleFavorContentDataBase>();

	public RoleFavorClassifyDataBase(string titleTableId, int roleId)
	{
		TitleTableId = titleTableId;
		RoleId = roleId;
	}

	protected abstract void InitContentDataList();

	public List<RoleFavorContentDataBase> GetContentDataList()
	{
		if (ContentDataList.Count == 0)
		{
			InitContentDataList();
		}
		return ContentDataList;
	}

	public RoleFavorContentDataBase? GetContentDataByIndex(int index)
	{
		if (index < 0 || index >= ContentDataList.Count)
		{
			return null;
		}
		return ContentDataList[index];
	}

	protected void SortContentDataList()
	{
		ContentDataList.Sort((RoleFavorContentDataBase a, RoleFavorContentDataBase b) =>
		{
			EFavorItemStatus itemStatus = GetItemStatus(a);
			EFavorItemStatus itemStatus2 = GetItemStatus(b);
			return (itemStatus != itemStatus2) ? (itemStatus2 - itemStatus) : (a.ConfigId - b.ConfigId);
		});
	}

	protected EFavorItemStatus GetItemStatus(RoleFavorContentDataBase contentData)
	{
		RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(RoleId);
		if (roleInstanceById == null)
		{
			return EFavorItemStatus.ItemLocked;
		}
		RoleFavorData favorData = roleInstanceById.GetFavorData();
		if (contentData.FavorContentType == EFavorContentType.Action)
		{
			return (EFavorItemStatus)MotionModel.Instance.GetRoleMotionState(roleInstanceById.GetRoleId(), contentData.ConfigId);
		}
		return favorData.GetFavorItemState(contentData.ConfigId, contentData.FavorContentType);
	}

	protected abstract EFavorTabType GetFavorTabType();
}
