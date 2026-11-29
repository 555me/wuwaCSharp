using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PersonalOptionView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PersonalOptionView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PersonalOptionView personalOptionView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					personalOptionView.TitleItem = new PlayerTitleItem();
					UniTask val = personalOptionView.TitleItem.CreateThenShowByActorAsync(((UActorComponent)personalOptionView.GetItem(14)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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
				personalOptionView.TitleItem.Refresh(PersonalModel.Instance.GetDressedPlayerTitleId(), PersonalModel.Instance.GetDressedPlayerTitleLevel(), PersonalModel.Instance.GetSex());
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

	private GenericLayoutNew<PersonalOptionItem>? PersonalOptionItemLayout;

	private PlayerHeadItem? HeadPhotoItem;

	private PlayerTitleItem? TitleItem;

	public PersonalOptionView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIText)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIGridLayout)),
			(10, typeof(UUIText)),
			(11, typeof(UUIText)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIText)),
			(14, typeof(UUIItem)),
			(15, typeof(UUITexture)),
			(16, typeof(UUIItem)),
			(17, typeof(UUITexture)),
			(18, typeof(UUIButtonComponent)),
			(19, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (18, new Action(OnClickXboxButton)) };
	}

	private void OnClickXboxButton()
	{
		string thirdPartyUserId = PlayerInfoModel.Instance.GetThirdPartyUserId();
		if (!string.IsNullOrEmpty(thirdPartyUserId))
		{
			KuroSdkController.Instance.OpenProfileCard(thirdPartyUserId);
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnBirthChange, (Action)OnBirthChange);
		EventSystem.Instance.Add<int>(EEventName.OnHeadIconChange, OnHeadIconChange);
		EventSystem.Instance.Add(EEventName.OnNameChange, (Action)OnNameChange);
		EventSystem.Instance.Add(EEventName.OnSignChange, (Action)OnSignChange);
		EventSystem.Instance.Add(EEventName.OnPlayerTitleChange, (Action)RefreshPlayerTitle);
		EventSystem.Instance.Add(EEventName.OnCardChange, (Action)OnCardChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnBirthChange, (Action)OnBirthChange);
		EventSystem.Instance.Remove(EEventName.OnHeadIconChange, (Delegate)new Action<int>(OnHeadIconChange));
		EventSystem.Instance.Remove(EEventName.OnNameChange, (Action)OnNameChange);
		EventSystem.Instance.Remove(EEventName.OnSignChange, (Action)OnSignChange);
		EventSystem.Instance.Remove(EEventName.OnPlayerTitleChange, (Action)RefreshPlayerTitle);
		EventSystem.Instance.Remove(EEventName.OnCardChange, (Action)OnCardChange);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		HeadPhotoItem = new PlayerHeadItem(((UActorComponent)GetItem(0)).GetOwner());
		RefreshOptions();
		RefreshPlayerName();
		RefreshSign();
		int? playerLevel = FunctionModel.Instance.GetPlayerLevel();
		if (playerLevel.HasValue)
		{
			GetText(5).SetText(playerLevel.ToString(), true);
		}
		RefreshIcon();
		RefreshPlayStationItem();
		GetText(4).SetText("", true);
		LguiUtil.Instance.SetLocalText(GetText(10), "SetPersonalData");
		RefreshCard();
	}

	private ILayoutItem<PersonalOptionItem> InitPersonalOptionItem(object optionId, UUIItem uiItem, int index)
	{
		PersonalOptionItem personalOptionItem = new PersonalOptionItem(uiItem);
		personalOptionItem.Refresh((int)optionId, isSelected: false, index);
		return new LayoutItem<PersonalOptionItem>
		{
			Key = index,
			Value = personalOptionItem
		};
	}

	protected override void OnAfterShow()
	{
	}

	private void RefreshIcon()
	{
		int headIconId = PlayerInfoModel.Instance.GetHeadIconId();
		HeadPhotoItem.RefreshByRoleId(headIconId);
	}

	private void RefreshPlayStationItem()
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		if (KuroSdkController.Instance.NeedShowThirdPartyId())
		{
			string? thirdPartyUserId = PlayerInfoModel.Instance.GetThirdPartyUserId();
			string thirdPartyOnlineId = PlayerInfoModel.Instance.GetThirdPartyOnlineId();
			bool flag = thirdPartyUserId != "";
			UUIItem? item = GetItem(12);
			if (item != null)
			{
				item.SetUIActive(flag && Info.Instance.IsPs5Platform());
			}
			UUITexture? texture = GetTexture(15);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(flag && Info.Instance.IsPs5Platform());
			}
			if (flag && Info.Instance.IsPs5Platform())
			{
				UUIText? text = GetText(13);
				if (text != null)
				{
					text.SetText(thirdPartyOnlineId, true);
				}
			}
			UUIButtonComponent? button = GetButton(18);
			if (button != null)
			{
				UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
				if (val != null)
				{
					val.SetUIActive(flag && Info.Instance.IsXboxPlatform());
				}
			}
			if (flag && Info.Instance.IsXboxPlatform())
			{
				UUIText? text2 = GetText(19);
				if (text2 != null)
				{
					text2.SetText(thirdPartyOnlineId, true);
				}
			}
			UUIItem? item2 = GetItem(16);
			if (item2 != null)
			{
				item2.SetUIActive(!flag);
			}
		}
		else
		{
			UUIItem? item3 = GetItem(12);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
			UUITexture? texture2 = GetTexture(15);
			if (texture2 != null)
			{
				((UUIItem)texture2).SetUIActive(false);
			}
			UUIItem? item4 = GetItem(16);
			if (item4 != null)
			{
				item4.SetUIActive(false);
			}
		}
	}

	private void RefreshPlayerName()
	{
		string playerName = FunctionModel.Instance.GetPlayerName();
		if (playerName != null)
		{
			GetText(2).SetText(playerName, true);
		}
	}

	private void RefreshSign()
	{
		string signature = PersonalModel.Instance.GetSignature();
		UUIText text = GetText(11);
		if (signature != null && signature != "")
		{
			text.SetText(signature, true);
		}
		else
		{
			LguiUtil.Instance.SetLocalText(text, "EmptySign");
		}
	}

	private void RefreshCard()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		int curCardId = PersonalModel.Instance.GetCurCardId();
		Nullable config = ConfigBackgroundCardById.GetConfig(curCardId, true);
		if (config.HasValue)
		{
			BackgroundCard value = config.Value;
			SetTextureByPath(value.FunctionViewCardPath, GetTexture(17));
		}
	}

	private void OnBirthChange()
	{
		RefreshOptions();
	}

	private void OnHeadIconChange(int roleId)
	{
		RefreshIcon();
	}

	private void OnNameChange()
	{
		RefreshPlayerName();
	}

	private void OnSignChange()
	{
		RefreshSign();
	}

	private void RefreshPlayerTitle()
	{
		TitleItem?.Refresh(PersonalModel.Instance.GetDressedPlayerTitleId(), PersonalModel.Instance.GetDressedPlayerTitleLevel(), PersonalModel.Instance.GetSex());
	}

	private void OnCardChange()
	{
		RefreshCard();
	}

	protected void RefreshOptions()
	{
		List<int> list = new List<int>();
		list.Add(6);
		if (FunctionModel.Instance.IsOpen(10061))
		{
			list.Add(7);
		}
		if (FunctionModel.Instance.IsOpen(10082))
		{
			list.Add(14);
		}
		list.Add(8);
		list.Add(9);
		list.Add(10);
		if (!Info.Instance.IsHomeConsolePlatform())
		{
			list.Add(11);
		}
		if (FunctionModel.Instance.IsOpen(10060))
		{
			list.Add(15);
		}
		if (PersonalOptionItemLayout == null)
		{
			PersonalOptionItemLayout = new GenericLayoutNew<PersonalOptionItem>((UUILayoutBase)(object)GetGridLayout(9), InitPersonalOptionItem);
		}
		PersonalOptionItemLayout.ClearChildren();
		list.Sort((int a, int b) =>
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			PersonalTips value = ConfigPersonalTipsById.GetConfig(a, true).Value;
			PersonalTips value2 = ConfigPersonalTipsById.GetConfig(b, true).Value;
			return value.Sort - value2.Sort;
		});
		PersonalOptionItemLayout.RebuildLayoutByDataNew(list);
	}

	protected override void OnBeforeDestroy()
	{
		if (PersonalOptionItemLayout != null)
		{
			PersonalOptionItemLayout.ClearChildren();
			PersonalOptionItemLayout = null;
		}
		if (TitleItem != null)
		{
			TitleItem.Destroy();
			TitleItem = null;
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		int num = 3;
		if (FunctionModel.Instance.IsOpen(10061))
		{
			num++;
		}
		if (FunctionModel.Instance.IsOpen(10082))
		{
			num++;
		}
		UUIItem grid = PersonalOptionItemLayout.GetGrid(num);
		if (grid != null)
		{
			return new UUIItem[2] { grid, grid };
		}
		return null;
	}
}
