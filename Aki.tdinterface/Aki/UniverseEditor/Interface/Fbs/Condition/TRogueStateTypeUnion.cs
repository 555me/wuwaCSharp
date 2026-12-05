using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class TRogueStateTypeUnion
{
	public TRogueStateType Type { get; set; }

	public object Value { get; set; }

	public TRogueStateTypeUnion()
	{
		Type = TRogueStateType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICheckRogueMiracleCreationT AsICheckRogueMiracleCreation()
	{
		return As<ICheckRogueMiracleCreationT>();
	}

	public static TRogueStateTypeUnion FromICheckRogueMiracleCreation(ICheckRogueMiracleCreationT _icheckroguemiraclecreation)
	{
		return new TRogueStateTypeUnion
		{
			Type = TRogueStateType.ICheckRogueMiracleCreation,
			Value = _icheckroguemiraclecreation
		};
	}

	public ICheckRogueTalentT AsICheckRogueTalent()
	{
		return As<ICheckRogueTalentT>();
	}

	public static TRogueStateTypeUnion FromICheckRogueTalent(ICheckRogueTalentT _icheckroguetalent)
	{
		return new TRogueStateTypeUnion
		{
			Type = TRogueStateType.ICheckRogueTalent,
			Value = _icheckroguetalent
		};
	}

	public static int Pack(FlatBufferBuilder builder, TRogueStateTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TRogueStateType.ICheckRogueMiracleCreation => ICheckRogueMiracleCreation.Pack(builder, _o.AsICheckRogueMiracleCreation()).Value, 
			TRogueStateType.ICheckRogueTalent => ICheckRogueTalent.Pack(builder, _o.AsICheckRogueTalent()).Value, 
			_ => 0, 
		};
	}
}
