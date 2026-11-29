using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RoadBook;

public class RoadBookPhantomTaskView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoadBookPhantomTaskView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoadBookPhantomTaskView CS_0024_003C_003E8__locals13 = _003C_003E4__this;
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
						goto IL_015c;
					}
					CS_0024_003C_003E8__locals13.ActivityBaseData = CS_0024_003C_003E8__locals13.OpenParam as ActivityRoadBookData;
					CS_0024_003C_003E8__locals13.AreaLayoutList = new GenericScrollViewNew<PhantomCardItem, int>(CS_0024_003C_003E8__locals13.GetScrollViewWithScrollbar(2), CS_0024_003C_003E8__locals13.OnCreateItem);
					List<UniTask> list = new List<UniTask>();
					CS_0024_003C_003E8__locals13.CaptionComponent = new PopupCaptionItem();
					CS_0024_003C_003E8__locals13.CaptionComponent.SetHelpCallBack(CS_0024_003C_003E8__locals13.OnClickHelpBtn);
					list.Add(CS_0024_003C_003E8__locals13.CaptionComponent.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals13.GetItem(0)).GetOwner()));
					CS_0024_003C_003E8__locals13.CaptionComponent.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals13.CloseMe();
					});
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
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
				val2 = CS_0024_003C_003E8__locals13.Refresh();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
					return;
				}
				goto IL_015c;
				IL_015c:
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
	private struct _003CRefresh_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoadBookPhantomTaskView _003C_003E4__this;

		private List<int> _003CphantomIdList_003E5__2;

		private int _003CselectId_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoadBookPhantomTaskView roadBookPhantomTaskView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					Dictionary<int, bool> phantomDataMap = roadBookPhantomTaskView.ActivityBaseData.PhantomDataMap;
					_003CphantomIdList_003E5__2 = new List<int>();
					int num2 = 0;
					int num3 = 0;
					_003CselectId_003E5__3 = -1;
					Dictionary<int, bool>.Enumerator enumerator = phantomDataMap.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<int, bool> current = enumerator.Current;
							int key = current.Key;
							bool value = current.Value;
							_003CphantomIdList_003E5__2.Add(key);
							RoadBookPhantomGain value2 = ActivityRoadBookConfig.Instance.GetPhantomConfig(key).Value;
							int count = RewardConfig.Instance.GetDropPackagePreviewItemList(value2.UnLockReward)[0].Count;
							if (value)
							{
								if (_003CselectId_003E5__3 == -1 && roadBookPhantomTaskView.ActivityBaseData.GetPhantomNewUnlockState(key))
								{
									_003CselectId_003E5__3 = key;
								}
								num2 += count;
							}
							num3 += count;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					LguiUtil.Instance.SetLocalTextNew(roadBookPhantomTaskView.GetText(1), "RoadBookPhantomGain_Progress", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num2, num3 }));
					_003CphantomIdList_003E5__2.Sort((int a, int b) => a - b);
					UniTask val = roadBookPhantomTaskView.AreaLayoutList.RefreshByDataAsync(_003CphantomIdList_003E5__2);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefresh_003Ed__9>(ref val2, ref this);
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
				roadBookPhantomTaskView.AreaLayoutList.GetGenericLayout().PlayGridAnim();
				int num4 = _003CphantomIdList_003E5__2.IndexOf(_003CselectId_003E5__3);
				if (num4 != -1)
				{
					roadBookPhantomTaskView.ScrollToCenter(num4);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CphantomIdList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CphantomIdList_003E5__2 = null;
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

	private PopupCaptionItem? CaptionComponent;

	private ActivityRoadBookData ActivityBaseData;

	protected LevelSequencePlayer? LevelSequencePlayer;

	private GenericScrollViewNew<PhantomCardItem, int> AreaLayoutList;

	public RoadBookPhantomTaskView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIScrollViewWithScrollbarComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>();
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

	protected override void OnBeforeShow()
	{
		foreach (KeyValuePair<int, bool> item in ActivityBaseData.PhantomDataMap)
		{
			int key = item.Key;
			if (item.Value)
			{
				int id = key - 6000000;
				ActivityBaseData.SaveFirstCheckRedDotState(ERoadBookSaveFlag.PhantomCollectNewUnlock, id);
			}
		}
	}

	private PhantomCardItem OnCreateItem()
	{
		return new PhantomCardItem(ActivityBaseData);
	}

	[AsyncStateMachine(typeof(_003CRefresh_003Ed__9))]
	protected UniTask Refresh()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefresh_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefresh_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickHelpBtn()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		HelpController instance = HelpController.Instance;
		Activity value = ActivityBaseData.LocalConfig.Value;
		instance.OpenHelpById(value.HelpId);
	}

	private void ScrollToCenter(int index)
	{
		UUIItem item = AreaLayoutList.GetItemByIndex(Math.Max(index, 0));
		if (item == null)
		{
			return;
		}
		TTimerAction val2 = default;
		AreaLayoutList.BindLateUpdate((float delta) =>
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			TimerSystemInstance gameplayTimeInstance = TimerSystem.GameplayTimeInstance;
			TTimerAction val = val2;
			if (val == null)
			{
				val2 = (float _) =>
				{
					//IL_0057: Unknown result type (might be due to invalid IL or missing references)
					//IL_005c: Unknown result type (might be due to invalid IL or missing references)
					//IL_0065: Unknown result type (might be due to invalid IL or missing references)
					//IL_006a: Unknown result type (might be due to invalid IL or missing references)
					//IL_006e: Unknown result type (might be due to invalid IL or missing references)
					//IL_0073: Unknown result type (might be due to invalid IL or missing references)
					UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(2);
					int num = (int)Math.Floor(AreaLayoutList.ScrollWidth / item.Width / 2f);
					UUIItem itemByIndex = AreaLayoutList.GetItemByIndex(Math.Max(index - num, 0));
					FVector relativeLocation = ((USceneComponent)((UUIScrollViewComponent)scrollViewWithScrollbar).ContentUIItem.Get()).RelativeLocation;
					FVector2D val4 = new FVector2D(ref relativeLocation);
					scrollViewWithScrollbar.ScrollToLeft(ref val4, itemByIndex, false);
				};
				TTimerAction val3 = val2;
				val2 = val2;
				val = val3;
			}
			gameplayTimeInstance.Next(val, (Stat)null, (string)null);
			AreaLayoutList.UnBindLateUpdate();
		});
	}
}
