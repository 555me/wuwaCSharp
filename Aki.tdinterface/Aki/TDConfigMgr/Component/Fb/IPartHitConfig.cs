using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPartHitConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPartHitConfig Instance;

	private Aki.TDConfigMgr.Component.IHitBulletType _HitBulletsCache;

	private bool _HitBulletsInited;

	private List<ActionInfo>? _ActionsCache;

	private bool _ActionsInited;

	public virtual string PartName => Instance.PartName;

	public virtual Aki.TDConfigMgr.Component.IHitBulletType HitBullets
	{
		get
		{
			if (_HitBulletsInited)
			{
				return _HitBulletsCache;
			}
			_HitBulletsInited = true;
			_HitBulletsCache = ComponentReadHelper.ReadIPartHitConfig_HitBullets(Instance);
			return _HitBulletsCache;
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
			if ((Instance.NullMask & 1) == 0)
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

	public static IPartHitConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IPartHitConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPartHitConfig
		{
			Instance = instance.Value
		};
	}
}
