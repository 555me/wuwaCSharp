using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IConnectorPointToPointPathAdvance : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EConnectorLogicType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EConnectorLogicType.Range;
			}
			return (EConnectorLogicType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConnectorEffectConfig? EffectConfig
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConnectorEffectConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IConnectorPathAdvanceInitiator? Initiator
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IConnectorPathAdvanceInitiator).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IConnectorPathAdvanceReceiver? Receiver
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IConnectorPathAdvanceReceiver).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IConnectorPointToPointPathAdvance GetRootAsIConnectorPointToPointPathAdvance(ByteBuffer _bb)
	{
		return GetRootAsIConnectorPointToPointPathAdvance(_bb, default);
	}

	public static IConnectorPointToPointPathAdvance GetRootAsIConnectorPointToPointPathAdvance(ByteBuffer _bb, IConnectorPointToPointPathAdvance obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConnectorPointToPointPathAdvance __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
