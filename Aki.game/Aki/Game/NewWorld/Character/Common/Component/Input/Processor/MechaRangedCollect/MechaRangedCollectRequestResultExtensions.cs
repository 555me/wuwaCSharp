namespace Aki.Game.NewWorld.Character.Common.Component.Input.Processor.MechaRangedCollect;

public static class MechaRangedCollectRequestResultExtensions
{
	public static bool IsAccepted(this EMechaRangedCollectRequestResult result)
	{
		if ((uint)(result - 2) <= 2u)
		{
			return true;
		}
		return false;
	}
}
