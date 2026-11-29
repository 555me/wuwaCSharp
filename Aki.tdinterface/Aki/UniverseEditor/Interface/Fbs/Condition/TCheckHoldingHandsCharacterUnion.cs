using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class TCheckHoldingHandsCharacterUnion
{
	public TCheckHoldingHandsCharacter Type { get; set; }

	public object Value { get; set; }

	public TCheckHoldingHandsCharacterUnion()
	{
		Type = TCheckHoldingHandsCharacter.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICheckIsEntityHoldingHandsT AsICheckIsEntityHoldingHands()
	{
		return As<ICheckIsEntityHoldingHandsT>();
	}

	public static TCheckHoldingHandsCharacterUnion FromICheckIsEntityHoldingHands(ICheckIsEntityHoldingHandsT _icheckisentityholdinghands)
	{
		return new TCheckHoldingHandsCharacterUnion
		{
			Type = TCheckHoldingHandsCharacter.ICheckIsEntityHoldingHands,
			Value = _icheckisentityholdinghands
		};
	}

	public ICheckIsPlayerHoldingHandsT AsICheckIsPlayerHoldingHands()
	{
		return As<ICheckIsPlayerHoldingHandsT>();
	}

	public static TCheckHoldingHandsCharacterUnion FromICheckIsPlayerHoldingHands(ICheckIsPlayerHoldingHandsT _icheckisplayerholdinghands)
	{
		return new TCheckHoldingHandsCharacterUnion
		{
			Type = TCheckHoldingHandsCharacter.ICheckIsPlayerHoldingHands,
			Value = _icheckisplayerholdinghands
		};
	}

	public static int Pack(FlatBufferBuilder builder, TCheckHoldingHandsCharacterUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TCheckHoldingHandsCharacter.ICheckIsEntityHoldingHands => ICheckIsEntityHoldingHands.Pack(builder, _o.AsICheckIsEntityHoldingHands()).Value, 
			TCheckHoldingHandsCharacter.ICheckIsPlayerHoldingHands => ICheckIsPlayerHoldingHands.Pack(builder, _o.AsICheckIsPlayerHoldingHands()).Value, 
			_ => 0, 
		};
	}
}
