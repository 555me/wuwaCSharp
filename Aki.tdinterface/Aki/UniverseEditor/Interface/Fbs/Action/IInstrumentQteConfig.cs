using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IInstrumentQteConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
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

	public EInstrumentType InstrumentType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EInstrumentType.ChineseZither;
			}
			return (EInstrumentType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Description
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int QteSequenceLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string PreludeAsset
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static IInstrumentQteConfig GetRootAsIInstrumentQteConfig(ByteBuffer _bb)
	{
		return GetRootAsIInstrumentQteConfig(_bb, default);
	}

	public static IInstrumentQteConfig GetRootAsIInstrumentQteConfig(ByteBuffer _bb, IInstrumentQteConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInstrumentQteConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IInstrumentQteConfig_QteSequenceRow? QteSequence(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IInstrumentQteConfig_QteSequenceRow).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
