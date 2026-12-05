using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Interaction;

public class CommonConfirmBoxAction : InteractConfirmBoxActionBase
{
	protected override ConfirmBoxDataNew? ConfigConfirmBoxData()
	{
		IInteractionConfirmBoxType type = ((IInteractOption)Context.Option).ConfirmBox.Type;
		ICommonConfirmBox val = (ICommonConfirmBox)(object)((type is ICommonConfirmBox) ? type : null);
		if (val == null)
		{
			return null;
		}
		return new ConfirmBoxDataNew((EConfirmBoxConfigId)val.Id)
		{
			FunctionMap = 
			{
				[1] = () =>
				{
					ExecuteFinish(confirmResult: false);
				},
				[2] = () =>
				{
					ExecuteFinish(confirmResult: true);
				}
			}
		};
	}
}
