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
		string s_step_id = log.s_step_id;
		string s_step_id2 = ((suffixTag != null) ? $"{EventPrefix}-{suffixTag}_{s_step_id}_start" : (EventPrefix + "_" + s_step_id + "_start"));
		try
		{
			log.s_step_id = s_step_id2;
			HotPatchLogReport.Instance.Report(log);
		}
		finally
		{
			log.s_step_id = s_step_id;
		}
	}

	public void End(CSharpScript.Launcher.Define.HotPatchLog log, string? suffixTag = null)
	{
		string s_step_id = log.s_step_id;
		string s_step_id2 = ((suffixTag != null) ? $"{EventPrefix}-{suffixTag}_{s_step_id}_end" : (EventPrefix + "_" + s_step_id + "_end"));
		try
		{
			log.s_step_id = s_step_id2;
			HotPatchLogReport.Instance.Report(log);
		}
		finally
		{
			log.s_step_id = s_step_id;
		}
	}

	public void Event(CSharpScript.Launcher.Define.HotPatchLog log, string? suffixTag = null)
	{
		string s_step_id = log.s_step_id;
		string s_step_id2 = ((suffixTag != null) ? $"{EventPrefix}-{suffixTag}_{s_step_id}_event" : (EventPrefix + "_" + s_step_id + "_event"));
		try
		{
			log.s_step_id = s_step_id2;
			HotPatchLogReport.Instance.Report(log);
		}
		finally
		{
			log.s_step_id = s_step_id;
		}
	}
}
