using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckInfrastructureStage : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECheckSystemStateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECheckSystemStateType.TrackMoonBuilding;
			}
			return (ECheckSystemStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EInfrastructureStage InfrastructureStage
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EInfrastructureStage.None;
			}
			return (EInfrastructureStage)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ICheckInfrastructureStage GetRootAsICheckInfrastructureStage(ByteBuffer _bb)
	{
		return GetRootAsICheckInfrastructureStage(_bb, default);
	}

	public static ICheckInfrastructureStage GetRootAsICheckInfrastructureStage(ByteBuffer _bb, ICheckInfrastructureStage obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckInfrastructureStage __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
