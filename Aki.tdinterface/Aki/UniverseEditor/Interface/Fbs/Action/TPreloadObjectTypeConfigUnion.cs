using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TPreloadObjectTypeConfigUnion
{
	public TPreloadObjectTypeConfig Type { get; set; }

	public object Value { get; set; }

	public TPreloadObjectTypeConfigUnion()
	{
		Type = TPreloadObjectTypeConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPreloadFlowsT AsIPreloadFlows()
	{
		return As<IPreloadFlowsT>();
	}

	public static TPreloadObjectTypeConfigUnion FromIPreloadFlows(IPreloadFlowsT _ipreloadflows)
	{
		return new TPreloadObjectTypeConfigUnion
		{
			Type = TPreloadObjectTypeConfig.IPreloadFlows,
			Value = _ipreloadflows
		};
	}

	public IPreloadLinkResourceT AsIPreloadLinkResource()
	{
		return As<IPreloadLinkResourceT>();
	}

	public static TPreloadObjectTypeConfigUnion FromIPreloadLinkResource(IPreloadLinkResourceT _ipreloadlinkresource)
	{
		return new TPreloadObjectTypeConfigUnion
		{
			Type = TPreloadObjectTypeConfig.IPreloadLinkResource,
			Value = _ipreloadlinkresource
		};
	}

	public IPreloadMp4sT AsIPreloadMp4s()
	{
		return As<IPreloadMp4sT>();
	}

	public static TPreloadObjectTypeConfigUnion FromIPreloadMp4s(IPreloadMp4sT _ipreloadmp4s)
	{
		return new TPreloadObjectTypeConfigUnion
		{
			Type = TPreloadObjectTypeConfig.IPreloadMp4s,
			Value = _ipreloadmp4s
		};
	}

	public IPreloadPhantomCharacterForSkillT AsIPreloadPhantomCharacterForSkill()
	{
		return As<IPreloadPhantomCharacterForSkillT>();
	}

	public static TPreloadObjectTypeConfigUnion FromIPreloadPhantomCharacterForSkill(IPreloadPhantomCharacterForSkillT _ipreloadphantomcharacterforskill)
	{
		return new TPreloadObjectTypeConfigUnion
		{
			Type = TPreloadObjectTypeConfig.IPreloadPhantomCharacterForSkill,
			Value = _ipreloadphantomcharacterforskill
		};
	}

	public IPreloadTrialCharacterForSkillT AsIPreloadTrialCharacterForSkill()
	{
		return As<IPreloadTrialCharacterForSkillT>();
	}

	public static TPreloadObjectTypeConfigUnion FromIPreloadTrialCharacterForSkill(IPreloadTrialCharacterForSkillT _ipreloadtrialcharacterforskill)
	{
		return new TPreloadObjectTypeConfigUnion
		{
			Type = TPreloadObjectTypeConfig.IPreloadTrialCharacterForSkill,
			Value = _ipreloadtrialcharacterforskill
		};
	}

	public static int Pack(FlatBufferBuilder builder, TPreloadObjectTypeConfigUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TPreloadObjectTypeConfig.IPreloadFlows => IPreloadFlows.Pack(builder, _o.AsIPreloadFlows()).Value, 
			TPreloadObjectTypeConfig.IPreloadLinkResource => IPreloadLinkResource.Pack(builder, _o.AsIPreloadLinkResource()).Value, 
			TPreloadObjectTypeConfig.IPreloadMp4s => IPreloadMp4s.Pack(builder, _o.AsIPreloadMp4s()).Value, 
			TPreloadObjectTypeConfig.IPreloadPhantomCharacterForSkill => IPreloadPhantomCharacterForSkill.Pack(builder, _o.AsIPreloadPhantomCharacterForSkill()).Value, 
			TPreloadObjectTypeConfig.IPreloadTrialCharacterForSkill => IPreloadTrialCharacterForSkill.Pack(builder, _o.AsIPreloadTrialCharacterForSkill()).Value, 
			_ => 0, 
		};
	}
}
