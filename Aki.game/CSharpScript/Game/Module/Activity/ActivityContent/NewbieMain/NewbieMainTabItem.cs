using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.NewbieMain;

public class NewbieMainTabItem : GridProxyAbstract<NewbieMainTabItemData>
{
	private class EComponents
	{
		public const int ItemButton = 0;

		public const int TypeIconSprite = 1;

		public const int TitleText = 2;

		public const int TotalProgressText = 3;

		public const int NewTagItem = 4;

		public const int TagText = 5;

		public const int TaskTexture = 6;

		public const int TaskLockItem = 7;

		public const int ProcessingItem = 8;

		public const int ProcessingTitleText = 9;

		public const int ProcessingCountText = 10;

		public const int WaitingItem = 11;

		public const int WaitingText = 12;

		public const int FinishedItem = 13;

		public const int LockItem = 14;

		public const int BgTexture = 15;

		public const int BgTextureTransition = 16;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass7_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRefreshBgTexture_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass7_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0055: Unknown result type (might be due to invalid IL or missing references)
				//IL_005a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0061: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0025: Unknown result type (might be due to invalid IL or missing references)
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass7_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.RefreshBgTextureTransition(obj.resourceList);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefreshBgTexture_003Eb__0_003Ed>(ref val2, ref this);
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

		public NewbieMainTabItem _003C_003E4__this;

		public IReadOnlyList<string> resourceList;

		[AsyncStateMachine(typeof(_003C_003CRefreshBgTexture_003Eb__0_003Ed))]
		internal UniTask _003CRefreshBgTexture_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRefreshBgTexture_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRefreshBgTexture_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshBgTextureTransition_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NewbieMainTabItem _003C_003E4__this;

		public IReadOnlyList<string> resourceList;

		private UUITextureTransitionComponent _003CbgTransition_003E5__2;

		private string _003CpathHold_003E5__3;

		private string _003CpathPress_003E5__4;

		private string _003CpathDisable_003E5__5;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_0238: Unknown result type (might be due to invalid IL or missing references)
			//IL_023f: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			NewbieMainTabItem newbieMainTabItem = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					_003CbgTransition_003E5__2 = newbieMainTabItem.GetUiTextureTransitionComponent(16);
					if (_003CbgTransition_003E5__2 != null)
					{
						string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceList[0]);
						_003CpathHold_003E5__3 = UiResourceConfig.Instance.GetResourcePath(resourceList[1]);
						_003CpathPress_003E5__4 = UiResourceConfig.Instance.GetResourcePath(resourceList[2]);
						_003CpathDisable_003E5__5 = UiResourceConfig.Instance.GetResourcePath(resourceList[3]);
						val2 = newbieMainTabItem.SetTextureTransitionByPath(resourcePath, _003CbgTransition_003E5__2, (EUISelectableSelectionState)0);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshBgTextureTransition_003Ed__8>(ref val, ref this);
							return;
						}
						goto IL_010a;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010a;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0176;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01e2;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01e2:
					val.GetResult();
					val2 = newbieMainTabItem.SetTextureTransitionByPath(_003CpathDisable_003E5__5, _003CbgTransition_003E5__2, (EUISelectableSelectionState)3);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshBgTextureTransition_003Ed__8>(ref val, ref this);
						return;
					}
					break;
					IL_0176:
					val.GetResult();
					val2 = newbieMainTabItem.SetTextureTransitionByPath(_003CpathPress_003E5__4, _003CbgTransition_003E5__2, (EUISelectableSelectionState)2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshBgTextureTransition_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_01e2;
					IL_010a:
					val.GetResult();
					val2 = newbieMainTabItem.SetTextureTransitionByPath(_003CpathHold_003E5__3, _003CbgTransition_003E5__2, (EUISelectableSelectionState)1);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshBgTextureTransition_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_0176;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CbgTransition_003E5__2 = null;
				_003CpathHold_003E5__3 = null;
				_003CpathPress_003E5__4 = null;
				_003CpathDisable_003E5__5 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CbgTransition_003E5__2 = null;
			_003CpathHold_003E5__3 = null;
			_003CpathPress_003E5__4 = null;
			_003CpathDisable_003E5__5 = null;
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

	private NewbieMainTabItemData? TabItemData;

	public Action<NewbieMainTabItemData>? OnClickTab;

	protected override void OnRegisterComponent()
	{
		int num = 17;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUITexture));
		num2++;
		span[num2] = (16, typeof(UUITextureTransitionComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickTabInternal));
		BtnBindInfo = list2;
	}

	public override void Refresh(NewbieMainTabItemData data, bool isSelected, int gridIndex)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		TabItemData = data;
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(data.IsNew);
		}
		RefreshProgressText(data);
		RefreshTexture(data);
		RefreshBgTexture(data);
		RefreshStateDisplay(data.State);
		RefreshWaitingTitleText(data);
		RefreshProcessingTitleText(data);
		UUIText text = GetText(2);
		LguiUtil.Instance.SetLocalTextNew(text, data.TabConfig.TitleText);
		bool flag = data.TabConfig.Type == 1;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag, ref val);
		SetSpriteByPath(data.TabConfig.TitleIcon, GetSprite(1), setSize: false);
		RefreshProcessingCountText(data);
	}

	private void RefreshProgressText(NewbieMainTabItemData data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		NewbieMainActTab tabConfig = data.TabConfig;
		int completedTaskCount = data.TabData.GetCompletedTaskCount();
		int tabTasksCount = NewbieMainModel.Instance.GetTabTasksCount(tabConfig.Id);
		string textStringId = ((tabConfig.Type == 1) ? "NewPlayer_TaskAwards_010" : "NewPlayer_TaskAwards_019");
		LguiUtil.Instance.SetLocalTextNew(GetText(3), textStringId, new _003C_003Ez__ReadOnlyArray<object>(new object[2] { completedTaskCount, tabTasksCount }));
	}

	private void RefreshTexture(NewbieMainTabItemData data)
	{
		string path = ((PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male) ? data.TabConfig.MaleTaskTexture : data.TabConfig.FemaleTaskTexture);
		SetTextureByPath(path, GetTexture(6));
	}

	private void RefreshBgTexture(NewbieMainTabItemData data)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass7_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass7_0();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		if (NewbieMainDefine.NewbieMainBgTextureResourceMap.TryGetValue((ENewbieMainTabType)data.TabConfig.Type, out CS_0024_003C_003E8__locals4.resourceList))
		{
			UUITexture texture = GetTexture(15);
			if (texture != null)
			{
				string resourcePath = UiResourceConfig.Instance.GetResourcePath(CS_0024_003C_003E8__locals4.resourceList[0]);
				SetTextureByPath(resourcePath, texture);
			}
			UiAsyncTask task = new UiAsyncTask("RefreshBgTextureTransition", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass7_0._003C_003CRefreshBgTexture_003Eb__0_003Ed))] () =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass7_0._003C_003CRefreshBgTexture_003Eb__0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = CS_0024_003C_003E8__locals4;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass7_0._003C_003CRefreshBgTexture_003Eb__0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			});
			UniTaskExtensions.Forget(RunAsyncTask(task));
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshBgTextureTransition_003Ed__8))]
	private UniTask RefreshBgTextureTransition(IReadOnlyList<string> resourceList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshBgTextureTransition_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.resourceList = resourceList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshBgTextureTransition_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshStateDisplay(ENewbieMainTabState state)
	{
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(state == ENewbieMainTabState.Completed);
		}
		UUIItem? item2 = GetItem(13);
		if (item2 != null)
		{
			item2.SetUIActive(state == ENewbieMainTabState.Finished);
		}
		UUIItem? item3 = GetItem(8);
		if (item3 != null)
		{
			item3.SetUIActive(state == ENewbieMainTabState.InProgress);
		}
		UUIItem? item4 = GetItem(14);
		if (item4 != null)
		{
			item4.SetUIActive(state == ENewbieMainTabState.Lock);
		}
		UUIItem? item5 = GetItem(7);
		if (item5 != null)
		{
			item5.SetUIActive(state == ENewbieMainTabState.Lock);
		}
	}

	private void RefreshProcessingTitleText(NewbieMainTabItemData data)
	{
		if (data.State == ENewbieMainTabState.InProgress)
		{
			UUIText text = GetText(9);
			if (data.TabConfig.Type == 1)
			{
				LguiUtil.Instance.SetLocalTextNew(text, "NewPlayer_TaskAwards_001");
			}
			else if (data.TabConfig.Type == 2)
			{
				LguiUtil.Instance.SetLocalTextNew(text, "NewPlayer_TaskAwards_008");
			}
		}
	}

	private void RefreshWaitingTitleText(NewbieMainTabItemData data)
	{
		if (data.State == ENewbieMainTabState.Completed)
		{
			UUIText text = GetText(12);
			if (data.TabConfig.Type == 2)
			{
				LguiUtil.Instance.SetLocalTextNew(text, "NewPlayer_TaskAwards_014");
			}
			else if (data.TabConfig.Type == 1)
			{
				LguiUtil.Instance.SetLocalTextNew(text, "NewPlayer_TaskAwards_007");
			}
		}
	}

	private void RefreshProcessingCountText(NewbieMainTabItemData data)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (data.State == ENewbieMainTabState.InProgress)
		{
			NewbieMainActTab tabConfig = data.TabConfig;
			if (tabConfig.Type == 1)
			{
				RefreshMainProcessingText(data);
			}
			else if (tabConfig.Type == 2)
			{
				int acceptedTaskCount = NewbieMainModel.Instance.GetAcceptedTaskCount(tabConfig.Id, data.TabData);
				LguiUtil.Instance.SetLocalTextNew(GetText(10), "NewPlayer_TaskAwards_009", new _003C_003Ez__ReadOnlySingleElementList<object>(acceptedTaskCount));
			}
		}
	}

	private void RefreshMainProcessingText(NewbieMainTabItemData data)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(10);
		ref Nullable progressingTask = ref data.ProgressingTask;
		int? num;
		NewbieMainActTask val;
		if (!progressingTask.HasValue)
		{
			num = null;
		}
		else
		{
			val = progressingTask.GetValueOrDefault();
			num = val.QuestType;
		}
		int? num2 = num;
		if (num2 == 2)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "NewPlayer_TaskAwards_017");
		}
		else if (num2 == 3)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "NewPlayer_TaskAwards_018");
		}
		else if (num2 == 4)
		{
			LguiUtil instance = LguiUtil.Instance;
			val = data.ProgressingTask.Value;
			instance.SetLocalTextNew(text, "NewPlayer_TaskAwards_002", new _003C_003Ez__ReadOnlySingleElementList<object>(val.Act));
		}
	}

	private void OnClickTabInternal()
	{
		if (TabItemData != null)
		{
			OnClickTab?.Invoke(TabItemData);
		}
	}
}
