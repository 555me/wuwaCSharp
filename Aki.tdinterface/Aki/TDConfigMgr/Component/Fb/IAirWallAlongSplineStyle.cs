using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IAirWallAlongSplineStyle : IAirWallSpawnStyle
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IAirWallAlongSplineStyle Instance;

	private IAirWallCover? _CoverCache;

	private bool _CoverInited;

	public override EAirWallSpawnStyle Type => (EAirWallSpawnStyle)Instance.Type;

	public virtual EAirWallAlignType AlignType => (EAirWallAlignType)Instance.AlignType;

	public virtual IAirWallCover? Cover
	{
		get
		{
			if (_CoverInited)
			{
				return _CoverCache;
			}
			_CoverInited = true;
			_CoverCache = IAirWallCover.Create(Instance.Cover);
			return _CoverCache;
		}
	}

	public static IAirWallAlongSplineStyle Create(Aki.UniverseEditor.Interface.Fbs.Component.IAirWallAlongSplineStyle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAirWallAlongSplineStyle
		{
			Instance = instance.Value
		};
	}
}
