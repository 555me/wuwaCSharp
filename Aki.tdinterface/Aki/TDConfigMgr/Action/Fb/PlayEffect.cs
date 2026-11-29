using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class PlayEffect : ActionParams
{
	private IPlayEffect Instance;

	private Aki.TDConfigMgr.Action.IBasePos2 _Pos2Cache;

	private bool _Pos2Inited;

	public virtual string Path => Instance.Path;

	public virtual Aki.TDConfigMgr.Action.IBasePos2 Pos2
	{
		get
		{
			if (_Pos2Inited)
			{
				return _Pos2Cache;
			}
			_Pos2Inited = true;
			_Pos2Cache = ActionReadHelper.ReadPlayEffect_Pos2(Instance);
			return _Pos2Cache;
		}
	}

	public static PlayEffect Create(IPlayEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new PlayEffect
		{
			Instance = instance.Value
		};
	}
}
