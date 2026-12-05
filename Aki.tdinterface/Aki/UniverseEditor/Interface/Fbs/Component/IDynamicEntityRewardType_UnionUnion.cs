using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDynamicEntityRewardType_UnionUnion
{
	public IDynamicEntityRewardType_Union Type { get; set; }

	public object Value { get; set; }

	public IDynamicEntityRewardType_UnionUnion()
	{
		Type = IDynamicEntityRewardType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDynamicEntityRewardTypeT AsIDynamicEntityRewardType()
	{
		return As<IDynamicEntityRewardTypeT>();
	}

	public static IDynamicEntityRewardType_UnionUnion FromIDynamicEntityRewardType(IDynamicEntityRewardTypeT _idynamicentityrewardtype)
	{
		return new IDynamicEntityRewardType_UnionUnion
		{
			Type = IDynamicEntityRewardType_Union.IDynamicEntityRewardType,
			Value = _idynamicentityrewardtype
		};
	}

	public IDynamicTrafficRewardT AsIDynamicTrafficReward()
	{
		return As<IDynamicTrafficRewardT>();
	}

	public static IDynamicEntityRewardType_UnionUnion FromIDynamicTrafficReward(IDynamicTrafficRewardT _idynamictrafficreward)
	{
		return new IDynamicEntityRewardType_UnionUnion
		{
			Type = IDynamicEntityRewardType_Union.IDynamicTrafficReward,
			Value = _idynamictrafficreward
		};
	}

	public static int Pack(FlatBufferBuilder builder, IDynamicEntityRewardType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IDynamicEntityRewardType_Union.IDynamicEntityRewardType => IDynamicEntityRewardType.Pack(builder, _o.AsIDynamicEntityRewardType()).Value, 
			IDynamicEntityRewardType_Union.IDynamicTrafficReward => IDynamicTrafficReward.Pack(builder, _o.AsIDynamicTrafficReward()).Value, 
			_ => 0, 
		};
	}
}
