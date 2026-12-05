using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClaimDynamicEntityRewardType_UnionUnion
{
	public IClaimDynamicEntityRewardType_Union Type { get; set; }

	public object Value { get; set; }

	public IClaimDynamicEntityRewardType_UnionUnion()
	{
		Type = IClaimDynamicEntityRewardType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IClaimDynamicEntityRewardTypeT AsIClaimDynamicEntityRewardType()
	{
		return As<IClaimDynamicEntityRewardTypeT>();
	}

	public static IClaimDynamicEntityRewardType_UnionUnion FromIClaimDynamicEntityRewardType(IClaimDynamicEntityRewardTypeT _iclaimdynamicentityrewardtype)
	{
		return new IClaimDynamicEntityRewardType_UnionUnion
		{
			Type = IClaimDynamicEntityRewardType_Union.IClaimDynamicEntityRewardType,
			Value = _iclaimdynamicentityrewardtype
		};
	}

	public IClaimDynamicTrafficRewardT AsIClaimDynamicTrafficReward()
	{
		return As<IClaimDynamicTrafficRewardT>();
	}

	public static IClaimDynamicEntityRewardType_UnionUnion FromIClaimDynamicTrafficReward(IClaimDynamicTrafficRewardT _iclaimdynamictrafficreward)
	{
		return new IClaimDynamicEntityRewardType_UnionUnion
		{
			Type = IClaimDynamicEntityRewardType_Union.IClaimDynamicTrafficReward,
			Value = _iclaimdynamictrafficreward
		};
	}

	public static int Pack(FlatBufferBuilder builder, IClaimDynamicEntityRewardType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IClaimDynamicEntityRewardType_Union.IClaimDynamicEntityRewardType => IClaimDynamicEntityRewardType.Pack(builder, _o.AsIClaimDynamicEntityRewardType()).Value, 
			IClaimDynamicEntityRewardType_Union.IClaimDynamicTrafficReward => IClaimDynamicTrafficReward.Pack(builder, _o.AsIClaimDynamicTrafficReward()).Value, 
			_ => 0, 
		};
	}
}
