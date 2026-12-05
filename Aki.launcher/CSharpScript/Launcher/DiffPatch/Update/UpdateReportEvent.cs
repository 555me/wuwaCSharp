using CSharpScript.Launcher.Define;

namespace CSharpScript.Launcher.DiffPatch.Update;

public class UpdateReportEvent : IDiffUpdateReportEvent
{
	private readonly string EventPrefix;

	public UpdateReportEvent(string eventPrefix)
	{
		EventPrefix = eventPrefix;
	}

	public void Start(CSharpScript.Launcher.Define.HotPatchLog log, string? suffixTag = null)
	{
		string s_step_id = ((suffixTag != null) ? $"{EventPrefix}-{suffixTag}_{log.s_step_id}_start" : (EventPrefix + "_" + log.s_step_id + "_start"));
		log.s_step_id = s_step_id;
		HotPatchLogReport.Instance.Report(log);
	}

	public void End(CSharpScript.Launcher.Define.HotPatchLog log, string? suffixTag = null)
	{
		string s_step_id = ((suffixTag != null) ? $"{EventPrefix}-{suffixTag}_{log.s_step_id}_end" : (EventPrefix + "_" + log.s_step_id + "_end"));
		log.s_step_id = s_step_id;
		HotPatchLogReport.Instance.Report(log);
	}

	public void Event(CSharpScript.Launcher.Define.HotPatchLog log, string? suffixTag = null)
	{
		string s_step_id = ((suffixTag != null) ? $"{EventPrefix}-{suffixTag}_{log.s_step_id}_event" : (EventPrefix + "_" + log.s_step_id + "_event"));
		log.s_step_id = s_step_id;
		HotPatchLogReport.Instance.Report(log);
	}
}
