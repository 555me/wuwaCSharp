using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public class IFrequencyDetectTalkConfigT
{
	public EFrequencyDetectTalkTriggerTiming TriggerTiming { get; set; }

	public string LineId { get; set; }

	public bool IsBlockPlayerOperation { get; set; }

	public ICommonTalkMessageT Message { get; set; }

	public IFrequencyDetectTalkConfigT()
	{
		TriggerTiming = EFrequencyDetectTalkTriggerTiming.AiStartPaint;
		LineId = null;
		IsBlockPlayerOperation = false;
		Message = null;
	}
}
