using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IIndependentSystemRewardType_UnionUnion
{
	public IIndependentSystemRewardType_Union Type { get; set; }

	public object Value { get; set; }

	public IIndependentSystemRewardType_UnionUnion()
	{
		Type = IIndependentSystemRewardType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IIndependentSystemRewardTypeT AsIIndependentSystemRewardType()
	{
		return As<IIndependentSystemRewardTypeT>();
	}

	public static IIndependentSystemRewardType_UnionUnion FromIIndependentSystemRewardType(IIndependentSystemRewardTypeT _iindependentsystemrewardtype)
	{
		return new IIndependentSystemRewardType_UnionUnion
		{
			Type = IIndependentSystemRewardType_Union.IIndependentSystemRewardType,
			Value = _iindependentsystemrewardtype
		};
	}

	public IDarkTideIndependentSystemRewardT AsIDarkTideIndependentSystemReward()
	{
		return As<IDarkTideIndependentSystemRewardT>();
	}

	public static IIndependentSystemRewardType_UnionUnion FromIDarkTideIndependentSystemReward(IDarkTideIndependentSystemRewardT _idarktideindependentsystemreward)
	{
		return new IIndependentSystemRewardType_UnionUnion
		{
			Type = IIndependentSystemRewardType_Union.IDarkTideIndependentSystemReward,
			Value = _idarktideindependentsystemreward
		};
	}

	public static int Pack(FlatBufferBuilder builder, IIndependentSystemRewardType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IIndependentSystemRewardType_Union.IIndependentSystemRewardType => IIndependentSystemRewardType.Pack(builder, _o.AsIIndependentSystemRewardType()).Value, 
			IIndependentSystemRewardType_Union.IDarkTideIndependentSystemReward => IDarkTideIndependentSystemReward.Pack(builder, _o.AsIDarkTideIndependentSystemReward()).Value, 
			_ => 0, 
		};
	}
}
