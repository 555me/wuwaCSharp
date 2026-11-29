using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class TLevelPlayRewardUnion
{
	public TLevelPlayReward Type { get; set; }

	public object Value { get; set; }

	public TLevelPlayRewardUnion()
	{
		Type = TLevelPlayReward.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAutomaticRewardParamT AsIAutomaticRewardParam()
	{
		return As<IAutomaticRewardParamT>();
	}

	public static TLevelPlayRewardUnion FromIAutomaticRewardParam(IAutomaticRewardParamT _iautomaticrewardparam)
	{
		return new TLevelPlayRewardUnion
		{
			Type = TLevelPlayReward.IAutomaticRewardParam,
			Value = _iautomaticrewardparam
		};
	}

	public IInteractRewardParamT AsIInteractRewardParam()
	{
		return As<IInteractRewardParamT>();
	}

	public static TLevelPlayRewardUnion FromIInteractRewardParam(IInteractRewardParamT _iinteractrewardparam)
	{
		return new TLevelPlayRewardUnion
		{
			Type = TLevelPlayReward.IInteractRewardParam,
			Value = _iinteractrewardparam
		};
	}

	public INoneRewardParamT AsINoneRewardParam()
	{
		return As<INoneRewardParamT>();
	}

	public static TLevelPlayRewardUnion FromINoneRewardParam(INoneRewardParamT _inonerewardparam)
	{
		return new TLevelPlayRewardUnion
		{
			Type = TLevelPlayReward.INoneRewardParam,
			Value = _inonerewardparam
		};
	}

	public IVariableRewardParamT AsIVariableRewardParam()
	{
		return As<IVariableRewardParamT>();
	}

	public static TLevelPlayRewardUnion FromIVariableRewardParam(IVariableRewardParamT _ivariablerewardparam)
	{
		return new TLevelPlayRewardUnion
		{
			Type = TLevelPlayReward.IVariableRewardParam,
			Value = _ivariablerewardparam
		};
	}

	public static int Pack(FlatBufferBuilder builder, TLevelPlayRewardUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TLevelPlayReward.IAutomaticRewardParam => IAutomaticRewardParam.Pack(builder, _o.AsIAutomaticRewardParam()).Value, 
			TLevelPlayReward.IInteractRewardParam => IInteractRewardParam.Pack(builder, _o.AsIInteractRewardParam()).Value, 
			TLevelPlayReward.INoneRewardParam => INoneRewardParam.Pack(builder, _o.AsINoneRewardParam()).Value, 
			TLevelPlayReward.IVariableRewardParam => IVariableRewardParam.Pack(builder, _o.AsIVariableRewardParam()).Value, 
			_ => 0, 
		};
	}
}
