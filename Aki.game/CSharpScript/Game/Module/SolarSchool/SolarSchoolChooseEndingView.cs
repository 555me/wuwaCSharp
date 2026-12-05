using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.AutoAttach;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolChooseEndingView(UiViewInfo info) : SolarSchoolHideHudViewBase(info)
{
	private class EComponent
	{
		public const int PnlItem = 0;

		public const int CardItem = 1;

		public const int BtnConfirm = 2;

		public const int PnlPage = 3;

		public const int PageItem = 4;

		public const int TexNum1 = 5;

		public const int TexNum2 = 6;

		public const int PnlTips = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadMoveCurveAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UCurveFloat> _003C_003Et__builder;

		private string _003Cpath_003E5__2;

		private Awaiter<UCurveFloat?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UCurveFloat result;
			try
			{
				Awaiter<UCurveFloat> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cb;
				}
				_003Cpath_003E5__2 = UiResourceConfig.Instance.GetResourcePath("SolarSchoolCurve_Card");
				if (!string.IsNullOrEmpty(_003Cpath_003E5__2))
				{
					UniTaskCompletionSource<UCurveFloat?> loadCompletion = new UniTaskCompletionSource<UCurveFloat>();
					ResourceSystem.Instance.LoadAsync<UCurveFloat>(_003Cpath_003E5__2, (Action<UCurveFloat, string>)((UCurveFloat? curve, string _) =>
					{
						loadCompletion.TrySetResult(curve);
					}), (EResourceLoadPriority)102, "js_undefined");
					val = loadCompletion.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CLoadMoveCurveAsync_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_00cb;
				}
				result = null;
				goto end_IL_0007;
				IL_00cb:
				UCurveFloat result2 = val.GetResult();
				if (result2 == null || !((UnrealObject)result2).IsValid())
				{
					Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 结局卡片滑动曲线加载失败", new ReadOnlySpan<(string, object)>(("path", (object)_003Cpath_003E5__2)));
					result = null;
				}
				else
				{
					result = result2;
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpath_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpath_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolChooseEndingView _003C_003E4__this;

		private UUIItem _003CdragRoot_003E5__2;

		private UUIItem _003CcardTemplate_003E5__3;

		private Awaiter _003C_003Eu__1;

		private Awaiter<UCurveFloat?> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolChooseEndingView solarSchoolChooseEndingView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01cf;
				}
				Awaiter<UCurveFloat> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0231;
				}
				if (!(solarSchoolChooseEndingView.OpenParam is SolarSchoolChooseEndingViewParam solarSchoolChooseEndingViewParam))
				{
					Log.Instance.Error((ELogModule)352, (ELogAuthor)100, "[SolarSchool] 结局选择界面打开参数缺失或类型错误", default(ReadOnlySpan<(string, object)>));
					solarSchoolChooseEndingView.CancelAndClose();
				}
				else
				{
					solarSchoolChooseEndingView.ConfirmCallback = solarSchoolChooseEndingViewParam.OnConfirm;
					solarSchoolChooseEndingView.CancelCallback = solarSchoolChooseEndingViewParam.OnCancel;
					solarSchoolChooseEndingView.ActivityId = solarSchoolChooseEndingViewParam.ActivityId;
					solarSchoolChooseEndingView.EndingRows = BuildEndingRows(solarSchoolChooseEndingViewParam);
					bool flag = solarSchoolChooseEndingView.EndingRows.Count > 0;
					UUIButtonComponent? button = solarSchoolChooseEndingView.GetButton(2);
					if (button != null)
					{
						((UUISelectableComponent)button).SetSelfInteractive(flag);
					}
					if (flag)
					{
						_003CdragRoot_003E5__2 = solarSchoolChooseEndingView.GetItem(0);
						_003CcardTemplate_003E5__3 = solarSchoolChooseEndingView.GetItem(1);
						UUIHorizontalLayout horizontalLayout = solarSchoolChooseEndingView.GetHorizontalLayout(3);
						UUIItem? item = solarSchoolChooseEndingView.GetItem(4);
						AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
						AUIBaseActor gridActor = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
						UUIItem val3 = _003CdragRoot_003E5__2;
						if (val3 != null)
						{
							AActor owner = ((UActorComponent)val3).GetOwner();
							if (owner != null)
							{
								owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIDraggableComponent.StaticClass()));
							}
						}
						solarSchoolChooseEndingView.PageLayout = new GenericLayout<SolarSchoolEndingPageItem, int>((UUILayoutBase)(object)horizontalLayout, solarSchoolChooseEndingView.CreateEndingPageItem, gridActor);
						int[] array = new int[solarSchoolChooseEndingView.EndingRows.Count];
						for (int i = 0; i < array.Length; i++)
						{
							array[i] = i;
						}
						UniTask val4 = solarSchoolChooseEndingView.PageLayout.RefreshByDataAsync(array);
						val = val4.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_01cf;
					}
					solarSchoolChooseEndingView.CancelAndClose();
				}
				goto end_IL_000e;
				IL_01cf:
				val.GetResult();
				val2 = solarSchoolChooseEndingView.LoadMoveCurveAsync().GetAwaiter();
				if (!val2.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val2;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003COnBeforeStartAsync_003Ed__15>(ref val2, ref this);
					return;
				}
				goto IL_0231;
				IL_0231:
				UCurveFloat result = val2.GetResult();
				solarSchoolChooseEndingView.MoveCurve = result;
				solarSchoolChooseEndingView.EndingAttachView = new NoCircleAttachView<SolarSchoolEnding, SolarSchoolEndingCardItem>(((UActorComponent)_003CdragRoot_003E5__2).GetOwner());
				solarSchoolChooseEndingView.EndingAttachView.SetItemSelectMode(EAttachMode.EndMove);
				solarSchoolChooseEndingView.EndingAttachView.SetPageLimitState(state: true);
				solarSchoolChooseEndingView.EndingAttachView.CreateItems(((UActorComponent)_003CcardTemplate_003E5__3).GetOwner(), 492f - _003CcardTemplate_003E5__3.GetWidth(), solarSchoolChooseEndingView.CreateEndingCardItem);
				_003CcardTemplate_003E5__3.SetUIActive(false);
				solarSchoolChooseEndingView.SelectedEndingIndex = 0;
				SolarSchoolEnding val5 = solarSchoolChooseEndingView.EndingRows[0];
				solarSchoolChooseEndingView.SelectedEndingId = val5.Id;
				solarSchoolChooseEndingView.EndingAttachView.ReloadView(solarSchoolChooseEndingView.EndingRows.Count, solarSchoolChooseEndingView.EndingRows.ToArray());
				solarSchoolChooseEndingView.RefreshSelectedPage(solarSchoolChooseEndingView.SelectedEndingIndex);
				solarSchoolChooseEndingView.RefreshPageNumber(solarSchoolChooseEndingView.SelectedEndingIndex);
				solarSchoolChooseEndingView.RefreshTips();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CdragRoot_003E5__2 = null;
				_003CcardTemplate_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CdragRoot_003E5__2 = null;
			_003CcardTemplate_003E5__3 = null;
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

	private const float SMALL_CARD_SPACING = 492f;

	private const float SELECTED_CARD_SPACING = 800f;

	private const string MOVE_CURVE_RESOURCE_ID = "SolarSchoolCurve_Card";

	private NoCircleAttachView<SolarSchoolEnding, SolarSchoolEndingCardItem>? EndingAttachView;

	private GenericLayout<SolarSchoolEndingPageItem, int>? PageLayout;

	private List<SolarSchoolEnding> EndingRows = new List<SolarSchoolEnding>();

	private UCurveFloat? MoveCurve;

	private Action<int>? ConfirmCallback;

	private Action? CancelCallback;

	private int SelectedEndingId;

	private int SelectedEndingIndex;

	private int ActivityId;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnConfirmClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(0);
		object obj;
		if (item == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)item).GetOwner();
			obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass())) : null);
		}
		object obj2 = ((obj is UUIInturnAnimController) ? obj : null);
		if (obj2 != null)
		{
			((UUIInturnAnimController)obj2).Play("", -1, false);
		}
		return UniTask.CompletedTask;
	}

	protected override void OnBeforeDestroy()
	{
		Action? cancelCallback = CancelCallback;
		ConfirmCallback = null;
		CancelCallback = null;
		EndingAttachView?.Clear();
		EndingAttachView = null;
		MoveCurve = null;
		PageLayout?.ClearChildren();
		PageLayout = null;
		EndingRows = new List<SolarSchoolEnding>();
		SelectedEndingId = 0;
		SelectedEndingIndex = 0;
		ActivityId = 0;
		cancelCallback?.Invoke();
	}

	private static List<SolarSchoolEnding> BuildEndingRows(SolarSchoolChooseEndingViewParam param)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		List<SolarSchoolEnding> list = new List<SolarSchoolEnding>();
		foreach (SolarSchoolEnding ending in SolarSchoolConfig.Instance.GetEndingList(param.ActivityId))
		{
			SolarSchoolEnding current = ending;
			if (param.CandidateIds == null)
			{
				list.Add(current);
				continue;
			}
			bool flag = false;
			foreach (int candidateId in param.CandidateIds)
			{
				if (candidateId == current.Id)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				list.Add(current);
			}
		}
		List<SolarSchoolEnding> list2 = SolarSchoolUtils.FilterAvailableEndings(list, param.EndingType);
		if (list2.Count == 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("activityId", param.ActivityId);
			buffer[1] = ("endingType", param.EndingType);
			instance.Error((ELogModule)352, (ELogAuthor)100, "[SolarSchool] 当前没有可选的结局", (ReadOnlySpan<(string, object)>)buffer);
		}
		return list2;
	}

	[AsyncStateMachine(typeof(_003CLoadMoveCurveAsync_003Ed__19))]
	private UniTask<UCurveFloat?> LoadMoveCurveAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadMoveCurveAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UCurveFloat>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadMoveCurveAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnSelectEnding(int endingId)
	{
		int num = EndingRows.FindIndex((SolarSchoolEnding config) => config.Id == endingId);
		if (num >= 0)
		{
			SelectedEndingId = endingId;
			SelectedEndingIndex = num;
			RefreshSelectedPage(num);
			RefreshPageNumber(num);
			RefreshTips();
		}
	}

	private void RefreshTips()
	{
		bool uIActive = SolarSchoolModel.Instance.GetActivityData(ActivityId)?.IsEndingUnlocked(SelectedEndingId) ?? false;
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	private SolarSchoolEndingCardItem CreateEndingCardItem(AActor actor, int index, int showNum)
	{
		return new SolarSchoolEndingCardItem(actor)
		{
			SelectCallback = OnSelectEnding,
			AttachCallback = OnAttachEnding,
			CanClickCallback = CanClickEnding,
			MoveCurve = MoveCurve,
			ItemSpacing = 492f,
			SelectedItemSpacing = 800f,
			MaxHierarchyIndex = EndingRows.Count + 1
		};
	}

	private void OnAttachEnding(int index)
	{
		if (index >= 0 && index < EndingRows.Count)
		{
			EndingAttachView?.AttachToIndex(index);
		}
	}

	private SolarSchoolEndingPageItem CreateEndingPageItem()
	{
		return new SolarSchoolEndingPageItem
		{
			ClickCallback = OnPageClick
		};
	}

	private void OnPageClick(int index)
	{
		if (!CanClickEnding())
		{
			RefreshSelectedPage(SelectedEndingIndex);
		}
		else
		{
			OnAttachEnding(index);
		}
	}

	private void RefreshSelectedPage(int index)
	{
		if (PageLayout != null && index >= 0 && index < PageLayout.GetDisplayGridNum())
		{
			PageLayout.SelectGridProxy(index);
		}
	}

	private void RefreshPageNumber(int index)
	{
		SetPageNumberTexture(GetTexture(5), index + 1);
		SetPageNumberTexture(GetTexture(6), EndingRows.Count);
	}

	private void SetPageNumberTexture(UUITexture? texture, int number)
	{
		string pageNumberTexturePath = GetPageNumberTexturePath(number);
		if (texture != null && !string.IsNullOrEmpty(pageNumberTexturePath))
		{
			SetTextureByPath(pageNumberTexturePath, texture);
		}
	}

	private static string? GetPageNumberTexturePath(int number)
	{
		return null;
	}

	private bool CanClickEnding()
	{
		if (EndingAttachView != null && !EndingAttachView.MovingState())
		{
			return !EndingAttachView.IsVelocityMoveState();
		}
		return false;
	}

	private void OnConfirmClick()
	{
		if (SelectedEndingId != 0)
		{
			int selectedEndingId = SelectedEndingId;
			Action<int>? confirmCallback = ConfirmCallback;
			ConfirmCallback = null;
			CancelCallback = null;
			CloseSelf();
			confirmCallback?.Invoke(selectedEndingId);
		}
	}

	private void CancelAndClose()
	{
		Action? cancelCallback = CancelCallback;
		ConfirmCallback = null;
		CancelCallback = null;
		CloseSelf();
		cancelCallback?.Invoke();
	}
}
