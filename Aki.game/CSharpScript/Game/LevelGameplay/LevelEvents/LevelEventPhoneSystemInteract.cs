using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.PhoneMessage;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventPhoneSystemInteract : LevelEventBase
{
	public LevelEventPhoneSystemInteract(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and I4
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Invalid comparison between Unknown and I4
		PhoneSystemInteract val = (PhoneSystemInteract)(object)((inParams is PhoneSystemInteract) ? inParams : null);
		if ((int)val.InteractType.Type != 2 && (int)val.InteractType.Type != 3)
		{
			return;
		}
		Nullable shortMessageConfig = GetShortMessageConfig(val);
		if (!shortMessageConfig.HasValue)
		{
			FinishExecute(value: false);
		}
		else if ((int)val.InteractType.Type == 2)
		{
			if (context != null && context.Type == EGeneralContextType.Plot)
			{
				UiManager.Instance.OpenViewWithLayer(EUiViewName.PhoneMsgPanelViewBig, ELayerType.Pop, shortMessageConfig);
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.PhoneMsgPanelViewBig, shortMessageConfig);
			}
			FinishExecute(value: true);
		}
		else if ((int)val.InteractType.Type == 3)
		{
			PhoneMsgPanelViewData param = new PhoneMsgPanelViewData
			{
				ShortMessage = shortMessageConfig,
				NeedShowTips = false,
				NeedForceReadAllMsg = true,
				OpenWay = EPhoneMsgOpenWay.ForceOpen,
				ViewType = EPhoneMsgViewType.Small
			};
			if (context != null && context.Type == EGeneralContextType.Plot)
			{
				UiManager.Instance.OpenViewWithLayer(EUiViewName.PhoneMsgPanelViewSmall, ELayerType.Pop, param);
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.PhoneMsgPanelViewSmall, param);
			}
			FinishExecute(value: true);
		}
	}

	private Nullable GetShortMessageConfig(PhoneSystemInteract param)
	{
		IPhoneSystemInteractBase interactType = param.InteractType;
		IOpenPhoneMessageBoard val = (IOpenPhoneMessageBoard)(object)((interactType is IOpenPhoneMessageBoard) ? interactType : null);
		IMessageBoard val3;
		if (val == null)
		{
			IFlowOpenPhoneMessage val2 = (IFlowOpenPhoneMessage)(object)((interactType is IFlowOpenPhoneMessage) ? interactType : null);
			val3 = ((val2 == null) ? null : val2.PhoneBoardType);
		}
		else
		{
			val3 = val.PhoneBoardType;
		}
		IMessageBoard val4 = val3;
		if (val4 == null)
		{
			return null;
		}
		IPhoneMessageBoardConfig messageBoardConfig = val4.MessageBoardConfig;
		if (messageBoardConfig == null)
		{
			return null;
		}
		int? phoneMessageId = messageBoardConfig.PhoneMessageId;
		if (!phoneMessageId.HasValue)
		{
			return null;
		}
		return PhoneMsgConfig.Instance.GetPhoneMsgConfig(phoneMessageId.Value);
	}
}
