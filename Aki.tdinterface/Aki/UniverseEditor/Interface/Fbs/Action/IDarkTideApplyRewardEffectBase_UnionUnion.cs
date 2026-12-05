using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDarkTideApplyRewardEffectBase_UnionUnion
{
	public IDarkTideApplyRewardEffectBase_Union Type { get; set; }

	public object Value { get; set; }

	public IDarkTideApplyRewardEffectBase_UnionUnion()
	{
		Type = IDarkTideApplyRewardEffectBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDarkTideApplyRewardEffectBaseT AsIDarkTideApplyRewardEffectBase()
	{
		return As<IDarkTideApplyRewardEffectBaseT>();
	}

	public static IDarkTideApplyRewardEffectBase_UnionUnion FromIDarkTideApplyRewardEffectBase(IDarkTideApplyRewardEffectBaseT _idarktideapplyrewardeffectbase)
	{
		return new IDarkTideApplyRewardEffectBase_UnionUnion
		{
			Type = IDarkTideApplyRewardEffectBase_Union.IDarkTideApplyRewardEffectBase,
			Value = _idarktideapplyrewardeffectbase
		};
	}

	public IDarkTideApplyRewardEffectRefreshDyingCountT AsIDarkTideApplyRewardEffectRefreshDyingCount()
	{
		return As<IDarkTideApplyRewardEffectRefreshDyingCountT>();
	}

	public static IDarkTideApplyRewardEffectBase_UnionUnion FromIDarkTideApplyRewardEffectRefreshDyingCount(IDarkTideApplyRewardEffectRefreshDyingCountT _idarktideapplyrewardeffectrefreshdyingcount)
	{
		return new IDarkTideApplyRewardEffectBase_UnionUnion
		{
			Type = IDarkTideApplyRewardEffectBase_Union.IDarkTideApplyRewardEffectRefreshDyingCount,
			Value = _idarktideapplyrewardeffectrefreshdyingcount
		};
	}

	public static int Pack(FlatBufferBuilder builder, IDarkTideApplyRewardEffectBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IDarkTideApplyRewardEffectBase_Union.IDarkTideApplyRewardEffectBase => IDarkTideApplyRewardEffectBase.Pack(builder, _o.AsIDarkTideApplyRewardEffectBase()).Value, 
			IDarkTideApplyRewardEffectBase_Union.IDarkTideApplyRewardEffectRefreshDyingCount => IDarkTideApplyRewardEffectRefreshDyingCount.Pack(builder, _o.AsIDarkTideApplyRewardEffectRefreshDyingCount()).Value, 
			_ => 0, 
		};
	}
}
