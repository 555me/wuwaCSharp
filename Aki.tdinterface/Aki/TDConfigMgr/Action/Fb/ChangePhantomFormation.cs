using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ChangePhantomFormation : ActionParams
{
	private IChangePhantomFormation Instance;

	private List<long>? _AppendBuffIdsCache;

	private bool _AppendBuffIdsInited;

	public virtual int FormationId => Instance.FormationId;

	public virtual bool? RetainRole
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.RetainRole;
		}
	}

	public virtual int? TeleportEntityId
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.TeleportEntityId;
		}
	}

	public virtual int? TeleportRuntimeEntityId
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.TeleportRuntimeEntityId;
		}
	}

	public virtual List<long>? AppendBuffIds
	{
		get
		{
			if (_AppendBuffIdsInited)
			{
				return _AppendBuffIdsCache;
			}
			_AppendBuffIdsInited = true;
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			int appendBuffIdsLength = Instance.AppendBuffIdsLength;
			_AppendBuffIdsCache = new List<long>(appendBuffIdsLength);
			for (int i = 0; i < appendBuffIdsLength; i++)
			{
				_AppendBuffIdsCache.Add(Instance.AppendBuffIds(i));
			}
			return _AppendBuffIdsCache;
		}
	}

	public static ChangePhantomFormation Create(IChangePhantomFormation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ChangePhantomFormation
		{
			Instance = instance.Value
		};
	}
}
