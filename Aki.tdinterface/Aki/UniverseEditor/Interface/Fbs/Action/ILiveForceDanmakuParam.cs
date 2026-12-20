using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILiveForceDanmakuParam : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELiveParamType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELiveParamType.Heat;
			}
			return (ELiveParamType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ELiveForceDanmakuState State
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ELiveForceDanmakuState.Force;
			}
			return (ELiveForceDanmakuState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ILiveForceDanmakuParam GetRootAsILiveForceDanmakuParam(ByteBuffer _bb)
	{
		return GetRootAsILiveForceDanmakuParam(_bb, default);
	}

	public static ILiveForceDanmakuParam GetRootAsILiveForceDanmakuParam(ByteBuffer _bb, ILiveForceDanmakuParam obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiveForceDanmakuParam __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
