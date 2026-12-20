using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct TCsvFindSunSpiritLevelData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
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

	public IFindSunSpiritLevelConfig? Data
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IFindSunSpiritLevelConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static TCsvFindSunSpiritLevelData GetRootAsTCsvFindSunSpiritLevelData(ByteBuffer _bb)
	{
		return GetRootAsTCsvFindSunSpiritLevelData(_bb, default);
	}

	public static TCsvFindSunSpiritLevelData GetRootAsTCsvFindSunSpiritLevelData(ByteBuffer _bb, TCsvFindSunSpiritLevelData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TCsvFindSunSpiritLevelData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
