using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEnterRandomMovieCamera : IEnterMovieCameraType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEnterRandomMovieCamera Instance;

	private List<string> _RowNamesCache;

	private bool _RowNamesInited;

	public override EMovieCameraType Type => (EMovieCameraType)Instance.Type;

	public virtual List<string> RowNames
	{
		get
		{
			if (_RowNamesInited)
			{
				return _RowNamesCache;
			}
			_RowNamesInited = true;
			int rowNamesLength = Instance.RowNamesLength;
			_RowNamesCache = new List<string>(rowNamesLength);
			for (int i = 0; i < rowNamesLength; i++)
			{
				_RowNamesCache.Add(Instance.RowNames(i));
			}
			return _RowNamesCache;
		}
	}

	public static IEnterRandomMovieCamera Create(Aki.UniverseEditor.Interface.Fbs.Action.IEnterRandomMovieCamera? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEnterRandomMovieCamera
		{
			Instance = instance.Value
		};
	}
}
