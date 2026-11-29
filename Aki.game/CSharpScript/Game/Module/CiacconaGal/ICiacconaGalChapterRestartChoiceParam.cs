namespace CSharpScript.Game.Module.CiacconaGal;

public interface ICiacconaGalChapterRestartChoiceParam
{
	ECiacconaGalChapterRestartChoiceType Type { get; set; }

	string Desc { get; set; }

	CiacconaGalChapterData ChapterData { get; set; }
}
