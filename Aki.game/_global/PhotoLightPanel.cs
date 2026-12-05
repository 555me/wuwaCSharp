using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhotoLightPanel : PhotoDetailPanelBase
{
	private enum EComponents
	{
		ItemTabMenu,
		LoopScrollLight,
		ItemLightTemplate,
		ItemParamSet,
		ItemDirectionSlider,
		ItemEmpty,
		ItemTabLockPanel,
		TextTabLockTips,
		ItemSubTabLockPanel,
		TextSubTabLockTips
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoLightPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoLightPanel photoLightPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0145;
					}
					UUIItem? item = photoLightPanel.GetItem(0);
					if (item != null)
					{
						item.SetUIActive(false);
					}
					UUILoopScrollViewComponent? loopScrollViewComponent = photoLightPanel.GetLoopScrollViewComponent(1);
					AActor owner = ((UActorComponent)photoLightPanel.GetItem(2)).GetOwner();
					photoLightPanel.LightScroll = new LoopScrollView<PhotoLightItem, PhotoLight>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), photoLightPanel.CreateLightItem);
					photoLightPanel.DirectionItem = new PhotoLightDirectionItem();
					photoLightPanel.DirectionItem.OnDirectionChanged = photoLightPanel.OnLightDirectionChanged;
					val2 = photoLightPanel.DirectionItem.CreateThenShowByActorAsync(((UActorComponent)photoLightPanel.GetItem(4)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				val2 = photoLightPanel.RefreshLightList();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
					return;
				}
				goto IL_0145;
				IL_0145:
				val.GetResult();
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
	private struct _003CRefreshLightList_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoLightPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoLightPanel photoLightPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					photoLightPanel.LightDataList = new List<PhotoLight>();
					IReadOnlyList<PhotoLight> configList = ConfigPhotoLightAll.GetConfigList(true);
					if (configList != null)
					{
						photoLightPanel.LightDataList.AddRange(configList);
						photoLightPanel.LightDataList.Sort((PhotoLight a, PhotoLight b) => a.Id - b.Id);
					}
					UniTask val = photoLightPanel.LightScroll.RefreshByDataAsync(photoLightPanel.LightDataList, keepContentPosition: false, playGridAnim: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshLightList_003Ed__11>(ref val2, ref this);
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
				if (photoLightPanel.LightDataList.Count > 0)
				{
					int num2 = photoLightPanel.LightDataList.FindIndex((PhotoLight d) => d.IsDefault);
					photoLightPanel.OnLightClick((num2 >= 0) ? num2 : 0);
				}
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

	private LoopScrollView<PhotoLightItem, PhotoLight>? LightScroll;

	private PhotoLightDirectionItem? DirectionItem;

	private List<PhotoLight> LightDataList = new List<PhotoLight>();

	private bool IsDefaultLightSelected = true;

	protected override int TabLockPanelIndex => 6;

	protected override int SubTabLockPanelIndex => 8;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUILoopScrollViewComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIText))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshLightList_003Ed__11))]
	private UniTask RefreshLightList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshLightList_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshLightList_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnLightClick(int gridIndex)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (gridIndex >= 0 && gridIndex < LightDataList.Count)
		{
			LightScroll?.SelectGridProxy(gridIndex);
			PhotoLight data = LightDataList[gridIndex];
			bool flag = (IsDefaultLightSelected = data.IsDefault);
			RefreshLightParamPanelVisible();
			float num = ((float?)GetEffectComponent()?.SelectLight(data)) ?? data.Direction;
			ViewModel.CurrentLightId = data.Id;
			ViewModel.CurrentLightDirection = ((!flag) ? ((int)num) : 0);
			if (!flag)
			{
				DirectionItem?.SetDirection(num, data.Direction);
			}
		}
	}

	private void OnLightDirectionChanged(float value)
	{
		GetEffectComponent()?.SetLightDirection(value);
		ViewModel.CurrentLightDirection = (int)value;
	}

	protected override void RefreshContentVisible()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = !IsCurrentTabBanned;
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(1);
		if (loopScrollViewComponent != null)
		{
			UUIItem val = ((ULGUIBehaviour)loopScrollViewComponent).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(uIActive);
			}
		}
		RefreshLightParamPanelVisible();
	}

	private void RefreshLightParamPanelVisible()
	{
		bool flag = !IsCurrentTabBanned;
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(flag && !IsDefaultLightSelected);
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(flag && IsDefaultLightSelected);
		}
	}

	private PhotoCameraEffectComponent? GetEffectComponent()
	{
		return PhotographController.Instance.GetPhotoCameraComponent<PhotoCameraEffectComponent>(EPhotoCameraComponent.Effect);
	}

	private PhotoLightItem CreateLightItem()
	{
		return new PhotoLightItem
		{
			OnLightClick = OnLightClick
		};
	}
}
