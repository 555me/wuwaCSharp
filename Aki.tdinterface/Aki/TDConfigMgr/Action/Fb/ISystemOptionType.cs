using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISystemOptionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISystemOptionType Instance;

	private List<ISystemOption> _SystemOptionsCache;

	private bool _SystemOptionsInited;

	public virtual ESystemOptionType Type => (ESystemOptionType)Instance.Type;

	public virtual List<ISystemOption> SystemOptions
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

	public virtual bool? KeepPreTalkItem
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

	public static ISystemOptionType Create(Aki.UniverseEditor.Interface.Fbs.Action.ISystemOptionType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISystemOptionType
		{
			Instance = instance.Value
		};
	}
}
