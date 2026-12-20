using Aki.UniverseEditor.Interface.Fbs.Match;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMatchSequence : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EItemFoundationMatchType FoundationType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EItemFoundationMatchType.Branch;
			}
			return (EItemFoundationMatchType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? MatchPoint
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string MatchSequence
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static IMatchSequence GetRootAsIMatchSequence(ByteBuffer _bb)
	{
		return GetRootAsIMatchSequence(_bb, default);
	}

	public static IMatchSequence GetRootAsIMatchSequence(ByteBuffer _bb, IMatchSequence obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMatchSequence __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
