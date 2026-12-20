using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Flow;

public struct IPlotPosition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int PlayFlowLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int FlowStateLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static IPlotPosition GetRootAsIPlotPosition(ByteBuffer _bb)
	{
		return GetRootAsIPlotPosition(_bb, default);
	}

	public static IPlotPosition GetRootAsIPlotPosition(ByteBuffer _bb, IPlotPosition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlotPosition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IPlotPosPlayFlow? PlayFlow(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IPlotPosPlayFlow).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IPlotPosFlowState? FlowState(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IPlotPosFlowState).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
