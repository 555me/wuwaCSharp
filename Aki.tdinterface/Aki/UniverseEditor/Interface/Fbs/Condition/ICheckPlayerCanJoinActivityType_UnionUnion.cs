using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckPlayerCanJoinActivityType_UnionUnion
{
	public ICheckPlayerCanJoinActivityType_Union Type { get; set; }

	public object Value { get; set; }

	public ICheckPlayerCanJoinActivityType_UnionUnion()
	{
		Type = ICheckPlayerCanJoinActivityType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICheckPlayerCanJoinActivityTypeT AsICheckPlayerCanJoinActivityType()
	{
		return As<ICheckPlayerCanJoinActivityTypeT>();
	}

	public static ICheckPlayerCanJoinActivityType_UnionUnion FromICheckPlayerCanJoinActivityType(ICheckPlayerCanJoinActivityTypeT _icheckplayercanjoinactivitytype)
	{
		return new ICheckPlayerCanJoinActivityType_UnionUnion
		{
			Type = ICheckPlayerCanJoinActivityType_Union.ICheckPlayerCanJoinActivityType,
			Value = _icheckplayercanjoinactivitytype
		};
	}

	public ICheckPlayerCanJoinRogueT AsICheckPlayerCanJoinRogue()
	{
		return As<ICheckPlayerCanJoinRogueT>();
	}

	public static ICheckPlayerCanJoinActivityType_UnionUnion FromICheckPlayerCanJoinRogue(ICheckPlayerCanJoinRogueT _icheckplayercanjoinrogue)
	{
		return new ICheckPlayerCanJoinActivityType_UnionUnion
		{
			Type = ICheckPlayerCanJoinActivityType_Union.ICheckPlayerCanJoinRogue,
			Value = _icheckplayercanjoinrogue
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICheckPlayerCanJoinActivityType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICheckPlayerCanJoinActivityType_Union.ICheckPlayerCanJoinActivityType => ICheckPlayerCanJoinActivityType.Pack(builder, _o.AsICheckPlayerCanJoinActivityType()).Value, 
			ICheckPlayerCanJoinActivityType_Union.ICheckPlayerCanJoinRogue => ICheckPlayerCanJoinRogue.Pack(builder, _o.AsICheckPlayerCanJoinRogue()).Value, 
			_ => 0, 
		};
	}
}
