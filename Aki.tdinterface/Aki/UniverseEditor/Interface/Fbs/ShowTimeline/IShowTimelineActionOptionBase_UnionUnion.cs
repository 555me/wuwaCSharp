using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public class IShowTimelineActionOptionBase_UnionUnion
{
	public IShowTimelineActionOptionBase_Union Type { get; set; }

	public object Value { get; set; }

	public IShowTimelineActionOptionBase_UnionUnion()
	{
		Type = IShowTimelineActionOptionBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IShowTimelineActionOptionBaseT AsIShowTimelineActionOptionBase()
	{
		return As<IShowTimelineActionOptionBaseT>();
	}

	public static IShowTimelineActionOptionBase_UnionUnion FromIShowTimelineActionOptionBase(IShowTimelineActionOptionBaseT _ishowtimelineactionoptionbase)
	{
		return new IShowTimelineActionOptionBase_UnionUnion
		{
			Type = IShowTimelineActionOptionBase_Union.IShowTimelineActionOptionBase,
			Value = _ishowtimelineactionoptionbase
		};
	}

	public IShowTimelineCastSkillT AsIShowTimelineCastSkill()
	{
		return As<IShowTimelineCastSkillT>();
	}

	public static IShowTimelineActionOptionBase_UnionUnion FromIShowTimelineCastSkill(IShowTimelineCastSkillT _ishowtimelinecastskill)
	{
		return new IShowTimelineActionOptionBase_UnionUnion
		{
			Type = IShowTimelineActionOptionBase_Union.IShowTimelineCastSkill,
			Value = _ishowtimelinecastskill
		};
	}

	public IShowTimelineJumpT AsIShowTimelineJump()
	{
		return As<IShowTimelineJumpT>();
	}

	public static IShowTimelineActionOptionBase_UnionUnion FromIShowTimelineJump(IShowTimelineJumpT _ishowtimelinejump)
	{
		return new IShowTimelineActionOptionBase_UnionUnion
		{
			Type = IShowTimelineActionOptionBase_Union.IShowTimelineJump,
			Value = _ishowtimelinejump
		};
	}

	public IShowTimelineSwitchRoleT AsIShowTimelineSwitchRole()
	{
		return As<IShowTimelineSwitchRoleT>();
	}

	public static IShowTimelineActionOptionBase_UnionUnion FromIShowTimelineSwitchRole(IShowTimelineSwitchRoleT _ishowtimelineswitchrole)
	{
		return new IShowTimelineActionOptionBase_UnionUnion
		{
			Type = IShowTimelineActionOptionBase_Union.IShowTimelineSwitchRole,
			Value = _ishowtimelineswitchrole
		};
	}

	public static int Pack(FlatBufferBuilder builder, IShowTimelineActionOptionBase_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IShowTimelineActionOptionBase_Union.IShowTimelineActionOptionBase => IShowTimelineActionOptionBase.Pack(builder, _o.AsIShowTimelineActionOptionBase()).Value, 
			IShowTimelineActionOptionBase_Union.IShowTimelineCastSkill => IShowTimelineCastSkill.Pack(builder, _o.AsIShowTimelineCastSkill()).Value, 
			IShowTimelineActionOptionBase_Union.IShowTimelineJump => IShowTimelineJump.Pack(builder, _o.AsIShowTimelineJump()).Value, 
			IShowTimelineActionOptionBase_Union.IShowTimelineSwitchRole => IShowTimelineSwitchRole.Pack(builder, _o.AsIShowTimelineSwitchRole()).Value, 
			_ => 0, 
		};
	}
}
