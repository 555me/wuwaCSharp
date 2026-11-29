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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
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

	public static Offset<IMovieCameraConfig> CreateIMovieCameraConfig(FlatBufferBuilder builder, TEnterMovieCameraType MovieCameraType_type = TEnterMovieCameraType.NONE, int MovieCameraTypeOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMovieCameraType(builder, MovieCameraTypeOffset);
		AddMovieCameraTypeType(builder, MovieCameraType_type);
		return EndIMovieCameraConfig(builder);
	}

	public static void StartIMovieCameraConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddMovieCameraTypeType(FlatBufferBuilder builder, TEnterMovieCameraType movieCameraTypeType)
	{
		builder.AddByte(0, (byte)movieCameraTypeType, (byte)0);
	}

	public static void AddMovieCameraType(FlatBufferBuilder builder, int movieCameraTypeOffset)
	{
		builder.AddOffset(1, movieCameraTypeOffset, 0);
	}

	public static Offset<IMovieCameraConfig> EndIMovieCameraConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMovieCameraConfig>(builder.EndTable());
	}

	public IMovieCameraConfigT UnPack()
	{
		IMovieCameraConfigT movieCameraConfigT = new IMovieCameraConfigT();
		UnPackTo(movieCameraConfigT);
		return movieCameraConfigT;
	}

	public void UnPackTo(IMovieCameraConfigT _o)
	{
		_o.MovieCameraType = new TEnterMovieCameraTypeUnion();
		_o.MovieCameraType.Type = MovieCameraTypeType;
		switch (MovieCameraTypeType)
		{
		case TEnterMovieCameraType.IEnterCommonMovieCamera:
			_o.MovieCameraType.Value = (this.MovieCameraType<IEnterCommonMovieCamera>().HasValue ? this.MovieCameraType<IEnterCommonMovieCamera>().Value.UnPack() : null);
			break;
		case TEnterMovieCameraType.IEnterRandomMovieCamera:
			_o.MovieCameraType.Value = (this.MovieCameraType<IEnterRandomMovieCamera>().HasValue ? this.MovieCameraType<IEnterRandomMovieCamera>().Value.UnPack() : null);
			break;
		case TEnterMovieCameraType.IEnterSpecMovieCamera:
			_o.MovieCameraType.Value = (this.MovieCameraType<IEnterSpecMovieCamera>().HasValue ? this.MovieCameraType<IEnterSpecMovieCamera>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IMovieCameraConfig> Pack(FlatBufferBuilder builder, IMovieCameraConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TEnterMovieCameraType movieCameraType_type = ((_o.MovieCameraType != null) ? _o.MovieCameraType.Type : TEnterMovieCameraType.NONE);
		int movieCameraTypeOffset = ((_o.MovieCameraType != null) ? TEnterMovieCameraTypeUnion.Pack(builder, _o.MovieCameraType) : 0);
		return CreateIMovieCameraConfig(builder, movieCameraType_type, movieCameraTypeOffset);
	}
}
