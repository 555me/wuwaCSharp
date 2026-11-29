using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TSplineMoveTargetUnion
{
	public TSplineMoveTarget Type { get; set; }

	public object Value { get; set; }

	public TSplineMoveTargetUnion()
	{
		Type = TSplineMoveTarget.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAssistCharacterSplineMoveTargetT AsIAssistCharacterSplineMoveTarget()
	{
		return As<IAssistCharacterSplineMoveTargetT>();
	}

	public static TSplineMoveTargetUnion FromIAssistCharacterSplineMoveTarget(IAssistCharacterSplineMoveTargetT _iassistcharactersplinemovetarget)
	{
		return new TSplineMoveTargetUnion
		{
			Type = TSplineMoveTarget.IAssistCharacterSplineMoveTarget,
			Value = _iassistcharactersplinemovetarget
		};
	}

	public IEntitySplineMoveTargetT AsIEntitySplineMoveTarget()
	{
		return As<IEntitySplineMoveTargetT>();
	}

	public static TSplineMoveTargetUnion FromIEntitySplineMoveTarget(IEntitySplineMoveTargetT _ientitysplinemovetarget)
	{
		return new TSplineMoveTargetUnion
		{
			Type = TSplineMoveTarget.IEntitySplineMoveTarget,
			Value = _ientitysplinemovetarget
		};
	}

	public IPlayerSplineMoveTargetT AsIPlayerSplineMoveTarget()
	{
		return As<IPlayerSplineMoveTargetT>();
	}

	public static TSplineMoveTargetUnion FromIPlayerSplineMoveTarget(IPlayerSplineMoveTargetT _iplayersplinemovetarget)
	{
		return new TSplineMoveTargetUnion
		{
			Type = TSplineMoveTarget.IPlayerSplineMoveTarget,
			Value = _iplayersplinemovetarget
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSplineMoveTargetUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSplineMoveTarget.IAssistCharacterSplineMoveTarget => IAssistCharacterSplineMoveTarget.Pack(builder, _o.AsIAssistCharacterSplineMoveTarget()).Value, 
			TSplineMoveTarget.IEntitySplineMoveTarget => IEntitySplineMoveTarget.Pack(builder, _o.AsIEntitySplineMoveTarget()).Value, 
			TSplineMoveTarget.IPlayerSplineMoveTarget => IPlayerSplineMoveTarget.Pack(builder, _o.AsIPlayerSplineMoveTarget()).Value, 
			_ => 0, 
		};
	}
}
