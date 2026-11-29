using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class MoveToPosA : ActionParams
{
	private IMoveToPosA Instance;

	private PosA? _PosCache;

	private bool _PosInited;

	public virtual float Timeout => Instance.Timeout;

	public virtual PosA Pos
	{
		get
		{
			if (_PosInited)
			{
				return _PosCache;
			}
			_PosInited = true;
			_PosCache = PosA.Create(Instance.Pos);
			return _PosCache;
		}
	}

	public static MoveToPosA Create(IMoveToPosA? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new MoveToPosA
		{
			Instance = instance.Value
		};
	}
}
