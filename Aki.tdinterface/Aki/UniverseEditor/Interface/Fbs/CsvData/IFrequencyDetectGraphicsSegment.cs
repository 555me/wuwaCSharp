using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public struct IFrequencyDetectGraphicsSegment : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int PointsLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static IFrequencyDetectGraphicsSegment GetRootAsIFrequencyDetectGraphicsSegment(ByteBuffer _bb)
	{
		return GetRootAsIFrequencyDetectGraphicsSegment(_bb, default);
	}

	public static IFrequencyDetectGraphicsSegment GetRootAsIFrequencyDetectGraphicsSegment(ByteBuffer _bb, IFrequencyDetectGraphicsSegment obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFrequencyDetectGraphicsSegment __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string Points(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}
}
