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

public class DangoBrawlLevelBgItem : UiPanelBase
{
	private enum EBgItemComponent
	{
		SprLevelNum,
		RoleSpine
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass23_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRefreshSpine_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass23_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0067: Unknown result type (might be due to invalid IL or missing references)
				//IL_006c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0073: Unknown result type (might be due to invalid IL or missing references)
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				//IL_0037: Unknown result type (might be due to invalid IL or missing references)
				//IL_003c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0050: Unknown result type (might be due to invalid IL or missing references)
				//IL_0051: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass23_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.RefreshSpineAsync(obj.atlasPath, obj.skeletonPath, obj.spineAnim, obj.spineLoopAnim);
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

		public DangoBrawlLevelBgItem _003C_003E4__this;

		public string atlasPath;

		public string skeletonPath;

		public string spineAnim;

		public string spineLoopAnim;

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
	private struct _003CLoadSpineAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DangoBrawlLevelBgItem _003C_003E4__this;

		public string atlasPath;

		public string skeletonPath;

		private Awaiter<(USpineAtlasAsset, USpineSkeletonDataAsset)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlLevelBgItem dangoBrawlLevelBgItem = _003C_003E4__this;
			bool result2;
			try
			{
				Awaiter<(USpineAtlasAsset, USpineSkeletonDataAsset)> val;
				if (num != 0)
				{
					dangoBrawlLevelBgItem.CancelLoadSpine();
					dangoBrawlLevelBgItem.SpineAtlasPromise = new LoadAsyncPromise<USpineAtlasAsset>(atlasPath, (EResourceLoadPriority)100);
					dangoBrawlLevelBgItem.SpineSkeletonDataPromise = new LoadAsyncPromise<USpineSkeletonDataAsset>(skeletonPath, (EResourceLoadPriority)100);
					val = UniTask.WhenAll<USpineAtlasAsset, USpineSkeletonDataAsset>(dangoBrawlLevelBgItem.SpineAtlasPromise.Promise, dangoBrawlLevelBgItem.SpineSkeletonDataPromise.Promise).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(USpineAtlasAsset, USpineSkeletonDataAsset)>, _003CLoadSpineAsync_003Ed__30>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				(USpineAtlasAsset, USpineSkeletonDataAsset) result = val.GetResult();
				USpineAtlasAsset item = result.Item1;
				USpineSkeletonDataAsset item2 = result.Item2;
				USpineSkeletonAnimationComponent spine = dangoBrawlLevelBgItem.GetSpine(1);
				if (item == null || item2 == null || spine == null || !((UnrealObject)spine).IsValid())
				{
					result2 = false;
				}
				else
				{
					((USpineSkeletonComponent)spine).Atlas = item;
					((USpineSkeletonComponent)spine).SkeletonData = item2;
					dangoBrawlLevelBgItem.LoadedAtlasPath = atlasPath;
					dangoBrawlLevelBgItem.LoadedSkeletonPath = skeletonPath;
					dangoBrawlLevelBgItem.SpineAtlasPromise = null;
					dangoBrawlLevelBgItem.SpineSkeletonDataPromise = null;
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
	private struct _003CRefreshSpineAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string atlasPath;

		public string skeletonPath;

		public DangoBrawlLevelBgItem _003C_003E4__this;

		public string spineAnim;

		public string spineLoopAnim;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlLevelBgItem dangoBrawlLevelBgItem = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_008a;
				}
				bool flag;
				if (!string.IsNullOrEmpty(atlasPath) && !string.IsNullOrEmpty(skeletonPath))
				{
					dangoBrawlLevelBgItem.SpineAnim = spineAnim;
					dangoBrawlLevelBgItem.SpineLoopAnim = spineLoopAnim;
					if (atlasPath == dangoBrawlLevelBgItem.LoadedAtlasPath && skeletonPath == dangoBrawlLevelBgItem.LoadedSkeletonPath)
					{
						flag = true;
						goto IL_0107;
					}
					if (!dangoBrawlLevelBgItem.IsLoading)
					{
						dangoBrawlLevelBgItem.IsLoading = true;
						goto IL_008a;
					}
				}
				goto end_IL_000e;
				IL_0107:
				if (flag)
				{
					dangoBrawlLevelBgItem.HoldSpineAtAnimFirstFrame(dangoBrawlLevelBgItem.SpineAnim);
					if (dangoBrawlLevelBgItem.PendingSpinePlay)
					{
						string pendingSequenceName = dangoBrawlLevelBgItem.PendingSequenceName;
						dangoBrawlLevelBgItem.ClearPendingSpinePlay();
						dangoBrawlLevelBgItem.DoPlaySequenceThenSpine(pendingSequenceName);
					}
				}
				goto end_IL_000e;
				IL_008a:
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = dangoBrawlLevelBgItem.LoadSpineAsync(atlasPath, skeletonPath).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRefreshSpineAsync_003Ed__24>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					flag = val.GetResult();
				}
				finally
				{
					if (num < 0)
					{
						dangoBrawlLevelBgItem.IsLoading = false;
					}
				}
				goto IL_0107;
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

	private string LoadedAtlasPath = "";

	private string LoadedSkeletonPath = "";

	private string SpineAnim = "";

	private string SpineLoopAnim = "";

	private bool IsLoading;

	private UTrackEntry? SpineTrackEntry;

	private LoadAsyncPromise<USpineAtlasAsset>? SpineAtlasPromise;

	private LoadAsyncPromise<USpineSkeletonDataAsset>? SpineSkeletonDataPromise;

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
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(USpineSkeletonAnimationComponent));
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
		ClearSpineTrack();
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}

	public void PlaySequence(string sequenceName)
	{
		SequencePlayer?.PlayLevelSequenceByName(sequenceName);
	}

	public void PlayClose()
	{
		PlaySequence("Close");
	}

	public void Refresh(DangoBrawlLevelData levelData)
	{
		SetSpriteByPath(levelData.BgNumIcon, GetSprite(0), setSize: false);
		RefreshSpine(levelData.FirstSpineAtlasPath, levelData.FirstSpineSkeletonDataPath, levelData.FirstSpineAnim, levelData.FirstSpineLoopAnim);
	}

	public void RefreshSpine(string atlasPath, string skeletonPath, string spineAnim, string spineLoopAnim)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass23_0 CS_0024_003C_003E8__locals6 = new _003C_003Ec__DisplayClass23_0();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.atlasPath = atlasPath;
		CS_0024_003C_003E8__locals6.skeletonPath = skeletonPath;
		CS_0024_003C_003E8__locals6.spineAnim = spineAnim;
		CS_0024_003C_003E8__locals6.spineLoopAnim = spineLoopAnim;
		UiAsyncTask task = new UiAsyncTask("DangoBrawlLevelBgItem", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass23_0._003C_003CRefreshSpine_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass23_0._003C_003CRefreshSpine_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals6;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass23_0._003C_003CRefreshSpine_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		UniTaskExtensions.Forget(RunAsyncTask(task));
	}

	[AsyncStateMachine(typeof(_003CRefreshSpineAsync_003Ed__24))]
	private UniTask RefreshSpineAsync(string atlasPath, string skeletonPath, string spineAnim, string spineLoopAnim)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshSpineAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.atlasPath = atlasPath;
		obj.skeletonPath = skeletonPath;
		obj.spineAnim = spineAnim;
		obj.spineLoopAnim = spineLoopAnim;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshSpineAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PlaySequenceThenSpine(string sequenceName, float delayTime = 0f)
	{
		SpineAnimPlayDelay = delayTime;
		PendingSequenceName = sequenceName;
		if (IsLoading || string.IsNullOrEmpty(LoadedAtlasPath))
		{
			PendingSpinePlay = true;
			return;
		}
		ClearPendingSpinePlay();
		DoPlaySequenceThenSpine(sequenceName);
	}

	private void DoPlaySequenceThenSpine(string sequenceName)
	{
		HoldSpineAtAnimFirstFrame(SpineAnim);
		if (!string.IsNullOrEmpty(sequenceName))
		{
			PlaySequence(sequenceName);
		}
		PlaySpineAnimDelay();
	}

	private void PlaySpineAnimDelay()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		CancelSpineAnimPlayTimer();
		SpineAnimPlayTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			SpineAnimPlayTimer = null;
			ResumeHeldSpineAnimThenLoop();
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

	[AsyncStateMachine(typeof(_003CLoadSpineAsync_003Ed__30))]
	private UniTask<bool> LoadSpineAsync(string atlasPath, string skeletonPath)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadSpineAsync_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.atlasPath = atlasPath;
		obj.skeletonPath = skeletonPath;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadSpineAsync_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CancelLoadSpine()
	{
		SpineAtlasPromise?.CancelAsyncLoad();
		SpineSkeletonDataPromise?.CancelAsyncLoad();
		SpineAtlasPromise = null;
		SpineSkeletonDataPromise = null;
	}

	private void HoldSpineAtAnimFirstFrame(string anim)
	{
		ClearSpineTrack();
		USpineSkeletonAnimationComponent spine = GetSpine(1);
		if (spine == null || !((UnrealObject)spine).IsValid())
		{
			return;
		}
		((FMulticastScriptDelegate)spine.AnimationComplete).Clear();
		string text = ((!string.IsNullOrEmpty(anim)) ? anim : SpineLoopAnim);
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
		SpineTrackEntry = val;
	}

	private void ResumeHeldSpineAnimThenLoop()
	{
		if (!IsLoading)
		{
			if (SpineTrackEntry != null && !string.IsNullOrEmpty(SpineAnim) && !string.IsNullOrEmpty(SpineLoopAnim))
			{
				SpineTrackEntry.SetTimeScale(1f);
				((FMulticastScriptDelegate)SpineTrackEntry.AnimationComplete).Clear();
				SpineTrackEntry.AnimationComplete.Add((Action<UTrackEntry>)OnSpineAnimComplete);
			}
			else
			{
				PlaySpineAnimThenLoop(SpineAnim, SpineLoopAnim);
			}
		}
	}

	private void PlaySpineAnimThenLoop(string anim, string loopAnim)
	{
		if (IsLoading)
		{
			return;
		}
		USpineSkeletonAnimationComponent spine = GetSpine(1);
		if (spine == null || !((UnrealObject)spine).IsValid())
		{
			return;
		}
		ClearSpineTrack();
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
		UTrackEntry val = (SpineTrackEntry = spine.SetAnimation(0, anim, false));
		if (val != null)
		{
			val.AnimationComplete.Add((Action<UTrackEntry>)OnSpineAnimComplete);
		}
	}

	private void OnSpineAnimComplete(UTrackEntry entry)
	{
		if (entry == SpineTrackEntry)
		{
			SpineTrackEntry = null;
			USpineSkeletonAnimationComponent spine = GetSpine(1);
			if (spine != null && ((UnrealObject)spine).IsValid() && !string.IsNullOrEmpty(SpineLoopAnim))
			{
				spine.SetAnimation(0, SpineLoopAnim, true);
			}
		}
	}

	private void ClearSpineTrack()
	{
		SpineTrackEntry = null;
	}
}
