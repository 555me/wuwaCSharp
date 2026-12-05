using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPerformerAiMoveConfig_UnionUnion
{
	public IPerformerAiMoveConfig_Union Type { get; set; }

	public object Value { get; set; }

	public IPerformerAiMoveConfig_UnionUnion()
	{
		Type = IPerformerAiMoveConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPerformerAiMoveConfigT AsIPerformerAiMoveConfig()
	{
		return As<IPerformerAiMoveConfigT>();
	}

	public static IPerformerAiMoveConfig_UnionUnion FromIPerformerAiMoveConfig(IPerformerAiMoveConfigT _iperformeraimoveconfig)
	{
		return new IPerformerAiMoveConfig_UnionUnion
		{
			Type = IPerformerAiMoveConfig_Union.IPerformerAiMoveConfig,
			Value = _iperformeraimoveconfig
		};
	}

	public IPerformerAiMoveToPositionT AsIPerformerAiMoveToPosition()
	{
		return As<IPerformerAiMoveToPositionT>();
	}

	public static IPerformerAiMoveConfig_UnionUnion FromIPerformerAiMoveToPosition(IPerformerAiMoveToPositionT _iperformeraimovetoposition)
	{
		return new IPerformerAiMoveConfig_UnionUnion
		{
			Type = IPerformerAiMoveConfig_Union.IPerformerAiMoveToPosition,
			Value = _iperformeraimovetoposition
		};
	}

	public IPerformerAiMoveToEntityT AsIPerformerAiMoveToEntity()
	{
		return As<IPerformerAiMoveToEntityT>();
	}

	public static IPerformerAiMoveConfig_UnionUnion FromIPerformerAiMoveToEntity(IPerformerAiMoveToEntityT _iperformeraimovetoentity)
	{
		return new IPerformerAiMoveConfig_UnionUnion
		{
			Type = IPerformerAiMoveConfig_Union.IPerformerAiMoveToEntity,
			Value = _iperformeraimovetoentity
		};
	}

	public IPerformerAiMoveToPlayerT AsIPerformerAiMoveToPlayer()
	{
		return As<IPerformerAiMoveToPlayerT>();
	}

	public static IPerformerAiMoveConfig_UnionUnion FromIPerformerAiMoveToPlayer(IPerformerAiMoveToPlayerT _iperformeraimovetoplayer)
	{
		return new IPerformerAiMoveConfig_UnionUnion
		{
			Type = IPerformerAiMoveConfig_Union.IPerformerAiMoveToPlayer,
			Value = _iperformeraimovetoplayer
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPerformerAiMoveConfig_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPerformerAiMoveConfig_Union.IPerformerAiMoveConfig => IPerformerAiMoveConfig.Pack(builder, _o.AsIPerformerAiMoveConfig()).Value, 
			IPerformerAiMoveConfig_Union.IPerformerAiMoveToPosition => IPerformerAiMoveToPosition.Pack(builder, _o.AsIPerformerAiMoveToPosition()).Value, 
			IPerformerAiMoveConfig_Union.IPerformerAiMoveToEntity => IPerformerAiMoveToEntity.Pack(builder, _o.AsIPerformerAiMoveToEntity()).Value, 
			IPerformerAiMoveConfig_Union.IPerformerAiMoveToPlayer => IPerformerAiMoveToPlayer.Pack(builder, _o.AsIPerformerAiMoveToPlayer()).Value, 
			_ => 0, 
		};
	}
}
