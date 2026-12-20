using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFlowDefineNpcCancelMotorcycleSharingPerform : IFlatbufferObject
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

	public static IFlowDefineNpcCancelMotorcycleSharingPerform GetRootAsIFlowDefineNpcCancelMotorcycleSharingPerform(ByteBuffer _bb)
	{
		return GetRootAsIFlowDefineNpcCancelMotorcycleSharingPerform(_bb, default);
	}

	public static IFlowDefineNpcCancelMotorcycleSharingPerform GetRootAsIFlowDefineNpcCancelMotorcycleSharingPerform(ByteBuffer _bb, IFlowDefineNpcCancelMotorcycleSharingPerform obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFlowDefineNpcCancelMotorcycleSharingPerform __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
