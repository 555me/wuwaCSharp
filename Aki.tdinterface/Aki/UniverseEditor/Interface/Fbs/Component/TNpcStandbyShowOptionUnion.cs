using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TNpcStandbyShowOptionUnion
{
	public TNpcStandbyShowOption Type { get; set; }

	public object Value { get; set; }

	public TNpcStandbyShowOptionUnion()
	{
		Type = TNpcStandbyShowOption.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public INpcStandbyShowFinitelyT AsINpcStandbyShowFinitely()
	{
		return As<INpcStandbyShowFinitelyT>();
	}

	public static TNpcStandbyShowOptionUnion FromINpcStandbyShowFinitely(INpcStandbyShowFinitelyT _inpcstandbyshowfinitely)
	{
		return new TNpcStandbyShowOptionUnion
		{
			Type = TNpcStandbyShowOption.INpcStandbyShowFinitely,
			Value = _inpcstandbyshowfinitely
		};
	}

	public INpcStandbyShowLooplyT AsINpcStandbyShowLooply()
	{
		return As<INpcStandbyShowLooplyT>();
	}

	public static TNpcStandbyShowOptionUnion FromINpcStandbyShowLooply(INpcStandbyShowLooplyT _inpcstandbyshowlooply)
	{
		return new TNpcStandbyShowOptionUnion
		{
			Type = TNpcStandbyShowOption.INpcStandbyShowLooply,
			Value = _inpcstandbyshowlooply
		};
	}

	public INpcStandbySitT AsINpcStandbySit()
	{
		return As<INpcStandbySitT>();
	}

	public static TNpcStandbyShowOptionUnion FromINpcStandbySit(INpcStandbySitT _inpcstandbysit)
	{
		return new TNpcStandbyShowOptionUnion
		{
			Type = TNpcStandbyShowOption.INpcStandbySit,
			Value = _inpcstandbysit
		};
	}

	public static int Pack(FlatBufferBuilder builder, TNpcStandbyShowOptionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TNpcStandbyShowOption.INpcStandbyShowFinitely => INpcStandbyShowFinitely.Pack(builder, _o.AsINpcStandbyShowFinitely()).Value, 
			TNpcStandbyShowOption.INpcStandbyShowLooply => INpcStandbyShowLooply.Pack(builder, _o.AsINpcStandbyShowLooply()).Value, 
			TNpcStandbyShowOption.INpcStandbySit => INpcStandbySit.Pack(builder, _o.AsINpcStandbySit()).Value, 
			_ => 0, 
		};
	}
}
