using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IStateRepPerfSkillId : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EStateRepPerfType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EStateRepPerfType.SkillId;
			}
			return (EStateRepPerfType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public long SkillId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0L;
			}
			return __p.bb.GetLong(num + __p.bb_pos);
		}
	}

	public static IStateRepPerfSkillId GetRootAsIStateRepPerfSkillId(ByteBuffer _bb)
	{
		return GetRootAsIStateRepPerfSkillId(_bb, default);
	}

	public static IStateRepPerfSkillId GetRootAsIStateRepPerfSkillId(ByteBuffer _bb, IStateRepPerfSkillId obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStateRepPerfSkillId __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
