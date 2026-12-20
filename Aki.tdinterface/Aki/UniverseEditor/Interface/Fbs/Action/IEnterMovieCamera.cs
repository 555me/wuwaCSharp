using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnterMovieCamera : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TEnterMovieCameraType MovieCameraConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TEnterMovieCameraType.NONE;
			}
			return (TEnterMovieCameraType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IEnterMovieCamera GetRootAsIEnterMovieCamera(ByteBuffer _bb)
	{
		return GetRootAsIEnterMovieCamera(_bb, default);
	}

	public static IEnterMovieCamera GetRootAsIEnterMovieCamera(ByteBuffer _bb, IEnterMovieCamera obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnterMovieCamera __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? MovieCameraConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IEnterCommonMovieCamera MovieCameraConfigAsIEnterCommonMovieCamera()
	{
		return this.MovieCameraConfig<IEnterCommonMovieCamera>().Value;
	}

	public IEnterRandomMovieCamera MovieCameraConfigAsIEnterRandomMovieCamera()
	{
		return this.MovieCameraConfig<IEnterRandomMovieCamera>().Value;
	}

	public IEnterSpecMovieCamera MovieCameraConfigAsIEnterSpecMovieCamera()
	{
		return this.MovieCameraConfig<IEnterSpecMovieCamera>().Value;
	}
}
