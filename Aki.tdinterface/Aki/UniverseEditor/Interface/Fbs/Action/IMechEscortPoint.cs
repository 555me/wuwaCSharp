using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMechEscortPoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int SplinePointIndex
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float ForwardOffset
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float Radius
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float Angle
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public TEnterMovieCameraType MovieCameraType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return TEnterMovieCameraType.NONE;
			}
			return (TEnterMovieCameraType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IMechEscortPoint GetRootAsIMechEscortPoint(ByteBuffer _bb)
	{
		return GetRootAsIMechEscortPoint(_bb, default);
	}

	public static IMechEscortPoint GetRootAsIMechEscortPoint(ByteBuffer _bb, IMechEscortPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMechEscortPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? MovieCamera<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IEnterCommonMovieCamera MovieCameraAsIEnterCommonMovieCamera()
	{
		return this.MovieCamera<IEnterCommonMovieCamera>().Value;
	}

	public IEnterRandomMovieCamera MovieCameraAsIEnterRandomMovieCamera()
	{
		return this.MovieCamera<IEnterRandomMovieCamera>().Value;
	}

	public IEnterSpecMovieCamera MovieCameraAsIEnterSpecMovieCamera()
	{
		return this.MovieCamera<IEnterSpecMovieCamera>().Value;
	}
}
