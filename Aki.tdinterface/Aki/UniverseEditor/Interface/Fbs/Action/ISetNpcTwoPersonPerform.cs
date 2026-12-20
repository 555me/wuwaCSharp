using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetNpcTwoPersonPerform : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENpcGroupPerformType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENpcGroupPerformType.HandInHand;
			}
			return (ENpcGroupPerformType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IPlayerInitiator? Initiator
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayerInitiator).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int Target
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

	public string GroupPerformMark
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public ENpcGroupPerformNpcType NpcType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return ENpcGroupPerformNpcType.LevelBCommonMale;
			}
			return (ENpcGroupPerformNpcType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EWaitInteractNpcMontageWaitType WaitInteractNpcType
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return EWaitInteractNpcMontageWaitType.WaitForMontage;
			}
			return (EWaitInteractNpcMontageWaitType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ISetNpcTwoPersonPerform GetRootAsISetNpcTwoPersonPerform(ByteBuffer _bb)
	{
		return GetRootAsISetNpcTwoPersonPerform(_bb, default);
	}

	public static ISetNpcTwoPersonPerform GetRootAsISetNpcTwoPersonPerform(ByteBuffer _bb, ISetNpcTwoPersonPerform obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetNpcTwoPersonPerform __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
