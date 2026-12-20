using Aki.UniverseEditor.Interface.Fbs.Component;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IMechaTrackScoreMechanismStateType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IStaticEntitiyMatch? EntitiyMatch
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IStaticEntitiyMatch).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string State
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int ScoreId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static IMechaTrackScoreMechanismStateType GetRootAsIMechaTrackScoreMechanismStateType(ByteBuffer _bb)
	{
		return GetRootAsIMechaTrackScoreMechanismStateType(_bb, default);
	}

	public static IMechaTrackScoreMechanismStateType GetRootAsIMechaTrackScoreMechanismStateType(ByteBuffer _bb, IMechaTrackScoreMechanismStateType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMechaTrackScoreMechanismStateType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
