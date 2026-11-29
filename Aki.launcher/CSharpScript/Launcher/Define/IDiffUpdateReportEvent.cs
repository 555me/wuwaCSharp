namespace CSharpScript.Launcher.Define;

public interface IDiffUpdateReportEvent
{
	void Start(HotPatchLog log, string? suffixTag = null);

	void End(HotPatchLog log, string? suffixTag = null);

	void Event(HotPatchLog log, string? suffixTag = null);
}
