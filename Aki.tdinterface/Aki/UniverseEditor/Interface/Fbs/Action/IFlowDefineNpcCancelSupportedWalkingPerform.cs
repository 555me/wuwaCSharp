using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFlowDefineNpcCancelSupportedWalkingPerform : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENpcGroupPerformType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENpcGroupPerformType.HandInHand;
			}
			return (ENpcGroupPerformType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Key
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static IFlowDefineNpcCancelSupportedWalkingPerform GetRootAsIFlowDefineNpcCancelSupportedWalkingPerform(ByteBuffer _bb)
	{
		return GetRootAsIFlowDefineNpcCancelSupportedWalkingPerform(_bb, default);
	}

	public static IFlowDefineNpcCancelSupportedWalkingPerform GetRootAsIFlowDefineNpcCancelSupportedWalkingPerform(ByteBuffer _bb, IFlowDefineNpcCancelSupportedWalkingPerform obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFlowDefineNpcCancelSupportedWalkingPerform __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
