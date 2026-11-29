using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFanInteractType_UnionUnion
{
	public IFanInteractType_Union Type { get; set; }

	public object Value { get; set; }

	public IFanInteractType_UnionUnion()
	{
		Type = IFanInteractType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFanInteractTypeT AsIFanInteractType()
	{
		return As<IFanInteractTypeT>();
	}

	public static IFanInteractType_UnionUnion FromIFanInteractType(IFanInteractTypeT _ifaninteracttype)
	{
		return new IFanInteractType_UnionUnion
		{
			Type = IFanInteractType_Union.IFanInteractType,
			Value = _ifaninteracttype
		};
	}

	public IFanInteractByHitT AsIFanInteractByHit()
	{
		return As<IFanInteractByHitT>();
	}

	public static IFanInteractType_UnionUnion FromIFanInteractByHit(IFanInteractByHitT _ifaninteractbyhit)
	{
		return new IFanInteractType_UnionUnion
		{
			Type = IFanInteractType_Union.IFanInteractByHit,
			Value = _ifaninteractbyhit
		};
	}

	public IFanInteractByFKeyT AsIFanInteractByFKey()
	{
		return As<IFanInteractByFKeyT>();
	}

	public static IFanInteractType_UnionUnion FromIFanInteractByFKey(IFanInteractByFKeyT _ifaninteractbyfkey)
	{
		return new IFanInteractType_UnionUnion
		{
			Type = IFanInteractType_Union.IFanInteractByFKey,
			Value = _ifaninteractbyfkey
		};
	}

	public static int Pack(FlatBufferBuilder builder, IFanInteractType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IFanInteractType_Union.IFanInteractType => IFanInteractType.Pack(builder, _o.AsIFanInteractType()).Value, 
			IFanInteractType_Union.IFanInteractByHit => IFanInteractByHit.Pack(builder, _o.AsIFanInteractByHit()).Value, 
			IFanInteractType_Union.IFanInteractByFKey => IFanInteractByFKey.Pack(builder, _o.AsIFanInteractByFKey()).Value, 
			_ => 0, 
		};
	}
}
