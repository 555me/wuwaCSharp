using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelRoleIntroductionConfigBase_UnionUnion
{
	public IVisualNovelRoleIntroductionConfigBase_Union Type { get; set; }

	public object Value { get; set; }

	public IVisualNovelRoleIntroductionConfigBase_UnionUnion()
	{
		Type = IVisualNovelRoleIntroductionConfigBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IVisualNovelRoleIntroductionConfigBaseT AsIVisualNovelRoleIntroductionConfigBase()
	{
		return As<IVisualNovelRoleIntroductionConfigBaseT>();
	}

	public static IVisualNovelRoleIntroductionConfigBase_UnionUnion FromIVisualNovelRoleIntroductionConfigBase(IVisualNovelRoleIntroductionConfigBaseT _ivisualnovelroleintroductionconfigbase)
	{
		return new IVisualNovelRoleIntroductionConfigBase_UnionUnion
		{
			Type = IVisualNovelRoleIntroductionConfigBase_Union.IVisualNovelRoleIntroductionConfigBase,
			Value = _ivisualnovelroleintroductionconfigbase
		};
	}

	public IVisualNovelRoleIntroductionSolarSchoolT AsIVisualNovelRoleIntroductionSolarSchool()
	{
		return As<IVisualNovelRoleIntroductionSolarSchoolT>();
	}

	public static IVisualNovelRoleIntroductionConfigBase_UnionUnion FromIVisualNovelRoleIntroductionSolarSchool(IVisualNovelRoleIntroductionSolarSchoolT _ivisualnovelroleintroductionsolarschool)
	{
		return new IVisualNovelRoleIntroductionConfigBase_UnionUnion
		{
			Type = IVisualNovelRoleIntroductionConfigBase_Union.IVisualNovelRoleIntroductionSolarSchool,
			Value = _ivisualnovelroleintroductionsolarschool
		};
	}

	public static int Pack(FlatBufferBuilder builder, IVisualNovelRoleIntroductionConfigBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IVisualNovelRoleIntroductionConfigBase_Union.IVisualNovelRoleIntroductionConfigBase => IVisualNovelRoleIntroductionConfigBase.Pack(builder, _o.AsIVisualNovelRoleIntroductionConfigBase()).Value, 
			IVisualNovelRoleIntroductionConfigBase_Union.IVisualNovelRoleIntroductionSolarSchool => IVisualNovelRoleIntroductionSolarSchool.Pack(builder, _o.AsIVisualNovelRoleIntroductionSolarSchool()).Value, 
			_ => 0, 
		};
	}
}
