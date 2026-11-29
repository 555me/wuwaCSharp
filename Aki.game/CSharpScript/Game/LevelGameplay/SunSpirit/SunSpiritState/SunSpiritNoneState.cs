using CSharpScript.Game.LevelGamePlay.SunSpirit.SunSpiritPerform;

namespace CSharpScript.Game.LevelGamePlay.SunSpirit.SunSpiritState;

public class SunSpiritNoneState : SunSpiritBaseState
{
	public SunSpiritNoneState(SunSpiritData sunSpiritData)
		: base(ESunSpiritStateType.None, sunSpiritData)
	{
	}

	protected override bool OnEnter()
	{
		if (!(SunSpiritData.GetSunSpiritPerform() is SunSpiritNonePerform))
		{
			Transform val = Transform.Create();
			((ISunSpiritScenePerform)SunSpiritData.GetSunSpiritPerform()).GetTransform(val);
			SunSpiritData.ChangeSunSpiritPerform(new SunSpiritNonePerform(SunSpiritData, val));
		}
		return true;
	}
}
