using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct INpcGroupSequenceBlendAnimTypeBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENpcGroupSequenceBlendAnimType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENpcGroupSequenceBlendAnimType.AnimSequence;
			}
			return (ENpcGroupSequenceBlendAnimType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static INpcGroupSequenceBlendAnimTypeBase GetRootAsINpcGroupSequenceBlendAnimTypeBase(ByteBuffer _bb)
	{
		return GetRootAsINpcGroupSequenceBlendAnimTypeBase(_bb, default);
	}

	public static INpcGroupSequenceBlendAnimTypeBase GetRootAsINpcGroupSequenceBlendAnimTypeBase(ByteBuffer _bb, INpcGroupSequenceBlendAnimTypeBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcGroupSequenceBlendAnimTypeBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INpcGroupSequenceBlendAnimTypeBase> CreateINpcGroupSequenceBlendAnimTypeBase(FlatBufferBuilder builder, ENpcGroupSequenceBlendAnimType Type = ENpcGroupSequenceBlendAnimType.AnimSequence)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndINpcGroupSequenceBlendAnimTypeBase(builder);
	}

	public static void StartINpcGroupSequenceBlendAnimTypeBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ENpcGroupSequenceBlendAnimType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<INpcGroupSequenceBlendAnimTypeBase> EndINpcGroupSequenceBlendAnimTypeBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcGroupSequenceBlendAnimTypeBase>(builder.EndTable());
	}

	public INpcGroupSequenceBlendAnimTypeBaseT UnPack()
	{
		INpcGroupSequenceBlendAnimTypeBaseT npcGroupSequenceBlendAnimTypeBaseT = new INpcGroupSequenceBlendAnimTypeBaseT();
		UnPackTo(npcGroupSequenceBlendAnimTypeBaseT);
		return npcGroupSequenceBlendAnimTypeBaseT;
	}

	public void UnPackTo(INpcGroupSequenceBlendAnimTypeBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<INpcGroupSequenceBlendAnimTypeBase> Pack(FlatBufferBuilder builder, INpcGroupSequenceBlendAnimTypeBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateINpcGroupSequenceBlendAnimTypeBase(builder, _o.Type);
	}
}
