namespace CSharpScript.Game.Module.Map.MapDefine;

public interface IBoxMark
{
	string IconPath { get; }

	string GetTitleText();

	string GetDescText();
}
