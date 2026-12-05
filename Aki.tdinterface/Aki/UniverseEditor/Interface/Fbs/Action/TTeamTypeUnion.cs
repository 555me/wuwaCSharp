using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TTeamTypeUnion
{
	public TTeamType Type { get; set; }

	public object Value { get; set; }

	public TTeamTypeUnion()
	{
		Type = TTeamType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBattleTeamT AsIBattleTeam()
	{
		return As<IBattleTeamT>();
	}

	public static TTeamTypeUnion FromIBattleTeam(IBattleTeamT _ibattleteam)
	{
		return new TTeamTypeUnion
		{
			Type = TTeamType.IBattleTeam,
			Value = _ibattleteam
		};
	}

	public ICurrentTeamT AsICurrentTeam()
	{
		return As<ICurrentTeamT>();
	}

	public static TTeamTypeUnion FromICurrentTeam(ICurrentTeamT _icurrentteam)
	{
		return new TTeamTypeUnion
		{
			Type = TTeamType.ICurrentTeam,
			Value = _icurrentteam
		};
	}

	public IFlowTeamT AsIFlowTeam()
	{
		return As<IFlowTeamT>();
	}

	public static TTeamTypeUnion FromIFlowTeam(IFlowTeamT _iflowteam)
	{
		return new TTeamTypeUnion
		{
			Type = TTeamType.IFlowTeam,
			Value = _iflowteam
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTeamTypeUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTeamType.IBattleTeam => IBattleTeam.Pack(builder, _o.AsIBattleTeam()).Value, 
			TTeamType.ICurrentTeam => ICurrentTeam.Pack(builder, _o.AsICurrentTeam()).Value, 
			TTeamType.IFlowTeam => IFlowTeam.Pack(builder, _o.AsIFlowTeam()).Value, 
			_ => 0, 
		};
	}
}
