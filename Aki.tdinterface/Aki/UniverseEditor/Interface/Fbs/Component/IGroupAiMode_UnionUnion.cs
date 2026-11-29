using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IGroupAiMode_UnionUnion
{
	public IGroupAiMode_Union Type { get; set; }

	public object Value { get; set; }

	public IGroupAiMode_UnionUnion()
	{
		Type = IGroupAiMode_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IGroupAiModeT AsIGroupAiMode()
	{
		return As<IGroupAiModeT>();
	}

	public static IGroupAiMode_UnionUnion FromIGroupAiMode(IGroupAiModeT _igroupaimode)
	{
		return new IGroupAiMode_UnionUnion
		{
			Type = IGroupAiMode_Union.IGroupAiMode,
			Value = _igroupaimode
		};
	}

	public IGroupAiModeDefaultT AsIGroupAiModeDefault()
	{
		return As<IGroupAiModeDefaultT>();
	}

	public static IGroupAiMode_UnionUnion FromIGroupAiModeDefault(IGroupAiModeDefaultT _igroupaimodedefault)
	{
		return new IGroupAiMode_UnionUnion
		{
			Type = IGroupAiMode_Union.IGroupAiModeDefault,
			Value = _igroupaimodedefault
		};
	}

	public IGroupAiPatrolT AsIGroupAiPatrol()
	{
		return As<IGroupAiPatrolT>();
	}

	public static IGroupAiMode_UnionUnion FromIGroupAiPatrol(IGroupAiPatrolT _igroupaipatrol)
	{
		return new IGroupAiMode_UnionUnion
		{
			Type = IGroupAiMode_Union.IGroupAiPatrol,
			Value = _igroupaipatrol
		};
	}

	public IGroupAiMonsterEcologyT AsIGroupAiMonsterEcology()
	{
		return As<IGroupAiMonsterEcologyT>();
	}

	public static IGroupAiMode_UnionUnion FromIGroupAiMonsterEcology(IGroupAiMonsterEcologyT _igroupaimonsterecology)
	{
		return new IGroupAiMode_UnionUnion
		{
			Type = IGroupAiMode_Union.IGroupAiMonsterEcology,
			Value = _igroupaimonsterecology
		};
	}

	public static int Pack(FlatBufferBuilder builder, IGroupAiMode_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IGroupAiMode_Union.IGroupAiMode => IGroupAiMode.Pack(builder, _o.AsIGroupAiMode()).Value, 
			IGroupAiMode_Union.IGroupAiModeDefault => IGroupAiModeDefault.Pack(builder, _o.AsIGroupAiModeDefault()).Value, 
			IGroupAiMode_Union.IGroupAiPatrol => IGroupAiPatrol.Pack(builder, _o.AsIGroupAiPatrol()).Value, 
			IGroupAiMode_Union.IGroupAiMonsterEcology => IGroupAiMonsterEcology.Pack(builder, _o.AsIGroupAiMonsterEcology()).Value, 
			_ => 0, 
		};
	}
}
