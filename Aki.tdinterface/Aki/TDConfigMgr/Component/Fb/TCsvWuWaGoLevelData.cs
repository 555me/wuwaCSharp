using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class TCsvWuWaGoLevelData
{
	private Aki.UniverseEditor.Interface.Fbs.Component.TCsvWuWaGoLevelData Instance;

	private List<IWuWaGoGridData> _GridDatasCache;

	private bool _GridDatasInited;

	private List<IWuWaGoRoleInfo> _RoleListCache;

	private bool _RoleListInited;

	public virtual string Key => Instance.Key;

	public virtual List<IWuWaGoGridData> GridDatas
	{
		get
		{
			if (_GridDatasInited)
			{
				return _GridDatasCache;
			}
			_GridDatasInited = true;
			int gridDatasLength = Instance.GridDatasLength;
			_GridDatasCache = new List<IWuWaGoGridData>(gridDatasLength);
			for (int i = 0; i < gridDatasLength; i++)
			{
				_GridDatasCache.Add(IWuWaGoGridData.Create(Instance.GridDatas(i)));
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
			int roleListLength = Instance.RoleListLength;
			_RoleListCache = new List<IWuWaGoRoleInfo>(roleListLength);
			for (int i = 0; i < roleListLength; i++)
			{
				_RoleListCache.Add(IWuWaGoRoleInfo.Create(Instance.RoleList(i)));
			}
			return _RoleListCache;
		}
	}

	public static TCsvWuWaGoLevelData Create(Aki.UniverseEditor.Interface.Fbs.Component.TCsvWuWaGoLevelData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new TCsvWuWaGoLevelData
		{
			Instance = instance.Value
		};
	}
}
