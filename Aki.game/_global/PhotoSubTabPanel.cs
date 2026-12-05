using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhotoSubTabPanel : UiPanelBase
{
	private enum EComponents
	{
		SpriteDecoTop,
		SpriteDecoBottom,
		LayoutItemMenu,
		ItemTabTemplate
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshByDataAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoSubTabPanel _003C_003E4__this;

		public IReadOnlyList<PhotoSubTab> dataList;

		public bool playGridAnim;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoSubTabPanel photoSubTabPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = photoSubTabPanel.TabLayout.RefreshByDataAsync(dataList, playGridAnim);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshByDataAsync_003Ed__6>(ref val2, ref this);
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

	public Action<PhotoSubTab> OnSubTabClick = (PhotoSubTab data) =>
	{
	};

	private GenericLayout<PhotoSettingTabItem, PhotoSubTab>? TabLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIVerticalLayout)),
			(3, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(2);
		Func<PhotoSettingTabItem> gridProxyCreateFunction = CreateTabItem;
		AActor owner = ((UActorComponent)GetItem(3)).GetOwner();
		TabLayout = new GenericLayout<PhotoSettingTabItem, PhotoSubTab>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		RefreshDecoration();
	}

	private void RefreshDecoration()
	{
		bool flag = Info.Instance.IsInTouch();
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(flag);
		}
		UUISprite? sprite2 = GetSprite(1);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(!flag);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshByDataAsync_003Ed__6))]
	public UniTask RefreshByDataAsync(IReadOnlyList<PhotoSubTab> dataList, bool playGridAnim = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshByDataAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.dataList = dataList;
		obj.playGridAnim = playGridAnim;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshByDataAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SelectByKey(object key, bool fireEvent = false)
	{
		TabLayout?.SelectGridProxyByKey(key, fireEvent);
	}

	private PhotoSettingTabItem CreateTabItem()
	{
		return new PhotoSettingTabItem
		{
			OnSubTabClick = OnSubTabItemClick
		};
	}

	private void OnSubTabItemClick(PhotoSubTab data)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		OnSubTabClick(data);
	}
}
