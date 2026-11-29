using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Character.Input.Enum;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class MoveCursorPanel : BattleVisibleChildView, IExtraShowCursor, IBattleUiCenterPanelOtherMovePanel
{
	private enum EChildType
	{
		TexBtn = 1
	}

	private enum ESectorScreen
	{
		Right,
		UpRight,
		Up,
		UpLeft,
		Left,
		DowLeft,
		Down,
		DownRight
	}

	private const float SECTOR_ANGLE_SIZE = 1f / 45f;

	private const float HALF_SECTOR_ANGLE_SIZE = 22.5f;

	private const int SECTOR_NUM = 8;

	private const string MOUSE_SAFE_AREA_KEY = "GuyingxiongkaiSafeArea";

	private const string THIS_VIEW_NAME = "MoveCursorPanel";

	private float MouseSafeAreaX;

	private float MouseSafeAreaY;

	private ESectorScreen LastSector;

	private bool NeedCursor = true;

	private int[]? TagIdVisible;

	private UUITexture? TxtBtn;

	private BaseTagComponent? GameplayTagComp;

	private LevelSequencePlayer? LevelSequencePlayer;

	public void CreateDynamic(UUIItem parentItem)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		TagIdVisible = BattleUiModel.Instance.GetTagIdMoveCursorVisible();
		UniTaskExtensions.Forget(CreateThenShowByResourceIdAsync("UiItem_SlashTip", parentItem));
	}

	public override void Initialize(object? param = null)
	{
		IReadOnlyList<float> floatArrayConfig = ConfigCommonParamById.GetFloatArrayConfig("GuyingxiongkaiSafeArea");
		if (floatArrayConfig != null && floatArrayConfig.Count >= 2)
		{
			MouseSafeAreaX = floatArrayConfig[0];
			MouseSafeAreaY = floatArrayConfig[1];
		}
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		TxtBtn = GetTexture(1);
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (1, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnAfterShow()
	{
		LevelSequencePlayer?.PlaySequencePurely("Start");
		LevelSequencePlayer?.PlaySequencePurely("Loop");
		BattleUiRoleData curRoleData = BattleUiModel.Instance.GetCurRoleData();
		if (curRoleData != null)
		{
			if (TagIdVisible != null)
			{
				GameplayTagComp = curRoleData.GameplayTagComponent;
				if (GameplayTagComp != null)
				{
					if (GameplayTagComp.HasAnyTag((IEnumerable<int>)TagIdVisible))
					{
						NeedCursor = false;
						SetUiActive(visibility: false);
						curRoleData.MorphShowSpecialEnergyBar = true;
					}
					else
					{
						SetTexBtnIcon();
						curRoleData.MorphShowSpecialEnergyBar = false;
						InputDistributeController.Instance.BindActions(new _003C_003Ez__ReadOnlyArray<string>(new string[2] { "攻击", "闪避" }), InputAction);
						InputExtraShowCursorCenter.Instance.RegisterExtraRefreshData("MoveCursorPanel", this);
						int[] tagIdVisible = TagIdVisible;
						foreach (int tagId in tagIdVisible)
						{
							GameplayTagComp?.AddTagAddOrRemoveListener(tagId, OnTagAddOrRemove);
						}
					}
				}
				else
				{
					Log.Instance.Error((ELogModule)35, (ELogAuthor)21, "OnAfterShow this.GameplayTagComp 为空", default(ReadOnlySpan<(string, object)>));
				}
			}
		}
		else
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)21, "OnAfterShow roleData 为空", default(ReadOnlySpan<(string, object)>));
		}
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, InputControllerChange);
	}

	private void OnTagAddOrRemove(int tagId, bool tagExist)
	{
		if (tagExist)
		{
			BattleUiRoleData curRoleData = BattleUiModel.Instance.GetCurRoleData();
			if (curRoleData != null)
			{
				curRoleData.MorphShowSpecialEnergyBar = true;
			}
			else
			{
				Log.Instance.Error((ELogModule)35, (ELogAuthor)21, "OnTagAddOrRemove roleData 为空", default(ReadOnlySpan<(string, object)>));
			}
			EventSystem.Instance.Emit(EEventName.BattleUiEnergyBarVisible, p1: true);
			NeedCursor = false;
			SetUiActive(visibility: false);
			InputDistributeController.Instance.UnBindActions(new _003C_003Ez__ReadOnlyArray<string>(new string[2] { "攻击", "闪避" }), InputAction);
			InputExtraShowCursorCenter.Instance.UnRegisterExtraRefreshData("MoveCursorPanel");
			EventSystem.Instance.Emit(EEventName.RefreshCursor);
		}
	}

	private void InputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		if (TagIdVisible != null)
		{
			BaseTagComponent? gameplayTagComp = GameplayTagComp;
			if (gameplayTagComp != null && gameplayTagComp.HasAnyTag((IEnumerable<int>)TagIdVisible))
			{
				return;
			}
		}
		SetTexBtnIcon();
		if (Info.Instance.IsInKeyBoard())
		{
			NeedCursor = true;
			InputDistributeController.Instance.BindActions(new _003C_003Ez__ReadOnlyArray<string>(new string[2] { "攻击", "闪避" }), InputAction);
			InputExtraShowCursorCenter.Instance.RegisterExtraRefreshData("MoveCursorPanel", this);
			EventSystem.Instance.Emit(EEventName.RefreshCursor);
		}
		else
		{
			NeedCursor = false;
			InputDistributeController.Instance.UnBindActions(new _003C_003Ez__ReadOnlyArray<string>(new string[2] { "攻击", "闪避" }), InputAction);
			InputExtraShowCursorCenter.Instance.UnRegisterExtraRefreshData("MoveCursorPanel");
			EventSystem.Instance.Emit(EEventName.RefreshCursor);
		}
	}

	private void SetTexBtnIcon()
	{
		if (Info.Instance.IsInKeyBoard())
		{
			SetTextureByPath("/Game/Aki/UI/UIResources/Common/Image/UiIconPcBtn/T_IconPcBtn_Mouse2_UI.T_IconPcBtn_Mouse2_UI", TxtBtn);
		}
		else
		{
			SetTextureByPath("/Game/Aki/UI/UIResources/Common/Image/UiIconPcBtn/T_IconPcBtn_XboxL2_UI.T_IconPcBtn_XboxL2_UI", TxtBtn);
		}
	}

	protected override void OnHideBattleChildView()
	{
		if (NeedCursor)
		{
			InputDistributeController.Instance.UnBindActions(new _003C_003Ez__ReadOnlyArray<string>(new string[2] { "攻击", "闪避" }), InputAction);
			InputExtraShowCursorCenter.Instance.UnRegisterExtraRefreshData("MoveCursorPanel");
			EventSystem.Instance.Emit(EEventName.RefreshCursor);
		}
		BattleUiRoleData curRoleData = BattleUiModel.Instance.GetCurRoleData();
		if (curRoleData != null)
		{
			if (TagIdVisible != null && curRoleData.GameplayTagComponent != null)
			{
				int[] tagIdVisible = TagIdVisible;
				foreach (int tagId in tagIdVisible)
				{
					curRoleData.GameplayTagComponent.RemoveTagAddOrRemoveListener(tagId, OnTagAddOrRemove);
				}
			}
			curRoleData.MorphShowSpecialEnergyBar = true;
		}
		else
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)21, "OnBeforeDestroy roleData 为空", default(ReadOnlySpan<(string, object)>));
		}
		if (EventSystem.Instance.Has(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(InputControllerChange)))
		{
			EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(InputControllerChange));
		}
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
	}

	private static void InputAction(string name, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		if ("攻击" == name && actionType == InputDistributeDefine.EActionType.Press)
		{
			InputController.Instance.InputAction(CSharpScript.Game.Input.EInputAction.攻击, EInputState.Press);
		}
		else if ("闪避" == name && actionType == InputDistributeDefine.EActionType.Press)
		{
			InputController.Instance.InputAction(CSharpScript.Game.Input.EInputAction.闪避, EInputState.Press);
		}
	}

	public bool IsShowCursor()
	{
		if (!Info.Instance.IsInKeyBoard())
		{
			return false;
		}
		return NeedCursor;
	}

	public void Tick(float delta)
	{
		if (!IsShowCursor())
		{
			return;
		}
		Vector2D cursorPosition = Global.CharacterController.GetCursorPosition();
		if (cursorPosition == null)
		{
			return;
		}
		Vector2D viewportSize = BattleUiModel.Instance.ViewportSize;
		double num = viewportSize.X * 0.5;
		double num2 = viewportSize.Y * 0.5;
		double num3 = num * (double)MouseSafeAreaX;
		double num4 = num2 * (double)MouseSafeAreaY;
		double num5 = cursorPosition.X - num;
		double num6 = num2 - cursorPosition.Y;
		if (Math.Abs(num5) < num3 && Math.Abs(num6) < num4)
		{
			return;
		}
		float num7 = (float)(Math.Atan2(num6, num5) * 57.295780181884766);
		if (num7 < 0f)
		{
			num7 += 360f;
		}
		ESectorScreen eSectorScreen = (ESectorScreen)((int)Math.Floor((num7 + 22.5f) * (1f / 45f)) % 8);
		if (eSectorScreen != LastSector)
		{
			LastSector = eSectorScreen;
			switch (eSectorScreen)
			{
			case ESectorScreen.Right:
				InputController.Instance.InputAxis(EInputAxis.MoveRight, 1f);
				break;
			case ESectorScreen.UpRight:
				InputController.Instance.InputAxis(EInputAxis.MoveRight, 1f);
				InputController.Instance.InputAxis(EInputAxis.MoveForward, 1f);
				break;
			case ESectorScreen.Up:
				InputController.Instance.InputAxis(EInputAxis.MoveForward, 1f);
				break;
			case ESectorScreen.UpLeft:
				InputController.Instance.InputAxis(EInputAxis.MoveRight, -1f);
				InputController.Instance.InputAxis(EInputAxis.MoveForward, 1f);
				break;
			case ESectorScreen.Left:
				InputController.Instance.InputAxis(EInputAxis.MoveRight, -1f);
				break;
			case ESectorScreen.DowLeft:
				InputController.Instance.InputAxis(EInputAxis.MoveRight, -1f);
				InputController.Instance.InputAxis(EInputAxis.MoveForward, -1f);
				break;
			case ESectorScreen.Down:
				InputController.Instance.InputAxis(EInputAxis.MoveForward, -1f);
				break;
			case ESectorScreen.DownRight:
				InputController.Instance.InputAxis(EInputAxis.MoveRight, 1f);
				InputController.Instance.InputAxis(EInputAxis.MoveForward, -1f);
				break;
			}
		}
	}
}
