using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ILevelPlayReward_UnionUnion
{
	public ILevelPlayReward_Union Type { get; set; }

	public object Value { get; set; }

	public ILevelPlayReward_UnionUnion()
	{
		Type = ILevelPlayReward_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ILevelPlayRewardT AsILevelPlayReward()
	{
		return As<ILevelPlayRewardT>();
	}

	public static ILevelPlayReward_UnionUnion FromILevelPlayReward(ILevelPlayRewardT _ilevelplayreward)
	{
		return new ILevelPlayReward_UnionUnion
		{
			Type = ILevelPlayReward_Union.ILevelPlayReward,
			Value = _ilevelplayreward
		};
	}

	public INoneRewardParamT AsINoneRewardParam()
	{
		return As<INoneRewardParamT>();
	}

	public static ILevelPlayReward_UnionUnion FromINoneRewardParam(INoneRewardParamT _inonerewardparam)
	{
		return new ILevelPlayReward_UnionUnion
		{
			Type = ILevelPlayReward_Union.INoneRewardParam,
			Value = _inonerewardparam
		};
	}

	public IAutomaticRewardParamT AsIAutomaticRewardParam()
	{
		return As<IAutomaticRewardParamT>();
	}

	public static ILevelPlayReward_UnionUnion FromIAutomaticRewardParam(IAutomaticRewardParamT _iautomaticrewardparam)
	{
		return new ILevelPlayReward_UnionUnion
		{
			Type = ILevelPlayReward_Union.IAutomaticRewardParam,
			Value = _iautomaticrewardparam
		};
	}

	public IVariableRewardParamT AsIVariableRewardParam()
	{
		return As<IVariableRewardParamT>();
	}

	public static ILevelPlayReward_UnionUnion FromIVariableRewardParam(IVariableRewardParamT _ivariablerewardparam)
	{
		return new ILevelPlayReward_UnionUnion
		{
			Type = ILevelPlayReward_Union.IVariableRewardParam,
			Value = _ivariablerewardparam
		};
	}

	public IInteractRewardParamT AsIInteractRewardParam()
	{
		return As<IInteractRewardParamT>();
	}

	public static ILevelPlayReward_UnionUnion FromIInteractRewardParam(IInteractRewardParamT _iinteractrewardparam)
	{
		return new ILevelPlayReward_UnionUnion
		{
			Type = ILevelPlayReward_Union.IInteractRewardParam,
			Value = _iinteractrewardparam
		};
	}

	public static int Pack(FlatBufferBuilder builder, ILevelPlayReward_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ILevelPlayReward_Union.ILevelPlayReward => ILevelPlayReward.Pack(builder, _o.AsILevelPlayReward()).Value, 
			ILevelPlayReward_Union.INoneRewardParam => INoneRewardParam.Pack(builder, _o.AsINoneRewardParam()).Value, 
			ILevelPlayReward_Union.IAutomaticRewardParam => IAutomaticRewardParam.Pack(builder, _o.AsIAutomaticRewardParam()).Value, 
			ILevelPlayReward_Union.IVariableRewardParam => IVariableRewardParam.Pack(builder, _o.AsIVariableRewardParam()).Value, 
			ILevelPlayReward_Union.IInteractRewardParam => IInteractRewardParam.Pack(builder, _o.AsIInteractRewardParam()).Value, 
			_ => 0, 
		};
	}
}
