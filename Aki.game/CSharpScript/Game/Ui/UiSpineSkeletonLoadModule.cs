using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class UiSpineSkeletonLoadModule : UiResourceLoadModule
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass0_0
	{
		public USpineSkeletonDataAsset skeletonData;

		public CustomPromise<bool> customPromise;

		public UiSpineSkeletonLoadModule _003C_003E4__this;

		public USpineSkeletonAnimationComponent spine;

		internal void _003CLoadAtlasAssetAsync_003Eb__0(USpineSkeletonDataAsset? asset, string path)
		{
			skeletonData = asset;
			customPromise.SetResult(true);
			_003C_003E4__this.DeleteResourceHandle((UObject)(object)spine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadAtlasAssetAsync_003Ed__0 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<USpineSkeletonDataAsset> _003C_003Et__builder;

		public UiSpineSkeletonLoadModule _003C_003E4__this;

		public USpineSkeletonAnimationComponent spine;

		public string skeletonPath;

		private _003C_003Ec__DisplayClass0_0 _003C_003E8__1;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiSpineSkeletonLoadModule uiSpineSkeletonLoadModule = _003C_003E4__this;
			USpineSkeletonDataAsset result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0140;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass0_0();
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				_003C_003E8__1.spine = spine;
				if (GlobalData.World == null)
				{
					result = null;
				}
				else
				{
					if (_003C_003E8__1.spine != null && ((UnrealObject)_003C_003E8__1.spine).IsValid())
					{
						_003C_003E8__1.skeletonData = null;
						uiSpineSkeletonLoadModule.CancelResource((UObject)(object)_003C_003E8__1.spine);
						_003C_003E8__1.customPromise = new CustomPromise<bool>();
						int resourceId = ResourceSystem.Instance.LoadAsync<USpineSkeletonDataAsset>(skeletonPath, (Action<USpineSkeletonDataAsset, string>)((USpineSkeletonDataAsset? asset, string path) =>
						{
							_003C_003E8__1.skeletonData = asset;
							_003C_003E8__1.customPromise.SetResult(true);
							_003C_003E8__1._003C_003E4__this.DeleteResourceHandle((UObject)(object)_003C_003E8__1.spine);
						}), 100, "js_undefined");
						uiSpineSkeletonLoadModule.SetResourceId((UObject)(object)_003C_003E8__1.spine, resourceId);
						val = _003C_003E8__1.customPromise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadAtlasAssetAsync_003Ed__0>(ref val, ref this);
							return;
						}
						goto IL_0140;
					}
					result = null;
				}
				goto end_IL_000e;
				IL_0140:
				val.GetResult();
				result = _003C_003E8__1.skeletonData;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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

	[AsyncStateMachine(typeof(_003CLoadAtlasAssetAsync_003Ed__0))]
	public UniTask<USpineSkeletonDataAsset?> LoadAtlasAssetAsync(string skeletonPath, USpineSkeletonAnimationComponent spine)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadAtlasAssetAsync_003Ed__0 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<USpineSkeletonDataAsset>.Create();
		obj._003C_003E4__this = this;
		obj.skeletonPath = skeletonPath;
		obj.spine = spine;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadAtlasAssetAsync_003Ed__0>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
