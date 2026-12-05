using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RogueCharacterRoomItem : GridProxyAbstract<int>
{
	private class ERogueCharacterRoomItemDefine
	{
		public const int TextureIcon = 0;

		public const int TxtName = 1;

		public const int TxtDesc = 2;

		public const int ExtendToggle = 3;

		public const int ElementLayout = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueCharacterRoomItem _003C_003E4__this;

		private void MoveNext()
		{
			RogueCharacterRoomItem rogueCharacterRoomItem = _003C_003E4__this;
			try
			{
				rogueCharacterRoomItem.GenericLayout = new GenericLayout<CommonElementItem, int>((UUILayoutBase)(object)rogueCharacterRoomItem.GetHorizontalLayout(4), rogueCharacterRoomItem.CreateElement);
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

	public Action<int, bool, int>? ClickCallback;

	public int RoomId = -1;

	private GenericLayout<CommonElementItem, int>? GenericLayout;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (4, typeof(UUIHorizontalLayout));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action<EToggleState>(ToggleCallBackInternal));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private CommonElementItem CreateElement()
	{
		return new CommonElementItem();
	}

	public void SetItemToggleState(EToggleState state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(3).SetToggleState(state, false, false, false);
	}

	private void ToggleCallBackInternal(EToggleState state)
	{
		if (ClickCallback != null)
		{
			ClickCallback(GridIndex, IsSelectRoom(), RoomId);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetItemToggleState((EToggleState)0);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetItemToggleState((EToggleState)1);
	}

	public bool IsSelectRoom()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		return (int)GetExtendToggle(3).GetToggleState() == 1;
	}

	public override void Refresh(int roomId, bool isSelected, int gridIndex)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		RoomId = roomId;
		Nullable rogueRoomShowConfig = RoguelikeConfig.Instance.GetRogueRoomShowConfig(roomId);
		if (!rogueRoomShowConfig.HasValue)
		{
			return;
		}
		RoguelikeConfig instance = RoguelikeConfig.Instance;
		RogueRoomShowConfig value = rogueRoomShowConfig.Value;
		Nullable rogueBuffConfig = instance.GetRogueBuffConfig(value.BuffId);
		if (!rogueBuffConfig.HasValue)
		{
			return;
		}
		List<int> list = null;
		RogueBuffPool value2 = rogueBuffConfig.Value;
		foreach (DicIntInt item in value2.BuffElementIter())
		{
			DicIntInt current = item;
			int key = current.Key;
			int value3 = current.Value;
			list = new List<int>();
			for (int i = 0; i < value3; i++)
			{
				list.Add(key);
			}
		}
		if (list != null)
		{
			GenericLayout?.RefreshByData(list);
		}
		value = rogueRoomShowConfig.Value;
		SetTextureByPath(value.Icon, GetTexture(0));
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text = GetText(1);
		value = rogueRoomShowConfig.Value;
		instance2.SetLocalTextNew(text, value.Name);
		LguiUtil instance3 = LguiUtil.Instance;
		UUIText? text2 = GetText(2);
		value = rogueRoomShowConfig.Value;
		instance3.SetLocalTextNew(text2, value.Desc);
	}
}
