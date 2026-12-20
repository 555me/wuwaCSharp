using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public struct IFrequencyDetectTalkConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFrequencyDetectTalkTriggerTiming TriggerTiming
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFrequencyDetectTalkTriggerTiming.AiStartPaint;
			}
			return (EFrequencyDetectTalkTriggerTiming)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string LineId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool IsBlockPlayerOperation
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ICommonTalkMessage? Message
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ICommonTalkMessage).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IFrequencyDetectTalkConfig GetRootAsIFrequencyDetectTalkConfig(ByteBuffer _bb)
	{
		return GetRootAsIFrequencyDetectTalkConfig(_bb, default);
	}

	public static IFrequencyDetectTalkConfig GetRootAsIFrequencyDetectTalkConfig(ByteBuffer _bb, IFrequencyDetectTalkConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFrequencyDetectTalkConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
