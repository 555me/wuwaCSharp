using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Battle;

[Controller(0)]
public class MoraleBattleController : ControllerBase
{
	private const string MORALE_CHARACTER_BUFF_TIPS_PARAM = "0";

	private const int EXTRA_TEMP_MORALE_MAX_LEVEL_BUFF_ID = 632400018;

	private bool IsReviveFromMoraleBattle;

	private static MoraleBattleController? _Instance;

	public static MoraleBattleController Instance => _Instance;

	protected override bool OnInit()
	{
		Net.Instance.Register((ENotifyMessageId)21439, (Action<IMessage, CallbackStatus>)HandleMoraleInfoNotify);
		EventSystem.Instance.Add(EEventName.OnCloseLoadingView, (Action)OnCloseLoadingView);
		EventSystem.Instance.Add(EEventName.OnMoraleIndomitableLevelChanged, (Delegate)new Action<int, int>(OnMoraleIndomitableLevelChanged));
		EventSystem.Instance.Add(EEventName.CharOnBuffAddShowMoraleBuffTips, (Delegate)new Action<int, GameplayCue, bool, int>(OnBuffAddShowMoraleBuffTips));
		return true;
	}

	protected override bool OnClear()
	{
		Net.Instance.UnRegister((ENotifyMessageId)21439);
		EventSystem.Instance.Remove(EEventName.OnCloseLoadingView, (Action)OnCloseLoadingView);
		EventSystem.Instance.Remove(EEventName.OnMoraleIndomitableLevelChanged, (Delegate)new Action<int, int>(OnMoraleIndomitableLevelChanged));
		EventSystem.Instance.Remove(EEventName.CharOnBuffAddShowMoraleBuffTips, (Delegate)new Action<int, GameplayCue, bool, int>(OnBuffAddShowMoraleBuffTips));
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		IsReviveFromMoraleBattle = false;
		return true;
	}

	private void HandleMoraleInfoNotify(IMessage? msg, CallbackStatus? callbackStatus)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MoraleInfoNotify val = (MoraleInfoNotify)msg;
		if (val != null && CreatureModel.Instance.GetPlayerId() == val.PlayerId)
		{
			MoraleBattleModel.Instance.HandleMoraleInfoNotify(val);
		}
	}

	private void OnCloseLoadingView()
	{
		if (IsReviveFromMoraleBattle)
		{
			IsReviveFromMoraleBattle = false;
			if (MoraleBattleModel.Instance.IsMoraleActive() && MoraleBattleModel.Instance.GetLastMoraleLevel() > 1)
			{
				UiManager.Instance.OpenView(EUiViewName.MoraleLevelDecreaseView);
			}
		}
	}

	private void OnMoraleIndomitableLevelChanged(int oldLevel, int newLevel)
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.MoraleOccupiedSuccessView))
		{
			UiManager.Instance.CloseView(EUiViewName.MoraleOccupiedSuccessView, (bool success) =>
			{
				if (success)
				{
					UiManager.Instance.OpenView(EUiViewName.MoraleOccupiedSuccessView);
				}
			});
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.MoraleOccupiedSuccessView);
		}
	}

	private void OnBuffAddShowMoraleBuffTips(int entityId, GameplayCue cue, bool isAdd, int handleId)
	{
		if (!(cue.Parameters(0) != "0"))
		{
			string text = ((cue.ParametersLength > 1) ? cue.Parameters(1) : null);
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out var result) && result == 632400018)
			{
				MoraleBattleModel.Instance.SetIsUnlockTempMoraleMaxLevel(isAdd);
			}
		}
	}

	public void SetReviveFromMoraleBattle(bool isReviveFromMoraleBattle)
	{
		IsReviveFromMoraleBattle = isReviveFromMoraleBattle;
	}

	public static MoraleBattleController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new MoraleBattleController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MoraleBattleController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
