using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class GreatSwordTrialLevelItem : GridProxyAbstract<TrialSubChallenge>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GreatSwordTrialLevelItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GreatSwordTrialLevelItem greatSwordTrialLevelItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiPanelBase)greatSwordTrialLevelItem).OnBeforeStartAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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
				greatSwordTrialLevelItem.GetExtendToggle(0).bLockStateOnSelect = true;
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

	public int LevelIndex;

	public Action<int>? OnClickToggleCallBack;

	public Func<int, bool>? CanClickCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture)),
			(3, typeof(UUITexture)),
			(4, typeof(UUITexture)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	public override void Refresh(TrialSubChallenge data, bool isSelected, int gridIndex)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		LevelIndex = gridIndex;
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		BlackSwordGameplay config = data.Config;
		instance.SetLocalTextNew(text, config.TitleText);
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(!data.Unlocked);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(data.Completed);
		}
		RefreshStyleByIndex(data, gridIndex);
	}

	public override object GetKey(TrialSubChallenge data, int gridIndex)
	{
		return gridIndex;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)OnCanExecuteChange);
	}

	private void RefreshStyleByIndex(TrialSubChallenge data, int levelIndex)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		BlackSwordGameplay config = data.Config;
		Nullable config2 = ConfigBlackSwordUIAssetById.GetConfig(config.UIConfigId, true);
		object obj;
		BlackSwordUIAsset valueOrDefault;
		if (!config2.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = config2.GetValueOrDefault();
			obj = valueOrDefault.LevelColors();
		}
		if (obj == null)
		{
			obj = Array.Empty<string>();
		}
		string[] array = (string[])obj;
		object obj2;
		if (!config2.HasValue)
		{
			obj2 = null;
		}
		else
		{
			valueOrDefault = config2.GetValueOrDefault();
			obj2 = valueOrDefault.PatternPaths();
		}
		if (obj2 == null)
		{
			obj2 = Array.Empty<string>();
		}
		string[] array2 = (string[])obj2;
		object obj3;
		if (!config2.HasValue)
		{
			obj3 = null;
		}
		else
		{
			valueOrDefault = config2.GetValueOrDefault();
			obj3 = valueOrDefault.StarPaths();
		}
		if (obj3 == null)
		{
			obj3 = Array.Empty<string>();
		}
		string[] array3 = (string[])obj3;
		string obj4 = ((levelIndex < array.Length) ? array[levelIndex] : "#ffffff");
		string path = ((levelIndex < array2.Length) ? array2[levelIndex] : "");
		string path2 = ((levelIndex < array3.Length) ? array3[levelIndex] : "");
		FColor color = FColor.FromHex(obj4);
		UUITexture? texture = GetTexture(2);
		if (texture != null)
		{
			((UUIItem)texture).SetColor(color);
		}
		UUITexture texture2 = GetTexture(3);
		SetTextureByPath(path, texture2);
		UUITexture texture3 = GetTexture(4);
		SetTextureByPath(path2, texture3);
		bool flag = !data.Unlocked || data.Completed;
		if (texture3 != null)
		{
			((UUIItem)texture3).SetUIActive(!flag);
		}
	}

	public void SetToggleState(EToggleState state)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(state, false, false, false);
		}
	}

	public EToggleState GetToggleState()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle == null)
		{
			return (EToggleState)0;
		}
		return extendToggle.GetToggleState();
	}

	protected void OnClickToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			OnClickToggleCallBack?.Invoke(LevelIndex);
		}
	}

	private bool OnCanExecuteChange()
	{
		if (CanClickCallBack != null)
		{
			return CanClickCallBack(LevelIndex);
		}
		return false;
	}
}
