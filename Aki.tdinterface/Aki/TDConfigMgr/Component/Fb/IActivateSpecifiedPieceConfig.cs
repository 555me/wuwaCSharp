using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IActivateSpecifiedPieceConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IActivateSpecifiedPieceConfig Instance;

	private IJigsawConfig? _JigsawCache;

	private bool _JigsawInited;

	public virtual IJigsawConfig Jigsaw
	{
		get
		{
			if (_JigsawInited)
			{
				return _JigsawCache;
			}
			_JigsawInited = true;
			_JigsawCache = IJigsawConfig.Create(Instance.Jigsaw);
			return _JigsawCache;
		}
	}

	public virtual string SelfState => Instance.SelfState;

	public static IActivateSpecifiedPieceConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IActivateSpecifiedPieceConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActivateSpecifiedPieceConfig
		{
			Instance = instance.Value
		};
	}
}
