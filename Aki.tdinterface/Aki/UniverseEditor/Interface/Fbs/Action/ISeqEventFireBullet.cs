using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISeqEventFireBullet : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public long BulletId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0L;
			}
			return __p.bb.GetLong(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISeqEventFireBullet GetRootAsISeqEventFireBullet(ByteBuffer _bb)
	{
		return GetRootAsISeqEventFireBullet(_bb, default);
	}

	public static ISeqEventFireBullet GetRootAsISeqEventFireBullet(ByteBuffer _bb, ISeqEventFireBullet obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISeqEventFireBullet __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISeqEventFireBullet> CreateISeqEventFireBullet(FlatBufferBuilder builder, long BulletId = 0L)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddBulletId(builder, BulletId);
		return EndISeqEventFireBullet(builder);
	}

	public static void StartISeqEventFireBullet(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddBulletId(FlatBufferBuilder builder, long bulletId)
	{
		builder.AddLong(0, bulletId, 0L);
	}

	public static Offset<ISeqEventFireBullet> EndISeqEventFireBullet(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISeqEventFireBullet>(builder.EndTable());
	}

	public ISeqEventFireBulletT UnPack()
	{
		ISeqEventFireBulletT seqEventFireBulletT = new ISeqEventFireBulletT();
		UnPackTo(seqEventFireBulletT);
		return seqEventFireBulletT;
	}

	public void UnPackTo(ISeqEventFireBulletT _o)
	{
		_o.BulletId = BulletId;
	}

	public static Offset<ISeqEventFireBullet> Pack(FlatBufferBuilder builder, ISeqEventFireBulletT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISeqEventFireBullet(builder, _o.BulletId);
	}
}
