using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAssistCharacterEnterMoveToPoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAssistCharacterMoveToPointOption Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAssistCharacterMoveToPointOption.EnterMove;
			}
			return (EAssistCharacterMoveToPointOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int AssistCharacterId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public TAssistCharacterMoveType MoveTypeType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TAssistCharacterMoveType.NONE;
			}
			return (TAssistCharacterMoveType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Timeout
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static IAssistCharacterEnterMoveToPoint GetRootAsIAssistCharacterEnterMoveToPoint(ByteBuffer _bb)
	{
		return GetRootAsIAssistCharacterEnterMoveToPoint(_bb, default);
	}

	public static IAssistCharacterEnterMoveToPoint GetRootAsIAssistCharacterEnterMoveToPoint(ByteBuffer _bb, IAssistCharacterEnterMoveToPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAssistCharacterEnterMoveToPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? MoveType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAssistCharacterNavigationMove MoveTypeAsIAssistCharacterNavigationMove()
	{
		return this.MoveType<IAssistCharacterNavigationMove>().Value;
	}

	public IAssistCharacterSplineMove MoveTypeAsIAssistCharacterSplineMove()
	{
		return this.MoveType<IAssistCharacterSplineMove>().Value;
	}
}
