using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRandomPoolConfig : IFlatbufferObject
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

	public int Count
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRandomPoolConfig GetRootAsIRandomPoolConfig(ByteBuffer _bb)
	{
		return GetRootAsIRandomPoolConfig(_bb, default);
	}

	public static IRandomPoolConfig GetRootAsIRandomPoolConfig(ByteBuffer _bb, IRandomPoolConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRandomPoolConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRandomPoolConfig> CreateIRandomPoolConfig(FlatBufferBuilder builder, int Id = 0, int Count = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCount(builder, Count);
		AddId(builder, Id);
		return EndIRandomPoolConfig(builder);
	}

	public static void StartIRandomPoolConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddCount(FlatBufferBuilder builder, int count)
	{
		builder.AddInt(1, count, 0);
	}

	public static Offset<IRandomPoolConfig> EndIRandomPoolConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRandomPoolConfig>(builder.EndTable());
	}

	public IRandomPoolConfigT UnPack()
	{
		IRandomPoolConfigT randomPoolConfigT = new IRandomPoolConfigT();
		UnPackTo(randomPoolConfigT);
		return randomPoolConfigT;
	}

	public void UnPackTo(IRandomPoolConfigT _o)
	{
		_o.Id = Id;
		_o.Count = Count;
	}

	public static Offset<IRandomPoolConfig> Pack(FlatBufferBuilder builder, IRandomPoolConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRandomPoolConfig(builder, _o.Id, _o.Count);
	}
}
