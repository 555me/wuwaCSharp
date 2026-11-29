using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IUseSkillCheckBase_UnionUnion
{
	public IUseSkillCheckBase_Union Type { get; set; }

	public object Value { get; set; }

	public IUseSkillCheckBase_UnionUnion()
	{
		Type = IUseSkillCheckBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IUseSkillCheckBaseT AsIUseSkillCheckBase()
	{
		return As<IUseSkillCheckBaseT>();
	}

	public static IUseSkillCheckBase_UnionUnion FromIUseSkillCheckBase(IUseSkillCheckBaseT _iuseskillcheckbase)
	{
		return new IUseSkillCheckBase_UnionUnion
		{
			Type = IUseSkillCheckBase_Union.IUseSkillCheckBase,
			Value = _iuseskillcheckbase
		};
	}

	public IUseSkillCheckBySkillGenreT AsIUseSkillCheckBySkillGenre()
	{
		return As<IUseSkillCheckBySkillGenreT>();
	}

	public static IUseSkillCheckBase_UnionUnion FromIUseSkillCheckBySkillGenre(IUseSkillCheckBySkillGenreT _iuseskillcheckbyskillgenre)
	{
		return new IUseSkillCheckBase_UnionUnion
		{
			Type = IUseSkillCheckBase_Union.IUseSkillCheckBySkillGenre,
			Value = _iuseskillcheckbyskillgenre
		};
	}

	public IUseSkillCheckBySkillIdT AsIUseSkillCheckBySkillId()
	{
		return As<IUseSkillCheckBySkillIdT>();
	}

	public static IUseSkillCheckBase_UnionUnion FromIUseSkillCheckBySkillId(IUseSkillCheckBySkillIdT _iuseskillcheckbyskillid)
	{
		return new IUseSkillCheckBase_UnionUnion
		{
			Type = IUseSkillCheckBase_Union.IUseSkillCheckBySkillId,
			Value = _iuseskillcheckbyskillid
		};
	}

	public IUseSkillCheckByVisionSummonIdT AsIUseSkillCheckByVisionSummonId()
	{
		return As<IUseSkillCheckByVisionSummonIdT>();
	}

	public static IUseSkillCheckBase_UnionUnion FromIUseSkillCheckByVisionSummonId(IUseSkillCheckByVisionSummonIdT _iuseskillcheckbyvisionsummonid)
	{
		return new IUseSkillCheckBase_UnionUnion
		{
			Type = IUseSkillCheckBase_Union.IUseSkillCheckByVisionSummonId,
			Value = _iuseskillcheckbyvisionsummonid
		};
	}

	public IUseSkillCheckByVisionShowIdT AsIUseSkillCheckByVisionShowId()
	{
		return As<IUseSkillCheckByVisionShowIdT>();
	}

	public static IUseSkillCheckBase_UnionUnion FromIUseSkillCheckByVisionShowId(IUseSkillCheckByVisionShowIdT _iuseskillcheckbyvisionshowid)
	{
		return new IUseSkillCheckBase_UnionUnion
		{
			Type = IUseSkillCheckBase_Union.IUseSkillCheckByVisionShowId,
			Value = _iuseskillcheckbyvisionshowid
		};
	}

	public IUseSkillCheckByFollowShooterSkillIdT AsIUseSkillCheckByFollowShooterSkillId()
	{
		return As<IUseSkillCheckByFollowShooterSkillIdT>();
	}

	public static IUseSkillCheckBase_UnionUnion FromIUseSkillCheckByFollowShooterSkillId(IUseSkillCheckByFollowShooterSkillIdT _iuseskillcheckbyfollowshooterskillid)
	{
		return new IUseSkillCheckBase_UnionUnion
		{
			Type = IUseSkillCheckBase_Union.IUseSkillCheckByFollowShooterSkillId,
			Value = _iuseskillcheckbyfollowshooterskillid
		};
	}

	public static int Pack(FlatBufferBuilder builder, IUseSkillCheckBase_UnionUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IUseSkillCheckBase_Union.IUseSkillCheckBase => IUseSkillCheckBase.Pack(builder, _o.AsIUseSkillCheckBase()).Value, 
			IUseSkillCheckBase_Union.IUseSkillCheckBySkillGenre => IUseSkillCheckBySkillGenre.Pack(builder, _o.AsIUseSkillCheckBySkillGenre()).Value, 
			IUseSkillCheckBase_Union.IUseSkillCheckBySkillId => IUseSkillCheckBySkillId.Pack(builder, _o.AsIUseSkillCheckBySkillId()).Value, 
			IUseSkillCheckBase_Union.IUseSkillCheckByVisionSummonId => IUseSkillCheckByVisionSummonId.Pack(builder, _o.AsIUseSkillCheckByVisionSummonId()).Value, 
			IUseSkillCheckBase_Union.IUseSkillCheckByVisionShowId => IUseSkillCheckByVisionShowId.Pack(builder, _o.AsIUseSkillCheckByVisionShowId()).Value, 
			IUseSkillCheckBase_Union.IUseSkillCheckByFollowShooterSkillId => IUseSkillCheckByFollowShooterSkillId.Pack(builder, _o.AsIUseSkillCheckByFollowShooterSkillId()).Value, 
			_ => 0, 
		};
	}
}
