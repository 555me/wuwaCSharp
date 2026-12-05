using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IWuWaGoLevelData
{
	protected Aki.TDConfigMgr.Component.Fb.IWuWaGoLevelData? FbInstance;

	protected IWuWaGoLevelData_SetValue? PocoInterface;

	private List<IWuWaGoGridData> _GridDatasCache;

	private bool _GridDatasInited;

	private List<IWuWaGoRoleInfo> _RoleInfosCache;

	private bool _RoleInfosInited;

	public virtual string Key
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Key;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Key;
		}
		set
		{
			GetOrCreatePoco().Key = value;
		}
	}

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
			else
			{
				_GridDatasCache = PocoInterface?.GridDatas;
			}
			return _GridDatasCache;
		}
		set
		{
			GetOrCreatePoco().GridDatas = value;
			_GridDatasInited = false;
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
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IWuWaGoRoleInfo> roleInfos = FbInstance.RoleInfos;
				if (roleInfos != null)
				{
					_RoleInfosCache = new List<IWuWaGoRoleInfo>(roleInfos.Count);
					for (int i = 0; i < roleInfos.Count; i++)
					{
						_RoleInfosCache.Add(IWuWaGoRoleInfo.Create(roleInfos[i]));
					}
				}
			}
			else
			{
				_RoleInfosCache = PocoInterface?.RoleInfos;
			}
			return _RoleInfosCache;
		}
		set
		{
			GetOrCreatePoco().RoleInfos = value;
			_RoleInfosInited = false;
		}
	}

	private IWuWaGoLevelData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWuWaGoLevelData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWuWaGoLevelData_SetValue());
	}

	public static IWuWaGoLevelData Create(Aki.TDConfigMgr.Component.Fb.IWuWaGoLevelData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWuWaGoLevelData
		{
			FbInstance = instance
		};
	}

	public static IWuWaGoLevelData CreateFromSetValue(IWuWaGoLevelData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWuWaGoLevelData
		{
			PocoInterface = value
		};
	}

	public IWuWaGoLevelData_SetValue ToSetValue()
	{
		return new IWuWaGoLevelData_SetValue
		{
			Key = Key,
			GridDatas = GridDatas,
			RoleInfos = RoleInfos
		};
	}
}
