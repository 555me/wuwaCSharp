using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IEntityPackageData
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IEntityPackageData Instance;

	private List<IEntityPackageNode>? _PackageTreeCache;

	private bool _PackageTreeInited;

	public virtual int? PackagedLevelId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.PackagedLevelId;
		}
	}

	public virtual int? PackageEntityId
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.PackageEntityId;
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
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			int packageTreeLength = Instance.PackageTreeLength;
			_PackageTreeCache = new List<IEntityPackageNode>(packageTreeLength);
			for (int i = 0; i < packageTreeLength; i++)
			{
				_PackageTreeCache.Add(IEntityPackageNode.Create(Instance.PackageTree(i)));
			}
			return _PackageTreeCache;
		}
	}

	public static IEntityPackageData Create(Aki.UniverseEditor.Interface.Fbs.Component.IEntityPackageData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEntityPackageData
		{
			Instance = instance.Value
		};
	}
}
