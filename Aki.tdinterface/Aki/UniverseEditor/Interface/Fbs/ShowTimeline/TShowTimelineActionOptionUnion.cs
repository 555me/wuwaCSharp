using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public class TShowTimelineActionOptionUnion
{
	public TShowTimelineActionOption Type { get; set; }

	public object Value { get; set; }

	public TShowTimelineActionOptionUnion()
	{
		Type = TShowTimelineActionOption.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IShowTimelineCastSkillT AsIShowTimelineCastSkill()
	{
		return As<IShowTimelineCastSkillT>();
	}

	public static TShowTimelineActionOptionUnion FromIShowTimelineCastSkill(IShowTimelineCastSkillT _ishowtimelinecastskill)
	{
		return new TShowTimelineActionOptionUnion
		{
			Type = TShowTimelineActionOption.IShowTimelineCastSkill,
			Value = _ishowtimelinecastskill
		};
	}

	public IShowTimelineJumpT AsIShowTimelineJump()
	{
		return As<IShowTimelineJumpT>();
	}

	public static TShowTimelineActionOptionUnion FromIShowTimelineJump(IShowTimelineJumpT _ishowtimelinejump)
	{
		return new TShowTimelineActionOptionUnion
		{
			Type = TShowTimelineActionOption.IShowTimelineJump,
			Value = _ishowtimelinejump
		};
	}

	public IShowTimelineSwitchRoleT AsIShowTimelineSwitchRole()
	{
		return As<IShowTimelineSwitchRoleT>();
	}

	public static TShowTimelineActionOptionUnion FromIShowTimelineSwitchRole(IShowTimelineSwitchRoleT _ishowtimelineswitchrole)
	{
		return new TShowTimelineActionOptionUnion
		{
			Type = TShowTimelineActionOption.IShowTimelineSwitchRole,
			Value = _ishowtimelineswitchrole
		};
	}

	public static int Pack(FlatBufferBuilder builder, TShowTimelineActionOptionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TShowTimelineActionOption.IShowTimelineCastSkill => IShowTimelineCastSkill.Pack(builder, _o.AsIShowTimelineCastSkill()).Value, 
			TShowTimelineActionOption.IShowTimelineJump => IShowTimelineJump.Pack(builder, _o.AsIShowTimelineJump()).Value, 
			TShowTimelineActionOption.IShowTimelineSwitchRole => IShowTimelineSwitchRole.Pack(builder, _o.AsIShowTimelineSwitchRole()).Value, 
			_ => 0, 
		};
	}
}
