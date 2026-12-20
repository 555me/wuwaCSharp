using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ILevelPlayRecallData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERecallDataType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERecallDataType.LevelPlay;
			}
			return (ERecallDataType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Id
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public ILevelPlayRecallConfig? RecallConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ILevelPlayRecallConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static ILevelPlayRecallData GetRootAsILevelPlayRecallData(ByteBuffer _bb)
	{
		return GetRootAsILevelPlayRecallData(_bb, default);
	}

	public static ILevelPlayRecallData GetRootAsILevelPlayRecallData(ByteBuffer _bb, ILevelPlayRecallData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelPlayRecallData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
