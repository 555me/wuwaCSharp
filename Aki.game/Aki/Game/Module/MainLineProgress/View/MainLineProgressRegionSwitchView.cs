using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.MainLineProgress.View;

public class MainLineProgressRegionSwitchView : UiViewBase
{
	private enum EComponents
	{
		CaptionItem,
		FutureItem,
		NewUnionItem,
		MengZhouItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MainLineProgressRegionSwitchView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MainLineProgressRegionSwitchView mainLineProgressRegionSwitchView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mainLineProgressRegionSwitchView.CaptionItem = new PopupCaptionItem(mainLineProgressRegionSwitchView.GetItem(0));
					mainLineProgressRegionSwitchView.CaptionItem.SetCloseCallBack(mainLineProgressRegionSwitchView.OnCloseBtnClick);
					mainLineProgressRegionSwitchView.CaptionItem.SetHelpBtnActive(state: true);
					mainLineProgressRegionSwitchView.CaptionItem.SetHelpCallBack(() =>
					{
						HelpController.Instance.OpenHelpById(764);
					});
					mainLineProgressRegionSwitchView.MengZhouItem = new MainLineProgressRegionItem();
					mainLineProgressRegionSwitchView.NewUnionItem = new MainLineProgressRegionItem();
					mainLineProgressRegionSwitchView.FutureItem = new MainLineProgressRegionLockItem();
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						mainLineProgressRegionSwitchView.MengZhouItem.CreateThenShowByActorAsync(((UActorComponent)mainLineProgressRegionSwitchView.GetItem(3)).GetOwner()),
						mainLineProgressRegionSwitchView.NewUnionItem.CreateThenShowByActorAsync(((UActorComponent)mainLineProgressRegionSwitchView.GetItem(2)).GetOwner()),
						mainLineProgressRegionSwitchView.FutureItem.CreateThenShowByActorAsync(((UActorComponent)mainLineProgressRegionSwitchView.GetItem(1)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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

	private PopupCaptionItem CaptionItem;

	private MainLineProgressRegionItem MengZhouItem;

	private MainLineProgressRegionItem NewUnionItem;

	private MainLineProgressRegionLockItem FutureItem;

	private const int HelpId = 764;

	public MainLineProgressRegionSwitchView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		AudioSystem.Instance.SetState("music_zhuxian_jindu", "zhuxian_select", true);
		RefreshRegions();
	}

	private void RefreshRegions()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		int num2 = 0;
		foreach (MainLineRegion allRegion in MainLineProgressConfig.Instance.GetAllRegions())
		{
			MainLineRegion current = allRegion;
			switch ((EMainLineProgressRegionType)current.Type)
			{
			case EMainLineProgressRegionType.MengZhou:
				num = ((num == 0 && current.Id > 0) ? current.Id : (-1));
				break;
			case EMainLineProgressRegionType.NewUnion:
				num2 = ((num2 == 0 && current.Id > 0) ? current.Id : (-1));
				break;
			}
		}
		RefreshRegion(MengZhouItem, num);
		RefreshRegion(NewUnionItem, num2);
		FutureItem.Refresh();
	}

	private void RefreshRegion(MainLineProgressRegionItem item, int regionId)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ((regionId > 0) ? MainLineProgressConfig.Instance.GetRegionById(regionId) : ((Nullable)null));
		if (val.HasValue)
		{
			(int, int) regionProgress = MainLineProgressModel.Instance.GetRegionProgress(regionId);
			MainLineProgressRegionItemData mainLineProgressRegionItemData = new MainLineProgressRegionItemData
			{
				RegionId = regionId
			};
			MainLineRegion value = val.Value;
			mainLineProgressRegionItemData.RegionName = value.RegionName;
			value = val.Value;
			mainLineProgressRegionItemData.CrystalIconNorPath = value.CrystalIconNor;
			value = val.Value;
			mainLineProgressRegionItemData.CrystalIconFinishPath = value.CrystalIconFinish;
			value = val.Value;
			mainLineProgressRegionItemData.BadgeIconPath = value.BadgeIcon;
			mainLineProgressRegionItemData.Progress = regionProgress.Item1;
			mainLineProgressRegionItemData.Total = regionProgress.Item2;
			value = val.Value;
			mainLineProgressRegionItemData.IsContinuing = !value.IsFinalRegion;
			mainLineProgressRegionItemData.IsAllFinished = MainLineProgressModel.Instance.IsBadgeUnlocked(regionId);
			item.RefreshRegion(mainLineProgressRegionItemData);
		}
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}
}
