using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ISkillUseType_UnionUnion
{
	public ISkillUseType_Union Type { get; set; }

	public object Value { get; set; }

	public ISkillUseType_UnionUnion()
	{
		Type = ISkillUseType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISkillUseTypeT AsISkillUseType()
	{
		return As<ISkillUseTypeT>();
	}

	public static ISkillUseType_UnionUnion FromISkillUseType(ISkillUseTypeT _iskillusetype)
	{
		return new ISkillUseType_UnionUnion
		{
			Type = ISkillUseType_Union.ISkillUseType,
			Value = _iskillusetype
		};
	}

	public ISkillUseTypeRoleSkillT AsISkillUseTypeRoleSkill()
	{
		return As<ISkillUseTypeRoleSkillT>();
	}

	public static ISkillUseType_UnionUnion FromISkillUseTypeRoleSkill(ISkillUseTypeRoleSkillT _iskillusetyperoleskill)
	{
		return new ISkillUseType_UnionUnion
		{
			Type = ISkillUseType_Union.ISkillUseTypeRoleSkill,
			Value = _iskillusetyperoleskill
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISkillUseType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISkillUseType_Union.ISkillUseType => ISkillUseType.Pack(builder, _o.AsISkillUseType()).Value, 
			ISkillUseType_Union.ISkillUseTypeRoleSkill => ISkillUseTypeRoleSkill.Pack(builder, _o.AsISkillUseTypeRoleSkill()).Value, 
			_ => 0, 
		};
	}
}
