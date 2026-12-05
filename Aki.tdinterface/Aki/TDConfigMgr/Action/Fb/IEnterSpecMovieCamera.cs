using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEnterSpecMovieCamera : IEnterMovieCameraType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEnterSpecMovieCamera Instance;

	public override EMovieCameraType Type => (EMovieCameraType)Instance.Type;

	public virtual string RowName => Instance.RowName;

	public static IEnterSpecMovieCamera Create(Aki.UniverseEditor.Interface.Fbs.Action.IEnterSpecMovieCamera? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEnterSpecMovieCamera
		{
			Instance = instance.Value
		};
	}
}
