using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class ITargetType_UnionUnion
{
	public ITargetType_Union Type { get; set; }

	public object Value { get; set; }

	public ITargetType_UnionUnion()
	{
		Type = ITargetType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITargetTypeT AsITargetType()
	{
		return As<ITargetTypeT>();
	}

	public static ITargetType_UnionUnion FromITargetType(ITargetTypeT _itargettype)
	{
		return new ITargetType_UnionUnion
		{
			Type = ITargetType_Union.ITargetType,
			Value = _itargettype
		};
	}

	public ITargetPlayT AsITargetPlay()
	{
		return As<ITargetPlayT>();
	}

	public static ITargetType_UnionUnion FromITargetPlay(ITargetPlayT _itargetplay)
	{
		return new ITargetType_UnionUnion
		{
			Type = ITargetType_Union.ITargetPlay,
			Value = _itargetplay
		};
	}

	public ITargetLevelEntityT AsITargetLevelEntity()
	{
		return As<ITargetLevelEntityT>();
	}

	public static ITargetType_UnionUnion FromITargetLevelEntity(ITargetLevelEntityT _itargetlevelentity)
	{
		return new ITargetType_UnionUnion
		{
			Type = ITargetType_Union.ITargetLevelEntity,
			Value = _itargetlevelentity
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITargetType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITargetType_Union.ITargetType => ITargetType.Pack(builder, _o.AsITargetType()).Value, 
			ITargetType_Union.ITargetPlay => ITargetPlay.Pack(builder, _o.AsITargetPlay()).Value, 
			ITargetType_Union.ITargetLevelEntity => ITargetLevelEntity.Pack(builder, _o.AsITargetLevelEntity()).Value, 
			_ => 0, 
		};
	}
}
