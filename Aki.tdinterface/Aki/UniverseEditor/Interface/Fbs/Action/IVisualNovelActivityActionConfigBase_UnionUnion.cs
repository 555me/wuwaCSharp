using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelActivityActionConfigBase_UnionUnion
{
	public IVisualNovelActivityActionConfigBase_Union Type { get; set; }

	public object Value { get; set; }

	public IVisualNovelActivityActionConfigBase_UnionUnion()
	{
		Type = IVisualNovelActivityActionConfigBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IVisualNovelActivityActionConfigBaseT AsIVisualNovelActivityActionConfigBase()
	{
		return As<IVisualNovelActivityActionConfigBaseT>();
	}

	public static IVisualNovelActivityActionConfigBase_UnionUnion FromIVisualNovelActivityActionConfigBase(IVisualNovelActivityActionConfigBaseT _ivisualnovelactivityactionconfigbase)
	{
		return new IVisualNovelActivityActionConfigBase_UnionUnion
		{
			Type = IVisualNovelActivityActionConfigBase_Union.IVisualNovelActivityActionConfigBase,
			Value = _ivisualnovelactivityactionconfigbase
		};
	}

	public IVisualNovelActivityActionSolarSchoolT AsIVisualNovelActivityActionSolarSchool()
	{
		return As<IVisualNovelActivityActionSolarSchoolT>();
	}

	public static IVisualNovelActivityActionConfigBase_UnionUnion FromIVisualNovelActivityActionSolarSchool(IVisualNovelActivityActionSolarSchoolT _ivisualnovelactivityactionsolarschool)
	{
		return new IVisualNovelActivityActionConfigBase_UnionUnion
		{
			Type = IVisualNovelActivityActionConfigBase_Union.IVisualNovelActivityActionSolarSchool,
			Value = _ivisualnovelactivityactionsolarschool
		};
	}

	public static int Pack(FlatBufferBuilder builder, IVisualNovelActivityActionConfigBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IVisualNovelActivityActionConfigBase_Union.IVisualNovelActivityActionConfigBase => IVisualNovelActivityActionConfigBase.Pack(builder, _o.AsIVisualNovelActivityActionConfigBase()).Value, 
			IVisualNovelActivityActionConfigBase_Union.IVisualNovelActivityActionSolarSchool => IVisualNovelActivityActionSolarSchool.Pack(builder, _o.AsIVisualNovelActivityActionSolarSchool()).Value, 
			_ => 0, 
		};
	}
}
