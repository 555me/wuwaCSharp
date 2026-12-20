using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IGroupAiMonsterMember : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntityId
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

	public IPosAndRot? RelativeTransform
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPosAndRot).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IGroupAiMonsterMemberActionTagAttach? ActionTagAttach
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IGroupAiMonsterMemberActionTagAttach).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IGroupAiMonsterMember GetRootAsIGroupAiMonsterMember(ByteBuffer _bb)
	{
		return GetRootAsIGroupAiMonsterMember(_bb, default);
	}

	public static IGroupAiMonsterMember GetRootAsIGroupAiMonsterMember(ByteBuffer _bb, IGroupAiMonsterMember obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGroupAiMonsterMember __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
