using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMontageRegistered : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMontageConfigType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMontageConfigType.Asset;
			}
			return (EMontageConfigType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IMontageId? MontageId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IMontageId).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMontageRegistered GetRootAsIMontageRegistered(ByteBuffer _bb)
	{
		return GetRootAsIMontageRegistered(_bb, default);
	}

	public static IMontageRegistered GetRootAsIMontageRegistered(ByteBuffer _bb, IMontageRegistered obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMontageRegistered __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMontageRegistered> CreateIMontageRegistered(FlatBufferBuilder builder, EMontageConfigType Type = EMontageConfigType.Asset, Offset<IMontageId> MontageIdOffset = default(Offset<IMontageId>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMontageId(builder, MontageIdOffset);
		AddType(builder, Type);
		return EndIMontageRegistered(builder);
	}

	public static void StartIMontageRegistered(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EMontageConfigType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMontageId(FlatBufferBuilder builder, Offset<IMontageId> montageIdOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, montageIdOffset.Value, 0);
	}

	public static Offset<IMontageRegistered> EndIMontageRegistered(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMontageRegistered>(builder.EndTable());
	}

	public IMontageRegisteredT UnPack()
	{
		IMontageRegisteredT montageRegisteredT = new IMontageRegisteredT();
		UnPackTo(montageRegisteredT);
		return montageRegisteredT;
	}

	public void UnPackTo(IMontageRegisteredT _o)
	{
		_o.Type = Type;
		_o.MontageId = (MontageId.HasValue ? MontageId.Value.UnPack() : null);
	}

	public static Offset<IMontageRegistered> Pack(FlatBufferBuilder builder, IMontageRegisteredT _o)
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
		Offset<IMontageId> montageIdOffset = ((_o.MontageId == null) ? default(Offset<IMontageId>) : IMontageId.Pack(builder, _o.MontageId));
		return CreateIMontageRegistered(builder, _o.Type, montageIdOffset);
	}
}
