using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISpawnMonsterPreConditonType_UnionUnion
{
	public ISpawnMonsterPreConditonType_Union Type { get; set; }

	public object Value { get; set; }

	public ISpawnMonsterPreConditonType_UnionUnion()
	{
		Type = ISpawnMonsterPreConditonType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISpawnMonsterPreConditonTypeT AsISpawnMonsterPreConditonType()
	{
		return As<ISpawnMonsterPreConditonTypeT>();
	}

	public static ISpawnMonsterPreConditonType_UnionUnion FromISpawnMonsterPreConditonType(ISpawnMonsterPreConditonTypeT _ispawnmonsterpreconditontype)
	{
		return new ISpawnMonsterPreConditonType_UnionUnion
		{
			Type = ISpawnMonsterPreConditonType_Union.ISpawnMonsterPreConditonType,
			Value = _ispawnmonsterpreconditontype
		};
	}

	public ISpawnMonsterPreDependOnPrecedingT AsISpawnMonsterPreDependOnPreceding()
	{
		return As<ISpawnMonsterPreDependOnPrecedingT>();
	}

	public static ISpawnMonsterPreConditonType_UnionUnion FromISpawnMonsterPreDependOnPreceding(ISpawnMonsterPreDependOnPrecedingT _ispawnmonsterpredependonpreceding)
	{
		return new ISpawnMonsterPreConditonType_UnionUnion
		{
			Type = ISpawnMonsterPreConditonType_Union.ISpawnMonsterPreDependOnPreceding,
			Value = _ispawnmonsterpredependonpreceding
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISpawnMonsterPreConditonType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISpawnMonsterPreConditonType_Union.ISpawnMonsterPreConditonType => ISpawnMonsterPreConditonType.Pack(builder, _o.AsISpawnMonsterPreConditonType()).Value, 
			ISpawnMonsterPreConditonType_Union.ISpawnMonsterPreDependOnPreceding => ISpawnMonsterPreDependOnPreceding.Pack(builder, _o.AsISpawnMonsterPreDependOnPreceding()).Value, 
			_ => 0, 
		};
	}
}
