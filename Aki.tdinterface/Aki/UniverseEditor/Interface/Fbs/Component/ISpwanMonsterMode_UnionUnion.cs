using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISpwanMonsterMode_UnionUnion
{
	public ISpwanMonsterMode_Union Type { get; set; }

	public object Value { get; set; }

	public ISpwanMonsterMode_UnionUnion()
	{
		Type = ISpwanMonsterMode_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISpwanMonsterModeT AsISpwanMonsterMode()
	{
		return As<ISpwanMonsterModeT>();
	}

	public static ISpwanMonsterMode_UnionUnion FromISpwanMonsterMode(ISpwanMonsterModeT _ispwanmonstermode)
	{
		return new ISpwanMonsterMode_UnionUnion
		{
			Type = ISpwanMonsterMode_Union.ISpwanMonsterMode,
			Value = _ispwanmonstermode
		};
	}

	public ISpawnMonsterConstraintAnnularSectorT AsISpawnMonsterConstraintAnnularSector()
	{
		return As<ISpawnMonsterConstraintAnnularSectorT>();
	}

	public static ISpwanMonsterMode_UnionUnion FromISpawnMonsterConstraintAnnularSector(ISpawnMonsterConstraintAnnularSectorT _ispawnmonsterconstraintannularsector)
	{
		return new ISpwanMonsterMode_UnionUnion
		{
			Type = ISpwanMonsterMode_Union.ISpawnMonsterConstraintAnnularSector,
			Value = _ispawnmonsterconstraintannularsector
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISpwanMonsterMode_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISpwanMonsterMode_Union.ISpwanMonsterMode => ISpwanMonsterMode.Pack(builder, _o.AsISpwanMonsterMode()).Value, 
			ISpwanMonsterMode_Union.ISpawnMonsterConstraintAnnularSector => ISpawnMonsterConstraintAnnularSector.Pack(builder, _o.AsISpawnMonsterConstraintAnnularSector()).Value, 
			_ => 0, 
		};
	}
}
