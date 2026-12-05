using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IExtraAiAlert
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IExtraAiAlert Instance;

	private List<IStateAlert>? _SelfStateAlertCache;

	private bool _SelfStateAlertInited;

	public virtual int? MoveAlert
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.MoveAlert;
		}
	}

	public virtual int? StopAlert
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.StopAlert;
		}
	}

	public virtual List<IStateAlert>? SelfStateAlert
	{
		get
		{
			if (_SelfStateAlertInited)
			{
				return _SelfStateAlertCache;
			}
			_SelfStateAlertInited = true;
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			int selfStateAlertLength = Instance.SelfStateAlertLength;
			_SelfStateAlertCache = new List<IStateAlert>(selfStateAlertLength);
			for (int i = 0; i < selfStateAlertLength; i++)
			{
				_SelfStateAlertCache.Add(IStateAlert.Create(Instance.SelfStateAlert(i)));
			}
			return _SelfStateAlertCache;
		}
	}

	public static IExtraAiAlert Create(Aki.UniverseEditor.Interface.Fbs.Component.IExtraAiAlert? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IExtraAiAlert
		{
			Instance = instance.Value
		};
	}
}
