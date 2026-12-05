using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckEntityType_UnionUnion
{
	public ICheckEntityType_Union Type { get; set; }

	public object Value { get; set; }

	public ICheckEntityType_UnionUnion()
	{
		Type = ICheckEntityType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICheckEntityTypeT AsICheckEntityType()
	{
		return As<ICheckEntityTypeT>();
	}

	public static ICheckEntityType_UnionUnion FromICheckEntityType(ICheckEntityTypeT _icheckentitytype)
	{
		return new ICheckEntityType_UnionUnion
		{
			Type = ICheckEntityType_Union.ICheckEntityType,
			Value = _icheckentitytype
		};
	}

	public ICheckOnlinePlayerT AsICheckOnlinePlayer()
	{
		return As<ICheckOnlinePlayerT>();
	}

	public static ICheckEntityType_UnionUnion FromICheckOnlinePlayer(ICheckOnlinePlayerT _icheckonlineplayer)
	{
		return new ICheckEntityType_UnionUnion
		{
			Type = ICheckEntityType_Union.ICheckOnlinePlayer,
			Value = _icheckonlineplayer
		};
	}

	public ICheckTargetEntityT AsICheckTargetEntity()
	{
		return As<ICheckTargetEntityT>();
	}

	public static ICheckEntityType_UnionUnion FromICheckTargetEntity(ICheckTargetEntityT _ichecktargetentity)
	{
		return new ICheckEntityType_UnionUnion
		{
			Type = ICheckEntityType_Union.ICheckTargetEntity,
			Value = _ichecktargetentity
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICheckEntityType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICheckEntityType_Union.ICheckEntityType => ICheckEntityType.Pack(builder, _o.AsICheckEntityType()).Value, 
			ICheckEntityType_Union.ICheckOnlinePlayer => ICheckOnlinePlayer.Pack(builder, _o.AsICheckOnlinePlayer()).Value, 
			ICheckEntityType_Union.ICheckTargetEntity => ICheckTargetEntity.Pack(builder, _o.AsICheckTargetEntity()).Value, 
			_ => 0, 
		};
	}
}
