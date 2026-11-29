using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TEntityMatchUnion
{
	public TEntityMatch Type { get; set; }

	public object Value { get; set; }

	public TEntityMatchUnion()
	{
		Type = TEntityMatch.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IEntityMatchAllCharacterT AsIEntityMatchAllCharacter()
	{
		return As<IEntityMatchAllCharacterT>();
	}

	public static TEntityMatchUnion FromIEntityMatchAllCharacter(IEntityMatchAllCharacterT _ientitymatchallcharacter)
	{
		return new TEntityMatchUnion
		{
			Type = TEntityMatch.IEntityMatchAllCharacter,
			Value = _ientitymatchallcharacter
		};
	}

	public IEntityMatchDynamicT AsIEntityMatchDynamic()
	{
		return As<IEntityMatchDynamicT>();
	}

	public static TEntityMatchUnion FromIEntityMatchDynamic(IEntityMatchDynamicT _ientitymatchdynamic)
	{
		return new TEntityMatchUnion
		{
			Type = TEntityMatch.IEntityMatchDynamic,
			Value = _ientitymatchdynamic
		};
	}

	public IEntityMatchPlayerT AsIEntityMatchPlayer()
	{
		return As<IEntityMatchPlayerT>();
	}

	public static TEntityMatchUnion FromIEntityMatchPlayer(IEntityMatchPlayerT _ientitymatchplayer)
	{
		return new TEntityMatchUnion
		{
			Type = TEntityMatch.IEntityMatchPlayer,
			Value = _ientitymatchplayer
		};
	}

	public IEntityMatchSpecificBpT AsIEntityMatchSpecificBp()
	{
		return As<IEntityMatchSpecificBpT>();
	}

	public static TEntityMatchUnion FromIEntityMatchSpecificBp(IEntityMatchSpecificBpT _ientitymatchspecificbp)
	{
		return new TEntityMatchUnion
		{
			Type = TEntityMatch.IEntityMatchSpecificBp,
			Value = _ientitymatchspecificbp
		};
	}

	public static int Pack(FlatBufferBuilder builder, TEntityMatchUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TEntityMatch.IEntityMatchAllCharacter => IEntityMatchAllCharacter.Pack(builder, _o.AsIEntityMatchAllCharacter()).Value, 
			TEntityMatch.IEntityMatchDynamic => IEntityMatchDynamic.Pack(builder, _o.AsIEntityMatchDynamic()).Value, 
			TEntityMatch.IEntityMatchPlayer => IEntityMatchPlayer.Pack(builder, _o.AsIEntityMatchPlayer()).Value, 
			TEntityMatch.IEntityMatchSpecificBp => IEntityMatchSpecificBp.Pack(builder, _o.AsIEntityMatchSpecificBp()).Value, 
			_ => 0, 
		};
	}
}
