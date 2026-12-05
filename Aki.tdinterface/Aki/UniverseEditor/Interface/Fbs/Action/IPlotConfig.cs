using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlotConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPlotConfig GetRootAsIPlotConfig(ByteBuffer _bb)
	{
		return GetRootAsIPlotConfig(_bb, default);
	}

	public static IPlotConfig GetRootAsIPlotConfig(ByteBuffer _bb, IPlotConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlotConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartIPlotConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<IPlotConfig> EndIPlotConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlotConfig>(builder.EndTable());
	}

	public IPlotConfigT UnPack()
	{
		IPlotConfigT plotConfigT = new IPlotConfigT();
		UnPackTo(plotConfigT);
		return plotConfigT;
	}

	public void UnPackTo(IPlotConfigT _o)
	{
	}

	public static Offset<IPlotConfig> Pack(FlatBufferBuilder builder, IPlotConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartIPlotConfig(builder);
		return EndIPlotConfig(builder);
	}
}
