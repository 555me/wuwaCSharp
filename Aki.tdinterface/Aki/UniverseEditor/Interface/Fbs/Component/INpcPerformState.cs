using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INpcPerformState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IInitNpcPerformState? InitState
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IInitNpcPerformState).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int ConfigsLength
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

	public static INpcPerformState GetRootAsINpcPerformState(ByteBuffer _bb)
	{
		return GetRootAsINpcPerformState(_bb, default);
	}

	public static INpcPerformState GetRootAsINpcPerformState(ByteBuffer _bb, INpcPerformState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcPerformState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public INpcPerformStateConfig? Configs(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(INpcPerformStateConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
