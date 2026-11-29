using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TUseSkillCheckUnion
{
	public TUseSkillCheck Type { get; set; }

	public object Value { get; set; }

	public TUseSkillCheckUnion()
	{
		Type = TUseSkillCheck.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IUseSkillCheckByFollowShooterSkillIdT AsIUseSkillCheckByFollowShooterSkillId()
	{
		return As<IUseSkillCheckByFollowShooterSkillIdT>();
	}

	public static TUseSkillCheckUnion FromIUseSkillCheckByFollowShooterSkillId(IUseSkillCheckByFollowShooterSkillIdT _iuseskillcheckbyfollowshooterskillid)
	{
		return new TUseSkillCheckUnion
		{
			Type = TUseSkillCheck.IUseSkillCheckByFollowShooterSkillId,
			Value = _iuseskillcheckbyfollowshooterskillid
		};
	}

	public IUseSkillCheckBySkillGenreT AsIUseSkillCheckBySkillGenre()
	{
		return As<IUseSkillCheckBySkillGenreT>();
	}

	public static TUseSkillCheckUnion FromIUseSkillCheckBySkillGenre(IUseSkillCheckBySkillGenreT _iuseskillcheckbyskillgenre)
	{
		return new TUseSkillCheckUnion
		{
			Type = TUseSkillCheck.IUseSkillCheckBySkillGenre,
			Value = _iuseskillcheckbyskillgenre
		};
	}

	public IUseSkillCheckBySkillIdT AsIUseSkillCheckBySkillId()
	{
		return As<IUseSkillCheckBySkillIdT>();
	}

	public static TUseSkillCheckUnion FromIUseSkillCheckBySkillId(IUseSkillCheckBySkillIdT _iuseskillcheckbyskillid)
	{
		return new TUseSkillCheckUnion
		{
			Type = TUseSkillCheck.IUseSkillCheckBySkillId,
			Value = _iuseskillcheckbyskillid
		};
	}

	public IUseSkillCheckByVisionShowIdT AsIUseSkillCheckByVisionShowId()
	{
		return As<IUseSkillCheckByVisionShowIdT>();
	}

	public static TUseSkillCheckUnion FromIUseSkillCheckByVisionShowId(IUseSkillCheckByVisionShowIdT _iuseskillcheckbyvisionshowid)
	{
		return new TUseSkillCheckUnion
		{
			Type = TUseSkillCheck.IUseSkillCheckByVisionShowId,
			Value = _iuseskillcheckbyvisionshowid
		};
	}

	public IUseSkillCheckByVisionSummonIdT AsIUseSkillCheckByVisionSummonId()
	{
		return As<IUseSkillCheckByVisionSummonIdT>();
	}

	public static TUseSkillCheckUnion FromIUseSkillCheckByVisionSummonId(IUseSkillCheckByVisionSummonIdT _iuseskillcheckbyvisionsummonid)
	{
		return new TUseSkillCheckUnion
		{
			Type = TUseSkillCheck.IUseSkillCheckByVisionSummonId,
			Value = _iuseskillcheckbyvisionsummonid
		};
	}

	public static int Pack(FlatBufferBuilder builder, TUseSkillCheckUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TUseSkillCheck.IUseSkillCheckByFollowShooterSkillId => IUseSkillCheckByFollowShooterSkillId.Pack(builder, _o.AsIUseSkillCheckByFollowShooterSkillId()).Value, 
			TUseSkillCheck.IUseSkillCheckBySkillGenre => IUseSkillCheckBySkillGenre.Pack(builder, _o.AsIUseSkillCheckBySkillGenre()).Value, 
			TUseSkillCheck.IUseSkillCheckBySkillId => IUseSkillCheckBySkillId.Pack(builder, _o.AsIUseSkillCheckBySkillId()).Value, 
			TUseSkillCheck.IUseSkillCheckByVisionShowId => IUseSkillCheckByVisionShowId.Pack(builder, _o.AsIUseSkillCheckByVisionShowId()).Value, 
			TUseSkillCheck.IUseSkillCheckByVisionSummonId => IUseSkillCheckByVisionSummonId.Pack(builder, _o.AsIUseSkillCheckByVisionSummonId()).Value, 
			_ => 0, 
		};
	}
}
