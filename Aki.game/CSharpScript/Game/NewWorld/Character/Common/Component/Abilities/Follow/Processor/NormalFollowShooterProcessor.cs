using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Character.Input.Structures;
using CSharpScript.Game.Input;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow.Processor;

public class NormalFollowShooterProcessor : FollowShooterProcessorBase
{
	public NormalFollowShooterProcessor(IFollowShooterConfig? config)
		: base(config)
	{
	}

	public override SInputCommand? HandlePress(EInputAction action, float time)
	{
		SInputCommand result = null;
		switch (action)
		{
		case 4:
			result = BpInputComp.攻击按下(time);
			break;
		case 6:
			result = BpInputComp.技能1按下(time);
			break;
		case 7:
			result = BpInputComp.幻象1按下(time);
			break;
		case 9:
			result = BpInputComp.幻象2按下(time);
			break;
		case 8:
			result = BpInputComp.大招按下(time);
			break;
		}
		return result;
	}

	public override SInputCommand? HandleHold(EInputAction action, float time)
	{
		SInputCommand result = null;
		switch (action)
		{
		case 4:
			result = BpInputComp.攻击长按(time);
			break;
		case 6:
			result = BpInputComp.技能1长按(time);
			break;
		case 7:
			result = BpInputComp.幻象1长按(time);
			break;
		case 9:
			result = BpInputComp.幻象2长按(time);
			break;
		case 8:
			result = BpInputComp.大招长按(time);
			break;
		}
		return result;
	}

	public override SInputCommand? HandleRelease(EInputAction action, float time)
	{
		SInputCommand result = null;
		switch (action)
		{
		case 4:
			result = BpInputComp.攻击抬起(time);
			break;
		case 6:
			result = BpInputComp.技能1抬起(time);
			break;
		case 7:
			result = BpInputComp.幻象1抬起(time);
			break;
		case 9:
			result = BpInputComp.幻象2抬起(time);
			break;
		case 8:
			result = BpInputComp.大招抬起(time);
			break;
		}
		return result;
	}
}
