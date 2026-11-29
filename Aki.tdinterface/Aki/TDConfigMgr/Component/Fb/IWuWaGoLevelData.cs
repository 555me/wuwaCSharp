using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IWuWaGoLevelData
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IWuWaGoLevelData Instance;

	private List<IWuWaGoGridData> _GridDatasCache;

	private bool _GridDatasInited;

	private List<IWuWaGoRoleInfo> _RoleInfosCache;

	private bool _RoleInfosInited;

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

	public virtual List<IWuWaGoRoleInfo> RoleInfos
	{
		get
		{
			if (_RoleInfosInited)
			{
				return _RoleInfosCache;
			}
			_RoleInfosInited = true;
			int roleInfosLength = Instance.RoleInfosLength;
			_RoleInfosCache = new List<IWuWaGoRoleInfo>(roleInfosLength);
			for (int i = 0; i < roleInfosLength; i++)
			{
				_RoleInfosCache.Add(IWuWaGoRoleInfo.Create(Instance.RoleInfos(i)));
			}
			return _RoleInfosCache;
		}
	}

	public static IWuWaGoLevelData Create(Aki.UniverseEditor.Interface.Fbs.Component.IWuWaGoLevelData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWuWaGoLevelData
		{
			Instance = instance.Value
		};
	}
}
