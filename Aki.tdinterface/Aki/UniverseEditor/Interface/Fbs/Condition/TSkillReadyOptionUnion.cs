using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class TSkillReadyOptionUnion
{
	public TSkillReadyOption Type { get; set; }

	public object Value { get; set; }

	public TSkillReadyOptionUnion()
	{
		Type = TSkillReadyOption.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IESkillReadyT AsIESkillReady()
	{
		return As<IESkillReadyT>();
	}

	public static TSkillReadyOptionUnion FromIESkillReady(IESkillReadyT _ieskillready)
	{
		return new TSkillReadyOptionUnion
		{
			Type = TSkillReadyOption.IESkillReady,
			Value = _ieskillready
		};
	}

	public IUltimateSkillReadyT AsIUltimateSkillReady()
	{
		return As<IUltimateSkillReadyT>();
	}

	public static TSkillReadyOptionUnion FromIUltimateSkillReady(IUltimateSkillReadyT _iultimateskillready)
	{
		return new TSkillReadyOptionUnion
		{
			Type = TSkillReadyOption.IUltimateSkillReady,
			Value = _iultimateskillready
		};
	}

	public IVisionSkillReadyT AsIVisionSkillReady()
	{
		return As<IVisionSkillReadyT>();
	}

	public static TSkillReadyOptionUnion FromIVisionSkillReady(IVisionSkillReadyT _ivisionskillready)
	{
		return new TSkillReadyOptionUnion
		{
			Type = TSkillReadyOption.IVisionSkillReady,
			Value = _ivisionskillready
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSkillReadyOptionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSkillReadyOption.IESkillReady => IESkillReady.Pack(builder, _o.AsIESkillReady()).Value, 
			TSkillReadyOption.IUltimateSkillReady => IUltimateSkillReady.Pack(builder, _o.AsIUltimateSkillReady()).Value, 
			TSkillReadyOption.IVisionSkillReady => IVisionSkillReady.Pack(builder, _o.AsIVisionSkillReady()).Value, 
			_ => 0, 
		};
	}
}
