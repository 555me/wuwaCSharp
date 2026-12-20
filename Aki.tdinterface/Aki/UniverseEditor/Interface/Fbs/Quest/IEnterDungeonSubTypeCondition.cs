using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IEnterDungeonSubTypeCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDungeonConditionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDungeonConditionType.DungeonSubType;
			}
			return (EDungeonConditionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EDungeonSubType DungeonSubType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EDungeonSubType.Test;
			}
			return (EDungeonSubType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IEnterDungeonSubTypeCondition GetRootAsIEnterDungeonSubTypeCondition(ByteBuffer _bb)
	{
		return GetRootAsIEnterDungeonSubTypeCondition(_bb, default);
	}

	public static IEnterDungeonSubTypeCondition GetRootAsIEnterDungeonSubTypeCondition(ByteBuffer _bb, IEnterDungeonSubTypeCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnterDungeonSubTypeCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
