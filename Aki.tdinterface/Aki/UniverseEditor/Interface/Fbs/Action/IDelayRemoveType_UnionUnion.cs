using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDelayRemoveType_UnionUnion
{
	public IDelayRemoveType_Union Type { get; set; }

	public object Value { get; set; }

	public IDelayRemoveType_UnionUnion()
	{
		Type = IDelayRemoveType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDelayRemoveTypeT AsIDelayRemoveType()
	{
		return As<IDelayRemoveTypeT>();
	}

	public static IDelayRemoveType_UnionUnion FromIDelayRemoveType(IDelayRemoveTypeT _idelayremovetype)
	{
		return new IDelayRemoveType_UnionUnion
		{
			Type = IDelayRemoveType_Union.IDelayRemoveType,
			Value = _idelayremovetype
		};
	}

	public IDelayRemoveAfterSkillFinishT AsIDelayRemoveAfterSkillFinish()
	{
		return As<IDelayRemoveAfterSkillFinishT>();
	}

	public static IDelayRemoveType_UnionUnion FromIDelayRemoveAfterSkillFinish(IDelayRemoveAfterSkillFinishT _idelayremoveafterskillfinish)
	{
		return new IDelayRemoveType_UnionUnion
		{
			Type = IDelayRemoveType_Union.IDelayRemoveAfterSkillFinish,
			Value = _idelayremoveafterskillfinish
		};
	}

	public static int Pack(FlatBufferBuilder builder, IDelayRemoveType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IDelayRemoveType_Union.IDelayRemoveType => IDelayRemoveType.Pack(builder, _o.AsIDelayRemoveType()).Value, 
			IDelayRemoveType_Union.IDelayRemoveAfterSkillFinish => IDelayRemoveAfterSkillFinish.Pack(builder, _o.AsIDelayRemoveAfterSkillFinish()).Value, 
			_ => 0, 
		};
	}
}
