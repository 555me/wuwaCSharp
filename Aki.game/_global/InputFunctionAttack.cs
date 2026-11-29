using AkiClient.Game.Aki.Character.Input.Blueprints;
using AkiClient.Game.Aki.Character.Input.Enum;
using AkiClient.Game.Aki.Character.Input.Structures;
using CSharpScript.Game;

public static class InputFunctionAttack
{
	private static SInputCommand? AttackFunction(float time, BP_InputComponent_C bpInputComp)
	{
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter == null)
		{
			return null;
		}
		CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
		Entity val = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
		if (val == null)
		{
			return null;
		}
		BaseTagComponent component = val.GetComponent<BaseTagComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return null;
		}
		bpInputComp.通用_攻击按下 = false;
		InputFunctionCommon.IInputCommandTransformResult inputCommandTransformResult = InputFunctionCommon.CreateInputCommandFromDataTable(((ObjectBase)val).Id, EInputAction.攻击, EInputState.Press);
		if (inputCommandTransformResult != null)
		{
			bpInputComp.通用_攻击按下 = true;
			return inputCommandTransformResult.Command;
		}
		return null;
	}

	public static SInputCommand? AttackOnPress(float time, BP_InputComponent_C bpInputComp)
	{
		return AttackFunction(time, bpInputComp);
	}

	public static SInputCommand? AttackOnRelease(float time, BP_InputComponent_C bpInputComp)
	{
		return null;
	}
}
