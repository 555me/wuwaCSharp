using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FloroRanchTechNodeItem : UiPanelBase
{
	private class EComponents
	{
		public const int PrePos1 = 0;

		public const int PrePos2 = 1;

		public const int PrePos3 = 2;

		public const int OutPos1 = 3;

		public const int OutPos2 = 4;

		public const int OutPos3 = 5;

		public const int SpriteLock = 6;

		public const int SpriteUnlock = 7;

		public const int SpriteIcon = 8;

		public const int SpriteUp = 9;

		public const int Toggle = 10;

		public const int SpriteIconLock = 11;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRefresh_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public AActor prefab;

			public _003C_003Ec__DisplayClass9_0 _003C_003E4__this;

			private FloroRanchTechLine _003Ccomponent_003E5__2;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0072: Unknown result type (might be due to invalid IL or missing references)
				//IL_0077: Unknown result type (might be due to invalid IL or missing references)
				//IL_007e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0037: Unknown result type (might be due to invalid IL or missing references)
				//IL_003c: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0044: Unknown result type (might be due to invalid IL or missing references)
				//IL_0058: Unknown result type (might be due to invalid IL or missing references)
				//IL_0059: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass9_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_008d;
					}
					if (prefab != null)
					{
						_003Ccomponent_003E5__2 = new FloroRanchTechLine();
						UniTask val2 = _003Ccomponent_003E5__2.CreateThenShowByActorAsync(prefab);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefresh_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_008d;
					}
					goto end_IL_000e;
					IL_008d:
					val.GetResult();
					_003Ccomponent_003E5__2.Refresh(obj._003C_003E4__this.Data.IsUnLock);
					if (obj._003C_003E4__this.LineComponentList.Count <= obj.i)
					{
						obj._003C_003E4__this.LineComponentList.Add(_003Ccomponent_003E5__2);
					}
					else
					{
						obj._003C_003E4__this.LineComponentList[obj.i] = _003Ccomponent_003E5__2;
					}
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003Ccomponent_003E5__2 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003Ccomponent_003E5__2 = null;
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

		public FloroRanchTechNodeItem _003C_003E4__this;

		public int i;

		public Func<AActor, UniTask> _003C_003E9__0;

		[AsyncStateMachine(typeof(_003C_003CRefresh_003Eb__0_003Ed))]
		internal UniTask _003CRefresh_003Eb__0(AActor prefab)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRefresh_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj.prefab = prefab;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRefresh_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	public FloroRanchTechnologyData? Data;

	public UUIItem? PreItem;

	private List<FloroRanchTechLine> LineComponentList = new List<FloroRanchTechLine>();

	public UUIItem? GridPanelItem;

	public Action<FloroRanchTechNodeItem> OnClickCallback = (FloroRanchTechNodeItem floroRanchTechNodeItem) =>
	{
	};

	public FloroRanchTechNodeItem(UUIItem parent, FloroRanchTechnologyData data, UUIItem gridPanelItem)
	{
		Data = data;
		PreItem = parent;
		GridPanelItem = gridPanelItem;
	}

	protected override void OnRegisterComponent()
	{
		int num = 12;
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
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (10, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (11, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (10, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetExtendToggle(10).bLockStateOnSelect = true;
	}

	public void Refresh(FloroRanchTechnologyData? data = null)
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass9_0 CS_0024_003C_003E8__locals9 = new _003C_003Ec__DisplayClass9_0();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		Data = data ?? Data;
		FloroRanchActivityData activityData = FloroRanchModel.Instance.GetActivityData();
		int[] array = Data.PreNode ?? Array.Empty<int>();
		CS_0024_003C_003E8__locals9.i = 0;
		while (CS_0024_003C_003E8__locals9.i < array.Length)
		{
			int offset = activityData.GetFloroRanchTechnologyData(array[CS_0024_003C_003E8__locals9.i]).Row - Data.Row;
			UUIItem prePosItem = GetPrePosItem(offset);
			if (LineComponentList.Count <= CS_0024_003C_003E8__locals9.i || LineComponentList[CS_0024_003C_003E8__locals9.i] == null)
			{
				UniTaskExtensions.ContinueWith<AActor>(LguiUtil.Instance.LoadPrefabByResourceIdAsync("UiItem_PastureSkillLine", prePosItem, null, (EResourceLoadPriority)100), (Func<AActor, UniTask>)([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass9_0._003C_003CRefresh_003Eb__0_003Ed))] (AActor prefab) =>
				{
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					//IL_0039: Unknown result type (might be due to invalid IL or missing references)
					_003C_003Ec__DisplayClass9_0._003C_003CRefresh_003Eb__0_003Ed obj = default;
					obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
					obj._003C_003E4__this = CS_0024_003C_003E8__locals9;
					obj.prefab = prefab;
					obj._003C_003E1__state = -1;
					obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass9_0._003C_003CRefresh_003Eb__0_003Ed>(ref obj);
					return obj._003C_003Et__builder.Task;
				}));
			}
			else
			{
				LineComponentList[CS_0024_003C_003E8__locals9.i].Refresh(Data.IsUnLock);
			}
			CS_0024_003C_003E8__locals9.i++;
		}
		bool flag = activityData.GetTechnologyCoinNum() >= Data.Cost;
		bool flag2 = activityData.IsPreNodeAllUnlock(Data);
		SetSpriteByPath(Data.Icon, GetSprite(8), setSize: false);
		SetSpriteByPath(Data.Icon, GetSprite(11), setSize: false);
		((UUIItem)GetSprite(11)).SetUIActive(!Data.IsUnLock);
		((UUIItem)GetSprite(8)).SetUIActive(Data.IsUnLock);
		((UUIItem)GetSprite(6)).SetUIActive(!Data.IsUnLock);
		((UUIItem)GetSprite(7)).SetUIActive(Data.IsUnLock);
		((UUIItem)GetSprite(9)).SetUIActive(!Data.IsUnLock & flag & flag2);
		if (activityData.GetNextCanUnlockTechId() == Data.Id && UiManager.Instance.GetViewByName(EUiViewName.FloroRanchTechnologyView) is FloroRanchTechnologyView floroRanchTechnologyView && (floroRanchTechnologyView.IsShowOrShowing || floroRanchTechnologyView.IsStartOrStarting))
		{
			floroRanchTechnologyView.TrySelectTechNode(this);
		}
	}

	public UUIItem GetPrePosItem(int offset)
	{
		if (offset > 0)
		{
			return GetItem(2);
		}
		if (offset < 0)
		{
			return GetItem(0);
		}
		return GetItem(1);
	}

	private void OnToggleClick(EToggleState _)
	{
		OnClickCallback?.Invoke(this);
	}

	public void SetToggleState(EToggleState state)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(10).SetToggleState(state, false, false, false);
	}
}
