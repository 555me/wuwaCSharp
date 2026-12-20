using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay;

namespace CSharpScript.Game.Module.Interaction;

public class HonamiStoryConfirmBoxAction : InteractConfirmBoxActionBase
{
	protected override ConfirmBoxDataNew? ConfigConfirmBoxData()
	{
		IInteractionConfirmBoxType type = ((IInteractOption)Context.Option).ConfirmBox.Type;
		IHonamiStoryCorruptedChestConfirmBox val = (IHonamiStoryCorruptedChestConfirmBox)(object)((type is IHonamiStoryCorruptedChestConfirmBox) ? type : null);
		if (val == null)
		{
			return null;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew((EConfirmBoxConfigId)val.Id);
		confirmBoxDataNew.SetTextArgs(GetLifeSupportCost().ToString());
		confirmBoxDataNew.FunctionMap[1] = () =>
		{
			ExecuteFinish(confirmResult: false);
		};
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			ExecuteFinish(confirmResult: true);
		};
		return confirmBoxDataNew;
	}

	public float GetHonamiStoryLifeSupport()
	{
		return FormationAttributeController.Instance.GetValue(EFormationAttributeId.HonamiStoryLifeSupport);
	}

	public int GetLifeSupportCost()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Invalid comparison between Unknown and I4
		InteractSecondConfirmContext? context = Context;
		object obj;
		if (context == null)
		{
			obj = null;
		}
		else
		{
			CommonInteractOption? option = context.Option;
			obj = ((option != null) ? ((IInteractOption)option).Type : null);
		}
		IInteractActions val = (IInteractActions)((obj is IInteractActions) ? obj : null);
		int num = 0;
		if (val != null)
		{
			foreach (ActionInfo action in val.Actions)
			{
				if ((int)action.Name == 337)
				{
					ActionParams val2 = action.Params;
					HonamiStoryReceiveCorruptedChestReward val3 = (HonamiStoryReceiveCorruptedChestReward)(object)((val2 is HonamiStoryReceiveCorruptedChestReward) ? val2 : null);
					if (val3 != null && val3.CostGroup > 0)
					{
						num += HonamiStoryUtil.GetSteadyConsumeByCostGroup(val3.CostGroup.GetValueOrDefault());
					}
					else if (val3 != null)
					{
						num += val3.Cost;
					}
				}
			}
		}
		return num;
	}
}
