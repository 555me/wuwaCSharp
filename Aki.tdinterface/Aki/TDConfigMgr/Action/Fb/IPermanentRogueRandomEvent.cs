using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPermanentRogueRandomEvent : ISystemOptionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPermanentRogueRandomEvent Instance;

	private List<ISystemOption> _SystemOptionsCache;

	private bool _SystemOptionsInited;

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

	public virtual int EventId => Instance.EventId;

	public static IPermanentRogueRandomEvent Create(Aki.UniverseEditor.Interface.Fbs.Action.IPermanentRogueRandomEvent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPermanentRogueRandomEvent
		{
			Instance = instance.Value
		};
	}
}
