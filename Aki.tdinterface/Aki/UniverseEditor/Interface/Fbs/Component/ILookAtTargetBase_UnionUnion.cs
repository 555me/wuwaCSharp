using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ILookAtTargetBase_UnionUnion
{
	public ILookAtTargetBase_Union Type { get; set; }

	public object Value { get; set; }

	public ILookAtTargetBase_UnionUnion()
	{
		Type = ILookAtTargetBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ILookAtTargetBaseT AsILookAtTargetBase()
	{
		return As<ILookAtTargetBaseT>();
	}

	public static ILookAtTargetBase_UnionUnion FromILookAtTargetBase(ILookAtTargetBaseT _ilookattargetbase)
	{
		return new ILookAtTargetBase_UnionUnion
		{
			Type = ILookAtTargetBase_Union.ILookAtTargetBase,
			Value = _ilookattargetbase
		};
	}

	public ILookAtTargetEntityT AsILookAtTargetEntity()
	{
		return As<ILookAtTargetEntityT>();
	}

	public static ILookAtTargetBase_UnionUnion FromILookAtTargetEntity(ILookAtTargetEntityT _ilookattargetentity)
	{
		return new ILookAtTargetBase_UnionUnion
		{
			Type = ILookAtTargetBase_Union.ILookAtTargetEntity,
			Value = _ilookattargetentity
		};
	}

	public ILookAtTargetPlayerT AsILookAtTargetPlayer()
	{
		return As<ILookAtTargetPlayerT>();
	}

	public static ILookAtTargetBase_UnionUnion FromILookAtTargetPlayer(ILookAtTargetPlayerT _ilookattargetplayer)
	{
		return new ILookAtTargetBase_UnionUnion
		{
			Type = ILookAtTargetBase_Union.ILookAtTargetPlayer,
			Value = _ilookattargetplayer
		};
	}

	public static int Pack(FlatBufferBuilder builder, ILookAtTargetBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ILookAtTargetBase_Union.ILookAtTargetBase => ILookAtTargetBase.Pack(builder, _o.AsILookAtTargetBase()).Value, 
			ILookAtTargetBase_Union.ILookAtTargetEntity => ILookAtTargetEntity.Pack(builder, _o.AsILookAtTargetEntity()).Value, 
			ILookAtTargetBase_Union.ILookAtTargetPlayer => ILookAtTargetPlayer.Pack(builder, _o.AsILookAtTargetPlayer()).Value, 
			_ => 0, 
		};
	}
}
