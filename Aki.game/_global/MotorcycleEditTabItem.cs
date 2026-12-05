using Aki.Config;

public class MotorcycleEditTabItem : MotorcycleTabItem
{
	protected override void OnStart()
	{
		base.OnStart();
		string stringConfig = ConfigCommonParamById.GetStringConfig("MotorEditRedDotIcon");
		if (!string.IsNullOrEmpty(stringConfig))
		{
			SetSpriteByPath(stringConfig, GetSprite(4), setSize: true);
		}
	}
}
