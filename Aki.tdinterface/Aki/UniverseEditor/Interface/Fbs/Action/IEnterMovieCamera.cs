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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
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

	public static Offset<IEnterMovieCamera> CreateIEnterMovieCamera(FlatBufferBuilder builder, TEnterMovieCameraType MovieCameraConfig_type = TEnterMovieCameraType.NONE, int MovieCameraConfigOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMovieCameraConfig(builder, MovieCameraConfigOffset);
		AddMovieCameraConfigType(builder, MovieCameraConfig_type);
		return EndIEnterMovieCamera(builder);
	}

	public static void StartIEnterMovieCamera(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddMovieCameraConfigType(FlatBufferBuilder builder, TEnterMovieCameraType movieCameraConfigType)
	{
		builder.AddByte(0, (byte)movieCameraConfigType, (byte)0);
	}

	public static void AddMovieCameraConfig(FlatBufferBuilder builder, int movieCameraConfigOffset)
	{
		builder.AddOffset(1, movieCameraConfigOffset, 0);
	}

	public static Offset<IEnterMovieCamera> EndIEnterMovieCamera(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnterMovieCamera>(builder.EndTable());
	}

	public IEnterMovieCameraT UnPack()
	{
		IEnterMovieCameraT enterMovieCameraT = new IEnterMovieCameraT();
		UnPackTo(enterMovieCameraT);
		return enterMovieCameraT;
	}

	public void UnPackTo(IEnterMovieCameraT _o)
	{
		_o.MovieCameraConfig = new TEnterMovieCameraTypeUnion();
		_o.MovieCameraConfig.Type = MovieCameraConfigType;
		switch (MovieCameraConfigType)
		{
		case TEnterMovieCameraType.IEnterCommonMovieCamera:
			_o.MovieCameraConfig.Value = (this.MovieCameraConfig<IEnterCommonMovieCamera>().HasValue ? this.MovieCameraConfig<IEnterCommonMovieCamera>().Value.UnPack() : null);
			break;
		case TEnterMovieCameraType.IEnterRandomMovieCamera:
			_o.MovieCameraConfig.Value = (this.MovieCameraConfig<IEnterRandomMovieCamera>().HasValue ? this.MovieCameraConfig<IEnterRandomMovieCamera>().Value.UnPack() : null);
			break;
		case TEnterMovieCameraType.IEnterSpecMovieCamera:
			_o.MovieCameraConfig.Value = (this.MovieCameraConfig<IEnterSpecMovieCamera>().HasValue ? this.MovieCameraConfig<IEnterSpecMovieCamera>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IEnterMovieCamera> Pack(FlatBufferBuilder builder, IEnterMovieCameraT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TEnterMovieCameraType movieCameraConfig_type = ((_o.MovieCameraConfig != null) ? _o.MovieCameraConfig.Type : TEnterMovieCameraType.NONE);
		int movieCameraConfigOffset = ((_o.MovieCameraConfig != null) ? TEnterMovieCameraTypeUnion.Pack(builder, _o.MovieCameraConfig) : 0);
		return CreateIEnterMovieCamera(builder, movieCameraConfig_type, movieCameraConfigOffset);
	}
}
