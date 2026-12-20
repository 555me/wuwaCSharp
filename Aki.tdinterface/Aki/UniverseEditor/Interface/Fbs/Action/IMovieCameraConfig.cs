using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMovieCameraConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TEnterMovieCameraType MovieCameraTypeType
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

	public static IMovieCameraConfig GetRootAsIMovieCameraConfig(ByteBuffer _bb)
	{
		return GetRootAsIMovieCameraConfig(_bb, default);
	}

	public static IMovieCameraConfig GetRootAsIMovieCameraConfig(ByteBuffer _bb, IMovieCameraConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMovieCameraConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? MovieCameraType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IEnterCommonMovieCamera MovieCameraTypeAsIEnterCommonMovieCamera()
	{
		return this.MovieCameraType<IEnterCommonMovieCamera>().Value;
	}

	public IEnterRandomMovieCamera MovieCameraTypeAsIEnterRandomMovieCamera()
	{
		return this.MovieCameraType<IEnterRandomMovieCamera>().Value;
	}

	public IEnterSpecMovieCamera MovieCameraTypeAsIEnterSpecMovieCamera()
	{
		return this.MovieCameraType<IEnterSpecMovieCamera>().Value;
	}
}
