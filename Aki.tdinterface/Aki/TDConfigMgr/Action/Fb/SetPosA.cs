using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetPosA : ActionParams
{
	private ISetPosA Instance;

	private PosA? _PosCache;

	private bool _PosInited;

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

	public static SetPosA Create(ISetPosA? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetPosA
		{
			Instance = instance.Value
		};
	}
}
