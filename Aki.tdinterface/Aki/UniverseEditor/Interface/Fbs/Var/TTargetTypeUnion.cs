using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class TTargetTypeUnion
{
	public TTargetType Type { get; set; }

	public object Value { get; set; }

	public TTargetTypeUnion()
	{
		Type = TTargetType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITargetLevelEntityT AsITargetLevelEntity()
	{
		return As<ITargetLevelEntityT>();
	}

	public static TTargetTypeUnion FromITargetLevelEntity(ITargetLevelEntityT _itargetlevelentity)
	{
		return new TTargetTypeUnion
		{
			Type = TTargetType.ITargetLevelEntity,
			Value = _itargetlevelentity
		};
	}

	public ITargetPlayT AsITargetPlay()
	{
		return As<ITargetPlayT>();
	}

	public static TTargetTypeUnion FromITargetPlay(ITargetPlayT _itargetplay)
	{
		return new TTargetTypeUnion
		{
			Type = TTargetType.ITargetPlay,
			Value = _itargetplay
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTargetTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTargetType.ITargetLevelEntity => ITargetLevelEntity.Pack(builder, _o.AsITargetLevelEntity()).Value, 
			TTargetType.ITargetPlay => ITargetPlay.Pack(builder, _o.AsITargetPlay()).Value, 
			_ => 0, 
		};
	}
}
