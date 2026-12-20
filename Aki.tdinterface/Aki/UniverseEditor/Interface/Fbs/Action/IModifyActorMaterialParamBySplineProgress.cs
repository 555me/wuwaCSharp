using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IModifyActorMaterialParamBySplineProgress : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TModifyActorMaterialParamBySplineProgress ConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TModifyActorMaterialParamBySplineProgress.NONE;
			}
			return (TModifyActorMaterialParamBySplineProgress)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IModifyActorMaterialParamBySplineProgress GetRootAsIModifyActorMaterialParamBySplineProgress(ByteBuffer _bb)
	{
		return GetRootAsIModifyActorMaterialParamBySplineProgress(_bb, default);
	}

	public static IModifyActorMaterialParamBySplineProgress GetRootAsIModifyActorMaterialParamBySplineProgress(ByteBuffer _bb, IModifyActorMaterialParamBySplineProgress obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IModifyActorMaterialParamBySplineProgress __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Config<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IModifyActorMaterialParamBySplineProgressEnterSpline ConfigAsIModifyActorMaterialParamBySplineProgressEnterSpline()
	{
		return this.Config<IModifyActorMaterialParamBySplineProgressEnterSpline>().Value;
	}

	public IModifyActorMaterialParamBySplineProgressExitSpline ConfigAsIModifyActorMaterialParamBySplineProgressExitSpline()
	{
		return this.Config<IModifyActorMaterialParamBySplineProgressExitSpline>().Value;
	}
}
