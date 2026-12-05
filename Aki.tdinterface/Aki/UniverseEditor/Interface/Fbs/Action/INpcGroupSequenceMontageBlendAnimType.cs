using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct INpcGroupSequenceMontageBlendAnimType : IFlatbufferObject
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

	public int MontageId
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

	public static INpcGroupSequenceMontageBlendAnimType GetRootAsINpcGroupSequenceMontageBlendAnimType(ByteBuffer _bb)
	{
		return GetRootAsINpcGroupSequenceMontageBlendAnimType(_bb, default);
	}

	public static INpcGroupSequenceMontageBlendAnimType GetRootAsINpcGroupSequenceMontageBlendAnimType(ByteBuffer _bb, INpcGroupSequenceMontageBlendAnimType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcGroupSequenceMontageBlendAnimType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INpcGroupSequenceMontageBlendAnimType> CreateINpcGroupSequenceMontageBlendAnimType(FlatBufferBuilder builder, ENpcGroupSequenceBlendAnimType Type = ENpcGroupSequenceBlendAnimType.AnimSequence, int MontageId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMontageId(builder, MontageId);
		AddType(builder, Type);
		return EndINpcGroupSequenceMontageBlendAnimType(builder);
	}

	public static void StartINpcGroupSequenceMontageBlendAnimType(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ENpcGroupSequenceBlendAnimType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMontageId(FlatBufferBuilder builder, int montageId)
	{
		builder.AddInt(1, montageId, 0);
	}

	public static Offset<INpcGroupSequenceMontageBlendAnimType> EndINpcGroupSequenceMontageBlendAnimType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcGroupSequenceMontageBlendAnimType>(builder.EndTable());
	}

	public INpcGroupSequenceMontageBlendAnimTypeT UnPack()
	{
		INpcGroupSequenceMontageBlendAnimTypeT npcGroupSequenceMontageBlendAnimTypeT = new INpcGroupSequenceMontageBlendAnimTypeT();
		UnPackTo(npcGroupSequenceMontageBlendAnimTypeT);
		return npcGroupSequenceMontageBlendAnimTypeT;
	}

	public void UnPackTo(INpcGroupSequenceMontageBlendAnimTypeT _o)
	{
		_o.Type = Type;
		_o.MontageId = MontageId;
	}

	public static Offset<INpcGroupSequenceMontageBlendAnimType> Pack(FlatBufferBuilder builder, INpcGroupSequenceMontageBlendAnimTypeT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateINpcGroupSequenceMontageBlendAnimType(builder, _o.Type, _o.MontageId);
	}
}
