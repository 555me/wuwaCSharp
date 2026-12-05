using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

public class RhythmShipQuickSelectLevelView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RhythmShipQuickSelectLevelView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RhythmShipQuickSelectLevelView CS_0024_003C_003E8__locals10 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = CS_0024_003C_003E8__locals10.GetItem(0);
					CS_0024_003C_003E8__locals10.CaptionItem = new PopupCaptionItem();
					UniTask val = CS_0024_003C_003E8__locals10.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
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
				CS_0024_003C_003E8__locals10.CaptionItem.SetCloseCallBack(() =>
				{
					CS_0024_003C_003E8__locals10.CloseMe();
				});
				CS_0024_003C_003E8__locals10.PlanetMultiTemplateScrollView = new MultiTemplateScrollView(CS_0024_003C_003E8__locals10.GetMultiTemplateScrollViewComponent(1));
				CS_0024_003C_003E8__locals10.InitScrollViewData();
				MultiTemplateScrollViewRefreshContext context = new MultiTemplateScrollViewRefreshContext(CS_0024_003C_003E8__locals10.ScrollDataList)
				{
					ScrollToGridIndex = 0
				};
				CS_0024_003C_003E8__locals10.PlanetMultiTemplateScrollView.RefreshByData(context);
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

	private PopupCaptionItem? CaptionItem;

	private MultiTemplateScrollView? PlanetMultiTemplateScrollView;

	private readonly List<IMultiTemplateGridData> ScrollDataList = new List<IMultiTemplateGridData>();

	private ERhythmShipPlanetType CurrentShowType = ERhythmShipPlanetType.Normal;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIMultiTemplateScrollViewComponent))
		};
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
		CurrentShowType = (OpenParam as IRhythmShipQuickSelectLevelViewData)?.OpenShowType ?? ERhythmShipPlanetType.Normal;
	}

	private void InitScrollViewData()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		foreach (int item2 in RhythmShipConfig.Instance.GetRhythmShipPlanetIdListByType((int)CurrentShowType, RhythmShipModel.Instance.ActivityId))
		{
			RhythmShipQuickSelectLevelData rhythmShipQuickSelectLevelData = new RhythmShipQuickSelectLevelData();
			Nullable rhythmShipPlanetById = RhythmShipConfig.Instance.GetRhythmShipPlanetById(item2);
			object obj;
			if (!rhythmShipPlanetById.HasValue)
			{
				obj = null;
			}
			else
			{
				RhythmShipPlanet valueOrDefault = rhythmShipPlanetById.GetValueOrDefault();
				obj = valueOrDefault.Name;
			}
			if (obj == null)
			{
				obj = "";
			}
			string titleText = (string)obj;
			rhythmShipQuickSelectLevelData.TitleText = titleText;
			RhythmShipQuickSelectLevelGirdItemTitleData item = new RhythmShipQuickSelectLevelGirdItemTitleData(rhythmShipQuickSelectLevelData);
			ScrollDataList.Add(item);
			List<int> rhythmShipLevelIdListByPlanet = RhythmShipConfig.Instance.GetRhythmShipLevelIdListByPlanet(item2);
			if (rhythmShipLevelIdListByPlanet == null)
			{
				continue;
			}
			foreach (int item3 in rhythmShipLevelIdListByPlanet)
			{
				RhythmShipQuickSelectLevelGirdItemTitleData.RhythmShipQuickSelectLevelGirdItemLevelData rhythmShipQuickSelectLevelGirdItemLevelData = new RhythmShipQuickSelectLevelGirdItemTitleData.RhythmShipQuickSelectLevelGirdItemLevelData(new RhythmShipQuickSelectLevelData
				{
					LevelConfig = item3
				});
				rhythmShipQuickSelectLevelGirdItemLevelData.OnClickButtonCallBack = OnClickLevelItemClick;
				ScrollDataList.Add(rhythmShipQuickSelectLevelGirdItemLevelData);
			}
		}
	}

	private void OnClickLevelItemClick(int levelId)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		if (!RhythmShipModel.Instance.GetLevelIsUnlock(levelId))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId(RhythmShipModel.Instance.GetLevelLockTips(levelId) ?? "RhythmShipLevelLockTips");
			return;
		}
		Nullable rhythmShipLevelById = RhythmShipConfig.Instance.GetRhythmShipLevelById(levelId);
		if (rhythmShipLevelById.HasValue)
		{
			RhythmShipConfig instance = RhythmShipConfig.Instance;
			RhythmShipLevel value = rhythmShipLevelById.Value;
			Nullable rhythmShipPlanetById = instance.GetRhythmShipPlanetById(value.Planet);
			if (rhythmShipPlanetById.HasValue)
			{
				EventSystem instance2 = EventSystem.Instance;
				RhythmShipPlanet value2 = rhythmShipPlanetById.Value;
				int type = value2.Type;
				value2 = rhythmShipPlanetById.Value;
				instance2.Emit(EEventName.OnRhythmShipJumpLevel, type, value2.Id, levelId);
				CloseMe();
			}
		}
	}
}
