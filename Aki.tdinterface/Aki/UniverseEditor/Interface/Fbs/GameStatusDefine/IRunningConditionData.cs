using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public struct IRunningConditionData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int RequestId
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

	public int ResultLength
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

	public static IRunningConditionData GetRootAsIRunningConditionData(ByteBuffer _bb)
	{
		return GetRootAsIRunningConditionData(_bb, default);
	}

	public static IRunningConditionData GetRootAsIRunningConditionData(ByteBuffer _bb, IRunningConditionData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRunningConditionData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public bool Result(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return false;
		}
		return __p.bb.Get(__p.__vector(num) + j) != 0;
	}
}
