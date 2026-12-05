using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlAdventureLevelBgItem : UiPanelBase
{
	private enum EBgItemComponent
	{
		SprLevelNum,
		TexRoleL,
		TexRoleR,
		RoleSpineLeft,
		RoleSpineRight
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass29_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRefreshSpine_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass29_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_007f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0084: Unknown result type (might be due to invalid IL or missing references)
				//IL_008b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0047: Unknown result type (might be due to invalid IL or missing references)
				//IL_004c: Unknown result type (might be due to invalid IL or missing references)
				//IL_004f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0054: Unknown result type (might be due to invalid IL or missing references)
				//IL_0068: Unknown result type (might be due to invalid IL or missing references)
				//IL_0069: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass29_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.RefreshSpineAsync(obj.leftAtlasPath, obj.leftSkeletonPath, obj.leftAnim, obj.leftLoopAnim, obj.rightAtlasPath, obj.rightSkeletonPath, obj.rightAnim, obj.rightLoopAnim);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefreshSpine_003Eb__0_003Ed>(ref val2, ref this);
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

		public DangoBrawlAdventureLevelBgItem _003C_003E4__this;

		public string leftAtlasPath;

		public string leftSkeletonPath;

		public string leftAnim;

		public string leftLoopAnim;

		public string rightAtlasPath;

		public string rightSkeletonPath;

		public string rightAnim;

		public string rightLoopAnim;

		[AsyncStateMachine(typeof(_003C_003CRefreshSpine_003Eb__0_003Ed))]
		internal UniTask _003CRefreshSpine_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRefreshSpine_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRefreshSpine_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadSpineAsync_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DangoBrawlAdventureLevelBgItem _003C_003E4__this;

		public string leftAtlasPath;

		public string leftSkeletonPath;

		public string rightAtlasPath;

		public string rightSkeletonPath;

		private Awaiter<(USpineAtlasAsset, USpineSkeletonDataAsset, USpineAtlasAsset, USpineSkeletonDataAsset)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlAdventureLevelBgItem dangoBrawlAdventureLevelBgItem = _003C_003E4__this;
			bool result2;
			try
			{
				Awaiter<(USpineAtlasAsset, USpineSkeletonDataAsset, USpineAtlasAsset, USpineSkeletonDataAsset)> val;
				if (num != 0)
				{
					dangoBrawlAdventureLevelBgItem.CancelLoadSpine();
					dangoBrawlAdventureLevelBgItem.SpineAtlasLeftPromise = new LoadAsyncPromise<USpineAtlasAsset>(leftAtlasPath, (EResourceLoadPriority)100);
					dangoBrawlAdventureLevelBgItem.SpineSkeletonLeftPromise = new LoadAsyncPromise<USpineSkeletonDataAsset>(leftSkeletonPath, (EResourceLoadPriority)100);
					dangoBrawlAdventureLevelBgItem.SpineAtlasRightPromise = new LoadAsyncPromise<USpineAtlasAsset>(rightAtlasPath, (EResourceLoadPriority)100);
					dangoBrawlAdventureLevelBgItem.SpineSkeletonRightPromise = new LoadAsyncPromise<USpineSkeletonDataAsset>(rightSkeletonPath, (EResourceLoadPriority)100);
					val = UniTask.WhenAll<USpineAtlasAsset, USpineSkeletonDataAsset, USpineAtlasAsset, USpineSkeletonDataAsset>(dangoBrawlAdventureLevelBgItem.SpineAtlasLeftPromise.Promise, dangoBrawlAdventureLevelBgItem.SpineSkeletonLeftPromise.Promise, dangoBrawlAdventureLevelBgItem.SpineAtlasRightPromise.Promise, dangoBrawlAdventureLevelBgItem.SpineSkeletonRightPromise.Promise).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(USpineAtlasAsset, USpineSkeletonDataAsset, USpineAtlasAsset, USpineSkeletonDataAsset)>, _003CLoadSpineAsync_003Ed__36>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				(USpineAtlasAsset, USpineSkeletonDataAsset, USpineAtlasAsset, USpineSkeletonDataAsset) result = val.GetResult();
				USpineSkeletonAnimationComponent spine = dangoBrawlAdventureLevelBgItem.GetSpine(3);
				USpineSkeletonAnimationComponent spine2 = dangoBrawlAdventureLevelBgItem.GetSpine(4);
				bool flag = dangoBrawlAdventureLevelBgItem.IsSpineReady(result.Item1, result.Item2, spine);
				bool flag2 = dangoBrawlAdventureLevelBgItem.IsSpineReady(result.Item3, result.Item4, spine2);
				if (!flag || !flag2)
				{
					result2 = false;
				}
				else
				{
					((USpineSkeletonComponent)spine).Atlas = result.Item1;
					((USpineSkeletonComponent)spine).SkeletonData = result.Item2;
					((USpineSkeletonComponent)spine2).Atlas = result.Item3;
					((USpineSkeletonComponent)spine2).SkeletonData = result.Item4;
					dangoBrawlAdventureLevelBgItem.LoadedLeftAtlasPath = leftAtlasPath;
					dangoBrawlAdventureLevelBgItem.LoadedLeftSkeletonPath = leftSkeletonPath;
					dangoBrawlAdventureLevelBgItem.LoadedRightAtlasPath = rightAtlasPath;
					dangoBrawlAdventureLevelBgItem.LoadedRightSkeletonPath = rightSkeletonPath;
					dangoBrawlAdventureLevelBgItem.SpineAtlasLeftPromise = null;
					dangoBrawlAdventureLevelBgItem.SpineSkeletonLeftPromise = null;
					dangoBrawlAdventureLevelBgItem.SpineAtlasRightPromise = null;
					dangoBrawlAdventureLevelBgItem.SpineSkeletonRightPromise = null;
					result2 = true;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003CRefreshSpineAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlAdventureLevelBgItem _003C_003E4__this;

		public string leftAtlasPath;

		public string leftSkeletonPath;

		public string rightAtlasPath;

		public string rightSkeletonPath;

		public string leftAnim;

		public string leftLoopAnim;

		public string rightAnim;

		public string rightLoopAnim;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlAdventureLevelBgItem dangoBrawlAdventureLevelBgItem = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_00b9;
				}
				bool flag = dangoBrawlAdventureLevelBgItem.IsInvalidSpinePath(leftAtlasPath, leftSkeletonPath);
				bool flag2 = dangoBrawlAdventureLevelBgItem.IsInvalidSpinePath(rightAtlasPath, rightSkeletonPath);
				bool flag5;
				if (!(flag | flag2))
				{
					dangoBrawlAdventureLevelBgItem.LeftSpineAnim = leftAnim;
					dangoBrawlAdventureLevelBgItem.LeftSpineLoopAnim = leftLoopAnim;
					dangoBrawlAdventureLevelBgItem.RightSpineAnim = rightAnim;
					dangoBrawlAdventureLevelBgItem.RightSpineLoopAnim = rightLoopAnim;
					bool flag3 = dangoBrawlAdventureLevelBgItem.IsLeftSpineLoaded(leftAtlasPath, leftSkeletonPath);
					bool flag4 = dangoBrawlAdventureLevelBgItem.IsRightSpineLoaded(rightAtlasPath, rightSkeletonPath);
					if (flag3 & flag4)
					{
						flag5 = true;
						goto IL_0145;
					}
					if (!dangoBrawlAdventureLevelBgItem.IsLoading)
					{
						dangoBrawlAdventureLevelBgItem.IsLoading = true;
						goto IL_00b9;
					}
				}
				goto end_IL_000e;
				IL_00b9:
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = dangoBrawlAdventureLevelBgItem.LoadSpineAsync(leftAtlasPath, leftSkeletonPath, rightAtlasPath, rightSkeletonPath).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRefreshSpineAsync_003Ed__30>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					flag5 = val.GetResult();
				}
				finally
				{
					if (num < 0)
					{
						dangoBrawlAdventureLevelBgItem.IsLoading = false;
					}
				}
				goto IL_0145;
				IL_0145:
				if (flag5)
				{
					dangoBrawlAdventureLevelBgItem.HoldBothSpineAtAnimFirstFrame();
					if (dangoBrawlAdventureLevelBgItem.PendingSpinePlay)
					{
						string pendingSequenceName = dangoBrawlAdventureLevelBgItem.PendingSequenceName;
						dangoBrawlAdventureLevelBgItem.ClearPendingSpinePlay();
						dangoBrawlAdventureLevelBgItem.DoPlaySequenceThenSpine(pendingSequenceName);
					}
				}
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

	private string LoadedLeftAtlasPath = "";

	private string LoadedLeftSkeletonPath = "";

	private string LoadedRightAtlasPath = "";

	private string LoadedRightSkeletonPath = "";

	private string LeftSpineAnim = "";

	private string LeftSpineLoopAnim = "";

	private string RightSpineAnim = "";

	private string RightSpineLoopAnim = "";

	private bool IsLoading;

	private UTrackEntry? LeftSpineTrackEntry;

	private UTrackEntry? RightSpineTrackEntry;

	private LoadAsyncPromise<USpineAtlasAsset>? SpineAtlasLeftPromise;

	private LoadAsyncPromise<USpineSkeletonDataAsset>? SpineSkeletonLeftPromise;

	private LoadAsyncPromise<USpineAtlasAsset>? SpineAtlasRightPromise;

	private LoadAsyncPromise<USpineSkeletonDataAsset>? SpineSkeletonRightPromise;

	private LevelSequencePlayer? SequencePlayer;

	private float SpineAnimDelayTime;

	private TimerHandle? SpineAnimPlayTimer;

	private bool PendingSpinePlay;

	private string PendingSequenceName = "";

	public float SpineAnimPlayDelay
	{
		get
		{
			return SpineAnimDelayTime;
		}
		set
		{
			SpineAnimDelayTime = ((value < 0f) ? 0f : value);
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (4, typeof(USpineSkeletonAnimationComponent));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(GetRootItem());
	}

	protected override void OnBeforeDestroy()
	{
		ClearPendingSpinePlay();
		CancelLoadSpine();
		CancelSpineAnimPlayTimer();
		ClearSpineTracks();
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}

	public void PlaySequence(string sequenceName)
	{
		SequencePlayer?.PlayLevelSequenceByName(sequenceName);
	}

	public void Refresh(DangoBrawlLevelData levelData)
	{
		SetSpriteByPath(levelData.BgNumIcon, GetSprite(0), setSize: false);
		SetTextureByPath(levelData.AdventureLeftIcon, GetTexture(1));
		SetTextureByPath(levelData.AdventureRightIcon, GetTexture(2));
		RefreshSpine(levelData.FirstSpineAtlasPath, levelData.FirstSpineSkeletonDataPath, levelData.FirstSpineAnim, levelData.FirstSpineLoopAnim, levelData.SecondSpineAtlasPath, levelData.SecondSpineSkeletonDataPath, levelData.SecondSpineAnim, levelData.SecondSpineLoopAnim);
	}

	public void RefreshSpine(string leftAtlasPath, string leftSkeletonPath, string leftAnim, string leftLoopAnim, string rightAtlasPath, string rightSkeletonPath, string rightAnim, string rightLoopAnim)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass29_0 CS_0024_003C_003E8__locals10 = new _003C_003Ec__DisplayClass29_0();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.leftAtlasPath = leftAtlasPath;
		CS_0024_003C_003E8__locals10.leftSkeletonPath = leftSkeletonPath;
		CS_0024_003C_003E8__locals10.leftAnim = leftAnim;
		CS_0024_003C_003E8__locals10.leftLoopAnim = leftLoopAnim;
		CS_0024_003C_003E8__locals10.rightAtlasPath = rightAtlasPath;
		CS_0024_003C_003E8__locals10.rightSkeletonPath = rightSkeletonPath;
		CS_0024_003C_003E8__locals10.rightAnim = rightAnim;
		CS_0024_003C_003E8__locals10.rightLoopAnim = rightLoopAnim;
		UiAsyncTask task = new UiAsyncTask("DangoBrawlAdventureLevelBgItem", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass29_0._003C_003CRefreshSpine_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass29_0._003C_003CRefreshSpine_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals10;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass29_0._003C_003CRefreshSpine_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		UniTaskExtensions.Forget(RunAsyncTask(task));
	}

	[AsyncStateMachine(typeof(_003CRefreshSpineAsync_003Ed__30))]
	private UniTask RefreshSpineAsync(string leftAtlasPath, string leftSkeletonPath, string leftAnim, string leftLoopAnim, string rightAtlasPath, string rightSkeletonPath, string rightAnim, string rightLoopAnim)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshSpineAsync_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.leftAtlasPath = leftAtlasPath;
		obj.leftSkeletonPath = leftSkeletonPath;
		obj.leftAnim = leftAnim;
		obj.leftLoopAnim = leftLoopAnim;
		obj.rightAtlasPath = rightAtlasPath;
		obj.rightSkeletonPath = rightSkeletonPath;
		obj.rightAnim = rightAnim;
		obj.rightLoopAnim = rightLoopAnim;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshSpineAsync_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PlaySequenceThenSpine(string sequenceName, float delayTime = 0f)
	{
		SpineAnimPlayDelay = delayTime;
		PendingSequenceName = sequenceName;
		if (IsLoading || string.IsNullOrEmpty(LoadedLeftAtlasPath))
		{
			PendingSpinePlay = true;
			return;
		}
		ClearPendingSpinePlay();
		DoPlaySequenceThenSpine(sequenceName);
	}

	private void DoPlaySequenceThenSpine(string sequenceName)
	{
		HoldBothSpineAtAnimFirstFrame();
		if (!string.IsNullOrEmpty(sequenceName))
		{
			PlaySequence(sequenceName);
		}
		ScheduleSpineAnimPlay();
	}

	private void ScheduleSpineAnimPlay()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		CancelSpineAnimPlayTimer();
		SpineAnimPlayTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			SpineAnimPlayTimer = null;
			ResumeBothHeldSpineAnimThenLoop();
		}), SpineAnimDelayTime * 1000f, (Stat)null, (string)null, true, 1f);
	}

	private void CancelSpineAnimPlayTimer()
	{
		TimerHandle? spineAnimPlayTimer = SpineAnimPlayTimer;
		if (spineAnimPlayTimer != null)
		{
			spineAnimPlayTimer.Remove();
		}
		SpineAnimPlayTimer = null;
	}

	private void ClearPendingSpinePlay()
	{
		PendingSpinePlay = false;
		PendingSequenceName = "";
	}

	[AsyncStateMachine(typeof(_003CLoadSpineAsync_003Ed__36))]
	public UniTask<bool> LoadSpineAsync(string leftAtlasPath, string leftSkeletonPath, string rightAtlasPath, string rightSkeletonPath)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadSpineAsync_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.leftAtlasPath = leftAtlasPath;
		obj.leftSkeletonPath = leftSkeletonPath;
		obj.rightAtlasPath = rightAtlasPath;
		obj.rightSkeletonPath = rightSkeletonPath;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadSpineAsync_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CancelLoadSpine()
	{
		SpineAtlasLeftPromise?.CancelAsyncLoad();
		SpineSkeletonLeftPromise?.CancelAsyncLoad();
		SpineAtlasRightPromise?.CancelAsyncLoad();
		SpineSkeletonRightPromise?.CancelAsyncLoad();
		SpineAtlasLeftPromise = null;
		SpineSkeletonLeftPromise = null;
		SpineAtlasRightPromise = null;
		SpineSkeletonRightPromise = null;
	}

	private void PlayBothSpineAnimThenLoop()
	{
		if (!IsLoading)
		{
			PlaySpineAnimThenLoop(GetSpine(3), LeftSpineAnim, LeftSpineLoopAnim, isLeft: true);
			PlaySpineAnimThenLoop(GetSpine(4), RightSpineAnim, RightSpineLoopAnim, isLeft: false);
		}
	}

	private void HoldBothSpineAtAnimFirstFrame()
	{
		HoldSpineAtAnimFirstFrame(GetSpine(3), LeftSpineAnim, LeftSpineLoopAnim, isLeft: true);
		HoldSpineAtAnimFirstFrame(GetSpine(4), RightSpineAnim, RightSpineLoopAnim, isLeft: false);
	}

	private void HoldSpineAtAnimFirstFrame(USpineSkeletonAnimationComponent? spine, string anim, string loopAnim, bool isLeft)
	{
		if (isLeft)
		{
			LeftSpineTrackEntry = null;
		}
		else
		{
			RightSpineTrackEntry = null;
		}
		if (spine == null || !((UnrealObject)spine).IsValid())
		{
			return;
		}
		((FMulticastScriptDelegate)spine.AnimationComplete).Clear();
		string text = ((!string.IsNullOrEmpty(anim)) ? anim : loopAnim);
		if (string.IsNullOrEmpty(text))
		{
			spine.ClearTracks();
			return;
		}
		UTrackEntry val = spine.SetAnimation(0, text, false);
		if (val != null)
		{
			val.SetTrackTime(0f);
		}
		if (val != null)
		{
			val.SetTimeScale(0f);
		}
		if (isLeft)
		{
			LeftSpineTrackEntry = val;
		}
		else
		{
			RightSpineTrackEntry = val;
		}
	}

	private void ResumeBothHeldSpineAnimThenLoop()
	{
		if (!IsLoading)
		{
			if (!ResumeHeldSpineAnimThenLoop(LeftSpineTrackEntry, LeftSpineAnim, LeftSpineLoopAnim, isLeft: true))
			{
				PlaySpineAnimThenLoop(GetSpine(3), LeftSpineAnim, LeftSpineLoopAnim, isLeft: true);
			}
			if (!ResumeHeldSpineAnimThenLoop(RightSpineTrackEntry, RightSpineAnim, RightSpineLoopAnim, isLeft: false))
			{
				PlaySpineAnimThenLoop(GetSpine(4), RightSpineAnim, RightSpineLoopAnim, isLeft: false);
			}
		}
	}

	private bool ResumeHeldSpineAnimThenLoop(UTrackEntry? entry, string anim, string loopAnim, bool isLeft)
	{
		if (entry == null || string.IsNullOrEmpty(anim) || string.IsNullOrEmpty(loopAnim))
		{
			return false;
		}
		entry.SetTimeScale(1f);
		((FMulticastScriptDelegate)entry.AnimationComplete).Clear();
		if (isLeft)
		{
			entry.AnimationComplete.Add((Action<UTrackEntry>)OnLeftSpineAnimComplete);
		}
		else
		{
			entry.AnimationComplete.Add((Action<UTrackEntry>)OnRightSpineAnimComplete);
		}
		return true;
	}

	private void PlaySpineAnimThenLoop(USpineSkeletonAnimationComponent? spine, string anim, string loopAnim, bool isLeft)
	{
		if (spine == null || !((UnrealObject)spine).IsValid())
		{
			return;
		}
		if (isLeft)
		{
			LeftSpineTrackEntry = null;
		}
		else
		{
			RightSpineTrackEntry = null;
		}
		((FMulticastScriptDelegate)spine.AnimationComplete).Clear();
		if (string.IsNullOrEmpty(anim))
		{
			if (!string.IsNullOrEmpty(loopAnim))
			{
				spine.SetAnimation(0, loopAnim, true);
			}
			return;
		}
		if (string.IsNullOrEmpty(loopAnim))
		{
			spine.SetAnimation(0, anim, true);
			return;
		}
		UTrackEntry val = spine.SetAnimation(0, anim, false);
		if (isLeft)
		{
			LeftSpineTrackEntry = val;
			if (val != null)
			{
				val.AnimationComplete.Add((Action<UTrackEntry>)OnLeftSpineAnimComplete);
			}
		}
		else
		{
			RightSpineTrackEntry = val;
			if (val != null)
			{
				val.AnimationComplete.Add((Action<UTrackEntry>)OnRightSpineAnimComplete);
			}
		}
	}

	private void OnLeftSpineAnimComplete(UTrackEntry entry)
	{
		if (entry == LeftSpineTrackEntry)
		{
			LeftSpineTrackEntry = null;
			USpineSkeletonAnimationComponent spine = GetSpine(3);
			if (spine != null && ((UnrealObject)spine).IsValid() && !string.IsNullOrEmpty(LeftSpineLoopAnim))
			{
				spine.SetAnimation(0, LeftSpineLoopAnim, true);
			}
		}
	}

	private void OnRightSpineAnimComplete(UTrackEntry entry)
	{
		if (entry == RightSpineTrackEntry)
		{
			RightSpineTrackEntry = null;
			USpineSkeletonAnimationComponent spine = GetSpine(4);
			if (spine != null && ((UnrealObject)spine).IsValid() && !string.IsNullOrEmpty(RightSpineLoopAnim))
			{
				spine.SetAnimation(0, RightSpineLoopAnim, true);
			}
		}
	}

	private void ClearSpineTracks()
	{
		LeftSpineTrackEntry = null;
		RightSpineTrackEntry = null;
	}

	private bool IsInvalidSpinePath(string atlasPath, string skeletonPath)
	{
		if (!string.IsNullOrEmpty(atlasPath))
		{
			return string.IsNullOrEmpty(skeletonPath);
		}
		return true;
	}

	private bool IsLeftSpineLoaded(string atlasPath, string skeletonPath)
	{
		if (atlasPath == LoadedLeftAtlasPath)
		{
			return skeletonPath == LoadedLeftSkeletonPath;
		}
		return false;
	}

	private bool IsRightSpineLoaded(string atlasPath, string skeletonPath)
	{
		if (atlasPath == LoadedRightAtlasPath)
		{
			return skeletonPath == LoadedRightSkeletonPath;
		}
		return false;
	}

	private bool IsSpineReady(USpineAtlasAsset? atlas, USpineSkeletonDataAsset? skeletonData, USpineSkeletonAnimationComponent? spine)
	{
		if (atlas != null && skeletonData != null && spine != null)
		{
			return ((UnrealObject)spine).IsValid();
		}
		return false;
	}
}
