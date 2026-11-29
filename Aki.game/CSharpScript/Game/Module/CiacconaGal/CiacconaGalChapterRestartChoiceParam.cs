namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaGalChapterRestartChoiceParam : ICiacconaGalChapterRestartChoiceParam
{
	public ECiacconaGalChapterRestartChoiceType Type { get; set; }

	public string Desc { get; set; }

	public CiacconaGalChapterData ChapterData { get; set; }
}
