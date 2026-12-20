using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IBuffProducerComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TAddBuffMode AddBuffModeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TAddBuffMode.NONE;
			}
			return (TAddBuffMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public long BuffId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0L;
			}
			return __p.bb.GetLong(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IBuffProducerComponent GetRootAsIBuffProducerComponent(ByteBuffer _bb)
	{
		return GetRootAsIBuffProducerComponent(_bb, default);
	}

	public static IBuffProducerComponent GetRootAsIBuffProducerComponent(ByteBuffer _bb, IBuffProducerComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBuffProducerComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? AddBuffMode<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAdsorbAddBuff AddBuffModeAsIAdsorbAddBuff()
	{
		return this.AddBuffMode<IAdsorbAddBuff>().Value;
	}

	public IFireBulletAddBuff AddBuffModeAsIFireBulletAddBuff()
	{
		return this.AddBuffMode<IFireBulletAddBuff>().Value;
	}

	public IImmediateAddBuff AddBuffModeAsIImmediateAddBuff()
	{
		return this.AddBuffMode<IImmediateAddBuff>().Value;
	}
}
