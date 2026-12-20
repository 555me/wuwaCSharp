using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISheriffChangeCriminalState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int CriminalId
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

	public ESheriffCriminalState CriminalState
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ESheriffCriminalState.None;
			}
			return (ESheriffCriminalState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ISheriffChangeCriminalState GetRootAsISheriffChangeCriminalState(ByteBuffer _bb)
	{
		return GetRootAsISheriffChangeCriminalState(_bb, default);
	}

	public static ISheriffChangeCriminalState GetRootAsISheriffChangeCriminalState(ByteBuffer _bb, ISheriffChangeCriminalState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISheriffChangeCriminalState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
