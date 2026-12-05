using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TChangeElementalBoxStateTargetUnion
{
	public TChangeElementalBoxStateTarget Type { get; set; }

	public object Value { get; set; }

	public TChangeElementalBoxStateTargetUnion()
	{
		Type = TChangeElementalBoxStateTarget.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IChangeElementalBoxStatePlayerTargetT AsIChangeElementalBoxStatePlayerTarget()
	{
		return As<IChangeElementalBoxStatePlayerTargetT>();
	}

	public static TChangeElementalBoxStateTargetUnion FromIChangeElementalBoxStatePlayerTarget(IChangeElementalBoxStatePlayerTargetT _ichangeelementalboxstateplayertarget)
	{
		return new TChangeElementalBoxStateTargetUnion
		{
			Type = TChangeElementalBoxStateTarget.IChangeElementalBoxStatePlayerTarget,
			Value = _ichangeelementalboxstateplayertarget
		};
	}

	public IChangeElementalBoxStateTargetBoxIdT AsIChangeElementalBoxStateTargetBoxId()
	{
		return As<IChangeElementalBoxStateTargetBoxIdT>();
	}

	public static TChangeElementalBoxStateTargetUnion FromIChangeElementalBoxStateTargetBoxId(IChangeElementalBoxStateTargetBoxIdT _ichangeelementalboxstatetargetboxid)
	{
		return new TChangeElementalBoxStateTargetUnion
		{
			Type = TChangeElementalBoxStateTarget.IChangeElementalBoxStateTargetBoxId,
			Value = _ichangeelementalboxstatetargetboxid
		};
	}

	public static int Pack(FlatBufferBuilder builder, TChangeElementalBoxStateTargetUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TChangeElementalBoxStateTarget.IChangeElementalBoxStatePlayerTarget => IChangeElementalBoxStatePlayerTarget.Pack(builder, _o.AsIChangeElementalBoxStatePlayerTarget()).Value, 
			TChangeElementalBoxStateTarget.IChangeElementalBoxStateTargetBoxId => IChangeElementalBoxStateTargetBoxId.Pack(builder, _o.AsIChangeElementalBoxStateTargetBoxId()).Value, 
			_ => 0, 
		};
	}
}
