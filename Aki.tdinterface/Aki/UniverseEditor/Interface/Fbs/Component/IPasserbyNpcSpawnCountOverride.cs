using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPasserbyNpcSpawnCountOverride : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int PcSpawnCount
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

	public int MobileSpawnCount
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPasserbyNpcSpawnCountOverride GetRootAsIPasserbyNpcSpawnCountOverride(ByteBuffer _bb)
	{
		return GetRootAsIPasserbyNpcSpawnCountOverride(_bb, default);
	}

	public static IPasserbyNpcSpawnCountOverride GetRootAsIPasserbyNpcSpawnCountOverride(ByteBuffer _bb, IPasserbyNpcSpawnCountOverride obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPasserbyNpcSpawnCountOverride __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPasserbyNpcSpawnCountOverride> CreateIPasserbyNpcSpawnCountOverride(FlatBufferBuilder builder, int PcSpawnCount = 0, int MobileSpawnCount = 0, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddMobileSpawnCount(builder, MobileSpawnCount);
		AddPcSpawnCount(builder, PcSpawnCount);
		AddNullMask(builder, NullMask);
		return EndIPasserbyNpcSpawnCountOverride(builder);
	}

	public static void StartIPasserbyNpcSpawnCountOverride(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddPcSpawnCount(FlatBufferBuilder builder, int pcSpawnCount)
	{
		builder.AddInt(0, pcSpawnCount, 0);
	}

	public static void AddMobileSpawnCount(FlatBufferBuilder builder, int mobileSpawnCount)
	{
		builder.AddInt(1, mobileSpawnCount, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IPasserbyNpcSpawnCountOverride> EndIPasserbyNpcSpawnCountOverride(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPasserbyNpcSpawnCountOverride>(builder.EndTable());
	}

	public IPasserbyNpcSpawnCountOverrideT UnPack()
	{
		IPasserbyNpcSpawnCountOverrideT passerbyNpcSpawnCountOverrideT = new IPasserbyNpcSpawnCountOverrideT();
		UnPackTo(passerbyNpcSpawnCountOverrideT);
		return passerbyNpcSpawnCountOverrideT;
	}

	public void UnPackTo(IPasserbyNpcSpawnCountOverrideT _o)
	{
		_o.PcSpawnCount = PcSpawnCount;
		_o.MobileSpawnCount = MobileSpawnCount;
		_o.NullMask = NullMask;
	}

	public static Offset<IPasserbyNpcSpawnCountOverride> Pack(FlatBufferBuilder builder, IPasserbyNpcSpawnCountOverrideT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPasserbyNpcSpawnCountOverride(builder, _o.PcSpawnCount, _o.MobileSpawnCount, _o.NullMask);
	}
}
