using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IDartboardZoneType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDartboardZoneType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDartboardZoneType.CenterBull;
			}
			return (EDartboardZoneType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IDartboardZoneType GetRootAsIDartboardZoneType(ByteBuffer _bb)
	{
		return GetRootAsIDartboardZoneType(_bb, default);
	}

	public static IDartboardZoneType GetRootAsIDartboardZoneType(ByteBuffer _bb, IDartboardZoneType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDartboardZoneType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
