using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICustomBulletLogic_UnionUnion
{
	public ICustomBulletLogic_Union Type { get; set; }

	public object Value { get; set; }

	public ICustomBulletLogic_UnionUnion()
	{
		Type = ICustomBulletLogic_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICustomBulletLogicT AsICustomBulletLogic()
	{
		return As<ICustomBulletLogicT>();
	}

	public static ICustomBulletLogic_UnionUnion FromICustomBulletLogic(ICustomBulletLogicT _icustombulletlogic)
	{
		return new ICustomBulletLogic_UnionUnion
		{
			Type = ICustomBulletLogic_Union.ICustomBulletLogic,
			Value = _icustombulletlogic
		};
	}

	public ITrafficBulletLogicT AsITrafficBulletLogic()
	{
		return As<ITrafficBulletLogicT>();
	}

	public static ICustomBulletLogic_UnionUnion FromITrafficBulletLogic(ITrafficBulletLogicT _itrafficbulletlogic)
	{
		return new ICustomBulletLogic_UnionUnion
		{
			Type = ICustomBulletLogic_Union.ITrafficBulletLogic,
			Value = _itrafficbulletlogic
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICustomBulletLogic_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICustomBulletLogic_Union.ICustomBulletLogic => ICustomBulletLogic.Pack(builder, _o.AsICustomBulletLogic()).Value, 
			ICustomBulletLogic_Union.ITrafficBulletLogic => ITrafficBulletLogic.Pack(builder, _o.AsITrafficBulletLogic()).Value, 
			_ => 0, 
		};
	}
}
