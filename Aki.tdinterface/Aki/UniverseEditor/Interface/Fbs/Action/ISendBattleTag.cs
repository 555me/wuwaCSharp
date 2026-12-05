using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISendBattleTag : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int TagConfigId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISendBattleTag GetRootAsISendBattleTag(ByteBuffer _bb)
	{
		return GetRootAsISendBattleTag(_bb, default);
	}

	public static ISendBattleTag GetRootAsISendBattleTag(ByteBuffer _bb, ISendBattleTag obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISendBattleTag __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISendBattleTag> CreateISendBattleTag(FlatBufferBuilder builder, int TagConfigId = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddTagConfigId(builder, TagConfigId);
		return EndISendBattleTag(builder);
	}

	public static void StartISendBattleTag(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddTagConfigId(FlatBufferBuilder builder, int tagConfigId)
	{
		builder.AddInt(0, tagConfigId, 0);
	}

	public static Offset<ISendBattleTag> EndISendBattleTag(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISendBattleTag>(builder.EndTable());
	}

	public ISendBattleTagT UnPack()
	{
		ISendBattleTagT sendBattleTagT = new ISendBattleTagT();
		UnPackTo(sendBattleTagT);
		return sendBattleTagT;
	}

	public void UnPackTo(ISendBattleTagT _o)
	{
		_o.TagConfigId = TagConfigId;
	}

	public static Offset<ISendBattleTag> Pack(FlatBufferBuilder builder, ISendBattleTagT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISendBattleTag(builder, _o.TagConfigId);
	}
}
