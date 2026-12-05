using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class TCheckTargetUnion
{
	public TCheckTarget Type { get; set; }

	public object Value { get; set; }

	public TCheckTargetUnion()
	{
		Type = TCheckTarget.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICheckOnlinePlayerT AsICheckOnlinePlayer()
	{
		return As<ICheckOnlinePlayerT>();
	}

	public static TCheckTargetUnion FromICheckOnlinePlayer(ICheckOnlinePlayerT _icheckonlineplayer)
	{
		return new TCheckTargetUnion
		{
			Type = TCheckTarget.ICheckOnlinePlayer,
			Value = _icheckonlineplayer
		};
	}

	public ICheckTargetEntityT AsICheckTargetEntity()
	{
		return As<ICheckTargetEntityT>();
	}

	public static TCheckTargetUnion FromICheckTargetEntity(ICheckTargetEntityT _ichecktargetentity)
	{
		return new TCheckTargetUnion
		{
			Type = TCheckTarget.ICheckTargetEntity,
			Value = _ichecktargetentity
		};
	}

	public static int Pack(FlatBufferBuilder builder, TCheckTargetUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TCheckTarget.ICheckOnlinePlayer => ICheckOnlinePlayer.Pack(builder, _o.AsICheckOnlinePlayer()).Value, 
			TCheckTarget.ICheckTargetEntity => ICheckTargetEntity.Pack(builder, _o.AsICheckTargetEntity()).Value, 
			_ => 0, 
		};
	}
}
