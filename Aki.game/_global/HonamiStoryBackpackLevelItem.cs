using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HonamiStoryBackpackLevelItem : UiPanelBase
{
	private enum EItem
	{
		TxtPower,
		TxtLevel,
		TxtNum,
		BtnUpdate,
		Bar,
		PowerItem,
		StateSprite,
		Niagara,
		SpriteMax,
		TexBg,
		PanelTips,
		TxtName
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryBackpackLevelItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryBackpackLevelItem honamiStoryBackpackLevelItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					honamiStoryBackpackLevelItem.PowerItem = new HonamiStoryLevelPowerItem();
					UniTask val = honamiStoryBackpackLevelItem.PowerItem.CreateThenShowByActorAsync(((UActorComponent)honamiStoryBackpackLevelItem.GetItem(5)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const int ADD_FRAME = 9;

	private const int DOWN_FRAME = 6;

	private bool ActivityOpen;

	private bool IsAnimOn;

	private int OldValue;

	private int CurValue;

	private int NewValue;

	private bool IsAdd;

	private LevelSequencePlayer? LevelSequencePlayer;

	private TimerHandle? AnimTimerHandle;

	private int FrameCount;

	private HonamiStoryLevelPowerItem? PowerItem;

	private readonly bool IsInDungeon;

	public HonamiStoryBackpackLevelItem(bool isInDungeon)
	{
		IsInDungeon = isInDungeon;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIItem)),
			(6, typeof(UUISprite)),
			(7, typeof(UUINiagara)),
			(8, typeof(UUISprite)),
			(9, typeof(UUITexture)),
			(11, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action(OnClickedUpdate)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__16))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeShow()
	{
		ActivityOpen = HonamiStoryModel.Instance.GetActivityData(needErrorLog: false)?.GetPreGuideQuestFinishState() ?? false;
		PowerItem?.RefreshPowerVisible(ActivityOpen);
		RefreshLifeSupport();
		RefreshPowerLevel(needAnim: false, isAdd: false, 0, 0);
		CheckCanUpgrade();
		EventSystem.Instance.Add(EEventName.OnHonamiStoryLifeSupportLevelUp, (Action)ShowSuccessPanel);
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove(EEventName.OnHonamiStoryLifeSupportLevelUp, (Action)ShowSuccessPanel);
	}

	public void RefreshLifeSupport()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		int lifeSupportMaxLevel = HonamiStoryModel.Instance.GetPlayerData().GetLifeSupportMaxLevel();
		int lifeSupportLevel = HonamiStoryModel.Instance.GetPlayerData().LifeSupportLevel;
		bool flag = FunctionModel.Instance.IsOpen(10122);
		bool flag2 = (!IsInDungeon && lifeSupportLevel < lifeSupportMaxLevel) & flag;
		bool flag3 = HonamiStoryUtil.CheckInHonamiStoryDungeon();
		UUIButtonComponent? button = GetButton(3);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(flag2);
		}
		string resourceId = (flag2 ? "T_BackpackUpdateBgB" : "T_BackpackUpdateBg");
		string path = UiResourceConfig.Instance.GetResourcePath(resourceId) ?? string.Empty;
		SetTextureByPath(path, GetTexture(9));
		bool flag4 = FunctionModel.Instance.IsOpen(10105);
		UUIText? text = GetText(1);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(flag4 && lifeSupportLevel != lifeSupportMaxLevel);
		}
		UUISprite? sprite = GetSprite(8);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(flag4 && lifeSupportLevel == lifeSupportMaxLevel);
		}
		string text2 = (flag4 ? "HonamiStory_TableValue_1" : "HonamiStory_TableValue_0");
		UUIText? text3 = GetText(11);
		if (text3 != null)
		{
			text3.ShowTextNew(text2);
		}
		if (flag4 && lifeSupportLevel != lifeSupportMaxLevel)
		{
			UUIText? text4 = GetText(1);
			if (text4 != null)
			{
				text4.SetText($"{lifeSupportLevel}", true);
			}
		}
		EFormationAttributeId attrId = EFormationAttributeId.HonamiStoryLifeSupport;
		if (flag3)
		{
			float value = FormationAttributeController.Instance.GetValue(attrId);
			float max = FormationAttributeController.Instance.GetMax(attrId);
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "HonamiStory_LifeSupport_Value", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { value, max }));
			UUISprite? sprite2 = GetSprite(4);
			if (sprite2 != null)
			{
				sprite2.SetFillAmount(value / max);
			}
		}
		else
		{
			int curMaxValue = HonamiStoryModel.Instance.GetPlayerData().GetCurMaxValue();
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "HonamiStory_LifeSupport_Value", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { curMaxValue, curMaxValue }));
			UUISprite? sprite3 = GetSprite(4);
			if (sprite3 != null)
			{
				sprite3.SetFillAmount((float)(curMaxValue / curMaxValue));
			}
		}
		string lifeSupportIcon = HonamiStoryModel.Instance.GetPlayerData().GetLifeSupportIcon();
		SetSpriteByPath(lifeSupportIcon, GetSprite(6), setSize: false);
	}

	public void RefreshPowerLevel(bool needAnim, bool isAdd, int oldValue, int newValue)
	{
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected Obj, but got Unknown
		if (!ActivityOpen)
		{
			return;
		}
		if (!needAnim)
		{
			if (newValue != 0)
			{
				UUIText? text = GetText(0);
				if (text != null)
				{
					text.SetText($"{newValue}", true);
				}
				return;
			}
			int powerLevel = HonamiStoryModel.Instance.GetPlayerData().PowerLevel;
			UUIText? text2 = GetText(0);
			if (text2 != null)
			{
				text2.SetText($"{powerLevel}", true);
			}
			return;
		}
		FrameCount = 0;
		IsAdd = isAdd;
		NewValue = newValue;
		if (AnimTimerHandle != null)
		{
			if (AnimTimerHandle.Valid())
			{
				TimerSystem.GameplayTimeInstance.Remove(AnimTimerHandle);
			}
			OldValue = CurValue;
		}
		else
		{
			OldValue = oldValue;
		}
		AnimTimerHandle = TimerSystem.GameplayTimeInstance.Next((TTimerAction)OnPowerAnim, (Stat)null, (string)null);
		if (isAdd)
		{
			LevelSequencePlayer?.PlayOrReplaySequenceByName("Up");
			LevelSequencePlayer? levelSequencePlayer = LevelSequencePlayer;
			if (levelSequencePlayer != null && levelSequencePlayer.IsPlayingSequence("Down"))
			{
				LevelSequencePlayer?.StopSequenceByKey("Down");
			}
		}
		else
		{
			LevelSequencePlayer?.PlayOrReplaySequenceByName("Down");
			LevelSequencePlayer? levelSequencePlayer2 = LevelSequencePlayer;
			if (levelSequencePlayer2 != null && levelSequencePlayer2.IsPlayingSequence("Up"))
			{
				LevelSequencePlayer?.StopSequenceByKey("Up");
			}
		}
	}

	public void SetIsEnable(bool value)
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAlpha(value ? 1f : 0.4f);
		}
		UUIButtonComponent? button = GetButton(3);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(value);
		}
	}

	public void CheckCanUpgrade()
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		HonamiStoryActivityData activityData = HonamiStoryModel.Instance.GetActivityData();
		if (activityData == null || !FunctionModel.Instance.IsOpen(10122))
		{
			return;
		}
		int lifeSupportLevel = HonamiStoryModel.Instance.GetPlayerData().LifeSupportLevel;
		int lifeSupportMaxLevel = HonamiStoryModel.Instance.GetPlayerData().GetLifeSupportMaxLevel();
		if (IsInDungeon || lifeSupportLevel >= lifeSupportMaxLevel)
		{
			UUINiagara? uiNiagara = GetUiNiagara(7);
			if (uiNiagara != null)
			{
				((UUIItem)uiNiagara).SetUIActive(false);
			}
			return;
		}
		int curLevelId = HonamiStoryModel.Instance.GetPlayerData().GetCurLevelId(lifeSupportLevel);
		HonamiStoryLifeSupport value = HonamiStoryConfig.Instance.GetLifeSupport(curLevelId).Value;
		Dictionary<int, int> dictionary = value.ConsumeItems();
		int? num = null;
		if (dictionary.TryGetValue(activityData.OutCoinItemId, out var value2))
		{
			num = value2;
		}
		int currencyCount = HonamiStoryModel.Instance.GetCurrencyCount();
		bool flag = num.HasValue && num <= currencyCount;
		if (flag == IsAnimOn)
		{
			return;
		}
		IsAnimOn = flag;
		if (flag)
		{
			LevelSequencePlayer?.PlayLevelSequenceByName("Tips_Circle");
			return;
		}
		UUINiagara? uiNiagara2 = GetUiNiagara(7);
		if (uiNiagara2 != null)
		{
			((UUIItem)uiNiagara2).SetUIActive(false);
		}
	}

	private void OnClickedUpdate()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		if (IsInDungeon)
		{
			return;
		}
		int lifeSupportLevel = HonamiStoryModel.Instance.GetPlayerData().LifeSupportLevel;
		int lifeSupportMaxLevel = HonamiStoryModel.Instance.GetPlayerData().GetLifeSupportMaxLevel();
		if (lifeSupportLevel >= lifeSupportMaxLevel)
		{
			return;
		}
		int num = lifeSupportLevel + 1;
		int num2 = lifeSupportLevel + 1;
		int id = num + 1;
		HonamiStoryActivityData activityData = HonamiStoryModel.Instance.GetActivityData();
		if (activityData != null)
		{
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(activityData.OutCoinItemId);
			HonamiStoryLifeSupport value = HonamiStoryConfig.Instance.GetLifeSupport(num).Value;
			Dictionary<int, int> dictionary = value.ConsumeItems();
			int? num3 = null;
			if (dictionary.TryGetValue(activityData.OutCoinItemId, out var value2))
			{
				num3 = value2;
			}
			value = HonamiStoryConfig.Instance.GetLifeSupport(num).Value;
			int steadyValue = value.SteadyValue;
			value = HonamiStoryConfig.Instance.GetLifeSupport(id).Value;
			int steadyValue2 = value.SteadyValue;
			ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(activityData.OutCoinItemId);
			string value3 = string.Empty;
			if (itemConfigData != null && !string.IsNullOrEmpty(itemConfigData.IconSmall))
			{
				value3 = itemConfigData.IconSmall;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<texture=");
			stringBuilder.Append(value3);
			stringBuilder.Append("/>");
			int valueOrDefault = num3.GetValueOrDefault();
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.HonamiStoryLifeSupportLevelConfirm);
			confirmBoxDataNew.SetTextArgs(valueOrDefault.ToString(), stringBuilder.ToString(), num2.ToString(), steadyValue.ToString(), steadyValue2.ToString());
			confirmBoxDataNew.FunctionMap.Add(2, RequestForUpgrade);
			if (itemCountByConfigId < valueOrDefault)
			{
				confirmBoxDataNew.SetTipsBgRed = true;
				confirmBoxDataNew.SetTableTextArgNew("Text_NotEnoughItem_Text");
				confirmBoxDataNew.InteractionMap.Add(1, value: false);
			}
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}

	private void RequestForUpgrade()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith<bool>(HonamiStoryController.Instance.RequestHonamiStoryLifeSupportUp(), (Action<bool>)((bool _) =>
		{
			RefreshLifeSupport();
		}));
	}

	private void ShowSuccessPanel()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		CheckCanUpgrade();
		int lifeSupportLevel = HonamiStoryModel.Instance.GetPlayerData().LifeSupportLevel;
		int lifeSupportMaxLevel = HonamiStoryModel.Instance.GetPlayerData().GetLifeSupportMaxLevel();
		HonamiStoryLifeSupport value = HonamiStoryConfig.Instance.GetLifeSupport(lifeSupportLevel).Value;
		int steadyValue = value.SteadyValue;
		value = HonamiStoryConfig.Instance.GetLifeSupport(lifeSupportLevel + 1).Value;
		int steadyValue2 = value.SteadyValue;
		List<IAttributeInfo> list = new List<IAttributeInfo>();
		AttributeInfo item = new AttributeInfo
		{
			Name = "HonamiStory_Tech_TalentTreeTips",
			ShowArrow = true,
			PreText = steadyValue.ToString(),
			CurText = steadyValue2.ToString()
		};
		list.Add(item);
		LevelUpSuccessAttributeData data = new LevelUpSuccessAttributeData
		{
			LevelInfo = new LevelInfo
			{
				PreUpgradeLv = lifeSupportLevel - 1,
				UpgradeLv = lifeSupportLevel,
				FormatStringId = "Text_LevelShow_Text",
				IsMaxLevel = (lifeSupportLevel == lifeSupportMaxLevel)
			},
			WiderScrollView = true,
			AttributeInfo = list
		};
		RoleLevelUpSuccessController.Instance.OpenSuccessAttributeView(data);
	}

	private void OnPowerAnim(float _)
	{
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected Obj, but got Unknown
		FrameCount++;
		int num = (IsAdd ? 9 : 6);
		CurValue = (IsAdd ? ((int)Math.Ceiling((float)OldValue + (float)((NewValue - OldValue) * FrameCount) / (float)num)) : ((int)Math.Floor((float)OldValue - (float)((OldValue - NewValue) * FrameCount) / (float)num)));
		if (IsAdd)
		{
			CurValue = Math.Min(NewValue, CurValue);
		}
		else
		{
			CurValue = Math.Max(NewValue, CurValue);
		}
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText($"{CurValue}", true);
		}
		if (FrameCount < num)
		{
			AnimTimerHandle = TimerSystem.GameplayTimeInstance.Next((TTimerAction)OnPowerAnim, (Stat)null, (string)null);
		}
		else
		{
			AnimTimerHandle = null;
		}
	}
}
