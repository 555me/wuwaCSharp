using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckDangoCultivationProgressType_UnionUnion
{
	public ICheckDangoCultivationProgressType_Union Type { get; set; }

	public object Value { get; set; }

	public ICheckDangoCultivationProgressType_UnionUnion()
	{
		Type = ICheckDangoCultivationProgressType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICheckDangoCultivationProgressTypeT AsICheckDangoCultivationProgressType()
	{
		return As<ICheckDangoCultivationProgressTypeT>();
	}

	public static ICheckDangoCultivationProgressType_UnionUnion FromICheckDangoCultivationProgressType(ICheckDangoCultivationProgressTypeT _icheckdangocultivationprogresstype)
	{
		return new ICheckDangoCultivationProgressType_UnionUnion
		{
			Type = ICheckDangoCultivationProgressType_Union.ICheckDangoCultivationProgressType,
			Value = _icheckdangocultivationprogresstype
		};
	}

	public ICountDangoOverTargetLevelT AsICountDangoOverTargetLevel()
	{
		return As<ICountDangoOverTargetLevelT>();
	}

	public static ICheckDangoCultivationProgressType_UnionUnion FromICountDangoOverTargetLevel(ICountDangoOverTargetLevelT _icountdangoovertargetlevel)
	{
		return new ICheckDangoCultivationProgressType_UnionUnion
		{
			Type = ICheckDangoCultivationProgressType_Union.ICountDangoOverTargetLevel,
			Value = _icountdangoovertargetlevel
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICheckDangoCultivationProgressType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICheckDangoCultivationProgressType_Union.ICheckDangoCultivationProgressType => ICheckDangoCultivationProgressType.Pack(builder, _o.AsICheckDangoCultivationProgressType()).Value, 
			ICheckDangoCultivationProgressType_Union.ICountDangoOverTargetLevel => ICountDangoOverTargetLevel.Pack(builder, _o.AsICountDangoOverTargetLevel()).Value, 
			_ => 0, 
		};
	}
}
