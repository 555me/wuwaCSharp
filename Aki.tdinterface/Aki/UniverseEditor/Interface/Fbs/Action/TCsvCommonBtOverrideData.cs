using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct TCsvCommonBtOverrideData : IFlatbufferObject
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

	public ICommonBtOverride? Data
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ICommonBtOverride).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static TCsvCommonBtOverrideData GetRootAsTCsvCommonBtOverrideData(ByteBuffer _bb)
	{
		return GetRootAsTCsvCommonBtOverrideData(_bb, default);
	}

	public static TCsvCommonBtOverrideData GetRootAsTCsvCommonBtOverrideData(ByteBuffer _bb, TCsvCommonBtOverrideData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TCsvCommonBtOverrideData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<TCsvCommonBtOverrideData> CreateTCsvCommonBtOverrideData(FlatBufferBuilder builder, int Id = 0, Offset<ICommonBtOverride> DataOffset = default(Offset<ICommonBtOverride>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddData(builder, DataOffset);
		AddId(builder, Id);
		return EndTCsvCommonBtOverrideData(builder);
	}

	public static void StartTCsvCommonBtOverrideData(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddData(FlatBufferBuilder builder, Offset<ICommonBtOverride> dataOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, dataOffset.Value, 0);
	}

	public static Offset<TCsvCommonBtOverrideData> EndTCsvCommonBtOverrideData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<TCsvCommonBtOverrideData>(builder.EndTable());
	}

	public TCsvCommonBtOverrideDataT UnPack()
	{
		TCsvCommonBtOverrideDataT tCsvCommonBtOverrideDataT = new TCsvCommonBtOverrideDataT();
		UnPackTo(tCsvCommonBtOverrideDataT);
		return tCsvCommonBtOverrideDataT;
	}

	public void UnPackTo(TCsvCommonBtOverrideDataT _o)
	{
		_o.Id = Id;
		_o.Data = (Data.HasValue ? Data.Value.UnPack() : null);
	}

	public static Offset<TCsvCommonBtOverrideData> Pack(FlatBufferBuilder builder, TCsvCommonBtOverrideDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ICommonBtOverride> dataOffset = ((_o.Data == null) ? default(Offset<ICommonBtOverride>) : ICommonBtOverride.Pack(builder, _o.Data));
		return CreateTCsvCommonBtOverrideData(builder, _o.Id, dataOffset);
	}
}
