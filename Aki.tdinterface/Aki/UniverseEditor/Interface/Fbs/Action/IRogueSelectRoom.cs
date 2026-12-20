using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRogueSelectRoom : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IRogueRoleSelectRoom? Config
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IRogueRoleSelectRoom).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IRogueSelectRoom GetRootAsIRogueSelectRoom(ByteBuffer _bb)
	{
		return GetRootAsIRogueSelectRoom(_bb, default);
	}

	public static IRogueSelectRoom GetRootAsIRogueSelectRoom(ByteBuffer _bb, IRogueSelectRoom obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRogueSelectRoom __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
