using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Input;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarKeyItem : UiPanelBase
{
	private enum EChildType
	{
		InputMultiKeyItemGroupItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarKeyItem _003C_003E4__this;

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
			SpecialEnergyBarKeyItem specialEnergyBarKeyItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					specialEnergyBarKeyItem.KeyItem = new InputMultiKeyItemGroup();
					UniTask val = specialEnergyBarKeyItem.KeyItem.CreateByActorAsync(((UActorComponent)specialEnergyBarKeyItem.GetItem(0)).GetOwner());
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

	private InputMultiKeyItemGroup? KeyItem;

	private SpecialEnergyBarInfo? Config;

	private int KeyType;

	public void SetConfig(SpecialEnergyBarInfo config)
	{
		Config = config;
		KeyType = config.KeyType;
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIItem));
		ComponentRegisterInfos = list;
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
		SwitchToKeyInfoListInner(Config.KeyInfoList);
	}

	public void SwitchToDefault()
	{
		KeyType = Config.KeyType;
		SwitchToKeyInfoListInner(Config.KeyInfoList);
	}

	public void SetKeyType(int keyType)
	{
		KeyType = keyType;
	}

	public void SwitchToKeyInfoList(List<SpecialEnergyBarKeyInfo> keyInfoList)
	{
		SwitchToKeyInfoListInner(keyInfoList);
	}

	protected void SwitchToKeyInfoListInner(List<SpecialEnergyBarKeyInfo> keyInfoList)
	{
		SpecialEnergyBarKeyInfo keyInfo = keyInfoList[0];
		SpecialEnergyBarKeyInfo valueOrDefault = ListExtensions.GetValueOrDefault<SpecialEnergyBarKeyInfo>((IReadOnlyList<SpecialEnergyBarKeyInfo>)keyInfoList, 1);
		string linkString = ((KeyType == 0) ? string.Empty : (KeyType switch
		{
			1 => "+", 
			2 => "/", 
			_ => "", 
		}));
		InputActionOrAxisKeyItemGroup inputActionOrAxisKeyItemGroup = new InputActionOrAxisKeyItemGroup
		{
			SingleActionOrAxisKeyItem = ConvertToInputActionOrAxisKeyItem(keyInfo),
			DoubleActionOrAxisKeyItem = ((valueOrDefault != null) ? ConvertToInputActionOrAxisKeyItem(valueOrDefault) : null),
			LinkString = linkString
		};
		KeyItem?.Refresh(inputActionOrAxisKeyItemGroup);
		KeyItem?.SetActive(visibility: true);
	}

	private InputActionOrAxisKeyItem ConvertToInputActionOrAxisKeyItem(SpecialEnergyBarKeyInfo keyInfo)
	{
		bool value = keyInfo.Action == 1;
		return new InputActionOrAxisKeyItem
		{
			ActionOrAxisName = EInputAction.Defines[keyInfo.ActionType].Name,
			IsLongPressProcessVisible = value,
			IsTextArrowVisible = value
		};
	}

	public void RefreshKeyEnable(bool enable, bool bForce)
	{
		KeyItem?.SetEnable(enable, bForce);
	}
}
