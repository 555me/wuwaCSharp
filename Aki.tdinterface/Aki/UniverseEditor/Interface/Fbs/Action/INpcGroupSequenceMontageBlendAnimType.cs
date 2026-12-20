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
}
