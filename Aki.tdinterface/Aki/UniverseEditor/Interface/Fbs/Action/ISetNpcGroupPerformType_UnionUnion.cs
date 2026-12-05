using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetNpcGroupPerformType_UnionUnion
{
	public ISetNpcGroupPerformType_Union Type { get; set; }

	public object Value { get; set; }

	public ISetNpcGroupPerformType_UnionUnion()
	{
		Type = ISetNpcGroupPerformType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISetNpcGroupPerformTypeT AsISetNpcGroupPerformType()
	{
		return As<ISetNpcGroupPerformTypeT>();
	}

	public static ISetNpcGroupPerformType_UnionUnion FromISetNpcGroupPerformType(ISetNpcGroupPerformTypeT _isetnpcgroupperformtype)
	{
		return new ISetNpcGroupPerformType_UnionUnion
		{
			Type = ISetNpcGroupPerformType_Union.ISetNpcGroupPerformType,
			Value = _isetnpcgroupperformtype
		};
	}

	public ISetNpcHandInHandPerformT AsISetNpcHandInHandPerform()
	{
		return As<ISetNpcHandInHandPerformT>();
	}

	public static ISetNpcGroupPerformType_UnionUnion FromISetNpcHandInHandPerform(ISetNpcHandInHandPerformT _isetnpchandinhandperform)
	{
		return new ISetNpcGroupPerformType_UnionUnion
		{
			Type = ISetNpcGroupPerformType_Union.ISetNpcHandInHandPerform,
			Value = _isetnpchandinhandperform
		};
	}

	public ISetNpcHighFivePerformT AsISetNpcHighFivePerform()
	{
		return As<ISetNpcHighFivePerformT>();
	}

	public static ISetNpcGroupPerformType_UnionUnion FromISetNpcHighFivePerform(ISetNpcHighFivePerformT _isetnpchighfiveperform)
	{
		return new ISetNpcGroupPerformType_UnionUnion
		{
			Type = ISetNpcGroupPerformType_Union.ISetNpcHighFivePerform,
			Value = _isetnpchighfiveperform
		};
	}

	public ISetNpcHuggingBearPerformT AsISetNpcHuggingBearPerform()
	{
		return As<ISetNpcHuggingBearPerformT>();
	}

	public static ISetNpcGroupPerformType_UnionUnion FromISetNpcHuggingBearPerform(ISetNpcHuggingBearPerformT _isetnpchuggingbearperform)
	{
		return new ISetNpcGroupPerformType_UnionUnion
		{
			Type = ISetNpcGroupPerformType_Union.ISetNpcHuggingBearPerform,
			Value = _isetnpchuggingbearperform
		};
	}

	public ISetNpcTwoPersonPerformT AsISetNpcTwoPersonPerform()
	{
		return As<ISetNpcTwoPersonPerformT>();
	}

	public static ISetNpcGroupPerformType_UnionUnion FromISetNpcTwoPersonPerform(ISetNpcTwoPersonPerformT _isetnpctwopersonperform)
	{
		return new ISetNpcGroupPerformType_UnionUnion
		{
			Type = ISetNpcGroupPerformType_Union.ISetNpcTwoPersonPerform,
			Value = _isetnpctwopersonperform
		};
	}

	public ISetNpcSupportedWalkingPerformT AsISetNpcSupportedWalkingPerform()
	{
		return As<ISetNpcSupportedWalkingPerformT>();
	}

	public static ISetNpcGroupPerformType_UnionUnion FromISetNpcSupportedWalkingPerform(ISetNpcSupportedWalkingPerformT _isetnpcsupportedwalkingperform)
	{
		return new ISetNpcGroupPerformType_UnionUnion
		{
			Type = ISetNpcGroupPerformType_Union.ISetNpcSupportedWalkingPerform,
			Value = _isetnpcsupportedwalkingperform
		};
	}

	public ISetNpcSequencePerformT AsISetNpcSequencePerform()
	{
		return As<ISetNpcSequencePerformT>();
	}

	public static ISetNpcGroupPerformType_UnionUnion FromISetNpcSequencePerform(ISetNpcSequencePerformT _isetnpcsequenceperform)
	{
		return new ISetNpcGroupPerformType_UnionUnion
		{
			Type = ISetNpcGroupPerformType_Union.ISetNpcSequencePerform,
			Value = _isetnpcsequenceperform
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISetNpcGroupPerformType_UnionUnion _o)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISetNpcGroupPerformType_Union.ISetNpcGroupPerformType => ISetNpcGroupPerformType.Pack(builder, _o.AsISetNpcGroupPerformType()).Value, 
			ISetNpcGroupPerformType_Union.ISetNpcHandInHandPerform => ISetNpcHandInHandPerform.Pack(builder, _o.AsISetNpcHandInHandPerform()).Value, 
			ISetNpcGroupPerformType_Union.ISetNpcHighFivePerform => ISetNpcHighFivePerform.Pack(builder, _o.AsISetNpcHighFivePerform()).Value, 
			ISetNpcGroupPerformType_Union.ISetNpcHuggingBearPerform => ISetNpcHuggingBearPerform.Pack(builder, _o.AsISetNpcHuggingBearPerform()).Value, 
			ISetNpcGroupPerformType_Union.ISetNpcTwoPersonPerform => ISetNpcTwoPersonPerform.Pack(builder, _o.AsISetNpcTwoPersonPerform()).Value, 
			ISetNpcGroupPerformType_Union.ISetNpcSupportedWalkingPerform => ISetNpcSupportedWalkingPerform.Pack(builder, _o.AsISetNpcSupportedWalkingPerform()).Value, 
			ISetNpcGroupPerformType_Union.ISetNpcSequencePerform => ISetNpcSequencePerform.Pack(builder, _o.AsISetNpcSequencePerform()).Value, 
			_ => 0, 
		};
	}
}
