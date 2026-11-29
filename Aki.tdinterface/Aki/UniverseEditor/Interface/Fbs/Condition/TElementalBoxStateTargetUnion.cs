using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class TElementalBoxStateTargetUnion
{
	public TElementalBoxStateTarget Type { get; set; }

	public object Value { get; set; }

	public TElementalBoxStateTargetUnion()
	{
		Type = TElementalBoxStateTarget.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IElementalBoxStateFoundationSelfTargetT AsIElementalBoxStateFoundationSelfTarget()
	{
		return As<IElementalBoxStateFoundationSelfTargetT>();
	}

	public static TElementalBoxStateTargetUnion FromIElementalBoxStateFoundationSelfTarget(IElementalBoxStateFoundationSelfTargetT _ielementalboxstatefoundationselftarget)
	{
		return new TElementalBoxStateTargetUnion
		{
			Type = TElementalBoxStateTarget.IElementalBoxStateFoundationSelfTarget,
			Value = _ielementalboxstatefoundationselftarget
		};
	}

	public IElementalBoxStateFoundationTargetT AsIElementalBoxStateFoundationTarget()
	{
		return As<IElementalBoxStateFoundationTargetT>();
	}

	public static TElementalBoxStateTargetUnion FromIElementalBoxStateFoundationTarget(IElementalBoxStateFoundationTargetT _ielementalboxstatefoundationtarget)
	{
		return new TElementalBoxStateTargetUnion
		{
			Type = TElementalBoxStateTarget.IElementalBoxStateFoundationTarget,
			Value = _ielementalboxstatefoundationtarget
		};
	}

	public IElementalBoxStatePlayerTargetT AsIElementalBoxStatePlayerTarget()
	{
		return As<IElementalBoxStatePlayerTargetT>();
	}

	public static TElementalBoxStateTargetUnion FromIElementalBoxStatePlayerTarget(IElementalBoxStatePlayerTargetT _ielementalboxstateplayertarget)
	{
		return new TElementalBoxStateTargetUnion
		{
			Type = TElementalBoxStateTarget.IElementalBoxStatePlayerTarget,
			Value = _ielementalboxstateplayertarget
		};
	}

	public IElementalBoxStateSpecifiedTargetT AsIElementalBoxStateSpecifiedTarget()
	{
		return As<IElementalBoxStateSpecifiedTargetT>();
	}

	public static TElementalBoxStateTargetUnion FromIElementalBoxStateSpecifiedTarget(IElementalBoxStateSpecifiedTargetT _ielementalboxstatespecifiedtarget)
	{
		return new TElementalBoxStateTargetUnion
		{
			Type = TElementalBoxStateTarget.IElementalBoxStateSpecifiedTarget,
			Value = _ielementalboxstatespecifiedtarget
		};
	}

	public static int Pack(FlatBufferBuilder builder, TElementalBoxStateTargetUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TElementalBoxStateTarget.IElementalBoxStateFoundationSelfTarget => IElementalBoxStateFoundationSelfTarget.Pack(builder, _o.AsIElementalBoxStateFoundationSelfTarget()).Value, 
			TElementalBoxStateTarget.IElementalBoxStateFoundationTarget => IElementalBoxStateFoundationTarget.Pack(builder, _o.AsIElementalBoxStateFoundationTarget()).Value, 
			TElementalBoxStateTarget.IElementalBoxStatePlayerTarget => IElementalBoxStatePlayerTarget.Pack(builder, _o.AsIElementalBoxStatePlayerTarget()).Value, 
			TElementalBoxStateTarget.IElementalBoxStateSpecifiedTarget => IElementalBoxStateSpecifiedTarget.Pack(builder, _o.AsIElementalBoxStateSpecifiedTarget()).Value, 
			_ => 0, 
		};
	}
}
