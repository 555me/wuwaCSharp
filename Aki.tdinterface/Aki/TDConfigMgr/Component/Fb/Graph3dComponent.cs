using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class Graph3dComponent : IComponentBase
{
	private IGraph3dComponent Instance;

	private IGraph3dNormal? _GraphConfigCache;

	private bool _GraphConfigInited;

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

	public virtual IGraph3dNormal GraphConfig
	{
		get
		{
			if (_GraphConfigInited)
			{
				return _GraphConfigCache;
			}
			_GraphConfigInited = true;
			_GraphConfigCache = IGraph3dNormal.Create(Instance.GraphConfig);
			return _GraphConfigCache;
		}
	}

	public static Graph3dComponent Create(IGraph3dComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new Graph3dComponent
		{
			Instance = instance.Value
		};
	}
}
