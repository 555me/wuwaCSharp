using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcStandbyShowMode_UnionUnion
{
	public INpcStandbyShowMode_Union Type { get; set; }

	public object Value { get; set; }

	public INpcStandbyShowMode_UnionUnion()
	{
		Type = INpcStandbyShowMode_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public INpcStandbyShowModeT AsINpcStandbyShowMode()
	{
		return As<INpcStandbyShowModeT>();
	}

	public static INpcStandbyShowMode_UnionUnion FromINpcStandbyShowMode(INpcStandbyShowModeT _inpcstandbyshowmode)
	{
		return new INpcStandbyShowMode_UnionUnion
		{
			Type = INpcStandbyShowMode_Union.INpcStandbyShowMode,
			Value = _inpcstandbyshowmode
		};
	}

	public INpcStandbyShowFinitelyT AsINpcStandbyShowFinitely()
	{
		return As<INpcStandbyShowFinitelyT>();
	}

	public static INpcStandbyShowMode_UnionUnion FromINpcStandbyShowFinitely(INpcStandbyShowFinitelyT _inpcstandbyshowfinitely)
	{
		return new INpcStandbyShowMode_UnionUnion
		{
			Type = INpcStandbyShowMode_Union.INpcStandbyShowFinitely,
			Value = _inpcstandbyshowfinitely
		};
	}

	public INpcStandbyShowLooplyT AsINpcStandbyShowLooply()
	{
		return As<INpcStandbyShowLooplyT>();
	}

	public static INpcStandbyShowMode_UnionUnion FromINpcStandbyShowLooply(INpcStandbyShowLooplyT _inpcstandbyshowlooply)
	{
		return new INpcStandbyShowMode_UnionUnion
		{
			Type = INpcStandbyShowMode_Union.INpcStandbyShowLooply,
			Value = _inpcstandbyshowlooply
		};
	}

	public INpcStandbySitT AsINpcStandbySit()
	{
		return As<INpcStandbySitT>();
	}

	public static INpcStandbyShowMode_UnionUnion FromINpcStandbySit(INpcStandbySitT _inpcstandbysit)
	{
		return new INpcStandbyShowMode_UnionUnion
		{
			Type = INpcStandbyShowMode_Union.INpcStandbySit,
			Value = _inpcstandbysit
		};
	}

	public static int Pack(FlatBufferBuilder builder, INpcStandbyShowMode_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			INpcStandbyShowMode_Union.INpcStandbyShowMode => INpcStandbyShowMode.Pack(builder, _o.AsINpcStandbyShowMode()).Value, 
			INpcStandbyShowMode_Union.INpcStandbyShowFinitely => INpcStandbyShowFinitely.Pack(builder, _o.AsINpcStandbyShowFinitely()).Value, 
			INpcStandbyShowMode_Union.INpcStandbyShowLooply => INpcStandbyShowLooply.Pack(builder, _o.AsINpcStandbyShowLooply()).Value, 
			INpcStandbyShowMode_Union.INpcStandbySit => INpcStandbySit.Pack(builder, _o.AsINpcStandbySit()).Value, 
			_ => 0, 
		};
	}
}
