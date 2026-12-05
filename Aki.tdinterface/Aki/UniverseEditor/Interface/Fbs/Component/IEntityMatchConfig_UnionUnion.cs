using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityMatchConfig_UnionUnion
{
	public IEntityMatchConfig_Union Type { get; set; }

	public object Value { get; set; }

	public IEntityMatchConfig_UnionUnion()
	{
		Type = IEntityMatchConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IEntityMatchConfigT AsIEntityMatchConfig()
	{
		return As<IEntityMatchConfigT>();
	}

	public static IEntityMatchConfig_UnionUnion FromIEntityMatchConfig(IEntityMatchConfigT _ientitymatchconfig)
	{
		return new IEntityMatchConfig_UnionUnion
		{
			Type = IEntityMatchConfig_Union.IEntityMatchConfig,
			Value = _ientitymatchconfig
		};
	}

	public IEntityMatchAllCharacterT AsIEntityMatchAllCharacter()
	{
		return As<IEntityMatchAllCharacterT>();
	}

	public static IEntityMatchConfig_UnionUnion FromIEntityMatchAllCharacter(IEntityMatchAllCharacterT _ientitymatchallcharacter)
	{
		return new IEntityMatchConfig_UnionUnion
		{
			Type = IEntityMatchConfig_Union.IEntityMatchAllCharacter,
			Value = _ientitymatchallcharacter
		};
	}

	public IEntityMatchPlayerT AsIEntityMatchPlayer()
	{
		return As<IEntityMatchPlayerT>();
	}

	public static IEntityMatchConfig_UnionUnion FromIEntityMatchPlayer(IEntityMatchPlayerT _ientitymatchplayer)
	{
		return new IEntityMatchConfig_UnionUnion
		{
			Type = IEntityMatchConfig_Union.IEntityMatchPlayer,
			Value = _ientitymatchplayer
		};
	}

	public IEntityMatchDynamicT AsIEntityMatchDynamic()
	{
		return As<IEntityMatchDynamicT>();
	}

	public static IEntityMatchConfig_UnionUnion FromIEntityMatchDynamic(IEntityMatchDynamicT _ientitymatchdynamic)
	{
		return new IEntityMatchConfig_UnionUnion
		{
			Type = IEntityMatchConfig_Union.IEntityMatchDynamic,
			Value = _ientitymatchdynamic
		};
	}

	public IEntityMatchSpecificBpT AsIEntityMatchSpecificBp()
	{
		return As<IEntityMatchSpecificBpT>();
	}

	public static IEntityMatchConfig_UnionUnion FromIEntityMatchSpecificBp(IEntityMatchSpecificBpT _ientitymatchspecificbp)
	{
		return new IEntityMatchConfig_UnionUnion
		{
			Type = IEntityMatchConfig_Union.IEntityMatchSpecificBp,
			Value = _ientitymatchspecificbp
		};
	}

	public static int Pack(FlatBufferBuilder builder, IEntityMatchConfig_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IEntityMatchConfig_Union.IEntityMatchConfig => IEntityMatchConfig.Pack(builder, _o.AsIEntityMatchConfig()).Value, 
			IEntityMatchConfig_Union.IEntityMatchAllCharacter => IEntityMatchAllCharacter.Pack(builder, _o.AsIEntityMatchAllCharacter()).Value, 
			IEntityMatchConfig_Union.IEntityMatchPlayer => IEntityMatchPlayer.Pack(builder, _o.AsIEntityMatchPlayer()).Value, 
			IEntityMatchConfig_Union.IEntityMatchDynamic => IEntityMatchDynamic.Pack(builder, _o.AsIEntityMatchDynamic()).Value, 
			IEntityMatchConfig_Union.IEntityMatchSpecificBp => IEntityMatchSpecificBp.Pack(builder, _o.AsIEntityMatchSpecificBp()).Value, 
			_ => 0, 
		};
	}
}
