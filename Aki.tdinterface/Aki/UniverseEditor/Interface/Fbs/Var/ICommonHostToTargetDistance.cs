using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct ICommonHostToTargetDistance : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESystemVarName Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESystemVarName.CommonHotFixVar;
			}
			return (ESystemVarName)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IPosA? Pos
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPosA).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public EDistanceMeasureMode DistanceMeasureMode
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EDistanceMeasureMode.Horizontal;
			}
			return (EDistanceMeasureMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ICommonHostToTargetDistance GetRootAsICommonHostToTargetDistance(ByteBuffer _bb)
	{
		return GetRootAsICommonHostToTargetDistance(_bb, default);
	}

	public static ICommonHostToTargetDistance GetRootAsICommonHostToTargetDistance(ByteBuffer _bb, ICommonHostToTargetDistance obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICommonHostToTargetDistance __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
