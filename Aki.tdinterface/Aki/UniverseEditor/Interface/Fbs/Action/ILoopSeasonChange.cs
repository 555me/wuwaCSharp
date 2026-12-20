using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILoopSeasonChange : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EClientSetSeasonStateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EClientSetSeasonStateType.SwitchSeason;
			}
			return (EClientSetSeasonStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool EnableLoop
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ISeasonLoopConfig? SpringConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ISeasonLoopConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISeasonLoopConfig? SummerConfig
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ISeasonLoopConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISeasonLoopConfig? AutumnConfig
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(ISeasonLoopConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISeasonLoopConfig? WinterConfig
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(ISeasonLoopConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static ILoopSeasonChange GetRootAsILoopSeasonChange(ByteBuffer _bb)
	{
		return GetRootAsILoopSeasonChange(_bb, default);
	}

	public static ILoopSeasonChange GetRootAsILoopSeasonChange(ByteBuffer _bb, ILoopSeasonChange obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILoopSeasonChange __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
