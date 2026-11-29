using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IItemGetUiConfigBase_UnionUnion
{
	public IItemGetUiConfigBase_Union Type { get; set; }

	public object Value { get; set; }

	public IItemGetUiConfigBase_UnionUnion()
	{
		Type = IItemGetUiConfigBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IItemGetUiConfigBaseT AsIItemGetUiConfigBase()
	{
		return As<IItemGetUiConfigBaseT>();
	}

	public static IItemGetUiConfigBase_UnionUnion FromIItemGetUiConfigBase(IItemGetUiConfigBaseT _iitemgetuiconfigbase)
	{
		return new IItemGetUiConfigBase_UnionUnion
		{
			Type = IItemGetUiConfigBase_Union.IItemGetUiConfigBase,
			Value = _iitemgetuiconfigbase
		};
	}

	public IItemGetUiConfigSpecialQuestT AsIItemGetUiConfigSpecialQuest()
	{
		return As<IItemGetUiConfigSpecialQuestT>();
	}

	public static IItemGetUiConfigBase_UnionUnion FromIItemGetUiConfigSpecialQuest(IItemGetUiConfigSpecialQuestT _iitemgetuiconfigspecialquest)
	{
		return new IItemGetUiConfigBase_UnionUnion
		{
			Type = IItemGetUiConfigBase_Union.IItemGetUiConfigSpecialQuest,
			Value = _iitemgetuiconfigspecialquest
		};
	}

	public static int Pack(FlatBufferBuilder builder, IItemGetUiConfigBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IItemGetUiConfigBase_Union.IItemGetUiConfigBase => IItemGetUiConfigBase.Pack(builder, _o.AsIItemGetUiConfigBase()).Value, 
			IItemGetUiConfigBase_Union.IItemGetUiConfigSpecialQuest => IItemGetUiConfigSpecialQuest.Pack(builder, _o.AsIItemGetUiConfigSpecialQuest()).Value, 
			_ => 0, 
		};
	}
}
