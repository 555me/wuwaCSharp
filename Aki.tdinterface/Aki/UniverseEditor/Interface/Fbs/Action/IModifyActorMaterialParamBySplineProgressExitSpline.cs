using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IModifyActorMaterialParamBySplineProgressExitSpline : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EModifyActorMaterialParamBySplineProgressType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EModifyActorMaterialParamBySplineProgressType.EnterSpline;
			}
			return (EModifyActorMaterialParamBySplineProgressType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TModifyActorMaterialParamBySplineProgressTarget MoveTargetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TModifyActorMaterialParamBySplineProgressTarget.NONE;
			}
			return (TModifyActorMaterialParamBySplineProgressTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SplineEntityId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static IModifyActorMaterialParamBySplineProgressExitSpline GetRootAsIModifyActorMaterialParamBySplineProgressExitSpline(ByteBuffer _bb)
	{
		return GetRootAsIModifyActorMaterialParamBySplineProgressExitSpline(_bb, default);
	}

	public static IModifyActorMaterialParamBySplineProgressExitSpline GetRootAsIModifyActorMaterialParamBySplineProgressExitSpline(ByteBuffer _bb, IModifyActorMaterialParamBySplineProgressExitSpline obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IModifyActorMaterialParamBySplineProgressExitSpline __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? MoveTarget<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IModifyActorMaterialParamByEntitySplineProgress MoveTargetAsIModifyActorMaterialParamByEntitySplineProgress()
	{
		return this.MoveTarget<IModifyActorMaterialParamByEntitySplineProgress>().Value;
	}

	public IModifyActorMaterialParamByPlayerSplineProgress MoveTargetAsIModifyActorMaterialParamByPlayerSplineProgress()
	{
		return this.MoveTarget<IModifyActorMaterialParamByPlayerSplineProgress>().Value;
	}
}
