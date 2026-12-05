namespace CSharpScript.Launcher.Download;

public interface IResponse
{
	int Code { get; set; }

	string Result { get; set; }
}
