using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolSaveView : UiViewBase
{
	private class EComponents
	{
		public const int CaptionItem = 0;

		public const int TexBg01 = 1;

		public const int TexBg02 = 2;

		public const int PnlTitleSave = 3;

		public const int PnlTitleLoad = 4;

		public const int SvInfo = 5;

		public const int SaveItem = 6;

		public const int SpriteLoad = 7;

		public const int SpriteSave = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolSaveView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolSaveView solarSchoolSaveView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0102;
				}
				if (solarSchoolSaveView.OpenParam is SolarSchoolSaveViewParam solarSchoolSaveViewParam)
				{
					solarSchoolSaveView.ActivityId = solarSchoolSaveViewParam.ActivityId;
					solarSchoolSaveView.Mode = solarSchoolSaveViewParam.Mode;
					solarSchoolSaveView.ReturnToSettingOnClose = solarSchoolSaveViewParam.ReturnToSettingOnClose;
					solarSchoolSaveView.CloseAfterSaved = solarSchoolSaveViewParam.CloseAfterSaved;
					solarSchoolSaveView.CloseCallback = solarSchoolSaveViewParam.CloseCallback;
					solarSchoolSaveView.CaptionItem = new SolarSchoolShortCaptionItem();
					UniTask val2 = solarSchoolSaveView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolSaveView.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0102;
				}
				Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 存读档界面打开参数缺失或类型错误", default(ReadOnlySpan<(string, object)>));
				solarSchoolSaveView.CloseSelf();
				goto end_IL_000e;
				IL_0102:
				val.GetResult();
				solarSchoolSaveView.CaptionItem.SetNavCallbacks(solarSchoolSaveView.CloseSelf, solarSchoolSaveView.CloseSelf);
				solarSchoolSaveView.CaptionItem.SetCloseVisible(visible: true);
				UUIItem? item = solarSchoolSaveView.GetItem(3);
				if (item != null)
				{
					item.SetUIActive(solarSchoolSaveView.IsSaveMode);
				}
				UUIItem? item2 = solarSchoolSaveView.GetItem(4);
				if (item2 != null)
				{
					item2.SetUIActive(!solarSchoolSaveView.IsSaveMode);
				}
				UUISprite? sprite = solarSchoolSaveView.GetSprite(7);
				if (sprite != null)
				{
					((UUIItem)sprite).SetUIActive(!solarSchoolSaveView.IsSaveMode);
				}
				UUISprite? sprite2 = solarSchoolSaveView.GetSprite(8);
				if (sprite2 != null)
				{
					((UUIItem)sprite2).SetUIActive(solarSchoolSaveView.IsSaveMode);
				}
				UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = solarSchoolSaveView.GetScrollViewWithScrollbar(5);
				Func<SolarSchoolSaveSlotItem> gridProxyCreateFunction = solarSchoolSaveView.CreateSlotItem;
				AActor owner = ((UActorComponent)solarSchoolSaveView.GetItem(6)).GetOwner();
				solarSchoolSaveView.SlotScroll = new GenericScrollViewNew<SolarSchoolSaveSlotItem, SolarSchoolSaveSlotData>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
				end_IL_000e:;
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

	private SolarSchoolShortCaptionItem? CaptionItem;

	private GenericScrollViewNew<SolarSchoolSaveSlotItem, SolarSchoolSaveSlotData>? SlotScroll;

	private int ActivityId;

	private ESolarSchoolSaveViewMode Mode = ESolarSchoolSaveViewMode.Save;

	private bool IsLoading;

	private bool IsSaving;

	private bool ReturnToSettingOnClose;

	private bool CloseAfterSaved;

	private Action? CloseCallback;

	private bool IsSaveMode => Mode == ESolarSchoolSaveViewMode.Save;

	public SolarSchoolSaveView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RefreshSlots();
		SlotScroll?.PlayTurnAnimation();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.SolarSchoolSaveUpdate, (Action)RefreshSlots);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.SolarSchoolSaveUpdate, (Action)RefreshSlots);
	}

	private SolarSchoolSaveSlotItem CreateSlotItem()
	{
		return new SolarSchoolSaveSlotItem
		{
			ClickCallback = OnSlotClick
		};
	}

	private void RefreshSlots()
	{
		SolarSchoolActivityData activityData = SolarSchoolModel.Instance.GetActivityData(ActivityId);
		if (activityData == null)
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 存读档界面刷新失败：取不到活动数据", new ReadOnlySpan<(string, object)>(("activityId", (object)ActivityId)));
			return;
		}
		int saveSlotCount = SolarSchoolConfig.Instance.GetSaveSlotCount(ActivityId);
		int lastSavedSlotId = GetLastSavedSlotId(activityData, saveSlotCount);
		List<SolarSchoolSaveSlotData> list = new List<SolarSchoolSaveSlotData>();
		for (int i = 0; i < saveSlotCount; i++)
		{
			list.Add(new SolarSchoolSaveSlotData
			{
				ActivityId = ActivityId,
				SlotId = i,
				Mode = Mode,
				Preview = activityData.GetSavePreview(i),
				IsLastSaved = (i == lastSavedSlotId)
			});
		}
		SlotScroll?.RefreshByData(list);
	}

	private static int GetLastSavedSlotId(SolarSchoolActivityData activityData, int slotCount)
	{
		int result = -1;
		long num = 0L;
		for (int i = 0; i < slotCount; i++)
		{
			if (i != 0)
			{
				SolarSchoolSavePreviewPb savePreview = activityData.GetSavePreview(i);
				if (savePreview != null && savePreview.LastSaveTime > num)
				{
					result = i;
					num = savePreview.LastSaveTime;
				}
			}
		}
		return result;
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length < 2 || configParams[0] != "SaveSlot" || !int.TryParse(configParams[1], out var result) || result < 0)
		{
			return null;
		}
		UUIItem val = SlotScroll?.GetGenericLayout()?.GetLayoutItemByIndex(result)?.GetGuideSlotItem();
		if (val == null)
		{
			return null;
		}
		SlotScroll.ScrollTo(val);
		return new UUIItem[2] { val, val };
	}

	private void OnSlotClick(SolarSchoolSaveSlotData data)
	{
		if (IsSaveMode)
		{
			AskConfirm(EConfirmBoxConfigId.SolarSchoolSaveOverwriteConfirm, () =>
			{
				DoSave(data.SlotId);
			});
			return;
		}
		EConfirmBoxConfigId configId = (SolarSchoolGamePlayModel.Instance.IsInGamePlay ? EConfirmBoxConfigId.SolarSchoolLoadConfirm : EConfirmBoxConfigId.SolarSchoolEntranceLoadConfirm);
		AskConfirm(configId, () =>
		{
			DoLoad(data.SlotId);
		});
	}

	private void AskConfirm(EConfirmBoxConfigId configId, Action onConfirm)
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(configId);
		confirmBoxDataNew.FunctionMap[2] = onConfirm;
		if (!ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew))
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 存读档确认框弹出失败，检查 ConfirmBox 配表", new ReadOnlySpan<(string, object)>(("configId", (object)(int)configId)));
		}
	}

	private void DoSave(int slotId)
	{
		if (!CloseAfterSaved)
		{
			SolarSchoolController.Instance.SendManualSave(slotId);
		}
		else
		{
			if (IsSaving)
			{
				return;
			}
			IsSaving = true;
			SolarSchoolController.Instance.SendManualSave(slotId, (bool ok) =>
			{
				IsSaving = false;
				if (ok)
				{
					CloseSelf();
				}
			});
		}
	}

	private void DoLoad(int slotId)
	{
		if (IsLoading)
		{
			return;
		}
		if (GameModeModel.Instance.IsMulti)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Farm_ConnectBan");
		}
		else
		{
			if (!SolarSchoolModel.Instance.OpenLoadingView())
			{
				return;
			}
			IsLoading = true;
			SolarSchoolController.Instance.RequestLoad(ActivityId, slotId, (bool ok) =>
			{
				IsLoading = false;
				if (!ok)
				{
					SolarSchoolModel.Instance.CloseLoadingView();
				}
				else
				{
					ReturnToSettingOnClose = false;
					CloseSelf();
				}
			});
		}
	}

	protected override void OnAfterDestroy()
	{
		if (!IsDestroyByClear)
		{
			Action? closeCallback = CloseCallback;
			CloseCallback = null;
			closeCallback?.Invoke();
			if (!ReturnToSettingOnClose || !SolarSchoolGamePlayModel.Instance.IsInGamePlay)
			{
				SolarSchoolModel.Instance.CloseSettingView();
			}
			else
			{
				SolarSchoolModel.Instance.ShowSettingView();
			}
		}
	}
}
