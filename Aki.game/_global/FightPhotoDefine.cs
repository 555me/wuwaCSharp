using System.Collections.Generic;

public class FightPhotoDefine
{
	public const int DEFAULT_FIGHT_PHOTO_FILTER_ID = 1;

	public static readonly Dictionary<EFightPhotoFrameMode, float> fightPhotoFrameModeToActorMode;

	static FightPhotoDefine()
	{
		fightPhotoFrameModeToActorMode = new Dictionary<EFightPhotoFrameMode, float>
		{
			{
				EFightPhotoFrameMode.None,
				0.1f
			},
			{
				EFightPhotoFrameMode.Mask,
				0.5f
			},
			{
				EFightPhotoFrameMode.Frame,
				0.9f
			}
		};
	}
}
