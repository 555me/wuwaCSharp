using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICreateStageConfig : ILifeStageConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICreateStageConfig Instance;

	private ICreateBulletConfig? _BulletConfigCache;

	private bool _BulletConfigInited;

	private List<ActionInfo>? _ActionsCache;

	private bool _ActionsInited;

	public override float? PerformDuration
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.PerformDuration;
		}
	}

	public virtual ICreateBulletConfig? BulletConfig
	{
		get
		{
			if (_BulletConfigInited)
			{
				return _BulletConfigCache;
			}
			_BulletConfigInited = true;
			_BulletConfigCache = ICreateBulletConfig.Create(Instance.BulletConfig);
			return _BulletConfigCache;
		}
	}

	public virtual List<ActionInfo>? Actions
	{
		get
		{
			if (_ActionsInited)
			{
				return _ActionsCache;
			}
			_ActionsInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int actionsLength = Instance.ActionsLength;
			_ActionsCache = new List<ActionInfo>(actionsLength);
			for (int i = 0; i < actionsLength; i++)
			{
				_ActionsCache.Add(ActionInfo.Create(Instance.Actions(i)));
			}
			return _ActionsCache;
		}
	}

	public static ICreateStageConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.ICreateStageConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICreateStageConfig
		{
			Instance = instance.Value
		};
	}
}
