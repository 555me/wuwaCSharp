using System.Text;
using CSharpScript.Typing;

[LogJsonSerializable]
public class LogReportRecord : ILogRecord
{
	public readonly int Sp = (KuroApplication.IsBuildShipping() ? 1 : 0);

	public readonly int? Ed = (KuroApplication.IsWithEditor() ? new int?(1) : ((int?)null));

	public readonly int PlayerId;

	public readonly int Num;

	public readonly StringBuilder Detail;

	public string? P4V;

	public string? Br;

	public LogReportRecord(int playerId, int num, StringBuilder detail, string? p4v = null, string? br = null)
	{
		PlayerId = playerId;
		Num = num;
		Detail = detail;
		P4V = p4v;
		Br = br;
	}
}
