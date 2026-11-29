using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPieceBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPieceBase Instance;

	private IPieceIndex? _IndexCache;

	private bool _IndexInited;

	public virtual IPieceIndex Index
	{
		get
		{
			if (_IndexInited)
			{
				return _IndexCache;
			}
			_IndexInited = true;
			_IndexCache = IPieceIndex.Create(Instance.Index);
			return _IndexCache;
		}
	}

	public virtual bool Active => Instance.Active;

	public static IPieceBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IPieceBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPieceBase
		{
			Instance = instance.Value
		};
	}
}
