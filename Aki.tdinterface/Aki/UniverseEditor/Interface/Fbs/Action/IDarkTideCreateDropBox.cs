using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDarkTideCreateDropBox : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IAwakeWithTransformVar? Position
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IAwakeWithTransformVar).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int BoxId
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

	public static IDarkTideCreateDropBox GetRootAsIDarkTideCreateDropBox(ByteBuffer _bb)
	{
		return GetRootAsIDarkTideCreateDropBox(_bb, default);
	}

	public static IDarkTideCreateDropBox GetRootAsIDarkTideCreateDropBox(ByteBuffer _bb, IDarkTideCreateDropBox obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDarkTideCreateDropBox __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDarkTideCreateDropBox> CreateIDarkTideCreateDropBox(FlatBufferBuilder builder, Offset<IAwakeWithTransformVar> PositionOffset = default(Offset<IAwakeWithTransformVar>), int BoxId = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddBoxId(builder, BoxId);
		AddPosition(builder, PositionOffset);
		return EndIDarkTideCreateDropBox(builder);
	}

	public static void StartIDarkTideCreateDropBox(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddPosition(FlatBufferBuilder builder, Offset<IAwakeWithTransformVar> positionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, positionOffset.Value, 0);
	}

	public static void AddBoxId(FlatBufferBuilder builder, int boxId)
	{
		builder.AddInt(1, boxId, 0);
	}

	public static Offset<IDarkTideCreateDropBox> EndIDarkTideCreateDropBox(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDarkTideCreateDropBox>(builder.EndTable());
	}

	public IDarkTideCreateDropBoxT UnPack()
	{
		IDarkTideCreateDropBoxT darkTideCreateDropBoxT = new IDarkTideCreateDropBoxT();
		UnPackTo(darkTideCreateDropBoxT);
		return darkTideCreateDropBoxT;
	}

	public void UnPackTo(IDarkTideCreateDropBoxT _o)
	{
		_o.Position = (Position.HasValue ? Position.Value.UnPack() : null);
		_o.BoxId = BoxId;
	}

	public static Offset<IDarkTideCreateDropBox> Pack(FlatBufferBuilder builder, IDarkTideCreateDropBoxT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IAwakeWithTransformVar> positionOffset = ((_o.Position == null) ? default(Offset<IAwakeWithTransformVar>) : IAwakeWithTransformVar.Pack(builder, _o.Position));
		return CreateIDarkTideCreateDropBox(builder, positionOffset, _o.BoxId);
	}
}
