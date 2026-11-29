using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class NavMeshComponent : IComponentBase
{
	private INavMeshComponent Instance;

	private INavMeshAkiEntitySource? _SourceCache;

	private bool _SourceInited;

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

	public virtual INavMeshAkiEntitySource Source
	{
		get
		{
			if (_SourceInited)
			{
				return _SourceCache;
			}
			_SourceInited = true;
			_SourceCache = INavMeshAkiEntitySource.Create(Instance.Source);
			return _SourceCache;
		}
	}

	public static NavMeshComponent Create(INavMeshComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new NavMeshComponent
		{
			Instance = instance.Value
		};
	}
}
