using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaGalChapterData
{
	private CiacconaGalChapter Config;

	private readonly int[] InternelSubEndingIds;

	private bool IsFinishedInternal;

	private bool IsUnlockInternal;

	public int Id => Config.Id;

	public string Title => Config.Title;

	public string Desc => Config.Desc;

	public int[] StepIds => Config.Steps();

	public string ImageSmallPath => Config.ChapterImageSmall;

	public string ImageLargePath => Config.ChapterImageLarge;

	public int[] SubEndingIds => InternelSubEndingIds;

	public int BranchingStepId => Config.BranchPoint;

	public bool IsFinished => IsFinishedInternal;

	public bool IsUnlocked => IsUnlockInternal;

	public string MusicEvent => Config.MusicEvent;

	public CiacconaGalChapterData(CiacconaGalChapter Config)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		this.Config = Config;
		InternelSubEndingIds = new int[3] { Config.SubEnding1, Config.SubEnding2, Config.SubEnding3 };
	}

	public int GetSubEndingId(int index)
	{
		return InternelSubEndingIds[index];
	}

	public void UpdateByServerData(CiacconaChapterPbData data)
	{
		foreach (CiacconaChapterResultPbData resultData in data.ResultDatas)
		{
			if (resultData.Finish)
			{
				IsFinishedInternal = true;
				break;
			}
		}
		IsUnlockInternal = data.Unlock;
	}
}
