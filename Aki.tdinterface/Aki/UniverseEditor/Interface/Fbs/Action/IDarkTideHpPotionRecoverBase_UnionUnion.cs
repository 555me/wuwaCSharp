using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDarkTideHpPotionRecoverBase_UnionUnion
{
	public IDarkTideHpPotionRecoverBase_Union Type { get; set; }

	public object Value { get; set; }

	public IDarkTideHpPotionRecoverBase_UnionUnion()
	{
		Type = IDarkTideHpPotionRecoverBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDarkTideHpPotionRecoverBaseT AsIDarkTideHpPotionRecoverBase()
	{
		return As<IDarkTideHpPotionRecoverBaseT>();
	}

	public static IDarkTideHpPotionRecoverBase_UnionUnion FromIDarkTideHpPotionRecoverBase(IDarkTideHpPotionRecoverBaseT _idarktidehppotionrecoverbase)
	{
		return new IDarkTideHpPotionRecoverBase_UnionUnion
		{
			Type = IDarkTideHpPotionRecoverBase_Union.IDarkTideHpPotionRecoverBase,
			Value = _idarktidehppotionrecoverbase
		};
	}

	public IDarkTideHpPotionRecoverRefillFullT AsIDarkTideHpPotionRecoverRefillFull()
	{
		return As<IDarkTideHpPotionRecoverRefillFullT>();
	}

	public static IDarkTideHpPotionRecoverBase_UnionUnion FromIDarkTideHpPotionRecoverRefillFull(IDarkTideHpPotionRecoverRefillFullT _idarktidehppotionrecoverrefillfull)
	{
		return new IDarkTideHpPotionRecoverBase_UnionUnion
		{
			Type = IDarkTideHpPotionRecoverBase_Union.IDarkTideHpPotionRecoverRefillFull,
			Value = _idarktidehppotionrecoverrefillfull
		};
	}

	public static int Pack(FlatBufferBuilder builder, IDarkTideHpPotionRecoverBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IDarkTideHpPotionRecoverBase_Union.IDarkTideHpPotionRecoverBase => IDarkTideHpPotionRecoverBase.Pack(builder, _o.AsIDarkTideHpPotionRecoverBase()).Value, 
			IDarkTideHpPotionRecoverBase_Union.IDarkTideHpPotionRecoverRefillFull => IDarkTideHpPotionRecoverRefillFull.Pack(builder, _o.AsIDarkTideHpPotionRecoverRefillFull()).Value, 
			_ => 0, 
		};
	}
}
