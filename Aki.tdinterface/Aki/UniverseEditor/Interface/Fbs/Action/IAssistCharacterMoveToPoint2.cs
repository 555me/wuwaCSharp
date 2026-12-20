using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAssistCharacterMoveToPoint2 : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TAssistCharacterMoveToPointOption OptionType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TAssistCharacterMoveToPointOption.NONE;
			}
			return (TAssistCharacterMoveToPointOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IAssistCharacterMoveToPoint2 GetRootAsIAssistCharacterMoveToPoint2(ByteBuffer _bb)
	{
		return GetRootAsIAssistCharacterMoveToPoint2(_bb, default);
	}

	public static IAssistCharacterMoveToPoint2 GetRootAsIAssistCharacterMoveToPoint2(ByteBuffer _bb, IAssistCharacterMoveToPoint2 obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAssistCharacterMoveToPoint2 __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Option<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAssistCharacterEnterMoveToPoint OptionAsIAssistCharacterEnterMoveToPoint()
	{
		return this.Option<IAssistCharacterEnterMoveToPoint>().Value;
	}

	public IAssistCharacterExitMoveToPoint OptionAsIAssistCharacterExitMoveToPoint()
	{
		return this.Option<IAssistCharacterExitMoveToPoint>().Value;
	}
}
