using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckRogueStateType_UnionUnion
{
	public ICheckRogueStateType_Union Type { get; set; }

	public object Value { get; set; }

	public ICheckRogueStateType_UnionUnion()
	{
		Type = ICheckRogueStateType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICheckRogueStateTypeT AsICheckRogueStateType()
	{
		return As<ICheckRogueStateTypeT>();
	}

	public static ICheckRogueStateType_UnionUnion FromICheckRogueStateType(ICheckRogueStateTypeT _icheckroguestatetype)
	{
		return new ICheckRogueStateType_UnionUnion
		{
			Type = ICheckRogueStateType_Union.ICheckRogueStateType,
			Value = _icheckroguestatetype
		};
	}

	public ICheckRogueTalentT AsICheckRogueTalent()
	{
		return As<ICheckRogueTalentT>();
	}

	public static ICheckRogueStateType_UnionUnion FromICheckRogueTalent(ICheckRogueTalentT _icheckroguetalent)
	{
		return new ICheckRogueStateType_UnionUnion
		{
			Type = ICheckRogueStateType_Union.ICheckRogueTalent,
			Value = _icheckroguetalent
		};
	}

	public ICheckRogueMiracleCreationT AsICheckRogueMiracleCreation()
	{
		return As<ICheckRogueMiracleCreationT>();
	}

	public static ICheckRogueStateType_UnionUnion FromICheckRogueMiracleCreation(ICheckRogueMiracleCreationT _icheckroguemiraclecreation)
	{
		return new ICheckRogueStateType_UnionUnion
		{
			Type = ICheckRogueStateType_Union.ICheckRogueMiracleCreation,
			Value = _icheckroguemiraclecreation
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICheckRogueStateType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICheckRogueStateType_Union.ICheckRogueStateType => ICheckRogueStateType.Pack(builder, _o.AsICheckRogueStateType()).Value, 
			ICheckRogueStateType_Union.ICheckRogueTalent => ICheckRogueTalent.Pack(builder, _o.AsICheckRogueTalent()).Value, 
			ICheckRogueStateType_Union.ICheckRogueMiracleCreation => ICheckRogueMiracleCreation.Pack(builder, _o.AsICheckRogueMiracleCreation()).Value, 
			_ => 0, 
		};
	}
}
