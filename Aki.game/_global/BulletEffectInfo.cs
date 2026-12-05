using CSharpScript.Game.Effect;

public class BulletEffectInfo
{
	public BulletDataRender? EffectData;

	public int Effect;

	public int EffectExtremity;

	public int EffectBlock;

	public bool HandOver;

	public bool IsFinishAuto;

	public float EffectOriginSize;

	public bool IsEffectDestroy;

	public bool DisablePostProcess;

	public void Clear()
	{
		if (EffectSystem.Instance.IsValid(EffectExtremity))
		{
			EffectSystem.Instance.StopEffectById(EffectExtremity, "[BulletEffectInfo.Clear]", immediately: true);
		}
		if (EffectSystem.Instance.IsValid(EffectBlock))
		{
			EffectSystem.Instance.StopEffectById(EffectBlock, "[BulletEffectInfo.Clear]", immediately: true);
		}
		EffectData = null;
		Effect = 0;
		EffectExtremity = 0;
		EffectBlock = 0;
		HandOver = false;
		IsFinishAuto = false;
		EffectOriginSize = 0f;
		IsEffectDestroy = false;
		DisablePostProcess = false;
	}
}
