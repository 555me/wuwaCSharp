using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ProceduralVisualComponent : IComponentBase
{
	private IProceduralVisualComponent Instance;

	private List<Aki.TDConfigMgr.Component.IProceduralVisualBase> _ConfigsCache;

	private bool _ConfigsInited;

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

	public virtual List<Aki.TDConfigMgr.Component.IProceduralVisualBase> Configs
	{
		get
		{
			if (_ConfigsInited)
			{
				return _ConfigsCache;
			}
			_ConfigsInited = true;
			_ConfigsCache = ComponentReadHelper.ReadProceduralVisualComponent_Configs(Instance);
			return _ConfigsCache;
		}
	}

	public static ProceduralVisualComponent Create(IProceduralVisualComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ProceduralVisualComponent
		{
			Instance = instance.Value
		};
	}
}
