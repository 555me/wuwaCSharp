using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TGroupAiOptionUnion
{
	public TGroupAiOption Type { get; set; }

	public object Value { get; set; }

	public TGroupAiOptionUnion()
	{
		Type = TGroupAiOption.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IGroupAiModeDefaultT AsIGroupAiModeDefault()
	{
		return As<IGroupAiModeDefaultT>();
	}

	public static TGroupAiOptionUnion FromIGroupAiModeDefault(IGroupAiModeDefaultT _igroupaimodedefault)
	{
		return new TGroupAiOptionUnion
		{
			Type = TGroupAiOption.IGroupAiModeDefault,
			Value = _igroupaimodedefault
		};
	}

	public IGroupAiMonsterEcologyT AsIGroupAiMonsterEcology()
	{
		return As<IGroupAiMonsterEcologyT>();
	}

	public static TGroupAiOptionUnion FromIGroupAiMonsterEcology(IGroupAiMonsterEcologyT _igroupaimonsterecology)
	{
		return new TGroupAiOptionUnion
		{
			Type = TGroupAiOption.IGroupAiMonsterEcology,
			Value = _igroupaimonsterecology
		};
	}

	public IGroupAiPatrolT AsIGroupAiPatrol()
	{
		return As<IGroupAiPatrolT>();
	}

	public static TGroupAiOptionUnion FromIGroupAiPatrol(IGroupAiPatrolT _igroupaipatrol)
	{
		return new TGroupAiOptionUnion
		{
			Type = TGroupAiOption.IGroupAiPatrol,
			Value = _igroupaipatrol
		};
	}

	public static int Pack(FlatBufferBuilder builder, TGroupAiOptionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TGroupAiOption.IGroupAiModeDefault => IGroupAiModeDefault.Pack(builder, _o.AsIGroupAiModeDefault()).Value, 
			TGroupAiOption.IGroupAiMonsterEcology => IGroupAiMonsterEcology.Pack(builder, _o.AsIGroupAiMonsterEcology()).Value, 
			TGroupAiOption.IGroupAiPatrol => IGroupAiPatrol.Pack(builder, _o.AsIGroupAiPatrol()).Value, 
			_ => 0, 
		};
	}
}
