using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolScheduleGroupItem : GridProxyAbstract<SolarSchoolScheduleGroupData>
{
	private class EComponents
	{
		public const int BtnRoot = 0;

		public const int PnlList = 1;

		public const int CellTemplate = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayCellAnimationsAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int refreshVersion;

		public SolarSchoolScheduleGroupItem _003C_003E4__this;

		private List<SolarSchoolScheduleCellItem> _003Ccells_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolScheduleGroupItem solarSchoolScheduleGroupItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0105;
				}
				if (refreshVersion == solarSchoolScheduleGroupItem.RefreshVersion && solarSchoolScheduleGroupItem.Data != null && solarSchoolScheduleGroupItem.CellLayout != null)
				{
					Func<bool>? canPlayAnimations = solarSchoolScheduleGroupItem.CanPlayAnimations;
					if (canPlayAnimations == null || canPlayAnimations())
					{
						_003Ccells_003E5__2 = solarSchoolScheduleGroupItem.CellLayout.GetLayoutItemList();
						List<UniTask> list = new List<UniTask>();
						List<SolarSchoolScheduleCellItem>.Enumerator enumerator = _003Ccells_003E5__2.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								SolarSchoolScheduleCellItem current = enumerator.Current;
								current.RefreshPreviewAnimation();
								list.Add(current.PlayTransitionAsync());
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCellAnimationsAsync_003Ed__16>(ref val, ref this);
							return;
						}
						goto IL_0105;
					}
				}
				goto end_IL_000e;
				IL_0105:
				val.GetResult();
				if (refreshVersion == solarSchoolScheduleGroupItem.RefreshVersion && solarSchoolScheduleGroupItem.Data != null)
				{
					Func<bool>? canPlayAnimations2 = solarSchoolScheduleGroupItem.CanPlayAnimations;
					if (canPlayAnimations2 == null || canPlayAnimations2())
					{
						List<SolarSchoolScheduleCellItem>.Enumerator enumerator = _003Ccells_003E5__2.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								SolarSchoolScheduleCellItem current2 = enumerator.Current;
								current2.RefreshPreviewAnimation();
								if (current2.ShouldPlayRefreshAnimation())
								{
									current2.PlayStartAnimation();
								}
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccells_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccells_003E5__2 = null;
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

	private SolarSchoolScheduleGroupData? Data;

	private int RefreshVersion;

	private GenericLayout<SolarSchoolScheduleCellItem, SolarSchoolScheduleCellData>? CellLayout;

	public Action<SolarSchoolScheduleGroupData>? DeleteCallback { get; set; }

	public Func<bool>? CanPlayAnimations { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickGroup));
		BtnBindInfo = list2;
	}

	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		UUIVerticalLayout verticalLayout = GetVerticalLayout(1);
		UUIItem? item = GetItem(2);
		AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
		AUIBaseActor val = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
		if (verticalLayout != null && val != null)
		{
			CellLayout = new GenericLayout<SolarSchoolScheduleCellItem, SolarSchoolScheduleCellData>((UUILayoutBase)(object)verticalLayout, () => new SolarSchoolScheduleCellItem(), val);
		}
		return UniTask.CompletedTask;
	}

	public override void Refresh(SolarSchoolScheduleGroupData data, bool isSelected, int gridIndex)
	{
		bool flag = HasSameCells(data);
		Data = data;
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive((data.BehaviorId != 0 && data.CanDelete) || data.IsEmptyClickable);
		}
		if (flag)
		{
			return;
		}
		int refreshVersion = ++RefreshVersion;
		List<SolarSchoolScheduleCellItem> list = CellLayout?.GetLayoutItemList();
		if (list != null)
		{
			for (int i = data.Cells.Count; i < list.Count; i++)
			{
				list[i].Clear();
			}
		}
		CellLayout?.RefreshByData(data.Cells, () =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget(PlayCellAnimationsAsync(refreshVersion));
		});
	}

	private bool HasSameCells(SolarSchoolScheduleGroupData data)
	{
		if (Data == null || Data.Slot != data.Slot || Data.FirstWeekday != data.FirstWeekday || Data.Cells.Count != data.Cells.Count)
		{
			return false;
		}
		for (int i = 0; i < data.Cells.Count; i++)
		{
			SolarSchoolScheduleCellData solarSchoolScheduleCellData = Data.Cells[i];
			SolarSchoolScheduleCellData solarSchoolScheduleCellData2 = data.Cells[i];
			if (solarSchoolScheduleCellData2.PlayRefreshAnimation || solarSchoolScheduleCellData2.PlayCancelAnimation || solarSchoolScheduleCellData.Weekday != solarSchoolScheduleCellData2.Weekday || solarSchoolScheduleCellData.BehaviorId != solarSchoolScheduleCellData2.BehaviorId || solarSchoolScheduleCellData.State != solarSchoolScheduleCellData2.State || solarSchoolScheduleCellData.IsSpecialDay != solarSchoolScheduleCellData2.IsSpecialDay || solarSchoolScheduleCellData.Text != solarSchoolScheduleCellData2.Text || solarSchoolScheduleCellData.BgPath != solarSchoolScheduleCellData2.BgPath || solarSchoolScheduleCellData.CanDelete != solarSchoolScheduleCellData2.CanDelete)
			{
				return false;
			}
		}
		return true;
	}

	[AsyncStateMachine(typeof(_003CPlayCellAnimationsAsync_003Ed__16))]
	private UniTask PlayCellAnimationsAsync(int refreshVersion)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCellAnimationsAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.refreshVersion = refreshVersion;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCellAnimationsAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetPreviewCoveredWeekdays(HashSet<int>? coveredWeekdays)
	{
		if (Data != null)
		{
			foreach (SolarSchoolScheduleCellData cell in Data.Cells)
			{
				cell.IsPreviewCovered = coveredWeekdays?.Contains(cell.Weekday) ?? false;
			}
		}
		List<SolarSchoolScheduleCellItem> list = CellLayout?.GetLayoutItemList();
		if (list == null)
		{
			return;
		}
		Func<bool>? canPlayAnimations = CanPlayAnimations;
		if (canPlayAnimations != null && !canPlayAnimations())
		{
			return;
		}
		foreach (SolarSchoolScheduleCellItem item in list)
		{
			item.SetPreviewCovered(coveredWeekdays?.Contains(item.GetWeekday()) ?? false);
		}
	}

	public void ResetAnimations()
	{
		RefreshVersion++;
		List<SolarSchoolScheduleCellItem> list = CellLayout?.GetLayoutItemList();
		if (list == null)
		{
			return;
		}
		foreach (SolarSchoolScheduleCellItem item in list)
		{
			item.Clear();
		}
	}

	public override void Clear()
	{
		Data = null;
		ResetAnimations();
	}

	protected override void OnBeforeDestroy()
	{
		Clear();
	}

	public UUIItem? GetGuideGroupItem()
	{
		UUIButtonComponent? button = GetButton(0);
		if (button == null)
		{
			return null;
		}
		return ((ULGUIBehaviour)button).GetRootComponent();
	}

	private void OnClickGroup()
	{
		if (Data != null)
		{
			UUIButtonComponent? button = GetButton(0);
			if (button != null)
			{
				((UUISelectableComponent)button).SetSelectionState((EUISelectableSelectionState)0);
			}
			if (Data.BehaviorId != 0 && Data.CanDelete)
			{
				DeleteCallback?.Invoke(Data);
			}
		}
	}
}
