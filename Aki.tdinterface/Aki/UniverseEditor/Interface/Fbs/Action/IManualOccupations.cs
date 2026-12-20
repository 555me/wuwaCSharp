using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IManualOccupations : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EOccupationActionType OccupationType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EOccupationActionType.Request;
			}
			return (EOccupationActionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int OccupationsLength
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

	public static IManualOccupations GetRootAsIManualOccupations(ByteBuffer _bb)
	{
		return GetRootAsIManualOccupations(_bb, default);
	}

	public static IManualOccupations GetRootAsIManualOccupations(ByteBuffer _bb, IManualOccupations obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IManualOccupations __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string Occupations(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}
}
