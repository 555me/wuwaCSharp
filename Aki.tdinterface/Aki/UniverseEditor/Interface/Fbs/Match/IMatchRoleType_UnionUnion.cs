using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Match;

public class IMatchRoleType_UnionUnion
{
	public IMatchRoleType_Union Type { get; set; }

	public object Value { get; set; }

	public IMatchRoleType_UnionUnion()
	{
		Type = IMatchRoleType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IMatchRoleTypeT AsIMatchRoleType()
	{
		return As<IMatchRoleTypeT>();
	}

	public static IMatchRoleType_UnionUnion FromIMatchRoleType(IMatchRoleTypeT _imatchroletype)
	{
		return new IMatchRoleType_UnionUnion
		{
			Type = IMatchRoleType_Union.IMatchRoleType,
			Value = _imatchroletype
		};
	}

	public IMatchPlayerRoleT AsIMatchPlayerRole()
	{
		return As<IMatchPlayerRoleT>();
	}

	public static IMatchRoleType_UnionUnion FromIMatchPlayerRole(IMatchPlayerRoleT _imatchplayerrole)
	{
		return new IMatchRoleType_UnionUnion
		{
			Type = IMatchRoleType_Union.IMatchPlayerRole,
			Value = _imatchplayerrole
		};
	}

	public IMatchPhantomRoleT AsIMatchPhantomRole()
	{
		return As<IMatchPhantomRoleT>();
	}

	public static IMatchRoleType_UnionUnion FromIMatchPhantomRole(IMatchPhantomRoleT _imatchphantomrole)
	{
		return new IMatchRoleType_UnionUnion
		{
			Type = IMatchRoleType_Union.IMatchPhantomRole,
			Value = _imatchphantomrole
		};
	}

	public IMatchAssistCharacterRoleT AsIMatchAssistCharacterRole()
	{
		return As<IMatchAssistCharacterRoleT>();
	}

	public static IMatchRoleType_UnionUnion FromIMatchAssistCharacterRole(IMatchAssistCharacterRoleT _imatchassistcharacterrole)
	{
		return new IMatchRoleType_UnionUnion
		{
			Type = IMatchRoleType_Union.IMatchAssistCharacterRole,
			Value = _imatchassistcharacterrole
		};
	}

	public static int Pack(FlatBufferBuilder builder, IMatchRoleType_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IMatchRoleType_Union.IMatchRoleType => IMatchRoleType.Pack(builder, _o.AsIMatchRoleType()).Value, 
			IMatchRoleType_Union.IMatchPlayerRole => IMatchPlayerRole.Pack(builder, _o.AsIMatchPlayerRole()).Value, 
			IMatchRoleType_Union.IMatchPhantomRole => IMatchPhantomRole.Pack(builder, _o.AsIMatchPhantomRole()).Value, 
			IMatchRoleType_Union.IMatchAssistCharacterRole => IMatchAssistCharacterRole.Pack(builder, _o.AsIMatchAssistCharacterRole()).Value, 
			_ => 0, 
		};
	}
}
