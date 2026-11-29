using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICollect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int TargetEntity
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(6);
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

	public static ICollect GetRootAsICollect(ByteBuffer _bb)
	{
		return GetRootAsICollect(_bb, default);
	}

	public static ICollect GetRootAsICollect(ByteBuffer _bb, ICollect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICollect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICollect> CreateICollect(FlatBufferBuilder builder, int TargetEntity = 0, byte NullMask = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTargetEntity(builder, TargetEntity);
		AddNullMask(builder, NullMask);
		return EndICollect(builder);
	}

	public static void StartICollect(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddTargetEntity(FlatBufferBuilder builder, int targetEntity)
	{
		builder.AddInt(0, targetEntity, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(1, nullMask, (byte)0);
	}

	public static Offset<ICollect> EndICollect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICollect>(builder.EndTable());
	}

	public ICollectT UnPack()
	{
		ICollectT collectT = new ICollectT();
		UnPackTo(collectT);
		return collectT;
	}

	public void UnPackTo(ICollectT _o)
	{
		_o.TargetEntity = TargetEntity;
		_o.NullMask = NullMask;
	}

	public static Offset<ICollect> Pack(FlatBufferBuilder builder, ICollectT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICollect(builder, _o.TargetEntity, _o.NullMask);
	}
}
