public class CharacterResponseInputDisableHandler : DisableHandler<InputFunctionContext>
{
	protected override bool ShouldStop(InputFunctionContext context)
	{
		return !InputFunctionCommon.CanCharacterResponseInput();
	}
}
