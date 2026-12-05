namespace CSharpScript.Game.LevelGamePlay.SunSpirit.SunSpiritPerform;

public class SunSpiritBasePerform
{
	protected SunSpiritData SunSpiritData;

	public SunSpiritBasePerform(SunSpiritData sunSpiritData)
	{
		SunSpiritData = sunSpiritData;
	}

	public bool Init()
	{
		return OnInit();
	}

	protected virtual bool OnInit()
	{
		return true;
	}

	public void Destroy()
	{
		OnDestroy();
	}

	protected virtual void OnDestroy()
	{
	}
}
