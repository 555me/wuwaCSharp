using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlotFilmModeConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsAdaptFilmAspectRatio
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPlotFilmModeConfig GetRootAsIPlotFilmModeConfig(ByteBuffer _bb)
	{
		return GetRootAsIPlotFilmModeConfig(_bb, default);
	}

	public static IPlotFilmModeConfig GetRootAsIPlotFilmModeConfig(ByteBuffer _bb, IPlotFilmModeConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlotFilmModeConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPlotFilmModeConfig> CreateIPlotFilmModeConfig(FlatBufferBuilder builder, bool IsAdaptFilmAspectRatio = false, byte NullMask = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddNullMask(builder, NullMask);
		AddIsAdaptFilmAspectRatio(builder, IsAdaptFilmAspectRatio);
		return EndIPlotFilmModeConfig(builder);
	}

	public static void StartIPlotFilmModeConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddIsAdaptFilmAspectRatio(FlatBufferBuilder builder, bool isAdaptFilmAspectRatio)
	{
		builder.AddBool(0, isAdaptFilmAspectRatio, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(1, nullMask, (byte)0);
	}

	public static Offset<IPlotFilmModeConfig> EndIPlotFilmModeConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlotFilmModeConfig>(builder.EndTable());
	}

	public IPlotFilmModeConfigT UnPack()
	{
		IPlotFilmModeConfigT plotFilmModeConfigT = new IPlotFilmModeConfigT();
		UnPackTo(plotFilmModeConfigT);
		return plotFilmModeConfigT;
	}

	public void UnPackTo(IPlotFilmModeConfigT _o)
	{
		_o.IsAdaptFilmAspectRatio = IsAdaptFilmAspectRatio;
		_o.NullMask = NullMask;
	}

	public static Offset<IPlotFilmModeConfig> Pack(FlatBufferBuilder builder, IPlotFilmModeConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPlotFilmModeConfig(builder, _o.IsAdaptFilmAspectRatio, _o.NullMask);
	}
}
