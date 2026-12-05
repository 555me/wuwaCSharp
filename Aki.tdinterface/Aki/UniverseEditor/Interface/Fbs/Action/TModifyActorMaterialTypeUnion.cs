using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TModifyActorMaterialTypeUnion
{
	public TModifyActorMaterialType Type { get; set; }

	public object Value { get; set; }

	public TModifyActorMaterialTypeUnion()
	{
		Type = TModifyActorMaterialType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IChangeActorMaterialDataT AsIChangeActorMaterialData()
	{
		return As<IChangeActorMaterialDataT>();
	}

	public static TModifyActorMaterialTypeUnion FromIChangeActorMaterialData(IChangeActorMaterialDataT _ichangeactormaterialdata)
	{
		return new TModifyActorMaterialTypeUnion
		{
			Type = TModifyActorMaterialType.IChangeActorMaterialData,
			Value = _ichangeactormaterialdata
		};
	}

	public IChangeActorMPCT AsIChangeActorMPC()
	{
		return As<IChangeActorMPCT>();
	}

	public static TModifyActorMaterialTypeUnion FromIChangeActorMPC(IChangeActorMPCT _ichangeactormpc)
	{
		return new TModifyActorMaterialTypeUnion
		{
			Type = TModifyActorMaterialType.IChangeActorMPC,
			Value = _ichangeactormpc
		};
	}

	public static int Pack(FlatBufferBuilder builder, TModifyActorMaterialTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TModifyActorMaterialType.IChangeActorMaterialData => IChangeActorMaterialData.Pack(builder, _o.AsIChangeActorMaterialData()).Value, 
			TModifyActorMaterialType.IChangeActorMPC => IChangeActorMPC.Pack(builder, _o.AsIChangeActorMPC()).Value, 
			_ => 0, 
		};
	}
}
