using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IBaseAccessQuestCondition_UnionUnion
{
	public IBaseAccessQuestCondition_Union Type { get; set; }

	public object Value { get; set; }

	public IBaseAccessQuestCondition_UnionUnion()
	{
		Type = IBaseAccessQuestCondition_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBaseAccessQuestConditionT AsIBaseAccessQuestCondition()
	{
		return As<IBaseAccessQuestConditionT>();
	}

	public static IBaseAccessQuestCondition_UnionUnion FromIBaseAccessQuestCondition(IBaseAccessQuestConditionT _ibaseaccessquestcondition)
	{
		return new IBaseAccessQuestCondition_UnionUnion
		{
			Type = IBaseAccessQuestCondition_Union.IBaseAccessQuestCondition,
			Value = _ibaseaccessquestcondition
		};
	}

	public IExploreLevelCondtionT AsIExploreLevelCondtion()
	{
		return As<IExploreLevelCondtionT>();
	}

	public static IBaseAccessQuestCondition_UnionUnion FromIExploreLevelCondtion(IExploreLevelCondtionT _iexplorelevelcondtion)
	{
		return new IBaseAccessQuestCondition_UnionUnion
		{
			Type = IBaseAccessQuestCondition_Union.IExploreLevelCondtion,
			Value = _iexplorelevelcondtion
		};
	}

	public IPreQuestCondtionT AsIPreQuestCondtion()
	{
		return As<IPreQuestCondtionT>();
	}

	public static IBaseAccessQuestCondition_UnionUnion FromIPreQuestCondtion(IPreQuestCondtionT _iprequestcondtion)
	{
		return new IBaseAccessQuestCondition_UnionUnion
		{
			Type = IBaseAccessQuestCondition_Union.IPreQuestCondtion,
			Value = _iprequestcondtion
		};
	}

	public IPreChildQuestCondtionT AsIPreChildQuestCondtion()
	{
		return As<IPreChildQuestCondtionT>();
	}

	public static IBaseAccessQuestCondition_UnionUnion FromIPreChildQuestCondtion(IPreChildQuestCondtionT _iprechildquestcondtion)
	{
		return new IBaseAccessQuestCondition_UnionUnion
		{
			Type = IBaseAccessQuestCondition_Union.IPreChildQuestCondtion,
			Value = _iprechildquestcondtion
		};
	}

	public IItemConditionT AsIItemCondition()
	{
		return As<IItemConditionT>();
	}

	public static IBaseAccessQuestCondition_UnionUnion FromIItemCondition(IItemConditionT _iitemcondition)
	{
		return new IBaseAccessQuestCondition_UnionUnion
		{
			Type = IBaseAccessQuestCondition_Union.IItemCondition,
			Value = _iitemcondition
		};
	}

	public IPreLevelPlayCondtionT AsIPreLevelPlayCondtion()
	{
		return As<IPreLevelPlayCondtionT>();
	}

	public static IBaseAccessQuestCondition_UnionUnion FromIPreLevelPlayCondtion(IPreLevelPlayCondtionT _iprelevelplaycondtion)
	{
		return new IBaseAccessQuestCondition_UnionUnion
		{
			Type = IBaseAccessQuestCondition_Union.IPreLevelPlayCondtion,
			Value = _iprelevelplaycondtion
		};
	}

	public IPreGenderCondtionT AsIPreGenderCondtion()
	{
		return As<IPreGenderCondtionT>();
	}

	public static IBaseAccessQuestCondition_UnionUnion FromIPreGenderCondtion(IPreGenderCondtionT _ipregendercondtion)
	{
		return new IBaseAccessQuestCondition_UnionUnion
		{
			Type = IBaseAccessQuestCondition_Union.IPreGenderCondtion,
			Value = _ipregendercondtion
		};
	}

	public IReachAreaCondtionT AsIReachAreaCondtion()
	{
		return As<IReachAreaCondtionT>();
	}

	public static IBaseAccessQuestCondition_UnionUnion FromIReachAreaCondtion(IReachAreaCondtionT _ireachareacondtion)
	{
		return new IBaseAccessQuestCondition_UnionUnion
		{
			Type = IBaseAccessQuestCondition_Union.IReachAreaCondtion,
			Value = _ireachareacondtion
		};
	}

	public IOpenDateConditonT AsIOpenDateConditon()
	{
		return As<IOpenDateConditonT>();
	}

	public static IBaseAccessQuestCondition_UnionUnion FromIOpenDateConditon(IOpenDateConditonT _iopendateconditon)
	{
		return new IBaseAccessQuestCondition_UnionUnion
		{
			Type = IBaseAccessQuestCondition_Union.IOpenDateConditon,
			Value = _iopendateconditon
		};
	}

	public ISystemStateConditonT AsISystemStateConditon()
	{
		return As<ISystemStateConditonT>();
	}

	public static IBaseAccessQuestCondition_UnionUnion FromISystemStateConditon(ISystemStateConditonT _isystemstateconditon)
	{
		return new IBaseAccessQuestCondition_UnionUnion
		{
			Type = IBaseAccessQuestCondition_Union.ISystemStateConditon,
			Value = _isystemstateconditon
		};
	}

	public IDungeonQuestPreConditionT AsIDungeonQuestPreCondition()
	{
		return As<IDungeonQuestPreConditionT>();
	}

	public static IBaseAccessQuestCondition_UnionUnion FromIDungeonQuestPreCondition(IDungeonQuestPreConditionT _idungeonquestprecondition)
	{
		return new IBaseAccessQuestCondition_UnionUnion
		{
			Type = IBaseAccessQuestCondition_Union.IDungeonQuestPreCondition,
			Value = _idungeonquestprecondition
		};
	}

	public IFeatureCollectionLevelPreConditionT AsIFeatureCollectionLevelPreCondition()
	{
		return As<IFeatureCollectionLevelPreConditionT>();
	}

	public static IBaseAccessQuestCondition_UnionUnion FromIFeatureCollectionLevelPreCondition(IFeatureCollectionLevelPreConditionT _ifeaturecollectionlevelprecondition)
	{
		return new IBaseAccessQuestCondition_UnionUnion
		{
			Type = IBaseAccessQuestCondition_Union.IFeatureCollectionLevelPreCondition,
			Value = _ifeaturecollectionlevelprecondition
		};
	}

	public IMapThemedActivityReachRankT AsIMapThemedActivityReachRank()
	{
		return As<IMapThemedActivityReachRankT>();
	}

	public static IBaseAccessQuestCondition_UnionUnion FromIMapThemedActivityReachRank(IMapThemedActivityReachRankT _imapthemedactivityreachrank)
	{
		return new IBaseAccessQuestCondition_UnionUnion
		{
			Type = IBaseAccessQuestCondition_Union.IMapThemedActivityReachRank,
			Value = _imapthemedactivityreachrank
		};
	}

	public static int Pack(FlatBufferBuilder builder, IBaseAccessQuestCondition_UnionUnion _o)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IBaseAccessQuestCondition_Union.IBaseAccessQuestCondition => IBaseAccessQuestCondition.Pack(builder, _o.AsIBaseAccessQuestCondition()).Value, 
			IBaseAccessQuestCondition_Union.IExploreLevelCondtion => IExploreLevelCondtion.Pack(builder, _o.AsIExploreLevelCondtion()).Value, 
			IBaseAccessQuestCondition_Union.IPreQuestCondtion => IPreQuestCondtion.Pack(builder, _o.AsIPreQuestCondtion()).Value, 
			IBaseAccessQuestCondition_Union.IPreChildQuestCondtion => IPreChildQuestCondtion.Pack(builder, _o.AsIPreChildQuestCondtion()).Value, 
			IBaseAccessQuestCondition_Union.IItemCondition => IItemCondition.Pack(builder, _o.AsIItemCondition()).Value, 
			IBaseAccessQuestCondition_Union.IPreLevelPlayCondtion => IPreLevelPlayCondtion.Pack(builder, _o.AsIPreLevelPlayCondtion()).Value, 
			IBaseAccessQuestCondition_Union.IPreGenderCondtion => IPreGenderCondtion.Pack(builder, _o.AsIPreGenderCondtion()).Value, 
			IBaseAccessQuestCondition_Union.IReachAreaCondtion => IReachAreaCondtion.Pack(builder, _o.AsIReachAreaCondtion()).Value, 
			IBaseAccessQuestCondition_Union.IOpenDateConditon => IOpenDateConditon.Pack(builder, _o.AsIOpenDateConditon()).Value, 
			IBaseAccessQuestCondition_Union.ISystemStateConditon => ISystemStateConditon.Pack(builder, _o.AsISystemStateConditon()).Value, 
			IBaseAccessQuestCondition_Union.IDungeonQuestPreCondition => IDungeonQuestPreCondition.Pack(builder, _o.AsIDungeonQuestPreCondition()).Value, 
			IBaseAccessQuestCondition_Union.IFeatureCollectionLevelPreCondition => IFeatureCollectionLevelPreCondition.Pack(builder, _o.AsIFeatureCollectionLevelPreCondition()).Value, 
			IBaseAccessQuestCondition_Union.IMapThemedActivityReachRank => IMapThemedActivityReachRank.Pack(builder, _o.AsIMapThemedActivityReachRank()).Value, 
			_ => 0, 
		};
	}
}
