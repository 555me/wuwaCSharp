using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISolarSchoolTime : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IVisualNovelDate? Date
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IVisualNovelDate).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int PeriodId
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

	public static ISolarSchoolTime GetRootAsISolarSchoolTime(ByteBuffer _bb)
	{
		return GetRootAsISolarSchoolTime(_bb, default);
	}

	public static ISolarSchoolTime GetRootAsISolarSchoolTime(ByteBuffer _bb, ISolarSchoolTime obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISolarSchoolTime __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
