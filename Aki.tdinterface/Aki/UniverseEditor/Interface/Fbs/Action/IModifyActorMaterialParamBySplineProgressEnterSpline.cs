using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IModifyActorMaterialParamBySplineProgressEnterSpline : IFlatbufferObject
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

	public int ActorRefsLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static IModifyActorMaterialParamBySplineProgressEnterSpline GetRootAsIModifyActorMaterialParamBySplineProgressEnterSpline(ByteBuffer _bb)
	{
		return GetRootAsIModifyActorMaterialParamBySplineProgressEnterSpline(_bb, default);
	}

	public static IModifyActorMaterialParamBySplineProgressEnterSpline GetRootAsIModifyActorMaterialParamBySplineProgressEnterSpline(ByteBuffer _bb, IModifyActorMaterialParamBySplineProgressEnterSpline obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IModifyActorMaterialParamBySplineProgressEnterSpline __assign(int _i, ByteBuffer _bb)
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

	public IActorRefWithMaterialParam? ActorRefs(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IActorRefWithMaterialParam).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
