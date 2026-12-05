using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TCheckTrapDefenseEventUnion
{
	public TCheckTrapDefenseEvent Type { get; set; }

	public object Value { get; set; }

	public TCheckTrapDefenseEventUnion()
	{
		Type = TCheckTrapDefenseEvent.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICheckTrapDefenseBdBuffQualityUpT AsICheckTrapDefenseBdBuffQualityUp()
	{
		return As<ICheckTrapDefenseBdBuffQualityUpT>();
	}

	public static TCheckTrapDefenseEventUnion FromICheckTrapDefenseBdBuffQualityUp(ICheckTrapDefenseBdBuffQualityUpT _ichecktrapdefensebdbuffqualityup)
	{
		return new TCheckTrapDefenseEventUnion
		{
			Type = TCheckTrapDefenseEvent.ICheckTrapDefenseBdBuffQualityUp,
			Value = _ichecktrapdefensebdbuffqualityup
		};
	}

	public ICheckTrapDefenseEventMonsterKilledT AsICheckTrapDefenseEventMonsterKilled()
	{
		return As<ICheckTrapDefenseEventMonsterKilledT>();
	}

	public static TCheckTrapDefenseEventUnion FromICheckTrapDefenseEventMonsterKilled(ICheckTrapDefenseEventMonsterKilledT _ichecktrapdefenseeventmonsterkilled)
	{
		return new TCheckTrapDefenseEventUnion
		{
			Type = TCheckTrapDefenseEvent.ICheckTrapDefenseEventMonsterKilled,
			Value = _ichecktrapdefenseeventmonsterkilled
		};
	}

	public static int Pack(FlatBufferBuilder builder, TCheckTrapDefenseEventUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TCheckTrapDefenseEvent.ICheckTrapDefenseBdBuffQualityUp => ICheckTrapDefenseBdBuffQualityUp.Pack(builder, _o.AsICheckTrapDefenseBdBuffQualityUp()).Value, 
			TCheckTrapDefenseEvent.ICheckTrapDefenseEventMonsterKilled => ICheckTrapDefenseEventMonsterKilled.Pack(builder, _o.AsICheckTrapDefenseEventMonsterKilled()).Value, 
			_ => 0, 
		};
	}
}
