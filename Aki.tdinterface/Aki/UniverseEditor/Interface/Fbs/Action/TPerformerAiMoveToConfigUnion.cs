using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TPerformerAiMoveToConfigUnion
{
	public TPerformerAiMoveToConfig Type { get; set; }

	public object Value { get; set; }

	public TPerformerAiMoveToConfigUnion()
	{
		Type = TPerformerAiMoveToConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPerformerAiMoveToEntityT AsIPerformerAiMoveToEntity()
	{
		return As<IPerformerAiMoveToEntityT>();
	}

	public static TPerformerAiMoveToConfigUnion FromIPerformerAiMoveToEntity(IPerformerAiMoveToEntityT _iperformeraimovetoentity)
	{
		return new TPerformerAiMoveToConfigUnion
		{
			Type = TPerformerAiMoveToConfig.IPerformerAiMoveToEntity,
			Value = _iperformeraimovetoentity
		};
	}

	public IPerformerAiMoveToPlayerT AsIPerformerAiMoveToPlayer()
	{
		return As<IPerformerAiMoveToPlayerT>();
	}

	public static TPerformerAiMoveToConfigUnion FromIPerformerAiMoveToPlayer(IPerformerAiMoveToPlayerT _iperformeraimovetoplayer)
	{
		return new TPerformerAiMoveToConfigUnion
		{
			Type = TPerformerAiMoveToConfig.IPerformerAiMoveToPlayer,
			Value = _iperformeraimovetoplayer
		};
	}

	public IPerformerAiMoveToPositionT AsIPerformerAiMoveToPosition()
	{
		return As<IPerformerAiMoveToPositionT>();
	}

	public static TPerformerAiMoveToConfigUnion FromIPerformerAiMoveToPosition(IPerformerAiMoveToPositionT _iperformeraimovetoposition)
	{
		return new TPerformerAiMoveToConfigUnion
		{
			Type = TPerformerAiMoveToConfig.IPerformerAiMoveToPosition,
			Value = _iperformeraimovetoposition
		};
	}

	public static int Pack(FlatBufferBuilder builder, TPerformerAiMoveToConfigUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TPerformerAiMoveToConfig.IPerformerAiMoveToEntity => IPerformerAiMoveToEntity.Pack(builder, _o.AsIPerformerAiMoveToEntity()).Value, 
			TPerformerAiMoveToConfig.IPerformerAiMoveToPlayer => IPerformerAiMoveToPlayer.Pack(builder, _o.AsIPerformerAiMoveToPlayer()).Value, 
			TPerformerAiMoveToConfig.IPerformerAiMoveToPosition => IPerformerAiMoveToPosition.Pack(builder, _o.AsIPerformerAiMoveToPosition()).Value, 
			_ => 0, 
		};
	}
}
