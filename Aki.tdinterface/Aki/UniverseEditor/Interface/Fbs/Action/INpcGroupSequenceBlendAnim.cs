using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct INpcGroupSequenceBlendAnim : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Target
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

	public INpcGroupSequenceMontageBlendAnimType? BlendType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(INpcGroupSequenceMontageBlendAnimType).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static INpcGroupSequenceBlendAnim GetRootAsINpcGroupSequenceBlendAnim(ByteBuffer _bb)
	{
		return GetRootAsINpcGroupSequenceBlendAnim(_bb, default);
	}

	public static INpcGroupSequenceBlendAnim GetRootAsINpcGroupSequenceBlendAnim(ByteBuffer _bb, INpcGroupSequenceBlendAnim obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcGroupSequenceBlendAnim __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INpcGroupSequenceBlendAnim> CreateINpcGroupSequenceBlendAnim(FlatBufferBuilder builder, int Target = 0, Offset<INpcGroupSequenceMontageBlendAnimType> BlendTypeOffset = default(Offset<INpcGroupSequenceMontageBlendAnimType>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddBlendType(builder, BlendTypeOffset);
		AddTarget(builder, Target);
		return EndINpcGroupSequenceBlendAnim(builder);
	}

	public static void StartINpcGroupSequenceBlendAnim(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddTarget(FlatBufferBuilder builder, int target)
	{
		builder.AddInt(0, target, 0);
	}

	public static void AddBlendType(FlatBufferBuilder builder, Offset<INpcGroupSequenceMontageBlendAnimType> blendTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, blendTypeOffset.Value, 0);
	}

	public static Offset<INpcGroupSequenceBlendAnim> EndINpcGroupSequenceBlendAnim(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcGroupSequenceBlendAnim>(builder.EndTable());
	}

	public INpcGroupSequenceBlendAnimT UnPack()
	{
		INpcGroupSequenceBlendAnimT npcGroupSequenceBlendAnimT = new INpcGroupSequenceBlendAnimT();
		UnPackTo(npcGroupSequenceBlendAnimT);
		return npcGroupSequenceBlendAnimT;
	}

	public void UnPackTo(INpcGroupSequenceBlendAnimT _o)
	{
		_o.Target = Target;
		_o.BlendType = (BlendType.HasValue ? BlendType.Value.UnPack() : null);
	}

	public static Offset<INpcGroupSequenceBlendAnim> Pack(FlatBufferBuilder builder, INpcGroupSequenceBlendAnimT _o)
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
		Offset<INpcGroupSequenceMontageBlendAnimType> blendTypeOffset = ((_o.BlendType == null) ? default(Offset<INpcGroupSequenceMontageBlendAnimType>) : INpcGroupSequenceMontageBlendAnimType.Pack(builder, _o.BlendType));
		return CreateINpcGroupSequenceBlendAnim(builder, _o.Target, blendTypeOffset);
	}
}
