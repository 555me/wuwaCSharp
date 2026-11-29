using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IModifyMaterialConfig_UnionUnion
{
	public IModifyMaterialConfig_Union Type { get; set; }

	public object Value { get; set; }

	public IModifyMaterialConfig_UnionUnion()
	{
		Type = IModifyMaterialConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IModifyMaterialConfigT AsIModifyMaterialConfig()
	{
		return As<IModifyMaterialConfigT>();
	}

	public static IModifyMaterialConfig_UnionUnion FromIModifyMaterialConfig(IModifyMaterialConfigT _imodifymaterialconfig)
	{
		return new IModifyMaterialConfig_UnionUnion
		{
			Type = IModifyMaterialConfig_Union.IModifyMaterialConfig,
			Value = _imodifymaterialconfig
		};
	}

	public IChangeActorMaterialDataT AsIChangeActorMaterialData()
	{
		return As<IChangeActorMaterialDataT>();
	}

	public static IModifyMaterialConfig_UnionUnion FromIChangeActorMaterialData(IChangeActorMaterialDataT _ichangeactormaterialdata)
	{
		return new IModifyMaterialConfig_UnionUnion
		{
			Type = IModifyMaterialConfig_Union.IChangeActorMaterialData,
			Value = _ichangeactormaterialdata
		};
	}

	public IChangeActorMPCT AsIChangeActorMPC()
	{
		return As<IChangeActorMPCT>();
	}

	public static IModifyMaterialConfig_UnionUnion FromIChangeActorMPC(IChangeActorMPCT _ichangeactormpc)
	{
		return new IModifyMaterialConfig_UnionUnion
		{
			Type = IModifyMaterialConfig_Union.IChangeActorMPC,
			Value = _ichangeactormpc
		};
	}

	public static int Pack(FlatBufferBuilder builder, IModifyMaterialConfig_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IModifyMaterialConfig_Union.IModifyMaterialConfig => IModifyMaterialConfig.Pack(builder, _o.AsIModifyMaterialConfig()).Value, 
			IModifyMaterialConfig_Union.IChangeActorMaterialData => IChangeActorMaterialData.Pack(builder, _o.AsIChangeActorMaterialData()).Value, 
			IModifyMaterialConfig_Union.IChangeActorMPC => IChangeActorMPC.Pack(builder, _o.AsIChangeActorMPC()).Value, 
			_ => 0, 
		};
	}
}
