using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.ActivityCondition;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolMapItem : UiPanelBase
{
	private class EComponents
	{
		public const int TogMapItem = 0;

		public const int PnlHead01 = 1;

		public const int PnlHead02 = 2;

		public const int PnlCelebrate = 3;

		public const int PnlMapLocation = 4;

		public const int PnlInfo = 5;

		public const int PnlLock = 6;

		public const int TexIconLock = 7;

		public const int TxtContentLock = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolMapItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolMapItem solarSchoolMapItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					solarSchoolMapItem.HeadA = new SolarSchoolMapHeadItem();
					list.Add(solarSchoolMapItem.HeadA.CreateThenShowByActorAsync(((UActorComponent)solarSchoolMapItem.GetItem(1)).GetOwner()));
					solarSchoolMapItem.HeadB = new SolarSchoolMapHeadItem();
					list.Add(solarSchoolMapItem.HeadB.CreateThenShowByActorAsync(((UActorComponent)solarSchoolMapItem.GetItem(2)).GetOwner()));
					solarSchoolMapItem.LocationItem = new SolarSchoolMapLocationItem();
					list.Add(solarSchoolMapItem.LocationItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolMapItem.GetItem(4)).GetOwner()));
					solarSchoolMapItem.CelebrateItem = new SolarSchoolMapCelebrateItem();
					list.Add(solarSchoolMapItem.CelebrateItem.CreateByActorAsync(((UActorComponent)solarSchoolMapItem.GetItem(3)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayAnimationAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public SolarSchoolMapItem _003C_003E4__this;

		public string animationName;

		public bool blockClick;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolMapItem solarSchoolMapItem = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0097;
				}
				if (solarSchoolMapItem.SequencePlayer != null)
				{
					UniTask val2 = solarSchoolMapItem.SequencePlayer.PlaySequenceAsync(animationName, new CustomPromise<bool>(), blockClick);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAnimationAsync_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_0097;
				}
				result = false;
				goto end_IL_000e;
				IL_0097:
				val.GetResult();
				result = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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
	private struct _003CPlayUnlockAnimationAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public SolarSchoolMapItem _003C_003E4__this;

		public int locationId;

		public string animationName;

		public bool blockClick;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolMapItem solarSchoolMapItem = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b1;
				}
				if (solarSchoolMapItem.PendingUnlockLocationId == locationId && solarSchoolMapItem.LocationId == locationId)
				{
					solarSchoolMapItem.PendingUnlockLocationId = 0;
					solarSchoolMapItem.PendingUnlockAnimationName = string.Empty;
					solarSchoolMapItem.SetEnable(enable: true);
					val = solarSchoolMapItem.PlayAnimationAsync(animationName, blockClick).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayUnlockAnimationAsync_003Ed__26>(ref val, ref this);
						return;
					}
					goto IL_00b1;
				}
				result = false;
				goto end_IL_000e;
				IL_00b1:
				result = val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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

	private int LocationId;

	private bool IsEnable = true;

	private bool HasLockIcon;

	private SolarSchoolMapHeadItem? HeadA;

	private SolarSchoolMapHeadItem? HeadB;

	private SolarSchoolMapLocationItem? LocationItem;

	private SolarSchoolMapCelebrateItem? CelebrateItem;

	private LevelSequencePlayer? SequencePlayer;

	private bool HasUnviewedSpecialBehavior;

	private int PendingUnlockLocationId;

	private string PendingUnlockAnimationName = string.Empty;

	public Action<int>? ClickCallback;

	public Action? PointerDownCallback;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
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
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnMapItemStateChanged));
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

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(RootItem);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.CanExecuteChange.Bind((Func<bool>)(() => IsEnable));
		}
		if (extendToggle != null)
		{
			extendToggle.OnPointDownCallBack.Bind((Action<EToggleState>)OnMapItemPointerDown);
		}
		if (extendToggle != null)
		{
			extendToggle.OnUndeterminedClicked.Add((Action)OnMapItemUndeterminedClicked);
		}
	}

	protected override void OnBeforeDestroy()
	{
	}

	public void RefreshByLocation(SolarSchoolLocation loc, bool enable)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		SolarSchoolSpecialBehaviorCenter instance2 = SolarSchoolSpecialBehaviorCenter.Instance;
		LocationId = loc.Id;
		bool flag = PendingUnlockLocationId == loc.Id;
		RefreshLockHint(loc);
		SetEnable(enable);
		LocationItem?.SetLocationName(loc.Name, loc.Id);
		LocationItem?.SetLocationIcon(loc.MapIcon);
		LocationItem?.SetRedDotActive(instance.HasLocationNormalRedPoint(LocationId), instance.HasLocationAffinityRedPoint(LocationId));
		SolarSchoolLocationRole locationRole = instance.MapData.GetLocationRole(loc.Id);
		bool showAcceptEntry = instance2.ShowAcceptEntry(locationRole.RoleId);
		HasUnviewedSpecialBehavior = instance2.HasUnviewedSpecialBehavior(locationRole.RoleId);
		HeadA?.RefreshByRole(locationRole.RoleId);
		HeadA?.RefreshSpecialBehaviorState(showAcceptEntry, HasUnviewedSpecialBehavior);
		HeadB?.RefreshByRole(0);
		RefreshCelebrate(loc.FestivalName);
		if (flag)
		{
			SetAnimationFirstFrame(PendingUnlockAnimationName);
			SetEnable(enable: false);
		}
	}

	private void RefreshLockHint(SolarSchoolLocation location)
	{
		if (HasLockIcon = !string.IsNullOrEmpty(location.LockIcon))
		{
			SetTextureByPath(location.LockIcon, GetTexture(7));
			UUIText text = GetText(8);
			LguiUtil.Instance.SetLocalTextNew(text, "SolarSchool_LocationUnlockCondition", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { location.LockIcon, location.LockParam }));
		}
	}

	private void RefreshCelebrate(string? festivalName)
	{
		if (!string.IsNullOrEmpty(festivalName))
		{
			CelebrateItem?.SetFestivalText(festivalName);
			CelebrateItem?.PlayShow();
		}
		else
		{
			CelebrateItem?.SetUiActive(visibility: false);
		}
	}

	public UUIItem? GetRedDotItem()
	{
		return LocationItem?.GetRedDotItem();
	}

	public UUIItem? GetGuideLocationItem()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle == null)
		{
			return null;
		}
		return ((ULGUIBehaviour)extendToggle).GetRootComponent();
	}

	public bool PlayAnimation(string animationName)
	{
		SequencePlayer?.PlayOrReplaySequenceByName(animationName);
		return true;
	}

	[AsyncStateMachine(typeof(_003CPlayAnimationAsync_003Ed__24))]
	public UniTask<bool> PlayAnimationAsync(string animationName, bool blockClick = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayAnimationAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.animationName = animationName;
		obj.blockClick = blockClick;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayAnimationAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool PrepareUnlockAnimation(int locationId, string animationName)
	{
		bool isEnable = IsEnable;
		PendingUnlockLocationId = locationId;
		PendingUnlockAnimationName = animationName;
		if (SetAnimationFirstFrame(animationName))
		{
			SetEnable(enable: false);
			return true;
		}
		PendingUnlockLocationId = 0;
		PendingUnlockAnimationName = string.Empty;
		SetEnable(isEnable);
		return false;
	}

	[AsyncStateMachine(typeof(_003CPlayUnlockAnimationAsync_003Ed__26))]
	public UniTask<bool> PlayUnlockAnimationAsync(int locationId, string animationName, bool blockClick)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayUnlockAnimationAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.locationId = locationId;
		obj.animationName = animationName;
		obj.blockClick = blockClick;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayUnlockAnimationAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool SetAnimationFirstFrame(string animationName)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			FFrameTime val = new FFrameTime();
			rootActor.SequenceJumpToSecondByKey(animationName, ref val);
		}
		return true;
	}

	public void SetSelected(bool selected)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(selected ? 1 : 0), false, false, false);
		}
	}

	public void SetEnable(bool enable)
	{
		IsEnable = enable;
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)((!IsEnable) ? 2 : 0), false, false, false);
		}
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(IsEnable);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(!IsEnable && HasLockIcon);
		}
	}

	private void OnMapItemStateChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1 && LocationId != 0 && IsEnable)
		{
			ClickCallback?.Invoke(LocationId);
			SetSelected(selected: false);
		}
	}

	private void OnMapItemPointerDown(EToggleState _)
	{
		PointerDownCallback?.Invoke();
	}

	private void OnMapItemUndeterminedClicked()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		Nullable location = SolarSchoolConfig.Instance.GetLocation(LocationId);
		if (!location.HasValue)
		{
			return;
		}
		SolarSchoolLocation value = location.Value;
		int conditionGroupId = value.ConditionGroupId;
		if (conditionGroupId != 0)
		{
			Nullable conditionGroupConfig = ActivityConditionConfig.Instance.GetConditionGroupConfig(conditionGroupId);
			ActivityConditionGroup value2 = conditionGroupConfig.Value;
			if (!StringUtils.IsEmpty(value2.HintText))
			{
				ScrollingTipsController instance = ScrollingTipsController.Instance;
				value2 = conditionGroupConfig.Value;
				instance.ShowTipsByTextId(value2.HintText);
			}
		}
	}
}
