using AkiClient.Game.Aki.Character.BaseCharacter;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move;

public class SClimbState
{
	public EClimbState 攀爬状态;

	public EEnterClimb 进入攀爬类型;

	public EExitClimb 退出攀爬类型;

	public SClimbState(EClimbState? 攀爬状态 = null, EEnterClimb? 进入攀爬类型 = null, EExitClimb? 退出攀爬类型 = null)
	{
		this.攀爬状态 = 攀爬状态.GetValueOrDefault();
		this.进入攀爬类型 = 进入攀爬类型.GetValueOrDefault();
		this.退出攀爬类型 = 退出攀爬类型.GetValueOrDefault();
	}

	public bool Equals(SClimbState? inB)
	{
		if (inB != null && 攀爬状态 == inB.攀爬状态 && 进入攀爬类型 == inB.进入攀爬类型)
		{
			return 退出攀爬类型 == inB.退出攀爬类型;
		}
		return false;
	}

	public void DeepCopy(SClimbState other)
	{
		攀爬状态 = other.攀爬状态;
		进入攀爬类型 = other.进入攀爬类型;
		退出攀爬类型 = other.退出攀爬类型;
	}

	public SClimbState Copy()
	{
		return new SClimbState(攀爬状态, 进入攀爬类型, 退出攀爬类型);
	}
}
