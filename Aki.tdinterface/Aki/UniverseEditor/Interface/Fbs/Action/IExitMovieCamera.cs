using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IExitMovieCamera : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IExitMovieCamera GetRootAsIExitMovieCamera(ByteBuffer _bb)
	{
		return GetRootAsIExitMovieCamera(_bb, default);
	}

	public static IExitMovieCamera GetRootAsIExitMovieCamera(ByteBuffer _bb, IExitMovieCamera obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExitMovieCamera __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartIExitMovieCamera(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<IExitMovieCamera> EndIExitMovieCamera(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IExitMovieCamera>(builder.EndTable());
	}

	public IExitMovieCameraT UnPack()
	{
		IExitMovieCameraT exitMovieCameraT = new IExitMovieCameraT();
		UnPackTo(exitMovieCameraT);
		return exitMovieCameraT;
	}

	public void UnPackTo(IExitMovieCameraT _o)
	{
	}

	public static Offset<IExitMovieCamera> Pack(FlatBufferBuilder builder, IExitMovieCameraT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartIExitMovieCamera(builder);
		return EndIExitMovieCamera(builder);
	}
}
