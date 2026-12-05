using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.Views;

public abstract class MenuScrollSettingBaseItem : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MenuScrollSettingBaseItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MenuScrollSettingBaseItem menuScrollSettingBaseItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = menuScrollSettingBaseItem.CreateByActorAsync(((UActorComponent)menuScrollSettingBaseItem.SourceItem).GetOwner(), null, usePool: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__5>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSetToggleSprite_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MenuScrollSettingBaseItem _003C_003E4__this;

		public int spriteName;

		public string spritePath;

		public int name;

		public string lockSpritePath;

		private UUIExtendToggleSpriteTransition _003CtoggleTransition_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MenuScrollSettingBaseItem menuScrollSettingBaseItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00da;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0156;
				}
				UUISprite sprite = menuScrollSettingBaseItem.GetSprite(spriteName);
				if (sprite != null)
				{
					menuScrollSettingBaseItem.SetSpriteByPath(spritePath, sprite, setSize: false);
				}
				_003CtoggleTransition_003E5__2 = menuScrollSettingBaseItem.GetUiExtendToggleSpriteTransition(name);
				UniTask val2;
				if (_003CtoggleTransition_003E5__2 != null)
				{
					string path = lockSpritePath;
					UUIExtendToggleSpriteTransition uiExtendToggleSpriteTransition = _003CtoggleTransition_003E5__2;
					EToggleTransitionState[] array = new EToggleTransitionState[3];
					RuntimeHelpers.InitializeArray(array, __ldtoken(_003CPrivateImplementationDetails_003E._91650DAF0C20AAD166321F217258F564F1AFA535B9020A93910C2DB9759E444F));
					val2 = menuScrollSettingBaseItem.SetExtendToggleSpriteTransitionByStateList(path, uiExtendToggleSpriteTransition, array);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetToggleSprite_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_00da;
				}
				goto end_IL_000e;
				IL_00da:
				val.GetResult();
				string path2 = spritePath;
				UUIExtendToggleSpriteTransition uiExtendToggleSpriteTransition2 = _003CtoggleTransition_003E5__2;
				EToggleTransitionState[] array2 = new EToggleTransitionState[6];
				RuntimeHelpers.InitializeArray(array2, __ldtoken(_003CPrivateImplementationDetails_003E._7339C770D5C07EC3B82B3B5FD6B69D8590EC5FBECB6229EBCD558551730BC58A));
				val2 = menuScrollSettingBaseItem.SetExtendToggleSpriteTransitionByStateList(path2, uiExtendToggleSpriteTransition2, array2);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetToggleSprite_003Ed__21>(ref val, ref this);
					return;
				}
				goto IL_0156;
				IL_0156:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtoggleTransition_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtoggleTransition_003E5__2 = null;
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

	protected MenuData? Data;

	protected Action<float> FireSaveMenuChange = (float val) =>
	{
	};

	protected Action<string> PlaySequenceByName = (string name) =>
	{
	};

	private UUIItem? SourceItem;

	public void Initialize(UUIItem uiItem, Action<float> saveCallback, Action<string> sequence)
	{
		FireSaveMenuChange = saveCallback;
		PlaySequenceByName = sequence;
		SourceItem = uiItem;
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__5))]
	public UniTask Init()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
	}

	protected override void OnStart()
	{
	}

	protected override void OnBeforeDestroy()
	{
		Clear();
	}

	public void ClearItem()
	{
		Destroy();
	}

	public void Clear()
	{
		OnClear();
	}

	protected virtual void OnClear()
	{
	}

	public virtual UniTask ClearAsync()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	protected virtual void OnRemoveEvents()
	{
	}

	public virtual void PlaySequenceFromName(string name)
	{
	}

	protected bool GetItemClickLimit(UUISelectableComponent component)
	{
		if (!component.GetSelfInteractive())
		{
			MenuData? data = Data;
			if (data != null && data.BtnDisableTipsEnable)
			{
				return true;
			}
			if (Data != null && !string.IsNullOrEmpty(Data.BtnDisableTips))
			{
				ScrollingTipsController.Instance.ShowTipsByTextId(Data.BtnDisableTips);
			}
			else
			{
				GenericPromptController.Instance.ShowPromptByCode("NotModify");
			}
			return true;
		}
		return false;
	}

	public abstract void SetInteractionActive(bool val);

	public void ExecuteUpdate(MenuData data, bool bGameSettingsUpdate)
	{
		Data = data;
		Update(data, bGameSettingsUpdate);
		SetDetailVisible(data.GetIsDetailTextVisible());
	}

	public abstract void Update(MenuData data, bool bGameSettingsUpdate);

	public void SetDetailVisible(bool bVisible)
	{
		if (Data != null && (!bVisible || Data.HasDetailText()))
		{
			Data.SetDetailTextVisible(bVisible);
			OnSetDetailVisible(bVisible);
		}
	}

	protected virtual void OnSetDetailVisible(bool bVisible)
	{
	}

	[AsyncStateMachine(typeof(_003CSetToggleSprite_003Ed__21))]
	protected UniTask SetToggleSprite(string spritePath, string lockSpritePath, int name, int spriteName)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CSetToggleSprite_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.spritePath = spritePath;
		obj.lockSpritePath = lockSpritePath;
		obj.name = name;
		obj.spriteName = spriteName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetToggleSprite_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
