using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Match;

public class TMatchRoleOptionUnion
{
	public TMatchRoleOption Type { get; set; }

	public object Value { get; set; }

	public TMatchRoleOptionUnion()
	{
		Type = TMatchRoleOption.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IMatchAssistCharacterRoleT AsIMatchAssistCharacterRole()
	{
		return As<IMatchAssistCharacterRoleT>();
	}

	public static TMatchRoleOptionUnion FromIMatchAssistCharacterRole(IMatchAssistCharacterRoleT _imatchassistcharacterrole)
	{
		return new TMatchRoleOptionUnion
		{
			Type = TMatchRoleOption.IMatchAssistCharacterRole,
			Value = _imatchassistcharacterrole
		};
	}

	public IMatchPhantomRoleT AsIMatchPhantomRole()
	{
		return As<IMatchPhantomRoleT>();
	}

	public static TMatchRoleOptionUnion FromIMatchPhantomRole(IMatchPhantomRoleT _imatchphantomrole)
	{
		return new TMatchRoleOptionUnion
		{
			Type = TMatchRoleOption.IMatchPhantomRole,
			Value = _imatchphantomrole
		};
	}

	public IMatchPlayerRoleT AsIMatchPlayerRole()
	{
		return As<IMatchPlayerRoleT>();
	}

	public static TMatchRoleOptionUnion FromIMatchPlayerRole(IMatchPlayerRoleT _imatchplayerrole)
	{
		return new TMatchRoleOptionUnion
		{
			Type = TMatchRoleOption.IMatchPlayerRole,
			Value = _imatchplayerrole
		};
	}

	public static int Pack(FlatBufferBuilder builder, TMatchRoleOptionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TMatchRoleOption.IMatchAssistCharacterRole => IMatchAssistCharacterRole.Pack(builder, _o.AsIMatchAssistCharacterRole()).Value, 
			TMatchRoleOption.IMatchPhantomRole => IMatchPhantomRole.Pack(builder, _o.AsIMatchPhantomRole()).Value, 
			TMatchRoleOption.IMatchPlayerRole => IMatchPlayerRole.Pack(builder, _o.AsIMatchPlayerRole()).Value, 
			_ => 0, 
		};
	}
}
