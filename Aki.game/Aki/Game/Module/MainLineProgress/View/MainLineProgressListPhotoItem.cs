using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.MainLineProgress.View;

public class MainLineProgressListPhotoItem(bool hasDecoration = false) : UiPanelBase
{
	private enum EComponents
	{
		TexPhoto,
		TxtName,
		PnlLock,
		PnlOffsetY,
		PnlOffsetX
	}

	private enum EMengZhouComponents
	{
		SprTxt = 5,
		BtnPhoto
	}

	private enum ENewUnionComponents
	{
		BtnPhoto = 5
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayUnlockSequenceAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MainLineProgressListPhotoItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MainLineProgressListPhotoItem mainLineProgressListPhotoItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mainLineProgressListPhotoItem.SetUnlockedActive(active: true);
					if (mainLineProgressListPhotoItem.SeqPlayer == null)
					{
						goto IL_0097;
					}
					UniTask val = mainLineProgressListPhotoItem.SeqPlayer.PlaySequenceAsync("UnlockA", new CustomPromise<bool>());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayUnlockSequenceAsync_003Ed__13>(ref val2, ref this);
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
				goto IL_0097;
				IL_0097:
				UUIItem? item = mainLineProgressListPhotoItem.GetItem(2);
				if (item != null)
				{
					item.SetUIActive(false);
				}
				mainLineProgressListPhotoItem.SetDecorationAlpha(unlocked: true);
				mainLineProgressListPhotoItem.CanClick = true;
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

	private const float ExtraOffsetX = 80f;

	private const float DecorationLockedAlpha = 0.2f;

	private const float DecorationUnlockedAlpha = 1f;

	private LevelSequencePlayer? SeqPlayer;

	private int NodeIndex = -1;

	private bool CanClick;

	public Action<int>? OnClickPhoto;

	protected override void OnStart()
	{
		SeqPlayer = new LevelSequencePlayer(GetRootItem());
	}

	[AsyncStateMachine(typeof(_003CPlayUnlockSequenceAsync_003Ed__13))]
	public UniTask PlayUnlockSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayUnlockSequenceAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayUnlockSequenceAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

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
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		int item;
		if (hasDecoration)
		{
			ComponentRegisterInfos.Add((5, typeof(UUIItem)));
			item = 6;
		}
		else
		{
			item = 5;
		}
		ComponentRegisterInfos.Add((item, typeof(UUIButtonComponent)));
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (item, new Action(OnClickBtnPhoto));
		BtnBindInfo = list2;
	}

	private void OnClickBtnPhoto()
	{
		if (CanClick)
		{
			OnClickPhoto?.Invoke(NodeIndex);
		}
	}

	public bool IsFocusOwner(AActor? owner)
	{
		if (owner == null)
		{
			return false;
		}
		int name = (hasDecoration ? 6 : 5);
		UUIButtonComponent? button = GetButton(name);
		if (((button != null) ? ((UActorComponent)button).GetOwner() : null) != owner)
		{
			return GetRootActor() == owner;
		}
		return true;
	}

	public UUIItem? GetFocusItem()
	{
		int name = (hasDecoration ? 6 : 5);
		UUIButtonComponent? button = GetButton(name);
		if (button == null)
		{
			return null;
		}
		return ((ULGUIBehaviour)button).GetRootComponent();
	}

	public void SetPosition(int index)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		NodeIndex = index;
		UUIItem rootItem = GetRootItem();
		float width = GetItem(4).GetWidth();
		float height = GetItem(3).GetHeight();
		int num = index / 2;
		int num2 = index % 2;
		float num3 = 80f + (float)num * rootItem.GetWidth() + (float)num2 * width;
		float num4 = (float)(-num2) * height;
		rootItem.SetAnchorOffset(new FVector2D(num3, num4));
	}

	public void Refresh(MainLineProgressListPhotoItemData data, bool waitUnlock = false)
	{
		bool flag = data.State == EMainLineProgressPhotoState.Unlocked;
		bool flag2 = (CanClick = flag && !waitUnlock);
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(!flag2);
		}
		SetUnlockedActive(flag2);
		SetDecorationAlpha(flag2);
		if (flag)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), data.Name);
			SetTextureByPath(data.TexturePath, GetTexture(0));
		}
	}

	private void SetUnlockedActive(bool active)
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(active);
		}
		UUITexture? texture = GetTexture(0);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(active);
		}
	}

	private void SetDecorationAlpha(bool unlocked)
	{
		if (hasDecoration)
		{
			UUIItem? item = GetItem(5);
			if (item != null)
			{
				item.SetAlpha(unlocked ? 1f : 0.2f);
			}
		}
	}
}
