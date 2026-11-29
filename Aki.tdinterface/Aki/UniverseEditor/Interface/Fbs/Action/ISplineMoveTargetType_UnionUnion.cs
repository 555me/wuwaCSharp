using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISplineMoveTargetType_UnionUnion
{
	public ISplineMoveTargetType_Union Type { get; set; }

	public object Value { get; set; }

	public ISplineMoveTargetType_UnionUnion()
	{
		Type = ISplineMoveTargetType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISplineMoveTargetTypeT AsISplineMoveTargetType()
	{
		return As<ISplineMoveTargetTypeT>();
	}

	public static ISplineMoveTargetType_UnionUnion FromISplineMoveTargetType(ISplineMoveTargetTypeT _isplinemovetargettype)
	{
		return new ISplineMoveTargetType_UnionUnion
		{
			Type = ISplineMoveTargetType_Union.ISplineMoveTargetType,
			Value = _isplinemovetargettype
		};
	}

	public IEntitySplineMoveTargetT AsIEntitySplineMoveTarget()
	{
		return As<IEntitySplineMoveTargetT>();
	}

	public static ISplineMoveTargetType_UnionUnion FromIEntitySplineMoveTarget(IEntitySplineMoveTargetT _ientitysplinemovetarget)
	{
		return new ISplineMoveTargetType_UnionUnion
		{
			Type = ISplineMoveTargetType_Union.IEntitySplineMoveTarget,
			Value = _ientitysplinemovetarget
		};
	}

	public IPlayerSplineMoveTargetT AsIPlayerSplineMoveTarget()
	{
		return As<IPlayerSplineMoveTargetT>();
	}

	public static ISplineMoveTargetType_UnionUnion FromIPlayerSplineMoveTarget(IPlayerSplineMoveTargetT _iplayersplinemovetarget)
	{
		return new ISplineMoveTargetType_UnionUnion
		{
			Type = ISplineMoveTargetType_Union.IPlayerSplineMoveTarget,
			Value = _iplayersplinemovetarget
		};
	}

	public IAssistCharacterSplineMoveTargetT AsIAssistCharacterSplineMoveTarget()
	{
		return As<IAssistCharacterSplineMoveTargetT>();
	}

	public static ISplineMoveTargetType_UnionUnion FromIAssistCharacterSplineMoveTarget(IAssistCharacterSplineMoveTargetT _iassistcharactersplinemovetarget)
	{
		return new ISplineMoveTargetType_UnionUnion
		{
			Type = ISplineMoveTargetType_Union.IAssistCharacterSplineMoveTarget,
			Value = _iassistcharactersplinemovetarget
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISplineMoveTargetType_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISplineMoveTargetType_Union.ISplineMoveTargetType => ISplineMoveTargetType.Pack(builder, _o.AsISplineMoveTargetType()).Value, 
			ISplineMoveTargetType_Union.IEntitySplineMoveTarget => IEntitySplineMoveTarget.Pack(builder, _o.AsIEntitySplineMoveTarget()).Value, 
			ISplineMoveTargetType_Union.IPlayerSplineMoveTarget => IPlayerSplineMoveTarget.Pack(builder, _o.AsIPlayerSplineMoveTarget()).Value, 
			ISplineMoveTargetType_Union.IAssistCharacterSplineMoveTarget => IAssistCharacterSplineMoveTarget.Pack(builder, _o.AsIAssistCharacterSplineMoveTarget()).Value, 
			_ => 0, 
		};
	}
}
