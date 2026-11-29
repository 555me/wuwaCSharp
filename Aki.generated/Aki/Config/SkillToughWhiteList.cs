using Google.FlatBuffers;

namespace Aki.Config;

public struct SkillToughWhiteList : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public long Id
	{
		get
		{
			int num = __p.__offset(4);
			return (long)((num != 0) ? __p.bb.GetDouble(num + __p.bb_pos) : 0.0);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static SkillToughWhiteList GetRootAsSkillToughWhiteList(ByteBuffer _bb)
	{
		return GetRootAsSkillToughWhiteList(_bb, default);
	}

	public static SkillToughWhiteList GetRootAsSkillToughWhiteList(ByteBuffer _bb, SkillToughWhiteList obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SkillToughWhiteList __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
