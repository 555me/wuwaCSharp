using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.PhoneMessage;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SettingPanelChatRightItem : UiPanelBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass7_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CTryLoadDynamicDialogNode_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass7_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0055: Unknown result type (might be due to invalid IL or missing references)
				//IL_005a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0061: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0025: Unknown result type (might be due to invalid IL or missing references)
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass7_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.TryLoadDynamicDialogNodeAsync(obj.path);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CTryLoadDynamicDialogNode_003Eb__0_003Ed>(ref val2, ref this);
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

		public SettingPanelChatRightItem _003C_003E4__this;

		public string path;

		[AsyncStateMachine(typeof(_003C_003CTryLoadDynamicDialogNode_003Eb__0_003Ed))]
		internal UniTask _003CTryLoadDynamicDialogNode_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CTryLoadDynamicDialogNode_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CTryLoadDynamicDialogNode_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CTryLoadDynamicDialogNodeAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SettingPanelChatRightItem _003C_003E4__this;

		public string path;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SettingPanelChatRightItem settingPanelChatRightItem = _003C_003E4__this;
			try
			{
				Awaiter<AActor> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d3;
				}
				UUIItem item = settingPanelChatRightItem.GetItem(21);
				item.SetUIActive(false);
				if (!string.IsNullOrEmpty(path))
				{
					if (settingPanelChatRightItem.DynamicDialogActor != null && ((UnrealObject)settingPanelChatRightItem.DynamicDialogActor).IsValid())
					{
						ULGUIBPLibrary.DestroyActorWithHierarchy(settingPanelChatRightItem.DynamicDialogActor, true);
						settingPanelChatRightItem.DynamicDialogActor = null;
					}
					item.SetUIActive(true);
					val = LguiUtil.Instance.LoadPrefabByAsync(path, item, null, (EResourceLoadPriority)100).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CTryLoadDynamicDialogNodeAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_00d3;
				}
				goto end_IL_000e;
				IL_00d3:
				AActor result = val.GetResult();
				settingPanelChatRightItem.DynamicDialogActor = result;
				if (settingPanelChatRightItem.DynamicDialogActor != null && ((UnrealObject)settingPanelChatRightItem.DynamicDialogActor).IsValid())
				{
					TArray<UActorComponent> val2 = settingPanelChatRightItem.DynamicDialogActor.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
					if (val2 != null && val2.Num() > 0)
					{
						UActorComponent val3 = val2.Get(0);
						UUIItem uiItem = (UUIItem)(object)((val3 is UUIItem) ? val3 : null);
						settingPanelChatRightItem.DialogSequencePlayer = new LevelSequencePlayer(uiItem);
					}
					settingPanelChatRightItem.DialogSequencePlayer?.PlayLevelSequenceByName("Idle");
				}
				end_IL_000e:;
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

	private AActor? DynamicDialogActor;

	private LevelSequencePlayer? DialogSequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUITexture)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUITexture)),
			(10, typeof(UUISprite)),
			(11, typeof(UUIText)),
			(21, typeof(UUIItem))
		};
	}

	public void InitView()
	{
		RefreshSpeakerInfo();
	}

	private void RefreshSpeakerInfo()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		int value = RoleModel.Instance.GetCurSelectMainRoleId().Value;
		int roleSkinIdByRoleId = RoleSkinModel.Instance.GetRoleSkinIdByRoleId(value);
		RoleSkin value2 = SkinConfig.Instance.GetRoleSkinConfig(roleSkinIdByRoleId).Value;
		string roleHeadIconCircle = value2.RoleHeadIconCircle;
		string text = FunctionModel.Instance.GetPlayerName() ?? "";
		GetText(2).SetText(text, true);
		GetText(11).SetText(text, true);
		RefreshSpeakerNameTextColor(PhoneMsgModel.Instance.CurrentUsingChatBgId);
		SetTextureShowUntilLoaded(roleHeadIconCircle, GetTexture(1));
	}

	public void OnNameChange()
	{
		string text = FunctionModel.Instance.GetPlayerName() ?? "";
		if (!string.IsNullOrEmpty(text))
		{
			GetText(2).SetText(text, true);
			UUIText text2 = GetText(11);
			if (text2 != null)
			{
				text2.SetText(text, true);
			}
		}
	}

	public void RefreshDialog(int dialogId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		Nullable chatDialogConfig = PhoneMsgConfig.Instance.GetChatDialogConfig(dialogId);
		if (chatDialogConfig.HasValue)
		{
			ChatDialog value = chatDialogConfig.Value;
			SetSpriteByPath(value.BgPath, GetSprite(10), setSize: false);
			value = chatDialogConfig.Value;
			TryLoadDynamicDialogNode(value.SpineItemPath);
			UUIText? text = GetText(4);
			value = chatDialogConfig.Value;
			((UUIItem)text).SetColor(FColor.FromHex(value.TextColor));
		}
	}

	private void TryLoadDynamicDialogNode(string? path)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass7_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass7_0();
		CS_0024_003C_003E8__locals3._003C_003E4__this = this;
		CS_0024_003C_003E8__locals3.path = path;
		UiAsyncTask task = new UiAsyncTask("SettingPanelChatRightItem.TryLoadDynamicDialogNode", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass7_0._003C_003CTryLoadDynamicDialogNode_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass7_0._003C_003CTryLoadDynamicDialogNode_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals3;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass7_0._003C_003CTryLoadDynamicDialogNode_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		UniTaskExtensions.Forget(RunAsyncTask(task));
	}

	[AsyncStateMachine(typeof(_003CTryLoadDynamicDialogNodeAsync_003Ed__8))]
	private UniTask TryLoadDynamicDialogNodeAsync(string? path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CTryLoadDynamicDialogNodeAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryLoadDynamicDialogNodeAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshSpeakerNameTextColor(int bgId)
	{
		bool flag = PhoneMsgModel.Instance.IsDefaultChatBg(bgId);
		((UUIItem)GetText(2)).SetUIActive(flag);
		UUIText? text = GetText(11);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(!flag);
		}
	}

	public void HideRedDot()
	{
		GetItem(6).SetUIActive(false);
	}
}
