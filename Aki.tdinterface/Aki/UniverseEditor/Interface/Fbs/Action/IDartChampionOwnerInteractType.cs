using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDartChampionOwnerInteractType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDartInteractType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDartInteractType.Machine;
			}
			return (EDartInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int CompetitorId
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

	public static IDartChampionOwnerInteractType GetRootAsIDartChampionOwnerInteractType(ByteBuffer _bb)
	{
		return GetRootAsIDartChampionOwnerInteractType(_bb, default);
	}

	public static IDartChampionOwnerInteractType GetRootAsIDartChampionOwnerInteractType(ByteBuffer _bb, IDartChampionOwnerInteractType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDartChampionOwnerInteractType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
