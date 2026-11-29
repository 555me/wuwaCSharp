using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class AiAlertNotifyComponent : IComponentBase
{
	private IAiAlertNotifyComponent Instance;

	private IExtraAiAlert? _ExtraAiAlertCache;

	private bool _ExtraAiAlertInited;

	private List<int>? _ExcludeEntitiesCache;

	private bool _ExcludeEntitiesInited;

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

	public virtual IExtraAiAlert ExtraAiAlert
	{
		get
		{
			if (_ExtraAiAlertInited)
			{
				return _ExtraAiAlertCache;
			}
			_ExtraAiAlertInited = true;
			_ExtraAiAlertCache = IExtraAiAlert.Create(Instance.ExtraAiAlert);
			return _ExtraAiAlertCache;
		}
	}

	public virtual List<int>? ExcludeEntities
	{
		get
		{
			if (_ExcludeEntitiesInited)
			{
				return _ExcludeEntitiesCache;
			}
			_ExcludeEntitiesInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int excludeEntitiesLength = Instance.ExcludeEntitiesLength;
			_ExcludeEntitiesCache = new List<int>(excludeEntitiesLength);
			for (int i = 0; i < excludeEntitiesLength; i++)
			{
				_ExcludeEntitiesCache.Add(Instance.ExcludeEntities(i));
			}
			return _ExcludeEntitiesCache;
		}
	}

	public virtual string? AlertSound => Instance.AlertSound;

	public static AiAlertNotifyComponent Create(IAiAlertNotifyComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new AiAlertNotifyComponent
		{
			Instance = instance.Value
		};
	}
}
