using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PhoneMessage;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhoneMsgDialogItem : SyncGridProxyAbstract<PhoneMsgDialogItemData>
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass11_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CTryLoadDynamicDialogNode_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass11_0 _003C_003E4__this;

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
				_003C_003Ec__DisplayClass11_0 obj = _003C_003E4__this;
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

		public PhoneMsgDialogItem _003C_003E4__this;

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
	private struct _003CTryLoadDynamicDialogNodeAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneMsgDialogItem _003C_003E4__this;

		public string path;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneMsgDialogItem phoneMsgDialogItem = _003C_003E4__this;
			try
			{
				Awaiter<AActor> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d2;
				}
				UUIItem item = phoneMsgDialogItem.GetItem(5);
				item.SetUIActive(false);
				if (!string.IsNullOrEmpty(path))
				{
					if (phoneMsgDialogItem.DynamicDialogActor != null && ((UnrealObject)phoneMsgDialogItem.DynamicDialogActor).IsValid())
					{
						ULGUIBPLibrary.DestroyActorWithHierarchy(phoneMsgDialogItem.DynamicDialogActor, true);
						phoneMsgDialogItem.DynamicDialogActor = null;
					}
					item.SetUIActive(true);
					val = LguiUtil.Instance.LoadPrefabByAsync(path, item, null, (EResourceLoadPriority)100).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CTryLoadDynamicDialogNodeAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_00d2;
				}
				goto end_IL_000e;
				IL_00d2:
				AActor result = val.GetResult();
				phoneMsgDialogItem.DynamicDialogActor = result;
				if (phoneMsgDialogItem.DynamicDialogActor != null && ((UnrealObject)phoneMsgDialogItem.DynamicDialogActor).IsValid())
				{
					TArray<UActorComponent> val2 = phoneMsgDialogItem.DynamicDialogActor.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
					if (val2 != null && val2.Num() > 0)
					{
						UActorComponent val3 = val2.Get(0);
						UUIItem uiItem = (UUIItem)(object)((val3 is UUIItem) ? val3 : null);
						phoneMsgDialogItem.DialogSequencePlayer = new LevelSequencePlayer(uiItem);
					}
					phoneMsgDialogItem.DialogSequencePlayer?.PlayLevelSequenceByName("Idle");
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

	private PhoneMsgDialogItemData? PhoneMsgDialogData;

	private AActor? DynamicDialogActor;

	private LevelSequencePlayer? DialogSequencePlayer;

	public Action<int, PhoneMsgDialogItemData>? OnToggleCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUISprite)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add(EEventName.PhoneMsgDialogBgThemeCharmUpdate, (Action)OnRedDotUpdate);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.PhoneMsgDialogBgThemeCharmUpdate, (Action)OnRedDotUpdate);
	}

	private void OnRedDotUpdate()
	{
		RefreshRedDot();
	}

	public void RefreshRedDot()
	{
		GetItem(6).SetUIActive(PhoneMsgDialogData?.IsHasRedDot() ?? false);
	}

	public void HideRedDot()
	{
		GetItem(6).SetUIActive(false);
	}

	public override void Refresh(PhoneMsgDialogItemData data)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (data != null)
		{
			PhoneMsgDialogData = data;
			Nullable chatDialogConfig = PhoneMsgConfig.Instance.GetChatDialogConfig(data.DialogId);
			ChatDialog value;
			if (chatDialogConfig.HasValue)
			{
				value = chatDialogConfig.Value;
				SetSpriteByPath(value.BgPath, GetSprite(1), setSize: false);
			}
			value = chatDialogConfig.Value;
			TryLoadDynamicDialogNode(value.SpineItemPath);
			UUIText? text = GetText(4);
			value = chatDialogConfig.Value;
			((UUIItem)text).SetColor(FColor.FromHex(value.TextColor));
			((UUIItem)GetSprite(2)).SetUIActive(data.IsUsing);
			GetItem(3).SetUIActive(!data.IsUnlocked);
			GetItem(6).SetUIActive(data.IsHasRedDot());
			SetToggleState(data.IsSelected, isFirstRefresh: true);
		}
	}

	private void TryLoadDynamicDialogNode(string? path)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass11_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass11_0();
		CS_0024_003C_003E8__locals3._003C_003E4__this = this;
		CS_0024_003C_003E8__locals3.path = path;
		UiAsyncTask task = new UiAsyncTask("PhoneMsgDialogItem.TryLoadDynamicDialogNode", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass11_0._003C_003CTryLoadDynamicDialogNode_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass11_0._003C_003CTryLoadDynamicDialogNode_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals3;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass11_0._003C_003CTryLoadDynamicDialogNode_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		UniTaskExtensions.Forget(RunAsyncTask(task));
	}

	[AsyncStateMachine(typeof(_003CTryLoadDynamicDialogNodeAsync_003Ed__12))]
	private UniTask TryLoadDynamicDialogNodeAsync(string? path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CTryLoadDynamicDialogNodeAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryLoadDynamicDialogNodeAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void DestroyDynamicDialogActor()
	{
		if (DynamicDialogActor != null && ((UnrealObject)DynamicDialogActor).IsValid())
		{
			ULGUIBPLibrary.DestroyActorWithHierarchy(DynamicDialogActor, true);
			DynamicDialogActor = null;
		}
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		if (OnToggleCallBack != null && PhoneMsgDialogData != null)
		{
			OnToggleCallBack(GridIndex, PhoneMsgDialogData);
		}
		PhoneMsgDialogItemData? phoneMsgDialogData = PhoneMsgDialogData;
		if (phoneMsgDialogData != null && phoneMsgDialogData.IsHasRedDot())
		{
			PhoneMsgModel.Instance.RemoveChatShowRedDotById(PhoneMsgDialogData.DialogId);
			GetItem(6).SetUIActive(false);
		}
	}

	public void SetToggleState(bool state, bool isFirstRefresh = false)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (PhoneMsgDialogData != null)
		{
			PhoneMsgDialogData.IsSelected = state;
			EToggleState val = (EToggleState)(state ? 1 : 0);
			GetExtendToggle(0).SetToggleState(val, false, isFirstRefresh, isFirstRefresh);
		}
	}
}
