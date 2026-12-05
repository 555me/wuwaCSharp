using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class DarkTideCreateDropBox : ActionParams
{
	private IDarkTideCreateDropBox Instance;

	private IAwakeWithTransformVar? _PositionCache;

	private bool _PositionInited;

	public virtual IAwakeWithTransformVar Position
	{
		get
		{
			if (_PositionInited)
			{
				return _PositionCache;
			}
			_PositionInited = true;
			_PositionCache = IAwakeWithTransformVar.Create(Instance.Position);
			return _PositionCache;
		}
	}

	public virtual int BoxId => Instance.BoxId;

	public static DarkTideCreateDropBox Create(IDarkTideCreateDropBox? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new DarkTideCreateDropBox
		{
			Instance = instance.Value
		};
	}
}
