using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDynamicLevelPlayTypeBase_UnionUnion
{
	public IDynamicLevelPlayTypeBase_Union Type { get; set; }

	public object Value { get; set; }

	public IDynamicLevelPlayTypeBase_UnionUnion()
	{
		Type = IDynamicLevelPlayTypeBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDynamicLevelPlayTypeBaseT AsIDynamicLevelPlayTypeBase()
	{
		return As<IDynamicLevelPlayTypeBaseT>();
	}

	public static IDynamicLevelPlayTypeBase_UnionUnion FromIDynamicLevelPlayTypeBase(IDynamicLevelPlayTypeBaseT _idynamiclevelplaytypebase)
	{
		return new IDynamicLevelPlayTypeBase_UnionUnion
		{
			Type = IDynamicLevelPlayTypeBase_Union.IDynamicLevelPlayTypeBase,
			Value = _idynamiclevelplaytypebase
		};
	}

	public IDynamicLevelPlayDarkTideT AsIDynamicLevelPlayDarkTide()
	{
		return As<IDynamicLevelPlayDarkTideT>();
	}

	public static IDynamicLevelPlayTypeBase_UnionUnion FromIDynamicLevelPlayDarkTide(IDynamicLevelPlayDarkTideT _idynamiclevelplaydarktide)
	{
		return new IDynamicLevelPlayTypeBase_UnionUnion
		{
			Type = IDynamicLevelPlayTypeBase_Union.IDynamicLevelPlayDarkTide,
			Value = _idynamiclevelplaydarktide
		};
	}

	public static int Pack(FlatBufferBuilder builder, IDynamicLevelPlayTypeBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IDynamicLevelPlayTypeBase_Union.IDynamicLevelPlayTypeBase => IDynamicLevelPlayTypeBase.Pack(builder, _o.AsIDynamicLevelPlayTypeBase()).Value, 
			IDynamicLevelPlayTypeBase_Union.IDynamicLevelPlayDarkTide => IDynamicLevelPlayDarkTide.Pack(builder, _o.AsIDynamicLevelPlayDarkTide()).Value, 
			_ => 0, 
		};
	}
}
