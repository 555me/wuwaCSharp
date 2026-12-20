using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClientModifyEntityPrefabParams : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EClientExecEntityPrefabOption Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EClientExecEntityPrefabOption.ModifyPrefabParams;
			}
			return (EClientExecEntityPrefabOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntityId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string ReferenceActorKey
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TParamsPreset ParamsType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TParamsPreset.NONE;
			}
			return (TParamsPreset)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IClientModifyEntityPrefabParams GetRootAsIClientModifyEntityPrefabParams(ByteBuffer _bb)
	{
		return GetRootAsIClientModifyEntityPrefabParams(_bb, default);
	}

	public static IClientModifyEntityPrefabParams GetRootAsIClientModifyEntityPrefabParams(ByteBuffer _bb, IClientModifyEntityPrefabParams obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientModifyEntityPrefabParams __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Params<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IDecalParams ParamsAsIDecalParams()
	{
		return this.Params<IDecalParams>().Value;
	}

	public IEnergyFishParams ParamsAsIEnergyFishParams()
	{
		return this.Params<IEnergyFishParams>().Value;
	}

	public IFireBoxLampParams ParamsAsIFireBoxLampParams()
	{
		return this.Params<IFireBoxLampParams>().Value;
	}

	public IFishParams ParamsAsIFishParams()
	{
		return this.Params<IFishParams>().Value;
	}

	public ILightPlateParams ParamsAsILightPlateParams()
	{
		return this.Params<ILightPlateParams>().Value;
	}

	public IRushWarningEffectParams ParamsAsIRushWarningEffectParams()
	{
		return this.Params<IRushWarningEffectParams>().Value;
	}

	public IScoreDisplayMaterialParams ParamsAsIScoreDisplayMaterialParams()
	{
		return this.Params<IScoreDisplayMaterialParams>().Value;
	}

	public ITimeDisplayMaterialParams ParamsAsITimeDisplayMaterialParams()
	{
		return this.Params<ITimeDisplayMaterialParams>().Value;
	}

	public IWoodenBoxProliferateParams ParamsAsIWoodenBoxProliferateParams()
	{
		return this.Params<IWoodenBoxProliferateParams>().Value;
	}
}
