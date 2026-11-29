using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using FilterDefine;
using UnrealEngine;

public sealed class DiceGameLoadoutSelectView : UiViewBase
{
	private class EComponents
	{
		public const int BtnMask = 0;

		public const int PnlContent = 1;

		public const int BtnPopupBack = 2;

		public const int TxtTitle = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCompleteFilterAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameLoadoutSelectView _003C_003E4__this;

		private FilterViewData _003Cparameters_003E5__2;

		private Dictionary<FilterDefine.EFilterType, Dictionary<int, string>> _003Cselection_003E5__3;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameLoadoutSelectView diceGameLoadoutSelectView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b3;
				}
				if (!diceGameLoadoutSelectView.Pending && diceGameLoadoutSelectView.FilterParameters != null && diceGameLoadoutSelectView.FilterContent != null)
				{
					_003Cparameters_003E5__2 = diceGameLoadoutSelectView.FilterParameters;
					_003Cselection_003E5__3 = diceGameLoadoutSelectView.FilterContent.GetSelection();
					diceGameLoadoutSelectView.Pending = true;
					diceGameLoadoutSelectView.ChoiceCompleted = true;
					val = diceGameLoadoutSelectView.CloseMeAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCompleteFilterAsync_003Ed__26>(ref val, ref this);
						return;
					}
					goto IL_00b3;
				}
				goto end_IL_000e;
				IL_00b3:
				if (!val.GetResult())
				{
					diceGameLoadoutSelectView.Pending = false;
					diceGameLoadoutSelectView.ChoiceCompleted = false;
					diceGameLoadoutSelectView.Refresh();
				}
				else
				{
					DiceGameAssemblyFilterContent.ApplySelection(_003Cparameters_003E5__2, _003Cselection_003E5__3);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cparameters_003E5__2 = null;
				_003Cselection_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cparameters_003E5__2 = null;
			_003Cselection_003E5__3 = null;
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
	private struct _003CCompletePresetAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameLoadoutSelectView _003C_003E4__this;

		public bool preview;

		private DiceGamePresetSelectParam _003Cparameters_003E5__2;

		private int _003Cid_003E5__3;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameLoadoutSelectView diceGameLoadoutSelectView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ec;
				}
				if (!diceGameLoadoutSelectView.Pending && !(diceGameLoadoutSelectView.PresetParameters == null))
				{
					_003Cparameters_003E5__2 = diceGameLoadoutSelectView.PresetParameters;
					DiceGameViewData viewData = DiceGameModel.Instance.GetViewData(_003Cparameters_003E5__2.ActivityId);
					if (viewData != null && DiceGameLoadoutRules.TryGetPreset(viewData.ActivityId, diceGameLoadoutSelectView.SelectedPresetId, out var preset) && DiceGameLoadoutRules.IsPresetUnlocked(viewData, preset))
					{
						_003Cid_003E5__3 = diceGameLoadoutSelectView.SelectedPresetId;
						diceGameLoadoutSelectView.Pending = true;
						diceGameLoadoutSelectView.ChoiceCompleted = true;
						val = diceGameLoadoutSelectView.CloseMeAsync().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCompletePresetAsync_003Ed__27>(ref val, ref this);
							return;
						}
						goto IL_00ec;
					}
				}
				goto end_IL_000e;
				IL_00ec:
				if (!val.GetResult())
				{
					diceGameLoadoutSelectView.Pending = false;
					diceGameLoadoutSelectView.ChoiceCompleted = false;
					diceGameLoadoutSelectView.Refresh();
				}
				else if (preview)
				{
					_003Cparameters_003E5__2.OnPreview(_003Cid_003E5__3);
				}
				else
				{
					_003Cparameters_003E5__2.OnConfirm(_003Cid_003E5__3);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cparameters_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cparameters_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameLoadoutSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameLoadoutSelectView CS_0024_003C_003E8__locals16 = _003C_003E4__this;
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
						goto IL_012b;
					}
					CS_0024_003C_003E8__locals16.PresetContent = new DiceGamePresetSelectContent
					{
						OnPreview = CS_0024_003C_003E8__locals16.SelectPreset
					};
					val2 = CS_0024_003C_003E8__locals16.PresetContent.CreateThenShowByResourceIdAsync("UiItem_DicePopupFastBuild", CS_0024_003C_003E8__locals16.GetItem(1));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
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
				CS_0024_003C_003E8__locals16.FilterContent = new DiceGameAssemblyFilterContent
				{
					OnConfirm = () =>
					{
						//IL_0001: Unknown result type (might be due to invalid IL or missing references)
						UniTaskExtensions.Forget(CS_0024_003C_003E8__locals16.CompleteFilterAsync());
					}
				};
				val2 = CS_0024_003C_003E8__locals16.FilterContent.CreateThenShowByResourceIdAsync("UiItem_DicePopupSort", CS_0024_003C_003E8__locals16.GetItem(1));
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
					return;
				}
				goto IL_012b;
				IL_012b:
				val.GetResult();
				CS_0024_003C_003E8__locals16.PreviewButton = CS_0024_003C_003E8__locals16.PresetContent.PreviewButton;
				CS_0024_003C_003E8__locals16.ConfirmButton = CS_0024_003C_003E8__locals16.PresetContent.ConfirmButton;
				CS_0024_003C_003E8__locals16.PreviewButton?.SetFunction((int _) =>
				{
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					UniTaskExtensions.Forget(CS_0024_003C_003E8__locals16.CompletePresetAsync(preview: true));
				});
				CS_0024_003C_003E8__locals16.ConfirmButton?.SetFunction((int _) =>
				{
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					UniTaskExtensions.Forget(CS_0024_003C_003E8__locals16.CompletePresetAsync(preview: false));
				});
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

	private const string FastBuildResourceName = "UiItem_DicePopupFastBuild";

	private const string FilterTitleTextId = "PrefabTextItem_1284079451_Text";

	private DiceGamePresetSelectContent? PresetContent;

	private DiceGameAssemblyFilterContent? FilterContent;

	private FilterViewData? FilterParameters;

	private ButtonItem? PreviewButton;

	private ButtonItem? ConfirmButton;

	private DiceGamePresetSelectParam? PresetParameters;

	private int SelectedPresetId;

	private bool ChoiceCompleted;

	private bool Visible;

	private bool Pending;

	public DiceGameLoadoutSelectView(UiViewInfo viewInfo)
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
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(CloseSelection));
		num++;
		span2[num] = (2, new Action(CloseSelection));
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

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		Visible = true;
		Pending = false;
		PresetParameters = OpenParam as DiceGamePresetSelectParam;
		FilterParameters = OpenParam as FilterViewData;
		SelectedPresetId = PresetParameters?.SelectedPresetId ?? 0;
		ChoiceCompleted = false;
		if (!(PresetParameters == null) || FilterParameters != null)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(4), (FilterParameters != null) ? "PrefabTextItem_1284079451_Text" : "PrefabTextItem_855930173_Text");
			Refresh();
		}
	}

	protected override void OnAfterHideImplementImplement()
	{
		Visible = false;
		PresetContent?.ClearNewMarks();
		if (!ChoiceCompleted)
		{
			PresetParameters?.OnClose();
		}
		PresetParameters = null;
		FilterParameters = null;
		FilterContent?.Close();
	}

	protected override void OnAfterShow()
	{
		Refresh();
	}

	protected override void OnBeforeDestroy()
	{
		if (Visible && !ChoiceCompleted)
		{
			PresetParameters?.OnClose();
		}
		PresetContent?.ClearNewMarks();
		Visible = false;
		PresetParameters = null;
		FilterParameters = null;
		FilterContent?.Close();
	}

	protected override void OnAddEventListener()
	{
		DiceGameModel.Instance.ViewDataChanged += OnSnapshotChanged;
	}

	protected override void OnRemoveEventListener()
	{
		DiceGameModel.Instance.ViewDataChanged -= OnSnapshotChanged;
	}

	private void OnSnapshotChanged(int activityId)
	{
		if (Visible)
		{
			DiceGamePresetSelectParam? presetParameters = PresetParameters;
			if ((object)presetParameters != null && presetParameters.ActivityId == activityId)
			{
				Refresh();
			}
		}
	}

	private void CloseSelection()
	{
		if (!Pending)
		{
			CloseMe();
		}
	}

	private void Refresh()
	{
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		bool flag = PresetParameters != null;
		PresetContent?.SetUiActive(flag);
		FilterContent?.SetUiActive(FilterParameters != null);
		ButtonItem? previewButton = PreviewButton;
		if (previewButton != null)
		{
			UUIItem? rootItem = previewButton.GetRootItem();
			if (rootItem != null)
			{
				rootItem.SetUIActive(flag);
			}
		}
		ButtonItem? confirmButton = ConfirmButton;
		if (confirmButton != null)
		{
			UUIItem? rootItem2 = confirmButton.GetRootItem();
			if (rootItem2 != null)
			{
				rootItem2.SetUIActive(flag);
			}
		}
		FilterViewData filterParameters = FilterParameters;
		if (filterParameters != null)
		{
			FilterContent?.Open(filterParameters);
			FilterContent?.SetInteractive(!Pending);
			return;
		}
		DiceGamePresetSelectParam presetParameters = PresetParameters;
		if ((object)presetParameters != null)
		{
			DiceGameViewData viewData = DiceGameModel.Instance.GetViewData(presetParameters.ActivityId);
			if (viewData != null && PresetContent != null)
			{
				SelectedPresetId = PresetContent.Refresh(viewData, SelectedPresetId);
			}
			bool flag2 = viewData != null && DiceGameLoadoutRules.TryGetPreset(viewData.ActivityId, SelectedPresetId, out var preset) && DiceGameLoadoutRules.IsPresetUnlocked(viewData, preset);
			PreviewButton?.SetEnableClick(flag2 && !Pending);
			ConfirmButton?.SetEnableClick(flag2 && !Pending);
		}
	}

	private void SelectPreset(int id)
	{
		if (!Pending && !(PresetParameters == null))
		{
			SelectedPresetId = id;
			if (DiceGameModel.Instance.IsPresetNew(PresetParameters.ActivityId, id))
			{
				DiceGameModel.Instance.MarkPresetRead(PresetParameters.ActivityId, id);
			}
			Refresh();
		}
	}

	[AsyncStateMachine(typeof(_003CCompleteFilterAsync_003Ed__26))]
	private UniTask CompleteFilterAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCompleteFilterAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCompleteFilterAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCompletePresetAsync_003Ed__27))]
	private UniTask CompletePresetAsync(bool preview)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCompletePresetAsync_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.preview = preview;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCompletePresetAsync_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
