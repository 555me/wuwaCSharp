using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEnterCommonMovieCamera : IEnterMovieCameraType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEnterCommonMovieCamera Instance;

	public override EMovieCameraType Type => (EMovieCameraType)Instance.Type;

	public virtual string RowName => Instance.RowName;

	public virtual int? SpecElementIndex
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.SpecElementIndex;
		}
	}

	public static IEnterCommonMovieCamera Create(Aki.UniverseEditor.Interface.Fbs.Action.IEnterCommonMovieCamera? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEnterCommonMovieCamera
		{
			Instance = instance.Value
		};
	}
}
