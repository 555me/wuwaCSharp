using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class EntityBundleComponent : IComponentBase
{
	private IEntityBundleComponent Instance;

	private List<IEntityBundleChildInfo> _ChildInfosCache;

	private bool _ChildInfosInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual int BundleId => Instance.BundleId;

	public virtual List<IEntityBundleChildInfo> ChildInfos
	{
		get
		{
			if (_ChildInfosInited)
			{
				return _ChildInfosCache;
			}
			_ChildInfosInited = true;
			int childInfosLength = Instance.ChildInfosLength;
			_ChildInfosCache = new List<IEntityBundleChildInfo>(childInfosLength);
			for (int i = 0; i < childInfosLength; i++)
			{
				_ChildInfosCache.Add(IEntityBundleChildInfo.Create(Instance.ChildInfos(i)));
			}
			return _ChildInfosCache;
		}
	}

	public static EntityBundleComponent Create(IEntityBundleComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new EntityBundleComponent
		{
			Instance = instance.Value
		};
	}
}
