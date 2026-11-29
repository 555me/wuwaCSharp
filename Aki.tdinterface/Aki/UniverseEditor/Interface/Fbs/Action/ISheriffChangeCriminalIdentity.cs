using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISheriffChangeCriminalIdentity : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int CriminalId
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

	public int IdentityId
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

	public static ISheriffChangeCriminalIdentity GetRootAsISheriffChangeCriminalIdentity(ByteBuffer _bb)
	{
		return GetRootAsISheriffChangeCriminalIdentity(_bb, default);
	}

	public static ISheriffChangeCriminalIdentity GetRootAsISheriffChangeCriminalIdentity(ByteBuffer _bb, ISheriffChangeCriminalIdentity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISheriffChangeCriminalIdentity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISheriffChangeCriminalIdentity> CreateISheriffChangeCriminalIdentity(FlatBufferBuilder builder, int CriminalId = 0, int IdentityId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddIdentityId(builder, IdentityId);
		AddCriminalId(builder, CriminalId);
		return EndISheriffChangeCriminalIdentity(builder);
	}

	public static void StartISheriffChangeCriminalIdentity(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddCriminalId(FlatBufferBuilder builder, int criminalId)
	{
		builder.AddInt(0, criminalId, 0);
	}

	public static void AddIdentityId(FlatBufferBuilder builder, int identityId)
	{
		builder.AddInt(1, identityId, 0);
	}

	public static Offset<ISheriffChangeCriminalIdentity> EndISheriffChangeCriminalIdentity(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISheriffChangeCriminalIdentity>(builder.EndTable());
	}

	public ISheriffChangeCriminalIdentityT UnPack()
	{
		ISheriffChangeCriminalIdentityT sheriffChangeCriminalIdentityT = new ISheriffChangeCriminalIdentityT();
		UnPackTo(sheriffChangeCriminalIdentityT);
		return sheriffChangeCriminalIdentityT;
	}

	public void UnPackTo(ISheriffChangeCriminalIdentityT _o)
	{
		_o.CriminalId = CriminalId;
		_o.IdentityId = IdentityId;
	}

	public static Offset<ISheriffChangeCriminalIdentity> Pack(FlatBufferBuilder builder, ISheriffChangeCriminalIdentityT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISheriffChangeCriminalIdentity(builder, _o.CriminalId, _o.IdentityId);
	}
}
