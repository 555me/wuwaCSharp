using System;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Character.Input.Enum;
using CSharpScript.Game.Input;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventFakePlayerInput : LevelEventBase
{
	private PlayerInput? Params;

	public LevelEventFakePlayerInput(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected I4, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		if (inParams == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)32, "[LevelEventFakePlayerInput] 参数配置错误", default(ReadOnlySpan<(string, object)>));
		}
		Params = (PlayerInput?)(object)((inParams is PlayerInput) ? inParams : null);
		CSharpScript.Game.Input.EInputAction eInputAction = CSharpScript.Game.Input.EInputAction.None;
		EPlayerInputType input = Params.Input;
		switch (input - 1)
		{
		case 0:
			eInputAction = CSharpScript.Game.Input.EInputAction.跳跃;
			break;
		case 1:
			eInputAction = CSharpScript.Game.Input.EInputAction.攻击;
			break;
		case 2:
			eInputAction = CSharpScript.Game.Input.EInputAction.闪避;
			break;
		case 3:
			eInputAction = CSharpScript.Game.Input.EInputAction.技能1;
			break;
		case 4:
			eInputAction = CSharpScript.Game.Input.EInputAction.幻象1;
			break;
		case 6:
			eInputAction = CSharpScript.Game.Input.EInputAction.幻象2;
			break;
		case 5:
			eInputAction = CSharpScript.Game.Input.EInputAction.大招;
			break;
		}
		if (eInputAction == CSharpScript.Game.Input.EInputAction.None)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)32, "[LevelEventFakePlayerInput] 未知的输入类型", new ReadOnlySpan<(string, object)>(("Input", (object)Params.Input)));
			return;
		}
		InputController.Instance.InputAction(eInputAction, EInputState.Press);
		InputController.Instance.InputAction(eInputAction, EInputState.Release);
	}
}
