using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Morale;

public class MoraleBuffAddPanel : UiPanelBase
{
	private class EChildType
	{
		public const int BtnMask = 0;

		public const int LayoutContainer = 1;

		public const int ItemInfoTemplate = 2;

		public const int ItemRoot = 3;

		public const int TextTitle = 4;

		public const int TextSubTitle = 5;

		public const int LayoutAreaBuffRoot = 6;

		public const int ItemAreaBuffTemplate = 7;

		public const int TextAreaTitle = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleBuffAddPanel _003C_003E4__this;

		public UUIItem item;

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
			MoraleBuffAddPanel moraleBuffAddPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = moraleBuffAddPanel.CreateByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__4>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleBuffAddPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleBuffAddPanel moraleBuffAddPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiPanelBase)moraleBuffAddPanel).OnBeforeStartAsync();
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
				UUILayoutBase layoutBase = moraleBuffAddPanel.GetLayoutBase(1);
				AActor owner = ((UActorComponent)moraleBuffAddPanel.GetItem(2)).GetOwner();
				AUIBaseActor gridActor = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
				moraleBuffAddPanel.ItemLayout = new GenericLayout<MoraleBuffAddItem, IMoraleBuffAddItemData>(layoutBase, moraleBuffAddPanel.CreateItem, gridActor);
				UUILayoutBase layoutBase2 = moraleBuffAddPanel.GetLayoutBase(6);
				AActor owner2 = ((UActorComponent)moraleBuffAddPanel.GetItem(7)).GetOwner();
				AUIBaseActor gridActor2 = (AUIBaseActor)(object)((owner2 is AUIBaseActor) ? owner2 : null);
				moraleBuffAddPanel.AreaBuffLayout = new GenericLayout<MoraleBuffAddAreaItem, MoraleAreaData>(layoutBase2, moraleBuffAddPanel.CreateAreaItem, gridActor2);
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

	public GenericLayout<MoraleBuffAddItem, IMoraleBuffAddItemData> ItemLayout;

	public GenericLayout<MoraleBuffAddAreaItem, MoraleAreaData> AreaBuffLayout;

	public Action? CloseCallback;

	[AsyncStateMachine(typeof(_003CInit_003Ed__4))]
	public UniTask Init(UUIItem item)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUILayoutBase)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUILayoutBase)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnBtnMask)) };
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

	protected override void OnBeforeShow()
	{
		UpdateData();
	}

	protected override void OnBeforeDestroy()
	{
		if (GetActive())
		{
			CloseCallback?.Invoke();
		}
	}

	private void OnBtnMask()
	{
		SetActive(visibility: false);
		CloseCallback?.Invoke();
	}

	private MoraleBuffAddItem CreateItem()
	{
		return new MoraleBuffAddItem();
	}

	private MoraleBuffAddAreaItem CreateAreaItem()
	{
		return new MoraleBuffAddAreaItem();
	}

	public void UpdateData()
	{
		UpdateTitle();
		UpdateLvAddDesc();
		UpdateList();
		UpdateAreaList();
	}

	public void UpdateTitle()
	{
		string text = "Morale_title_22";
		UUIText? text2 = GetText(4);
		if (text2 != null)
		{
			text2.ShowTextNew(text);
		}
		string text3 = "Morale_title_38";
		UUIText? text4 = GetText(8);
		if (text4 != null)
		{
			text4.ShowTextNew(text3);
		}
	}

	public void UpdateList()
	{
		List<IMoraleBuffAddItemData> allRoleAttrAddList = MoraleModel.Instance.GetAllRoleAttrAddList();
		ItemLayout.RefreshByData(allRoleAttrAddList);
	}

	public void UpdateAreaList()
	{
		List<MoraleAreaData> areaDataList = MoraleModel.Instance.AreaDataList;
		AreaBuffLayout.RefreshByData(areaDataList);
	}

	public void UpdateLvAddDesc()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		int moraleLevel = MoraleBattleModel.Instance.GetMoraleLevel();
		Nullable val = MoraleBattleConfig.Instance?.GetExpConfig(moraleLevel);
		if (val.HasValue)
		{
			UUIText? text = GetText(5);
			MoraleKeepLevel value = val.Value;
			text.ShowTextNew(value.LvAddDesc);
		}
	}
}
