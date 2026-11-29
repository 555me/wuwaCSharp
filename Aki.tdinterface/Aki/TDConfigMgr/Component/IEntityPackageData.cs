using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IEntityPackageData
{
	protected Aki.TDConfigMgr.Component.Fb.IEntityPackageData? FbInstance;

	protected IEntityPackageData_SetValue? PocoInterface;

	private List<IEntityPackageNode>? _PackageTreeCache;

	private bool _PackageTreeInited;

	public virtual int? PackagedLevelId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PackagedLevelId;
			}
			return PocoInterface?.PackagedLevelId;
		}
		set
		{
			GetOrCreatePoco().PackagedLevelId = value;
		}
	}

	public virtual int? PackageEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PackageEntityId;
			}
			return PocoInterface?.PackageEntityId;
		}
		set
		{
			GetOrCreatePoco().PackageEntityId = value;
		}
	}

	public virtual List<IEntityPackageNode>? PackageTree
	{
		get
		{
			if (_PackageTreeInited)
			{
				return _PackageTreeCache;
			}
			_PackageTreeInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IEntityPackageNode> packageTree = FbInstance.PackageTree;
				if (packageTree != null)
				{
					_PackageTreeCache = new List<IEntityPackageNode>(packageTree.Count);
					for (int i = 0; i < packageTree.Count; i++)
					{
						_PackageTreeCache.Add(IEntityPackageNode.Create(packageTree[i]));
					}
				}
			}
			else
			{
				_PackageTreeCache = PocoInterface?.PackageTree;
			}
			return _PackageTreeCache;
		}
		set
		{
			GetOrCreatePoco().PackageTree = value;
			_PackageTreeInited = false;
		}
	}

	private IEntityPackageData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEntityPackageData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEntityPackageData_SetValue());
	}

	public static IEntityPackageData Create(Aki.TDConfigMgr.Component.Fb.IEntityPackageData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEntityPackageData
		{
			FbInstance = instance
		};
	}

	public static IEntityPackageData CreateFromSetValue(IEntityPackageData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEntityPackageData
		{
			PocoInterface = value
		};
	}

	public IEntityPackageData_SetValue ToSetValue()
	{
		return new IEntityPackageData_SetValue
		{
			PackagedLevelId = PackagedLevelId,
			PackageEntityId = PackageEntityId,
			PackageTree = PackageTree
		};
	}
}
