using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPasserbyNpcRandomStandGenerate : IPasserbyNpcGenerateTypeBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IPasserbyNpcRandomStandGenerate? FbInstance;

	protected new IPasserbyNpcRandomStandGenerate_SetValue? PocoInterface;

	private IPasserbyNpcSelfSpawnCenterPos _SpawnCenterPosCache;

	private bool _SpawnCenterPosInited;

	private List<IPasserbyNpcRandomGroup> _GroupsCache;

	private bool _GroupsInited;

	public override EPasserbyNpcGenerateType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPasserbyNpcGenerateType.RandomStand;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IPasserbyNpcSelfSpawnCenterPos SpawnCenterPos
	{
		get
		{
			if (_SpawnCenterPosInited)
			{
				return _SpawnCenterPosCache;
			}
			_SpawnCenterPosInited = true;
			if (FbInstance != null)
			{
				_SpawnCenterPosCache = IPasserbyNpcSelfSpawnCenterPos.Create(FbInstance.SpawnCenterPos);
			}
			else
			{
				_SpawnCenterPosCache = PocoInterface?.SpawnCenterPos;
			}
			return _SpawnCenterPosCache;
		}
		set
		{
			GetOrCreatePoco().SpawnCenterPos = value;
			_SpawnCenterPosInited = false;
		}
	}

	public virtual List<IPasserbyNpcRandomGroup> Groups
	{
		get
		{
			if (_GroupsInited)
			{
				return _GroupsCache;
			}
			_GroupsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IPasserbyNpcRandomGroup> groups = FbInstance.Groups;
				if (groups != null)
				{
					_GroupsCache = new List<IPasserbyNpcRandomGroup>(groups.Count);
					for (int i = 0; i < groups.Count; i++)
					{
						_GroupsCache.Add(IPasserbyNpcRandomGroup.Create(groups[i]));
					}
				}
			}
			else
			{
				_GroupsCache = PocoInterface?.Groups;
			}
			return _GroupsCache;
		}
		set
		{
			GetOrCreatePoco().Groups = value;
			_GroupsInited = false;
		}
	}

	private IPasserbyNpcRandomStandGenerate_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPasserbyNpcRandomStandGenerate 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPasserbyNpcRandomStandGenerate_SetValue());
	}

	public static IPasserbyNpcRandomStandGenerate Create(Aki.TDConfigMgr.Component.Fb.IPasserbyNpcRandomStandGenerate? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPasserbyNpcRandomStandGenerate
		{
			FbInstance = instance
		};
	}

	public static IPasserbyNpcRandomStandGenerate CreateFromSetValue(IPasserbyNpcRandomStandGenerate_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPasserbyNpcRandomStandGenerate
		{
			PocoInterface = value
		};
	}

	public new IPasserbyNpcRandomStandGenerate_SetValue ToSetValue()
	{
		return new IPasserbyNpcRandomStandGenerate_SetValue
		{
			Type = Type,
			SpawnCenterPos = SpawnCenterPos,
			Groups = Groups
		};
	}
}
