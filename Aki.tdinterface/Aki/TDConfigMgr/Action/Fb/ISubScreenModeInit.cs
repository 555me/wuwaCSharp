using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISubScreenModeInit : ISubScreenModeConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISubScreenModeInit Instance;

	private List<Aki.TDConfigMgr.Action.ISubScreenInitData> _InitConfigsCache;

	private bool _InitConfigsInited;

	public override ESubScreenOperationType Type => (ESubScreenOperationType)Instance.Type;

	public virtual List<Aki.TDConfigMgr.Action.ISubScreenInitData> InitConfigs
	{
		get
		{
			if (_InitConfigsInited)
			{
				return _InitConfigsCache;
			}
			_InitConfigsInited = true;
			_InitConfigsCache = ActionReadHelper.ReadISubScreenModeInit_InitConfigs(Instance);
			return _InitConfigsCache;
		}
	}

	public virtual bool? EnableExtraStreamingSource
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.EnableExtraStreamingSource;
		}
	}

	public virtual int? StreamingSourcePosEntityId
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.StreamingSourcePosEntityId;
		}
	}

	public static ISubScreenModeInit Create(Aki.UniverseEditor.Interface.Fbs.Action.ISubScreenModeInit? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISubScreenModeInit
		{
			Instance = instance.Value
		};
	}
}
