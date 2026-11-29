using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TLookAtTargetUnion
{
	public TLookAtTarget Type { get; set; }

	public object Value { get; set; }

	public TLookAtTargetUnion()
	{
		Type = TLookAtTarget.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ILookAtTargetEntityT AsILookAtTargetEntity()
	{
		return As<ILookAtTargetEntityT>();
	}

	public static TLookAtTargetUnion FromILookAtTargetEntity(ILookAtTargetEntityT _ilookattargetentity)
	{
		return new TLookAtTargetUnion
		{
			Type = TLookAtTarget.ILookAtTargetEntity,
			Value = _ilookattargetentity
		};
	}

	public ILookAtTargetPlayerT AsILookAtTargetPlayer()
	{
		return As<ILookAtTargetPlayerT>();
	}

	public static TLookAtTargetUnion FromILookAtTargetPlayer(ILookAtTargetPlayerT _ilookattargetplayer)
	{
		return new TLookAtTargetUnion
		{
			Type = TLookAtTarget.ILookAtTargetPlayer,
			Value = _ilookattargetplayer
		};
	}

	public static int Pack(FlatBufferBuilder builder, TLookAtTargetUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TLookAtTarget.ILookAtTargetEntity => ILookAtTargetEntity.Pack(builder, _o.AsILookAtTargetEntity()).Value, 
			TLookAtTarget.ILookAtTargetPlayer => ILookAtTargetPlayer.Pack(builder, _o.AsILookAtTargetPlayer()).Value, 
			_ => 0, 
		};
	}
}
