using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TSetNpcGroupPerformTypeUnion
{
	public TSetNpcGroupPerformType Type { get; set; }

	public object Value { get; set; }

	public TSetNpcGroupPerformTypeUnion()
	{
		Type = TSetNpcGroupPerformType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISetNpcHandInHandPerformT AsISetNpcHandInHandPerform()
	{
		return As<ISetNpcHandInHandPerformT>();
	}

	public static TSetNpcGroupPerformTypeUnion FromISetNpcHandInHandPerform(ISetNpcHandInHandPerformT _isetnpchandinhandperform)
	{
		return new TSetNpcGroupPerformTypeUnion
		{
			Type = TSetNpcGroupPerformType.ISetNpcHandInHandPerform,
			Value = _isetnpchandinhandperform
		};
	}

	public ISetNpcHighFivePerformT AsISetNpcHighFivePerform()
	{
		return As<ISetNpcHighFivePerformT>();
	}

	public static TSetNpcGroupPerformTypeUnion FromISetNpcHighFivePerform(ISetNpcHighFivePerformT _isetnpchighfiveperform)
	{
		return new TSetNpcGroupPerformTypeUnion
		{
			Type = TSetNpcGroupPerformType.ISetNpcHighFivePerform,
			Value = _isetnpchighfiveperform
		};
	}

	public ISetNpcHuggingBearPerformT AsISetNpcHuggingBearPerform()
	{
		return As<ISetNpcHuggingBearPerformT>();
	}

	public static TSetNpcGroupPerformTypeUnion FromISetNpcHuggingBearPerform(ISetNpcHuggingBearPerformT _isetnpchuggingbearperform)
	{
		return new TSetNpcGroupPerformTypeUnion
		{
			Type = TSetNpcGroupPerformType.ISetNpcHuggingBearPerform,
			Value = _isetnpchuggingbearperform
		};
	}

	public ISetNpcSequencePerformT AsISetNpcSequencePerform()
	{
		return As<ISetNpcSequencePerformT>();
	}

	public static TSetNpcGroupPerformTypeUnion FromISetNpcSequencePerform(ISetNpcSequencePerformT _isetnpcsequenceperform)
	{
		return new TSetNpcGroupPerformTypeUnion
		{
			Type = TSetNpcGroupPerformType.ISetNpcSequencePerform,
			Value = _isetnpcsequenceperform
		};
	}

	public ISetNpcSupportedWalkingPerformT AsISetNpcSupportedWalkingPerform()
	{
		return As<ISetNpcSupportedWalkingPerformT>();
	}

	public static TSetNpcGroupPerformTypeUnion FromISetNpcSupportedWalkingPerform(ISetNpcSupportedWalkingPerformT _isetnpcsupportedwalkingperform)
	{
		return new TSetNpcGroupPerformTypeUnion
		{
			Type = TSetNpcGroupPerformType.ISetNpcSupportedWalkingPerform,
			Value = _isetnpcsupportedwalkingperform
		};
	}

	public ISetNpcTwoPersonPerformT AsISetNpcTwoPersonPerform()
	{
		return As<ISetNpcTwoPersonPerformT>();
	}

	public static TSetNpcGroupPerformTypeUnion FromISetNpcTwoPersonPerform(ISetNpcTwoPersonPerformT _isetnpctwopersonperform)
	{
		return new TSetNpcGroupPerformTypeUnion
		{
			Type = TSetNpcGroupPerformType.ISetNpcTwoPersonPerform,
			Value = _isetnpctwopersonperform
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSetNpcGroupPerformTypeUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSetNpcGroupPerformType.ISetNpcHandInHandPerform => ISetNpcHandInHandPerform.Pack(builder, _o.AsISetNpcHandInHandPerform()).Value, 
			TSetNpcGroupPerformType.ISetNpcHighFivePerform => ISetNpcHighFivePerform.Pack(builder, _o.AsISetNpcHighFivePerform()).Value, 
			TSetNpcGroupPerformType.ISetNpcHuggingBearPerform => ISetNpcHuggingBearPerform.Pack(builder, _o.AsISetNpcHuggingBearPerform()).Value, 
			TSetNpcGroupPerformType.ISetNpcSequencePerform => ISetNpcSequencePerform.Pack(builder, _o.AsISetNpcSequencePerform()).Value, 
			TSetNpcGroupPerformType.ISetNpcSupportedWalkingPerform => ISetNpcSupportedWalkingPerform.Pack(builder, _o.AsISetNpcSupportedWalkingPerform()).Value, 
			TSetNpcGroupPerformType.ISetNpcTwoPersonPerform => ISetNpcTwoPersonPerform.Pack(builder, _o.AsISetNpcTwoPersonPerform()).Value, 
			_ => 0, 
		};
	}
}
