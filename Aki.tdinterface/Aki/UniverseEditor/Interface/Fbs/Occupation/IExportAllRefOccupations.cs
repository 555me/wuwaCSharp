using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public struct IExportAllRefOccupations : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int QuestLength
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

	public int LevelPlayLength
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

	public static IExportAllRefOccupations GetRootAsIExportAllRefOccupations(ByteBuffer _bb)
	{
		return GetRootAsIExportAllRefOccupations(_bb, default);
	}

	public static IExportAllRefOccupations GetRootAsIExportAllRefOccupations(ByteBuffer _bb, IExportAllRefOccupations obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExportAllRefOccupations __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IQuestAllRefOccupations? Quest(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IQuestAllRefOccupations).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public ILevelPlayAllRefOccupations? LevelPlay(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ILevelPlayAllRefOccupations).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
