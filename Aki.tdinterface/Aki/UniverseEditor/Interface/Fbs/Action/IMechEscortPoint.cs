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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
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

	public static Offset<IMechEscortPoint> CreateIMechEscortPoint(FlatBufferBuilder builder, int SplinePointIndex = 0, float ForwardOffset = 0f, float Radius = 0f, float Angle = 0f, TEnterMovieCameraType MovieCamera_type = TEnterMovieCameraType.NONE, int MovieCameraOffset = 0)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddMovieCamera(builder, MovieCameraOffset);
		AddAngle(builder, Angle);
		AddRadius(builder, Radius);
		AddForwardOffset(builder, ForwardOffset);
		AddSplinePointIndex(builder, SplinePointIndex);
		AddMovieCameraType(builder, MovieCamera_type);
		return EndIMechEscortPoint(builder);
	}

	public static void StartIMechEscortPoint(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddSplinePointIndex(FlatBufferBuilder builder, int splinePointIndex)
	{
		builder.AddInt(0, splinePointIndex, 0);
	}

	public static void AddForwardOffset(FlatBufferBuilder builder, float forwardOffset)
	{
		builder.AddFloat(1, forwardOffset, 0.0);
	}

	public static void AddRadius(FlatBufferBuilder builder, float radius)
	{
		builder.AddFloat(2, radius, 0.0);
	}

	public static void AddAngle(FlatBufferBuilder builder, float angle)
	{
		builder.AddFloat(3, angle, 0.0);
	}

	public static void AddMovieCameraType(FlatBufferBuilder builder, TEnterMovieCameraType movieCameraType)
	{
		builder.AddByte(4, (byte)movieCameraType, (byte)0);
	}

	public static void AddMovieCamera(FlatBufferBuilder builder, int movieCameraOffset)
	{
		builder.AddOffset(5, movieCameraOffset, 0);
	}

	public static Offset<IMechEscortPoint> EndIMechEscortPoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMechEscortPoint>(builder.EndTable());
	}

	public IMechEscortPointT UnPack()
	{
		IMechEscortPointT mechEscortPointT = new IMechEscortPointT();
		UnPackTo(mechEscortPointT);
		return mechEscortPointT;
	}

	public void UnPackTo(IMechEscortPointT _o)
	{
		_o.SplinePointIndex = SplinePointIndex;
		_o.ForwardOffset = ForwardOffset;
		_o.Radius = Radius;
		_o.Angle = Angle;
		_o.MovieCamera = new TEnterMovieCameraTypeUnion();
		_o.MovieCamera.Type = MovieCameraType;
		switch (MovieCameraType)
		{
		case TEnterMovieCameraType.IEnterCommonMovieCamera:
			_o.MovieCamera.Value = (this.MovieCamera<IEnterCommonMovieCamera>().HasValue ? this.MovieCamera<IEnterCommonMovieCamera>().Value.UnPack() : null);
			break;
		case TEnterMovieCameraType.IEnterRandomMovieCamera:
			_o.MovieCamera.Value = (this.MovieCamera<IEnterRandomMovieCamera>().HasValue ? this.MovieCamera<IEnterRandomMovieCamera>().Value.UnPack() : null);
			break;
		case TEnterMovieCameraType.IEnterSpecMovieCamera:
			_o.MovieCamera.Value = (this.MovieCamera<IEnterSpecMovieCamera>().HasValue ? this.MovieCamera<IEnterSpecMovieCamera>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IMechEscortPoint> Pack(FlatBufferBuilder builder, IMechEscortPointT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TEnterMovieCameraType movieCamera_type = ((_o.MovieCamera != null) ? _o.MovieCamera.Type : TEnterMovieCameraType.NONE);
		int movieCameraOffset = ((_o.MovieCamera != null) ? TEnterMovieCameraTypeUnion.Pack(builder, _o.MovieCamera) : 0);
		return CreateIMechEscortPoint(builder, _o.SplinePointIndex, _o.ForwardOffset, _o.Radius, _o.Angle, movieCamera_type, movieCameraOffset);
	}
}
