using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILiveInteractScOption : ISystemOptionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILiveInteractScOption Instance;

	private List<ISystemOption> _SystemOptionsCache;

	private bool _SystemOptionsInited;

	private List<int> _ScIdsCache;

	private bool _ScIdsInited;

	public override ESystemOptionType Type => (ESystemOptionType)Instance.Type;

	public override List<ISystemOption> SystemOptions
	{
		get
		{
			if (_SystemOptionsInited)
			{
				return _SystemOptionsCache;
			}
			_SystemOptionsInited = true;
			int systemOptionsLength = Instance.SystemOptionsLength;
			_SystemOptionsCache = new List<ISystemOption>(systemOptionsLength);
			for (int i = 0; i < systemOptionsLength; i++)
			{
				_SystemOptionsCache.Add(ISystemOption.Create(Instance.SystemOptions(i)));
			}
			return _SystemOptionsCache;
		}
	}

	public override bool? KeepPreTalkItem
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.KeepPreTalkItem;
		}
	}

	public virtual List<int> ScIds
	{
		get
		{
			if (_ScIdsInited)
			{
				return _ScIdsCache;
			}
			_ScIdsInited = true;
			int scIdsLength = Instance.ScIdsLength;
			_ScIdsCache = new List<int>(scIdsLength);
			for (int i = 0; i < scIdsLength; i++)
			{
				_ScIdsCache.Add(Instance.ScIds(i));
			}
			return _ScIdsCache;
		}
	}

	public static ILiveInteractScOption Create(Aki.UniverseEditor.Interface.Fbs.Action.ILiveInteractScOption? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILiveInteractScOption
		{
			Instance = instance.Value
		};
	}
}
