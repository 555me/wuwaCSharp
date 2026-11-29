using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class TCsvWuWaGoLevelData
{
	private Aki.TDConfigMgr.Component.Fb.TCsvWuWaGoLevelData FbInstance;

	private List<IWuWaGoGridData> _GridDatasCache;

	private bool _GridDatasInited;

	private List<IWuWaGoRoleInfo> _RoleListCache;

	private bool _RoleListInited;

	public virtual string Key => FbInstance.Key;

	public virtual List<IWuWaGoGridData> GridDatas
	{
		get
		{
			if (_GridDatasInited)
			{
				return _GridDatasCache;
			}
			_GridDatasInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IWuWaGoGridData> gridDatas = FbInstance.GridDatas;
				if (gridDatas != null)
				{
					_GridDatasCache = new List<IWuWaGoGridData>(gridDatas.Count);
					for (int i = 0; i < gridDatas.Count; i++)
					{
						_GridDatasCache.Add(IWuWaGoGridData.Create(gridDatas[i]));
					}
				}
			}
			return _GridDatasCache;
		}
	}

	public virtual List<IWuWaGoRoleInfo> RoleList
	{
		get
		{
			if (_RoleListInited)
			{
				return _RoleListCache;
			}
			_RoleListInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IWuWaGoRoleInfo> roleList = FbInstance.RoleList;
				if (roleList != null)
				{
					_RoleListCache = new List<IWuWaGoRoleInfo>(roleList.Count);
					for (int i = 0; i < roleList.Count; i++)
					{
						_RoleListCache.Add(IWuWaGoRoleInfo.Create(roleList[i]));
					}
				}
			}
			return _RoleListCache;
		}
	}

	public static TCsvWuWaGoLevelData Create(Aki.TDConfigMgr.Component.Fb.TCsvWuWaGoLevelData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new TCsvWuWaGoLevelData
		{
			FbInstance = instance
		};
	}
}
