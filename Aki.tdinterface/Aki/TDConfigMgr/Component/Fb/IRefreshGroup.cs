using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IRefreshGroup : IComponentBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IRefreshGroup Instance;

	private List<int> _EntityIdListCache;

	private bool _EntityIdListInited;

	private ICylinder? _IsUesCylinderCache;

	private bool _IsUesCylinderInited;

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

	public virtual int RefreshInterval => Instance.RefreshInterval;

	public virtual bool DelayRefresh => Instance.DelayRefresh;

	public virtual List<int> EntityIdList
	{
		get
		{
			if (_EntityIdListInited)
			{
				return _EntityIdListCache;
			}
			_EntityIdListInited = true;
			int entityIdListLength = Instance.EntityIdListLength;
			_EntityIdListCache = new List<int>(entityIdListLength);
			for (int i = 0; i < entityIdListLength; i++)
			{
				_EntityIdListCache.Add(Instance.EntityIdList(i));
			}
			return _EntityIdListCache;
		}
	}

	public virtual ICylinder IsUesCylinder
	{
		get
		{
			if (_IsUesCylinderInited)
			{
				return _IsUesCylinderCache;
			}
			_IsUesCylinderInited = true;
			_IsUesCylinderCache = ICylinder.Create(Instance.IsUesCylinder);
			return _IsUesCylinderCache;
		}
	}

	public static IRefreshGroup Create(Aki.UniverseEditor.Interface.Fbs.Component.IRefreshGroup? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRefreshGroup
		{
			Instance = instance.Value
		};
	}
}
