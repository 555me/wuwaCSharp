using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IExecBpActorFunc : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TBpActorFuncType ExecFuncTypeType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TBpActorFuncType.NONE;
			}
			return (TBpActorFuncType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IExecBpActorFunc GetRootAsIExecBpActorFunc(ByteBuffer _bb)
	{
		return GetRootAsIExecBpActorFunc(_bb, default);
	}

	public static IExecBpActorFunc GetRootAsIExecBpActorFunc(ByteBuffer _bb, IExecBpActorFunc obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExecBpActorFunc __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ExecFuncType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IBrokenBridgeEffectInMobileBpActorFunc ExecFuncTypeAsIBrokenBridgeEffectInMobileBpActorFunc()
	{
		return this.ExecFuncType<IBrokenBridgeEffectInMobileBpActorFunc>().Value;
	}

	public ICarPaintChangeBpActorFunc ExecFuncTypeAsICarPaintChangeBpActorFunc()
	{
		return this.ExecFuncType<ICarPaintChangeBpActorFunc>().Value;
	}
}
