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

public class RacingBetsBulletScreenPanel : UiPanelBase
{
	private enum EComponent
	{
		BulletContent
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetBulletScreenItemAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<RacingBetsBulletScreenItem> _003C_003Et__builder;

		public RacingBetsBulletScreenPanel _003C_003E4__this;

		private RacingBetsBulletScreenItem _003CbulletItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsBulletScreenPanel racingBetsBulletScreenPanel = _003C_003E4__this;
			RacingBetsBulletScreenItem result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e4;
				}
				if (racingBetsBulletScreenPanel.BulletScreenItemPool.Count > 0)
				{
					RacingBetsBulletScreenItem racingBetsBulletScreenItem = racingBetsBulletScreenPanel.BulletScreenItemPool[racingBetsBulletScreenPanel.BulletScreenItemPool.Count - 1];
					racingBetsBulletScreenPanel.BulletScreenItemPool.RemoveAt(racingBetsBulletScreenPanel.BulletScreenItemPool.Count - 1);
					result = racingBetsBulletScreenItem;
				}
				else
				{
					UUIItem? val2 = racingBetsBulletScreenPanel.CreateBulletActor();
					AActor val3 = ((val2 != null) ? ((UActorComponent)val2).GetOwner() : null);
					if (val3 != null)
					{
						_003CbulletItem_003E5__2 = new RacingBetsBulletScreenItem();
						UniTask val4 = _003CbulletItem_003E5__2.CreateThenShowByActorAsync(val3);
						val = val4.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGetBulletScreenItemAsync_003Ed__29>(ref val, ref this);
							return;
						}
						goto IL_00e4;
					}
					result = new RacingBetsBulletScreenItem();
				}
				goto end_IL_000e;
				IL_00e4:
				val.GetResult();
				result = _003CbulletItem_003E5__2;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CbulletItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CbulletItem_003E5__2 = null;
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
	private struct _003CShowBulletScreenAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsBulletScreenPanel _003C_003E4__this;

		private int _003CbulletScreenId_003E5__2;

		private bool _003CisSelf_003E5__3;

		private Awaiter<RacingBetsBulletScreenItem> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsBulletScreenPanel racingBetsBulletScreenPanel = _003C_003E4__this;
			try
			{
				Awaiter<RacingBetsBulletScreenItem> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ee;
				}
				if (racingBetsBulletScreenPanel.BulletScreenIdList.Count > 0 || racingBetsBulletScreenPanel.SelfBulletScreenIdList.Count > 0)
				{
					_003CbulletScreenId_003E5__2 = 0;
					_003CisSelf_003E5__3 = false;
					if (racingBetsBulletScreenPanel.SelfBulletScreenIdList.Count > 0)
					{
						_003CbulletScreenId_003E5__2 = racingBetsBulletScreenPanel.SelfBulletScreenIdList[0];
						racingBetsBulletScreenPanel.SelfBulletScreenIdList.RemoveAt(0);
						_003CisSelf_003E5__3 = true;
					}
					else
					{
						_003CbulletScreenId_003E5__2 = racingBetsBulletScreenPanel.BulletScreenIdList[0];
						racingBetsBulletScreenPanel.BulletScreenIdList.RemoveAt(0);
					}
					val = racingBetsBulletScreenPanel.GetBulletScreenItemAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<RacingBetsBulletScreenItem>, _003CShowBulletScreenAsync_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_00ee;
				}
				goto end_IL_000e;
				IL_00ee:
				RacingBetsBulletScreenItem result = val.GetResult();
				result.RefreshUi(_003CbulletScreenId_003E5__2, _003CisSelf_003E5__3);
				racingBetsBulletScreenPanel.InitBulletScreenBornPosition(_003CbulletScreenId_003E5__2, result);
				result.GetRootItem().SetUIActive(true);
				racingBetsBulletScreenPanel.BulletScreenItemList.Add(result);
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

	private float ViewportHeight;

	private float ViewportWidth;

	private readonly float BulletScreenItemHeight = 80f;

	private readonly float BulletScreenInternal = 200f;

	private readonly float BulletScreenSpeed = 0.2f;

	private readonly int MaxRandomTime = 5;

	private float BulletScreenCurInternal;

	private TimerHandle? TimerHandle;

	private readonly Dictionary<int, RacingBetsBulletScreenItem> BulletTrackMap = new Dictionary<int, RacingBetsBulletScreenItem>();

	private int BulletTrackCount;

	private readonly HashSet<RacingBetsBulletScreenItem> BulletScreenItemList = new HashSet<RacingBetsBulletScreenItem>();

	private readonly List<RacingBetsBulletScreenItem> BulletScreenItemPool = new List<RacingBetsBulletScreenItem>();

	private List<int> BulletScreenIdList = new List<int>();

	private readonly List<int> SelfBulletScreenIdList = new List<int>();

	private readonly List<RacingBetsBulletScreenItem> PendingRemoveList = new List<RacingBetsBulletScreenItem>();

	private AUIBaseActor? TemplateGridActor;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIItem)) };
	}

	protected override void OnStart()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		TimerHandle = TimerSystem.FlowTimeInstance.Forever((TTimerAction)OnTick, 20f, 1f, (Stat)null, (string)null, false);
		UUIItem? rootItem = GetRootItem();
		object obj;
		if (rootItem == null)
		{
			obj = null;
		}
		else
		{
			UUIItem attachUIChild = rootItem.GetAttachUIChild(0);
			obj = ((attachUIChild != null) ? ((UActorComponent)attachUIChild).GetOwner() : null);
		}
		TemplateGridActor = (AUIBaseActor?)((obj is AUIBaseActor) ? obj : null);
		if (TemplateGridActor != null)
		{
			UUIItem item = GetItem(0);
			if (item != null)
			{
				ViewportHeight = item.GetHeight();
				ViewportWidth = item.GetWidth();
			}
			BulletTrackCount = (int)Math.Floor(ViewportHeight / BulletScreenItemHeight);
			UUIItem uIItem = TemplateGridActor.GetUIItem();
			if (uIItem != null)
			{
				uIItem.SetUIActive(false);
			}
		}
	}

	private void OnTick(float delta)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		MoveBulletScreen(delta);
		BulletScreenCurInternal += delta;
		if (!(BulletScreenCurInternal < BulletScreenInternal) && CheckCanPushBulletScreen())
		{
			BulletScreenCurInternal %= BulletScreenInternal;
			UniTaskExtensions.Forget(ShowBulletScreenAsync());
		}
	}

	private void MoveBulletScreen(float delta)
	{
		float num = delta * BulletScreenSpeed;
		foreach (RacingBetsBulletScreenItem bulletScreenItem in BulletScreenItemList)
		{
			UUIItem? rootItem = bulletScreenItem.GetRootItem();
			float num2 = rootItem.GetAnchorOffsetX() - num;
			rootItem.SetAnchorOffsetX(num2);
			float num3 = 0f - bulletScreenItem.GetBulletScreenItemWidth();
			if (num2 < num3)
			{
				PendingRemoveList.Add(bulletScreenItem);
			}
		}
		if (PendingRemoveList.Count <= 0)
		{
			return;
		}
		foreach (RacingBetsBulletScreenItem pendingRemove in PendingRemoveList)
		{
			RemoveBulletScreen(pendingRemove);
		}
		PendingRemoveList.Clear();
	}

	[AsyncStateMachine(typeof(_003CShowBulletScreenAsync_003Ed__21))]
	private UniTask ShowBulletScreenAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CShowBulletScreenAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowBulletScreenAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RemoveBulletScreen(RacingBetsBulletScreenItem bulletScreenItem)
	{
		BulletScreenItemList.Remove(bulletScreenItem);
		bulletScreenItem.GetRootItem().SetUIActive(false);
		BulletScreenItemPool.Add(bulletScreenItem);
		foreach (int occupiedTrack in bulletScreenItem.OccupiedTracks)
		{
			BulletTrackMap.Remove(occupiedTrack);
		}
		bulletScreenItem.OccupiedTracks.Clear();
	}

	private void InitBulletScreenBornPosition(int bulletScreenId, RacingBetsBulletScreenItem bulletScreenItem)
	{
		int bulletScreenTrackCount = GetBulletScreenTrackCount(bulletScreenId);
		int randomTrack = GetRandomTrack(bulletScreenTrackCount);
		float num = BulletScreenItemHeight * (float)bulletScreenTrackCount - bulletScreenItem.GetBulletScreenItemHeight();
		float num2 = 0f;
		num2 = ((!(num <= 0f)) ? ((float)(Random.Shared.NextDouble() * (double)num - (double)(num / 2f))) : 0f);
		UUIItem? rootItem = bulletScreenItem.GetRootItem();
		rootItem.SetAnchorOffsetX(ViewportWidth);
		rootItem.SetAnchorOffsetY((float)(-randomTrack) * BulletScreenItemHeight - num2);
		bulletScreenItem.OccupiedTracks.Clear();
		for (int i = 0; i < bulletScreenTrackCount; i++)
		{
			int num3 = randomTrack + i;
			BulletTrackMap[num3] = bulletScreenItem;
			bulletScreenItem.OccupiedTracks.Add(num3);
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (TimerHandle != null)
		{
			TimerSystem.FlowTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	private int GetRandomTrack(int trackCount)
	{
		int num = 0;
		while (num < MaxRandomTime)
		{
			num++;
			int num2 = Random.Shared.Next(BulletTrackCount + 1 - trackCount);
			if (CheckMultiTrackCanPushBulletScreen(num2, trackCount))
			{
				return num2;
			}
		}
		for (int i = 0; i < BulletTrackCount; i++)
		{
			if (CheckMultiTrackCanPushBulletScreen(i, trackCount))
			{
				return i;
			}
		}
		return 0;
	}

	private bool CheckCanPushBulletScreen()
	{
		int num = 0;
		if (SelfBulletScreenIdList.Count > 0)
		{
			num = SelfBulletScreenIdList[0];
		}
		else
		{
			if (BulletScreenIdList.Count <= 0)
			{
				return false;
			}
			num = BulletScreenIdList[0];
		}
		int bulletScreenTrackCount = GetBulletScreenTrackCount(num);
		for (int i = 0; i < BulletTrackCount; i++)
		{
			if (CheckMultiTrackCanPushBulletScreen(i, bulletScreenTrackCount))
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckMultiTrackCanPushBulletScreen(int track, int trackCount)
	{
		for (int i = 0; i < trackCount; i++)
		{
			if (!CheckTrackCanPushBulletScreen(track + i))
			{
				return false;
			}
		}
		return true;
	}

	private bool CheckTrackCanPushBulletScreen(int track)
	{
		if (!BulletTrackMap.TryGetValue(track, out RacingBetsBulletScreenItem value))
		{
			return true;
		}
		UUIItem rootItem = value.GetRootItem();
		if (rootItem == null)
		{
			return true;
		}
		return rootItem.GetAnchorOffsetX() + value.GetBulletScreenItemWidth() < ViewportWidth;
	}

	[AsyncStateMachine(typeof(_003CGetBulletScreenItemAsync_003Ed__29))]
	private UniTask<RacingBetsBulletScreenItem> GetBulletScreenItemAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGetBulletScreenItemAsync_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<RacingBetsBulletScreenItem>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetBulletScreenItemAsync_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private int GetBulletScreenTrackCount(int bulletScreenId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable racingBetsBulletScreen = RacingBetsConfig.Instance.GetRacingBetsBulletScreen(bulletScreenId);
		if (!racingBetsBulletScreen.HasValue)
		{
			return 1;
		}
		RacingBetsBulletScreen value = racingBetsBulletScreen.Value;
		if (value.Type == 1)
		{
			return 2;
		}
		return 1;
	}

	private UUIItem? CreateBulletActor()
	{
		if (TemplateGridActor == null)
		{
			return null;
		}
		return LguiUtil.Instance.CopyItem(TemplateGridActor.GetUIItem(), (USceneComponent?)(object)GetRootItem());
	}

	public void SetBulletScreenShowType(ERacingBetsBulletScreenShowType showType)
	{
		if (showType == ERacingBetsBulletScreenShowType.Full)
		{
			BulletTrackCount = (int)Math.Floor(ViewportHeight / BulletScreenItemHeight);
		}
		else
		{
			BulletTrackCount = (int)Math.Floor(ViewportHeight / BulletScreenItemHeight / 2f);
		}
	}

	public void PushBulletScreen(IReadOnlyList<int> bulletScreenIdList, bool isSelf)
	{
		if (isSelf)
		{
			SelfBulletScreenIdList.AddRange(bulletScreenIdList);
		}
		else
		{
			BulletScreenIdList = new List<int>(bulletScreenIdList);
		}
	}
}
