using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ServerSetPlayerPos : ActionParams
{
	private IServerSetPlayerPos Instance;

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

	public static ServerSetPlayerPos Create(IServerSetPlayerPos? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ServerSetPlayerPos
		{
			Instance = instance.Value
		};
	}
}
