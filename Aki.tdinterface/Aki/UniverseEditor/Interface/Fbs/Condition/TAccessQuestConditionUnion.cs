using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class TAccessQuestConditionUnion
{
	public TAccessQuestCondition Type { get; set; }

	public object Value { get; set; }

	public TAccessQuestConditionUnion()
	{
		Type = TAccessQuestCondition.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDungeonQuestPreConditionT AsIDungeonQuestPreCondition()
	{
		return As<IDungeonQuestPreConditionT>();
	}

	public static TAccessQuestConditionUnion FromIDungeonQuestPreCondition(IDungeonQuestPreConditionT _idungeonquestprecondition)
	{
		return new TAccessQuestConditionUnion
		{
			Type = TAccessQuestCondition.IDungeonQuestPreCondition,
			Value = _idungeonquestprecondition
		};
	}

	public IExploreLevelCondtionT AsIExploreLevelCondtion()
	{
		return As<IExploreLevelCondtionT>();
	}

	public static TAccessQuestConditionUnion FromIExploreLevelCondtion(IExploreLevelCondtionT _iexplorelevelcondtion)
	{
		return new TAccessQuestConditionUnion
		{
			Type = TAccessQuestCondition.IExploreLevelCondtion,
			Value = _iexplorelevelcondtion
		};
	}

	public IFeatureCollectionLevelPreConditionT AsIFeatureCollectionLevelPreCondition()
	{
		return As<IFeatureCollectionLevelPreConditionT>();
	}

	public static TAccessQuestConditionUnion FromIFeatureCollectionLevelPreCondition(IFeatureCollectionLevelPreConditionT _ifeaturecollectionlevelprecondition)
	{
		return new TAccessQuestConditionUnion
		{
			Type = TAccessQuestCondition.IFeatureCollectionLevelPreCondition,
			Value = _ifeaturecollectionlevelprecondition
		};
	}

	public IItemConditionT AsIItemCondition()
	{
		return As<IItemConditionT>();
	}

	public static TAccessQuestConditionUnion FromIItemCondition(IItemConditionT _iitemcondition)
	{
		return new TAccessQuestConditionUnion
		{
			Type = TAccessQuestCondition.IItemCondition,
			Value = _iitemcondition
		};
	}

	public IPreChildQuestCondtionT AsIPreChildQuestCondtion()
	{
		return As<IPreChildQuestCondtionT>();
	}

	public static TAccessQuestConditionUnion FromIPreChildQuestCondtion(IPreChildQuestCondtionT _iprechildquestcondtion)
	{
		return new TAccessQuestConditionUnion
		{
			Type = TAccessQuestCondition.IPreChildQuestCondtion,
			Value = _iprechildquestcondtion
		};
	}

	public IPreGenderCondtionT AsIPreGenderCondtion()
	{
		return As<IPreGenderCondtionT>();
	}

	public static TAccessQuestConditionUnion FromIPreGenderCondtion(IPreGenderCondtionT _ipregendercondtion)
	{
		return new TAccessQuestConditionUnion
		{
			Type = TAccessQuestCondition.IPreGenderCondtion,
			Value = _ipregendercondtion
		};
	}

	public IPreLevelPlayCondtionT AsIPreLevelPlayCondtion()
	{
		return As<IPreLevelPlayCondtionT>();
	}

	public static TAccessQuestConditionUnion FromIPreLevelPlayCondtion(IPreLevelPlayCondtionT _iprelevelplaycondtion)
	{
		return new TAccessQuestConditionUnion
		{
			Type = TAccessQuestCondition.IPreLevelPlayCondtion,
			Value = _iprelevelplaycondtion
		};
	}

	public IPreQuestCondtionT AsIPreQuestCondtion()
	{
		return As<IPreQuestCondtionT>();
	}

	public static TAccessQuestConditionUnion FromIPreQuestCondtion(IPreQuestCondtionT _iprequestcondtion)
	{
		return new TAccessQuestConditionUnion
		{
			Type = TAccessQuestCondition.IPreQuestCondtion,
			Value = _iprequestcondtion
		};
	}

	public IReachAreaCondtionT AsIReachAreaCondtion()
	{
		return As<IReachAreaCondtionT>();
	}

	public static TAccessQuestConditionUnion FromIReachAreaCondtion(IReachAreaCondtionT _ireachareacondtion)
	{
		return new TAccessQuestConditionUnion
		{
			Type = TAccessQuestCondition.IReachAreaCondtion,
			Value = _ireachareacondtion
		};
	}

	public ISystemStateConditonT AsISystemStateConditon()
	{
		return As<ISystemStateConditonT>();
	}

	public static TAccessQuestConditionUnion FromISystemStateConditon(ISystemStateConditonT _isystemstateconditon)
	{
		return new TAccessQuestConditionUnion
		{
			Type = TAccessQuestCondition.ISystemStateConditon,
			Value = _isystemstateconditon
		};
	}

	public IOpenDateConditonT AsIOpenDateConditon()
	{
		return As<IOpenDateConditonT>();
	}

	public static TAccessQuestConditionUnion FromIOpenDateConditon(IOpenDateConditonT _iopendateconditon)
	{
		return new TAccessQuestConditionUnion
		{
			Type = TAccessQuestCondition.IOpenDateConditon,
			Value = _iopendateconditon
		};
	}

	public IMapThemedActivityReachRankT AsIMapThemedActivityReachRank()
	{
		return As<IMapThemedActivityReachRankT>();
	}

	public static TAccessQuestConditionUnion FromIMapThemedActivityReachRank(IMapThemedActivityReachRankT _imapthemedactivityreachrank)
	{
		return new TAccessQuestConditionUnion
		{
			Type = TAccessQuestCondition.IMapThemedActivityReachRank,
			Value = _imapthemedactivityreachrank
		};
	}

	public static int Pack(FlatBufferBuilder builder, TAccessQuestConditionUnion _o)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TAccessQuestCondition.IDungeonQuestPreCondition => IDungeonQuestPreCondition.Pack(builder, _o.AsIDungeonQuestPreCondition()).Value, 
			TAccessQuestCondition.IExploreLevelCondtion => IExploreLevelCondtion.Pack(builder, _o.AsIExploreLevelCondtion()).Value, 
			TAccessQuestCondition.IFeatureCollectionLevelPreCondition => IFeatureCollectionLevelPreCondition.Pack(builder, _o.AsIFeatureCollectionLevelPreCondition()).Value, 
			TAccessQuestCondition.IItemCondition => IItemCondition.Pack(builder, _o.AsIItemCondition()).Value, 
			TAccessQuestCondition.IPreChildQuestCondtion => IPreChildQuestCondtion.Pack(builder, _o.AsIPreChildQuestCondtion()).Value, 
			TAccessQuestCondition.IPreGenderCondtion => IPreGenderCondtion.Pack(builder, _o.AsIPreGenderCondtion()).Value, 
			TAccessQuestCondition.IPreLevelPlayCondtion => IPreLevelPlayCondtion.Pack(builder, _o.AsIPreLevelPlayCondtion()).Value, 
			TAccessQuestCondition.IPreQuestCondtion => IPreQuestCondtion.Pack(builder, _o.AsIPreQuestCondtion()).Value, 
			TAccessQuestCondition.IReachAreaCondtion => IReachAreaCondtion.Pack(builder, _o.AsIReachAreaCondtion()).Value, 
			TAccessQuestCondition.ISystemStateConditon => ISystemStateConditon.Pack(builder, _o.AsISystemStateConditon()).Value, 
			TAccessQuestCondition.IOpenDateConditon => IOpenDateConditon.Pack(builder, _o.AsIOpenDateConditon()).Value, 
			TAccessQuestCondition.IMapThemedActivityReachRank => IMapThemedActivityReachRank.Pack(builder, _o.AsIMapThemedActivityReachRank()).Value, 
			_ => 0, 
		};
	}
}
