using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IElementalBoxStateTarget_UnionUnion
{
	public IElementalBoxStateTarget_Union Type { get; set; }

	public object Value { get; set; }

	public IElementalBoxStateTarget_UnionUnion()
	{
		Type = IElementalBoxStateTarget_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IElementalBoxStateTargetT AsIElementalBoxStateTarget()
	{
		return As<IElementalBoxStateTargetT>();
	}

	public static IElementalBoxStateTarget_UnionUnion FromIElementalBoxStateTarget(IElementalBoxStateTargetT _ielementalboxstatetarget)
	{
		return new IElementalBoxStateTarget_UnionUnion
		{
			Type = IElementalBoxStateTarget_Union.IElementalBoxStateTarget,
			Value = _ielementalboxstatetarget
		};
	}

	public IElementalBoxStatePlayerTargetT AsIElementalBoxStatePlayerTarget()
	{
		return As<IElementalBoxStatePlayerTargetT>();
	}

	public static IElementalBoxStateTarget_UnionUnion FromIElementalBoxStatePlayerTarget(IElementalBoxStatePlayerTargetT _ielementalboxstateplayertarget)
	{
		return new IElementalBoxStateTarget_UnionUnion
		{
			Type = IElementalBoxStateTarget_Union.IElementalBoxStatePlayerTarget,
			Value = _ielementalboxstateplayertarget
		};
	}

	public IElementalBoxStateFoundationTargetT AsIElementalBoxStateFoundationTarget()
	{
		return As<IElementalBoxStateFoundationTargetT>();
	}

	public static IElementalBoxStateTarget_UnionUnion FromIElementalBoxStateFoundationTarget(IElementalBoxStateFoundationTargetT _ielementalboxstatefoundationtarget)
	{
		return new IElementalBoxStateTarget_UnionUnion
		{
			Type = IElementalBoxStateTarget_Union.IElementalBoxStateFoundationTarget,
			Value = _ielementalboxstatefoundationtarget
		};
	}

	public IElementalBoxStateFoundationSelfTargetT AsIElementalBoxStateFoundationSelfTarget()
	{
		return As<IElementalBoxStateFoundationSelfTargetT>();
	}

	public static IElementalBoxStateTarget_UnionUnion FromIElementalBoxStateFoundationSelfTarget(IElementalBoxStateFoundationSelfTargetT _ielementalboxstatefoundationselftarget)
	{
		return new IElementalBoxStateTarget_UnionUnion
		{
			Type = IElementalBoxStateTarget_Union.IElementalBoxStateFoundationSelfTarget,
			Value = _ielementalboxstatefoundationselftarget
		};
	}

	public IElementalBoxStateSpecifiedTargetT AsIElementalBoxStateSpecifiedTarget()
	{
		return As<IElementalBoxStateSpecifiedTargetT>();
	}

	public static IElementalBoxStateTarget_UnionUnion FromIElementalBoxStateSpecifiedTarget(IElementalBoxStateSpecifiedTargetT _ielementalboxstatespecifiedtarget)
	{
		return new IElementalBoxStateTarget_UnionUnion
		{
			Type = IElementalBoxStateTarget_Union.IElementalBoxStateSpecifiedTarget,
			Value = _ielementalboxstatespecifiedtarget
		};
	}

	public static int Pack(FlatBufferBuilder builder, IElementalBoxStateTarget_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IElementalBoxStateTarget_Union.IElementalBoxStateTarget => IElementalBoxStateTarget.Pack(builder, _o.AsIElementalBoxStateTarget()).Value, 
			IElementalBoxStateTarget_Union.IElementalBoxStatePlayerTarget => IElementalBoxStatePlayerTarget.Pack(builder, _o.AsIElementalBoxStatePlayerTarget()).Value, 
			IElementalBoxStateTarget_Union.IElementalBoxStateFoundationTarget => IElementalBoxStateFoundationTarget.Pack(builder, _o.AsIElementalBoxStateFoundationTarget()).Value, 
			IElementalBoxStateTarget_Union.IElementalBoxStateFoundationSelfTarget => IElementalBoxStateFoundationSelfTarget.Pack(builder, _o.AsIElementalBoxStateFoundationSelfTarget()).Value, 
			IElementalBoxStateTarget_Union.IElementalBoxStateSpecifiedTarget => IElementalBoxStateSpecifiedTarget.Pack(builder, _o.AsIElementalBoxStateSpecifiedTarget()).Value, 
			_ => 0, 
		};
	}
}
