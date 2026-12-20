using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISwitchSeason : IFlatbufferObject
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

	public ESeason Season
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ESeason.Spring;
			}
			return (ESeason)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float TransitionSpeed
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static ISwitchSeason GetRootAsISwitchSeason(ByteBuffer _bb)
	{
		return GetRootAsISwitchSeason(_bb, default);
	}

	public static ISwitchSeason GetRootAsISwitchSeason(ByteBuffer _bb, ISwitchSeason obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISwitchSeason __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
