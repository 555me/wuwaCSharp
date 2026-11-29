using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IChangeElementalBoxStateTarget_UnionUnion
{
	public IChangeElementalBoxStateTarget_Union Type { get; set; }

	public object Value { get; set; }

	public IChangeElementalBoxStateTarget_UnionUnion()
	{
		Type = IChangeElementalBoxStateTarget_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IChangeElementalBoxStateTargetT AsIChangeElementalBoxStateTarget()
	{
		return As<IChangeElementalBoxStateTargetT>();
	}

	public static IChangeElementalBoxStateTarget_UnionUnion FromIChangeElementalBoxStateTarget(IChangeElementalBoxStateTargetT _ichangeelementalboxstatetarget)
	{
		return new IChangeElementalBoxStateTarget_UnionUnion
		{
			Type = IChangeElementalBoxStateTarget_Union.IChangeElementalBoxStateTarget,
			Value = _ichangeelementalboxstatetarget
		};
	}

	public IChangeElementalBoxStatePlayerTargetT AsIChangeElementalBoxStatePlayerTarget()
	{
		return As<IChangeElementalBoxStatePlayerTargetT>();
	}

	public static IChangeElementalBoxStateTarget_UnionUnion FromIChangeElementalBoxStatePlayerTarget(IChangeElementalBoxStatePlayerTargetT _ichangeelementalboxstateplayertarget)
	{
		return new IChangeElementalBoxStateTarget_UnionUnion
		{
			Type = IChangeElementalBoxStateTarget_Union.IChangeElementalBoxStatePlayerTarget,
			Value = _ichangeelementalboxstateplayertarget
		};
	}

	public IChangeElementalBoxStateTargetBoxIdT AsIChangeElementalBoxStateTargetBoxId()
	{
		return As<IChangeElementalBoxStateTargetBoxIdT>();
	}

	public static IChangeElementalBoxStateTarget_UnionUnion FromIChangeElementalBoxStateTargetBoxId(IChangeElementalBoxStateTargetBoxIdT _ichangeelementalboxstatetargetboxid)
	{
		return new IChangeElementalBoxStateTarget_UnionUnion
		{
			Type = IChangeElementalBoxStateTarget_Union.IChangeElementalBoxStateTargetBoxId,
			Value = _ichangeelementalboxstatetargetboxid
		};
	}

	public static int Pack(FlatBufferBuilder builder, IChangeElementalBoxStateTarget_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IChangeElementalBoxStateTarget_Union.IChangeElementalBoxStateTarget => IChangeElementalBoxStateTarget.Pack(builder, _o.AsIChangeElementalBoxStateTarget()).Value, 
			IChangeElementalBoxStateTarget_Union.IChangeElementalBoxStatePlayerTarget => IChangeElementalBoxStatePlayerTarget.Pack(builder, _o.AsIChangeElementalBoxStatePlayerTarget()).Value, 
			IChangeElementalBoxStateTarget_Union.IChangeElementalBoxStateTargetBoxId => IChangeElementalBoxStateTargetBoxId.Pack(builder, _o.AsIChangeElementalBoxStateTargetBoxId()).Value, 
			_ => 0, 
		};
	}
}
