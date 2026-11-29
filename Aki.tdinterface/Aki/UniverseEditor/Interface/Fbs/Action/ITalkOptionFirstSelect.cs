using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkOptionFirstSelect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETalkOptionPreConditionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETalkOptionPreConditionType.PreOption;
			}
			return (ETalkOptionPreConditionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITalkOptionFirstSelect GetRootAsITalkOptionFirstSelect(ByteBuffer _bb)
	{
		return GetRootAsITalkOptionFirstSelect(_bb, default);
	}

	public static ITalkOptionFirstSelect GetRootAsITalkOptionFirstSelect(ByteBuffer _bb, ITalkOptionFirstSelect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkOptionFirstSelect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITalkOptionFirstSelect> CreateITalkOptionFirstSelect(FlatBufferBuilder builder, ETalkOptionPreConditionType Type = ETalkOptionPreConditionType.PreOption)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITalkOptionFirstSelect(builder);
	}

	public static void StartITalkOptionFirstSelect(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETalkOptionPreConditionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITalkOptionFirstSelect> EndITalkOptionFirstSelect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITalkOptionFirstSelect>(builder.EndTable());
	}

	public ITalkOptionFirstSelectT UnPack()
	{
		ITalkOptionFirstSelectT talkOptionFirstSelectT = new ITalkOptionFirstSelectT();
		UnPackTo(talkOptionFirstSelectT);
		return talkOptionFirstSelectT;
	}

	public void UnPackTo(ITalkOptionFirstSelectT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITalkOptionFirstSelect> Pack(FlatBufferBuilder builder, ITalkOptionFirstSelectT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITalkOptionFirstSelect(builder, _o.Type);
	}
}
