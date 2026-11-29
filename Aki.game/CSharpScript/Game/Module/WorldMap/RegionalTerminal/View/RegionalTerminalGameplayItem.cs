using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap.RegionalTerminal.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.RegionalTerminal.View;

public class RegionalTerminalGameplayItem : GridProxyAbstract<RegionalTerminalGameplayData>
{
	public static class EComponents
	{
		public const int Toggle = 0;

		public const int TexBg = 1;

		public const int TexIcon = 2;

		public const int TxtName = 3;

		public const int TxtTag = 4;

		public const int ItemPin = 5;

		public const int ItemLock = 6;

		public const int ItemRedDot = 7;

		public const int PanelText = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RegionalTerminalGameplayItem _003C_003E4__this;

		public RegionalTerminalGameplayData data;

		private bool _003CisLock_003E5__2;

		private UUIExtendToggleTextureTransition _003CtextureBg_003E5__3;

		private string _003CbgLockPath_003E5__4;

		private EToggleTransitionState[] _003CuncheckedStates_003E5__5;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_0225: Unknown result type (might be due to invalid IL or missing references)
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RegionalTerminalGameplayItem regionalTerminalGameplayItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01bb;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_023c;
				}
				regionalTerminalGameplayItem.Data = data;
				_003CisLock_003E5__2 = data.GetLockState();
				Nullable areaTerminalByGameplayId = RegionalTerminalConfig.Instance.GetAreaTerminalByGameplayId(data.Id);
				UniTask val3;
				if (areaTerminalByGameplayId.HasValue)
				{
					LguiUtil instance = LguiUtil.Instance;
					UUIText? text = regionalTerminalGameplayItem.GetText(3);
					AreaTerminal value = areaTerminalByGameplayId.Value;
					instance.SetLocalTextNew(text, value.Name);
					LguiUtil instance2 = LguiUtil.Instance;
					UUIText? text2 = regionalTerminalGameplayItem.GetText(4);
					value = areaTerminalByGameplayId.Value;
					instance2.SetLocalTextNew(text2, value.TagName);
					UUITexture texture = regionalTerminalGameplayItem.GetTexture(2);
					if (texture != null)
					{
						bool flag = _003CisLock_003E5__2;
						Nullable val2 = ((UUIItem)texture).changeColor;
						((UUIItem)texture).SetChangeColor(flag, ref val2);
						value = areaTerminalByGameplayId.Value;
						regionalTerminalGameplayItem.SetTextureShowUntilLoaded(value.Icon, texture);
					}
					_003CtextureBg_003E5__3 = regionalTerminalGameplayItem.GetUiExtendToggleTextureTransition(1);
					if (_003CtextureBg_003E5__3 != null)
					{
						value = areaTerminalByGameplayId.Value;
						_003CbgLockPath_003E5__4 = value.TexBgLock;
						value = areaTerminalByGameplayId.Value;
						string texBg = value.TexBg;
						_003CuncheckedStates_003E5__5 = new EToggleTransitionState[3]
						{
							default,
							(EToggleTransitionState)1,
							(EToggleTransitionState)2
						};
						EToggleTransitionState[] array = new EToggleTransitionState[3];
						RuntimeHelpers.InitializeArray(array, __ldtoken(_003CPrivateImplementationDetails_003E._2848698AA4B3431E3DB06C343CA2CB0455F8AAF16C85CDD828C92DDF7DC134F8));
						EToggleTransitionState[] states = array;
						if (!string.IsNullOrEmpty(texBg))
						{
							val3 = regionalTerminalGameplayItem.SetExtendToggleTextureTransitionGroupByPath(texBg, _003CtextureBg_003E5__3, states);
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__10>(ref val, ref this);
								return;
							}
							goto IL_01bb;
						}
						goto IL_01c2;
					}
					goto IL_0251;
				}
				goto end_IL_000e;
				IL_01c2:
				if (!string.IsNullOrEmpty(_003CbgLockPath_003E5__4))
				{
					val3 = regionalTerminalGameplayItem.SetExtendToggleTextureTransitionGroupByPath(_003CbgLockPath_003E5__4, _003CtextureBg_003E5__3, _003CuncheckedStates_003E5__5);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_023c;
				}
				goto IL_0243;
				IL_0251:
				regionalTerminalGameplayItem.SetPin(RegionalTerminalModel.Instance.IsGameplayPin(data.Id));
				UUIItem? item = regionalTerminalGameplayItem.GetItem(6);
				if (item != null)
				{
					item.SetUIActive(_003CisLock_003E5__2);
				}
				regionalTerminalGameplayItem.BindRedDot();
				bool toggleState = regionalTerminalGameplayItem.IsToggleSelectOn?.Invoke(data) ?? false;
				regionalTerminalGameplayItem.SetToggleState(toggleState);
				goto end_IL_000e;
				IL_0243:
				_003CbgLockPath_003E5__4 = null;
				_003CuncheckedStates_003E5__5 = null;
				goto IL_0251;
				IL_023c:
				val.GetResult();
				goto IL_0243;
				IL_01bb:
				val.GetResult();
				goto IL_01c2;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtextureBg_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtextureBg_003E5__3 = null;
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

	private RegionalTerminalGameplayData? Data;

	private ERedDotName? RedDotName;

	private int RedDotId;

	public bool EnableRedDot = true;

	public Action<bool, RegionalTerminalGameplayData>? OnClickToggleCallBack;

	public Func<RegionalTerminalGameplayData, bool>? IsToggleSelectOn;

	private const float LOCK_TEXT_ALPHA = 0.2f;

	private const float NORMAL_TEXT_ALPHA = 1f;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggleTextureTransition));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__10))]
	public override UniTask RefreshAsync(RegionalTerminalGameplayData data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		UnBindRedDot();
	}

	private void BindRedDot()
	{
		UUIItem item = GetItem(7);
		if (item == null)
		{
			return;
		}
		if (!EnableRedDot)
		{
			item.SetUIActive(false);
			return;
		}
		UnBindRedDot();
		RedDotName = Data.GetRedDotName();
		RedDotId = Data.GetRedDotId();
		if (RedDotName.HasValue)
		{
			RedDotController.Instance.BindRedDot(RedDotName.Value, item, null, RedDotId);
		}
		else
		{
			item.SetUIActive(Data.GetRedDotState());
		}
	}

	private void UnBindRedDot()
	{
		if (RedDotName.HasValue)
		{
			UUIItem item = GetItem(7);
			RedDotController.Instance.UnBindGivenUi(RedDotName.Value, item, RedDotId);
			RedDotId = 0;
			RedDotName = null;
		}
	}

	public void SetPin(bool visible)
	{
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(visible);
		}
	}

	public void RefreshFunctional()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		bool lockState = Data.GetLockState();
		UUITexture texture = GetTexture(2);
		if (texture != null)
		{
			bool flag = lockState;
			Nullable val = ((UUIItem)texture).changeColor;
			((UUIItem)texture).SetChangeColor(flag, ref val);
		}
		SetPin(RegionalTerminalModel.Instance.IsGameplayPin(Data.Id));
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(lockState);
		}
		if (!RedDotName.HasValue)
		{
			UUIItem item2 = GetItem(7);
			if (item2 != null)
			{
				item2.SetUIActive(Data.GetRedDotState());
			}
		}
	}

	private void RefreshTextState(bool state)
	{
		float alpha = ((!state && Data.GetLockState()) ? 0.2f : 1f);
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetAlpha(alpha);
		}
	}

	private void OnClickToggle(EToggleState state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		RefreshTextState((int)state == 1);
		OnClickToggleCallBack?.Invoke((int)state == 1, Data);
	}

	private void SetToggleState(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(state ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, false, false, false);
		}
		RefreshTextState(state);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState(state: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(state: false);
	}

	public override object GetKey(RegionalTerminalGameplayData data, int displayIndex)
	{
		return data.Id;
	}
}
