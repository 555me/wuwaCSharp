using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IActivateSpecifiedPiece : IJigsawCompleteCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IActivateSpecifiedPiece Instance;

	private List<IActivateSpecifiedPieceConfig> _ConfigCache;

	private bool _ConfigInited;

	public override EJigsawCompleteCondition Type => (EJigsawCompleteCondition)Instance.Type;

	public virtual List<IActivateSpecifiedPieceConfig> Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			int configLength = Instance.ConfigLength;
			_ConfigCache = new List<IActivateSpecifiedPieceConfig>(configLength);
			for (int i = 0; i < configLength; i++)
			{
				_ConfigCache.Add(IActivateSpecifiedPieceConfig.Create(Instance.Config(i)));
			}
			return _ConfigCache;
		}
	}

	public static IActivateSpecifiedPiece Create(Aki.UniverseEditor.Interface.Fbs.Component.IActivateSpecifiedPiece? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActivateSpecifiedPiece
		{
			Instance = instance.Value
		};
	}
}
