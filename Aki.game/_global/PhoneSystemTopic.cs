using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.PhoneMessage;
using CSharpScript.Game.Module.UiNavigation;
using CSharpScript.Game.Module.UiNavigation.UIComponent;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhoneSystemTopic : UiPanelBase
{
	private enum EComponent
	{
		TexChatBg,
		LeftChatItem,
		RightChatItem,
		TexTitle,
		TogATxt,
		TogATxt1,
		TogATxt2,
		TogBTxt,
		TexTitleR,
		TexModelT,
		TexModelTPrefab,
		TexSkinL,
		TexSkinLPrefab,
		TexSkinRT,
		TexSkinRTPrefab,
		TexFitter,
		Item1,
		TexSelected,
		Item2,
		Item3,
		Item4,
		TexSkinR,
		TexSkinRTopicShow,
		PnlPetContent,
		SprTxtNameRBg
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateCharmAndPlayAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneSystemTopic _003C_003E4__this;

		public string spinepre;

		public UUIItem petItem;

		public int charmId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneSystemTopic CS_0024_003C_003E8__locals4 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = CS_0024_003C_003E8__locals4.CharmPanel.CreateThenShowByPathAsync(spinepre, petItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCharmAndPlayAsync_003Ed__20>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals4.CharmPanel.Play(charmId);
				HotKeyComponentUtil.SetupComponents(CS_0024_003C_003E8__locals4.RootItem, EHotKeyCacheKey.PhonePetInteractCallback, (PhonePetInteractComponent component) =>
				{
					component.SetDataCallback(() =>
					{
						CS_0024_003C_003E8__locals4.CharmPanel.TriggerInteract();
						return 0;
					});
				});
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateTitle1AndPlayAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneSystemTopic _003C_003E4__this;

		public string prefabPath;

		public UUIItem parentItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneSystemTopic phoneSystemTopic = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = phoneSystemTopic.title1pre.CreateThenShowByPathAsync(prefabPath, parentItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateTitle1AndPlayAsync_003Ed__24>(ref val2, ref this);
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
				UUIItem rootItem = phoneSystemTopic.title1pre.GetRootItem();
				if (rootItem != null && ((UnrealObject)rootItem).IsValid())
				{
					phoneSystemTopic.title1SeqPlayer?.Clear();
					phoneSystemTopic.title1SeqPlayer = new LevelSequencePlayer(rootItem);
					phoneSystemTopic.title1SeqPlayer.PlayLevelSequenceByName("Idle");
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateTitle2AndPlayAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneSystemTopic _003C_003E4__this;

		public string prefabPath;

		public UUIItem parentItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneSystemTopic phoneSystemTopic = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = phoneSystemTopic.title2pre.CreateThenShowByPathAsync(prefabPath, parentItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateTitle2AndPlayAsync_003Ed__25>(ref val2, ref this);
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
				UUIItem rootItem = phoneSystemTopic.title2pre.GetRootItem();
				if (rootItem != null && ((UnrealObject)rootItem).IsValid())
				{
					phoneSystemTopic.title2SeqPlayer?.Clear();
					phoneSystemTopic.title2SeqPlayer = new LevelSequencePlayer(rootItem);
					phoneSystemTopic.title2SeqPlayer.PlayLevelSequenceByName("Idle");
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneSystemTopic _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneSystemTopic phoneSystemTopic = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phoneSystemTopic.LeftChatItem = new SettingPanelChatItem();
					phoneSystemTopic.RightChatItem = new SettingPanelChatRightItem();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						phoneSystemTopic.LeftChatItem.CreateThenShowByActorAsync(((UActorComponent)phoneSystemTopic.GetItem(1)).GetOwner()),
						phoneSystemTopic.RightChatItem.CreateThenShowByActorAsync(((UActorComponent)phoneSystemTopic.GetItem(2)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val2, ref this);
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
				phoneSystemTopic.SetSpineByCharmId(PhoneMsgModel.Instance.CurrentUsingChatCharmId);
				phoneSystemTopic.RefreshThemeId(PhoneMsgModel.Instance.CurrentUsingChatThemeId);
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

	public SettingPanelChatItem? LeftChatItem;

	public SettingPanelChatRightItem? RightChatItem;

	private PhoneSystemCharm? CharmPanel;

	private string? charmPrepath = "";

	private UiPanelBase? title1pre;

	private UiPanelBase? title2pre;

	private UiPanelBase? leftchatpre;

	private UiPanelBase? rightchatpre;

	private string title1prepath = "";

	private string? title2prepath = "";

	private string? leftchatprepath = "";

	private string? rightchatprepath = "";

	private LevelSequencePlayer? title1SeqPlayer;

	private LevelSequencePlayer? title2SeqPlayer;

	private string currenttitlepre = "";

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUIText)),
			(8, typeof(UUIText)),
			(9, typeof(UUITexture)),
			(10, typeof(UUIItem)),
			(11, typeof(UUITexture)),
			(12, typeof(UUIItem)),
			(13, typeof(UUITexture)),
			(14, typeof(UUIItem)),
			(15, typeof(UUISprite)),
			(16, typeof(UUITexture)),
			(17, typeof(UUISprite)),
			(18, typeof(UUITexture)),
			(19, typeof(UUITexture)),
			(20, typeof(UUITexture)),
			(21, typeof(UUITexture)),
			(22, typeof(UUITexture)),
			(23, typeof(UUIItem)),
			(24, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)>();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__17))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetChatBg(string chatBgPath)
	{
		UUITexture texture = GetTexture(0);
		SetTextureByPath(chatBgPath, texture);
	}

	public void SetSpineByCharmId(int charmId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		Nullable chatCharmConfig = PhoneMsgConfig.Instance.GetChatCharmConfig(charmId);
		if (!chatCharmConfig.HasValue)
		{
			return;
		}
		ChatCharm value = chatCharmConfig.Value;
		string spinepre = value.Spinepre;
		UUIItem item = GetItem(23);
		if (item == null)
		{
			return;
		}
		if (spinepre == "")
		{
			if (item != null)
			{
				item.SetUIActive(false);
			}
			CharmPanel?.SetActive(visibility: false);
			return;
		}
		if (item != null)
		{
			item.SetUIActive(true);
		}
		if (charmPrepath != spinepre)
		{
			CharmPanel?.Destroy();
			CharmPanel = new PhoneSystemCharm();
			charmPrepath = spinepre;
			CreateCharmAndPlayAsync(spinepre, item, charmId);
		}
		else
		{
			CharmPanel?.SetActive(visibility: true);
			CharmPanel?.Play(charmId);
		}
	}

	[AsyncStateMachine(typeof(_003CCreateCharmAndPlayAsync_003Ed__20))]
	private UniTask CreateCharmAndPlayAsync(string spinepre, UUIItem petItem, int charmId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCharmAndPlayAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.spinepre = spinepre;
		obj.petItem = petItem;
		obj.charmId = charmId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCharmAndPlayAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void TriggerCharmInteract()
	{
		CharmPanel?.TriggerInteract();
	}

	protected override void OnBeforeDestroy()
	{
		CharmPanel?.Destroy();
		CharmPanel = null;
		title1SeqPlayer?.Clear();
		title1SeqPlayer = null;
		title2SeqPlayer?.Clear();
		title2SeqPlayer = null;
	}

	public void RefreshThemeId(int themeId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		Nullable chatThemeConfig = PhoneMsgConfig.Instance.GetChatThemeConfig(themeId);
		if (!chatThemeConfig.HasValue)
		{
			return;
		}
		SetTopicTexture(themeId);
		ChatTheme value = chatThemeConfig.Value;
		string text = value.TogChatItemATextcol(3);
		value = chatThemeConfig.Value;
		string text2 = value.TogChatItemATextcol(0);
		value = chatThemeConfig.Value;
		string text3 = value.TogChatItemBTextcol(3);
		value = chatThemeConfig.Value;
		string text4 = value.TogChatItemBTextcol(0);
		value = chatThemeConfig.Value;
		string txtTitle = value.TxtTitle1;
		value = chatThemeConfig.Value;
		string txtTitle2 = value.TxtTitle2;
		if (text != "")
		{
			((UUIItem)GetText(4)).SetColor(FColor.FromHex(text));
		}
		if (text2 != "")
		{
			((UUIItem)GetText(7)).SetColor(FColor.FromHex(text2));
		}
		if (text3 != "")
		{
			((UUIItem)GetText(5)).SetColor(FColor.FromHex(text3));
		}
		if (text4 != "")
		{
			((UUIItem)GetText(6)).SetColor(FColor.FromHex(text4));
		}
		if (txtTitle != "")
		{
			((UUIItem)GetText(3)).SetColor(FColor.FromHex(txtTitle));
		}
		if (txtTitle2 != "")
		{
			((UUIItem)GetText(8)).SetColor(FColor.FromHex(txtTitle2));
		}
		value = chatThemeConfig.Value;
		string bgTitle = value.BgTitle1;
		value = chatThemeConfig.Value;
		string prefabTitle = value.PrefabTitle1;
		UUITexture texture = GetTexture(9);
		UUIItem item = GetItem(10);
		if (bgTitle != "" && texture != null)
		{
			SetTextureByPath(bgTitle, texture);
			title1pre?.SetActive(visibility: false);
		}
		else if (prefabTitle != "" && item != null)
		{
			if (title1prepath != prefabTitle)
			{
				title1pre?.Destroy();
				title1pre = new UiPanelBase();
				CreateTitle1AndPlayAsync(prefabTitle, item);
				title1prepath = prefabTitle;
			}
			title1pre?.SetActive(visibility: true);
			if (texture != null)
			{
				SetTextureByPath(PhoneMsgModel.Instance.GetEmptyTexturePath(), texture);
			}
		}
		value = chatThemeConfig.Value;
		string bgTitle2 = value.BgTitle2;
		value = chatThemeConfig.Value;
		string prefabTitle2 = value.PrefabTitle2;
		UUITexture texture2 = GetTexture(13);
		UUIItem item2 = GetItem(14);
		if (bgTitle2 != "" && texture2 != null)
		{
			SetTextureByPath(bgTitle2, texture2);
			title2pre?.SetActive(visibility: false);
		}
		else if (prefabTitle2 != "" && item2 != null)
		{
			if (title2prepath != prefabTitle2)
			{
				title2pre?.Destroy();
				title2pre = new UiPanelBase();
				CreateTitle2AndPlayAsync(prefabTitle2, item2);
				title2prepath = prefabTitle2;
			}
			title2pre?.SetActive(visibility: true);
			if (texture2 != null)
			{
				SetTextureByPath(PhoneMsgModel.Instance.GetEmptyTexturePath(), texture2);
			}
		}
		value = chatThemeConfig.Value;
		string bgLeftChat = value.BgLeftChat;
		value = chatThemeConfig.Value;
		string prefabLeftChat = value.PrefabLeftChat;
		UUITexture texture3 = GetTexture(11);
		UUIItem item3 = GetItem(12);
		if (bgLeftChat != "" && texture3 != null)
		{
			SetTextureByPath(bgLeftChat, texture3);
			leftchatpre?.SetActive(visibility: false);
		}
		else if (prefabLeftChat != "" && item3 != null)
		{
			if (leftchatprepath != prefabLeftChat)
			{
				leftchatpre?.Destroy();
				leftchatpre = new UiPanelBase();
				leftchatpre.CreateThenShowByPathAsync(prefabLeftChat, item3);
				leftchatprepath = prefabLeftChat;
			}
			leftchatpre?.SetActive(visibility: true);
			if (texture3 != null)
			{
				SetTextureByPath(PhoneMsgModel.Instance.GetEmptyTexturePath(), texture3);
			}
		}
		value = chatThemeConfig.Value;
		string bgName = value.BgName;
		UUISprite sprite = GetSprite(24);
		if (bgName != "" && sprite != null)
		{
			SetSpriteByPath(bgName, sprite, setSize: false);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(true);
			}
		}
		else if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		bool flag = PhoneMsgModel.Instance.IsDefaultTheme(themeId);
		UUITexture? texture4 = GetTexture(21);
		if (texture4 != null)
		{
			((UUIItem)texture4).SetUIActive(flag);
		}
		UUITexture? texture5 = GetTexture(22);
		if (texture5 != null)
		{
			((UUIItem)texture5).SetUIActive(!flag);
		}
	}

	[AsyncStateMachine(typeof(_003CCreateTitle1AndPlayAsync_003Ed__24))]
	private UniTask CreateTitle1AndPlayAsync(string prefabPath, UUIItem parentItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateTitle1AndPlayAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.prefabPath = prefabPath;
		obj.parentItem = parentItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateTitle1AndPlayAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateTitle2AndPlayAsync_003Ed__25))]
	private UniTask CreateTitle2AndPlayAsync(string prefabPath, UUIItem parentItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateTitle2AndPlayAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.prefabPath = prefabPath;
		obj.parentItem = parentItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateTitle2AndPlayAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetTopicTexture(int themeId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		Nullable chatThemeConfig = PhoneMsgConfig.Instance.GetChatThemeConfig(themeId);
		if (chatThemeConfig.HasValue)
		{
			ChatTheme value = chatThemeConfig.Value;
			string bgSelected = value.BgSelected;
			UUISprite sprite = GetSprite(17);
			if (bgSelected != "" && sprite != null)
			{
				SetSpriteByPath(bgSelected, sprite, setSize: false);
			}
			value = chatThemeConfig.Value;
			string bgFilterNml = value.BgFilterNml;
			UUISprite sprite2 = GetSprite(15);
			if (bgFilterNml != "" && sprite2 != null)
			{
				SetSpriteByPath(bgFilterNml, sprite2, setSize: false);
			}
			value = chatThemeConfig.Value;
			string togChatItemASel = value.TogChatItemASel;
			UUITexture texture = GetTexture(16);
			if (togChatItemASel != "" && texture != null)
			{
				SetTextureByPath(togChatItemASel, texture);
			}
			value = chatThemeConfig.Value;
			string togChatItemBSel = value.TogChatItemBSel;
			UUITexture texture2 = GetTexture(18);
			if (togChatItemBSel != "" && texture2 != null)
			{
				SetTextureByPath(togChatItemBSel, texture2);
			}
			value = chatThemeConfig.Value;
			string togChatItemBNml = value.TogChatItemBNml;
			UUITexture texture3 = GetTexture(19);
			if (togChatItemBNml != "" && texture3 != null)
			{
				SetTextureByPath(togChatItemBNml, texture3);
			}
			value = chatThemeConfig.Value;
			string togChatItemANml = value.TogChatItemANml;
			UUITexture texture4 = GetTexture(20);
			if (togChatItemANml != "" && texture4 != null)
			{
				SetTextureByPath(togChatItemANml, texture4);
			}
		}
	}
}
