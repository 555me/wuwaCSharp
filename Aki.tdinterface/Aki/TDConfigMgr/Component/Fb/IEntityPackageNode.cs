using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IEntityPackageNode
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IEntityPackageNode Instance;

	private List<IEntityPackageNode>? _ChildrenCache;

	private bool _ChildrenInited;

	public virtual int EntityId => Instance.EntityId;

	public virtual List<IEntityPackageNode>? Children
	{
		get
		{
			if (_ChildrenInited)
			{
				return _ChildrenCache;
			}
			_ChildrenInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int childrenLength = Instance.ChildrenLength;
			_ChildrenCache = new List<IEntityPackageNode>(childrenLength);
			for (int i = 0; i < childrenLength; i++)
			{
				_ChildrenCache.Add(Create(Instance.Children(i)));
			}
			return _ChildrenCache;
		}
	}

	public static IEntityPackageNode Create(Aki.UniverseEditor.Interface.Fbs.Component.IEntityPackageNode? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEntityPackageNode
		{
			Instance = instance.Value
		};
	}
}
