using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITeamType_UnionUnion
{
	public ITeamType_Union Type { get; set; }

	public object Value { get; set; }

	public ITeamType_UnionUnion()
	{
		Type = ITeamType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITeamTypeT AsITeamType()
	{
		return As<ITeamTypeT>();
	}

	public static ITeamType_UnionUnion FromITeamType(ITeamTypeT _iteamtype)
	{
		return new ITeamType_UnionUnion
		{
			Type = ITeamType_Union.ITeamType,
			Value = _iteamtype
		};
	}

	public ICurrentTeamT AsICurrentTeam()
	{
		return As<ICurrentTeamT>();
	}

	public static ITeamType_UnionUnion FromICurrentTeam(ICurrentTeamT _icurrentteam)
	{
		return new ITeamType_UnionUnion
		{
			Type = ITeamType_Union.ICurrentTeam,
			Value = _icurrentteam
		};
	}

	public IBattleTeamT AsIBattleTeam()
	{
		return As<IBattleTeamT>();
	}

	public static ITeamType_UnionUnion FromIBattleTeam(IBattleTeamT _ibattleteam)
	{
		return new ITeamType_UnionUnion
		{
			Type = ITeamType_Union.IBattleTeam,
			Value = _ibattleteam
		};
	}

	public IFlowTeamT AsIFlowTeam()
	{
		return As<IFlowTeamT>();
	}

	public static ITeamType_UnionUnion FromIFlowTeam(IFlowTeamT _iflowteam)
	{
		return new ITeamType_UnionUnion
		{
			Type = ITeamType_Union.IFlowTeam,
			Value = _iflowteam
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITeamType_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITeamType_Union.ITeamType => ITeamType.Pack(builder, _o.AsITeamType()).Value, 
			ITeamType_Union.ICurrentTeam => ICurrentTeam.Pack(builder, _o.AsICurrentTeam()).Value, 
			ITeamType_Union.IBattleTeam => IBattleTeam.Pack(builder, _o.AsIBattleTeam()).Value, 
			ITeamType_Union.IFlowTeam => IFlowTeam.Pack(builder, _o.AsIFlowTeam()).Value, 
			_ => 0, 
		};
	}
}
