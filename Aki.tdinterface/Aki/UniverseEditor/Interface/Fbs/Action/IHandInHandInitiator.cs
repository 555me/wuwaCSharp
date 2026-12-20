using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IHandInHandInitiator : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public THandInHandInitiator InitiatorType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return THandInHandInitiator.NONE;
			}
			return (THandInHandInitiator)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EHandType HandType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EHandType.Left;
			}
			return (EHandType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IHandInHandInitiator GetRootAsIHandInHandInitiator(ByteBuffer _bb)
	{
		return GetRootAsIHandInHandInitiator(_bb, default);
	}

	public static IHandInHandInitiator GetRootAsIHandInHandInitiator(ByteBuffer _bb, IHandInHandInitiator obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHandInHandInitiator __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Initiator<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IEntityHandInHandInitiator InitiatorAsIEntityHandInHandInitiator()
	{
		return this.Initiator<IEntityHandInHandInitiator>().Value;
	}

	public IPlayerHandInHandInitiator InitiatorAsIPlayerHandInHandInitiator()
	{
		return this.Initiator<IPlayerHandInHandInitiator>().Value;
	}
}
