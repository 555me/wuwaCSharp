using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ISkillReadyType_UnionUnion
{
	public ISkillReadyType_Union Type { get; set; }

	public object Value { get; set; }

	public ISkillReadyType_UnionUnion()
	{
		Type = ISkillReadyType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISkillReadyTypeT AsISkillReadyType()
	{
		return As<ISkillReadyTypeT>();
	}

	public static ISkillReadyType_UnionUnion FromISkillReadyType(ISkillReadyTypeT _iskillreadytype)
	{
		return new ISkillReadyType_UnionUnion
		{
			Type = ISkillReadyType_Union.ISkillReadyType,
			Value = _iskillreadytype
		};
	}

	public IUltimateSkillReadyT AsIUltimateSkillReady()
	{
		return As<IUltimateSkillReadyT>();
	}

	public static ISkillReadyType_UnionUnion FromIUltimateSkillReady(IUltimateSkillReadyT _iultimateskillready)
	{
		return new ISkillReadyType_UnionUnion
		{
			Type = ISkillReadyType_Union.IUltimateSkillReady,
			Value = _iultimateskillready
		};
	}

	public IESkillReadyT AsIESkillReady()
	{
		return As<IESkillReadyT>();
	}

	public static ISkillReadyType_UnionUnion FromIESkillReady(IESkillReadyT _ieskillready)
	{
		return new ISkillReadyType_UnionUnion
		{
			Type = ISkillReadyType_Union.IESkillReady,
			Value = _ieskillready
		};
	}

	public IVisionSkillReadyT AsIVisionSkillReady()
	{
		return As<IVisionSkillReadyT>();
	}

	public static ISkillReadyType_UnionUnion FromIVisionSkillReady(IVisionSkillReadyT _ivisionskillready)
	{
		return new ISkillReadyType_UnionUnion
		{
			Type = ISkillReadyType_Union.IVisionSkillReady,
			Value = _ivisionskillready
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISkillReadyType_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISkillReadyType_Union.ISkillReadyType => ISkillReadyType.Pack(builder, _o.AsISkillReadyType()).Value, 
			ISkillReadyType_Union.IUltimateSkillReady => IUltimateSkillReady.Pack(builder, _o.AsIUltimateSkillReady()).Value, 
			ISkillReadyType_Union.IESkillReady => IESkillReady.Pack(builder, _o.AsIESkillReady()).Value, 
			ISkillReadyType_Union.IVisionSkillReady => IVisionSkillReady.Pack(builder, _o.AsIVisionSkillReady()).Value, 
			_ => 0, 
		};
	}
}
