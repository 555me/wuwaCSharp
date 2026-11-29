using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPreloadCharacterType_UnionUnion
{
	public IPreloadCharacterType_Union Type { get; set; }

	public object Value { get; set; }

	public IPreloadCharacterType_UnionUnion()
	{
		Type = IPreloadCharacterType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPreloadCharacterTypeT AsIPreloadCharacterType()
	{
		return As<IPreloadCharacterTypeT>();
	}

	public static IPreloadCharacterType_UnionUnion FromIPreloadCharacterType(IPreloadCharacterTypeT _ipreloadcharactertype)
	{
		return new IPreloadCharacterType_UnionUnion
		{
			Type = IPreloadCharacterType_Union.IPreloadCharacterType,
			Value = _ipreloadcharactertype
		};
	}

	public IPreloadTrialCharacterForSkillT AsIPreloadTrialCharacterForSkill()
	{
		return As<IPreloadTrialCharacterForSkillT>();
	}

	public static IPreloadCharacterType_UnionUnion FromIPreloadTrialCharacterForSkill(IPreloadTrialCharacterForSkillT _ipreloadtrialcharacterforskill)
	{
		return new IPreloadCharacterType_UnionUnion
		{
			Type = IPreloadCharacterType_Union.IPreloadTrialCharacterForSkill,
			Value = _ipreloadtrialcharacterforskill
		};
	}

	public IPreloadPhantomCharacterForSkillT AsIPreloadPhantomCharacterForSkill()
	{
		return As<IPreloadPhantomCharacterForSkillT>();
	}

	public static IPreloadCharacterType_UnionUnion FromIPreloadPhantomCharacterForSkill(IPreloadPhantomCharacterForSkillT _ipreloadphantomcharacterforskill)
	{
		return new IPreloadCharacterType_UnionUnion
		{
			Type = IPreloadCharacterType_Union.IPreloadPhantomCharacterForSkill,
			Value = _ipreloadphantomcharacterforskill
		};
	}

	public IPreloadMp4sT AsIPreloadMp4s()
	{
		return As<IPreloadMp4sT>();
	}

	public static IPreloadCharacterType_UnionUnion FromIPreloadMp4s(IPreloadMp4sT _ipreloadmp4s)
	{
		return new IPreloadCharacterType_UnionUnion
		{
			Type = IPreloadCharacterType_Union.IPreloadMp4s,
			Value = _ipreloadmp4s
		};
	}

	public IPreloadFlowsT AsIPreloadFlows()
	{
		return As<IPreloadFlowsT>();
	}

	public static IPreloadCharacterType_UnionUnion FromIPreloadFlows(IPreloadFlowsT _ipreloadflows)
	{
		return new IPreloadCharacterType_UnionUnion
		{
			Type = IPreloadCharacterType_Union.IPreloadFlows,
			Value = _ipreloadflows
		};
	}

	public IPreloadLinkResourceT AsIPreloadLinkResource()
	{
		return As<IPreloadLinkResourceT>();
	}

	public static IPreloadCharacterType_UnionUnion FromIPreloadLinkResource(IPreloadLinkResourceT _ipreloadlinkresource)
	{
		return new IPreloadCharacterType_UnionUnion
		{
			Type = IPreloadCharacterType_Union.IPreloadLinkResource,
			Value = _ipreloadlinkresource
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPreloadCharacterType_UnionUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPreloadCharacterType_Union.IPreloadCharacterType => IPreloadCharacterType.Pack(builder, _o.AsIPreloadCharacterType()).Value, 
			IPreloadCharacterType_Union.IPreloadTrialCharacterForSkill => IPreloadTrialCharacterForSkill.Pack(builder, _o.AsIPreloadTrialCharacterForSkill()).Value, 
			IPreloadCharacterType_Union.IPreloadPhantomCharacterForSkill => IPreloadPhantomCharacterForSkill.Pack(builder, _o.AsIPreloadPhantomCharacterForSkill()).Value, 
			IPreloadCharacterType_Union.IPreloadMp4s => IPreloadMp4s.Pack(builder, _o.AsIPreloadMp4s()).Value, 
			IPreloadCharacterType_Union.IPreloadFlows => IPreloadFlows.Pack(builder, _o.AsIPreloadFlows()).Value, 
			IPreloadCharacterType_Union.IPreloadLinkResource => IPreloadLinkResource.Pack(builder, _o.AsIPreloadLinkResource()).Value, 
			_ => 0, 
		};
	}
}
