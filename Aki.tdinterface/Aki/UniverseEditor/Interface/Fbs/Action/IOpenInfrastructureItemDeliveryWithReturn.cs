using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IOpenInfrastructureItemDeliveryWithReturn : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESystemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESystemType.Shop;
			}
			return (ESystemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TInfrastructureItemDeliveryOption DeliveryTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TInfrastructureItemDeliveryOption.NONE;
			}
			return (TInfrastructureItemDeliveryOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarRef ReturnVarType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IOpenInfrastructureItemDeliveryWithReturn GetRootAsIOpenInfrastructureItemDeliveryWithReturn(ByteBuffer _bb)
	{
		return GetRootAsIOpenInfrastructureItemDeliveryWithReturn(_bb, default);
	}

	public static IOpenInfrastructureItemDeliveryWithReturn GetRootAsIOpenInfrastructureItemDeliveryWithReturn(ByteBuffer _bb, IOpenInfrastructureItemDeliveryWithReturn obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOpenInfrastructureItemDeliveryWithReturn __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? DeliveryType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IInfrastructureItemDeliveryObservatory DeliveryTypeAsIInfrastructureItemDeliveryObservatory()
	{
		return this.DeliveryType<IInfrastructureItemDeliveryObservatory>().Value;
	}

	public IInfrastructureItemDeliveryRoadBuild DeliveryTypeAsIInfrastructureItemDeliveryRoadBuild()
	{
		return this.DeliveryType<IInfrastructureItemDeliveryRoadBuild>().Value;
	}

	public TTable? ReturnVar<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef ReturnVarAsIConstVarRef()
	{
		return this.ReturnVar<IConstVarRef>().Value;
	}

	public IGlobalVarRef ReturnVarAsIGlobalVarRef()
	{
		return this.ReturnVar<IGlobalVarRef>().Value;
	}

	public IOtherVarRef ReturnVarAsIOtherVarRef()
	{
		return this.ReturnVar<IOtherVarRef>().Value;
	}

	public ISelfVarRef ReturnVarAsISelfVarRef()
	{
		return this.ReturnVar<ISelfVarRef>().Value;
	}

	public ISystemVarRef ReturnVarAsISystemVarRef()
	{
		return this.ReturnVar<ISystemVarRef>().Value;
	}
}
