using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public struct IFrequencyDetectGraphicsConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IFrequencyDetectGraphicsConfig_Canvas? Canvas
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IFrequencyDetectGraphicsConfig_Canvas).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int LinesLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static IFrequencyDetectGraphicsConfig GetRootAsIFrequencyDetectGraphicsConfig(ByteBuffer _bb)
	{
		return GetRootAsIFrequencyDetectGraphicsConfig(_bb, default);
	}

	public static IFrequencyDetectGraphicsConfig GetRootAsIFrequencyDetectGraphicsConfig(ByteBuffer _bb, IFrequencyDetectGraphicsConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFrequencyDetectGraphicsConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IFrequencyDetectGraphicsLine? Lines(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IFrequencyDetectGraphicsLine).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
