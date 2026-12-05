using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class UiSpineLoadModule
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadSpineAssetAsync_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiSpineLoadModule _003C_003E4__this;

		public string atlasPath;

		public USpineSkeletonAnimationComponent spine;

		public string skeletonPath;

		private Awaiter<(USpineAtlasAsset, USpineSkeletonDataAsset)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiSpineLoadModule uiSpineLoadModule = _003C_003E4__this;
			try
			{
				Awaiter<(USpineAtlasAsset, USpineSkeletonDataAsset)> val;
				if (num != 0)
				{
					val = UniTask.WhenAll<USpineAtlasAsset, USpineSkeletonDataAsset>(uiSpineLoadModule.AtlasModule.LoadAtlasAssetAsync(atlasPath, spine), uiSpineLoadModule.SkeletonModule.LoadAtlasAssetAsync(skeletonPath, spine)).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(USpineAtlasAsset, USpineSkeletonDataAsset)>, _003CLoadSpineAssetAsync_003Ed__2>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				var (atlas, skeletonData) = val.GetResult();
				((USpineSkeletonComponent)spine).Atlas = atlas;
				((USpineSkeletonComponent)spine).SkeletonData = skeletonData;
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

	private readonly UiSpineAtlasLoadModule AtlasModule = new UiSpineAtlasLoadModule();

	private readonly UiSpineSkeletonLoadModule SkeletonModule = new UiSpineSkeletonLoadModule();

	[AsyncStateMachine(typeof(_003CLoadSpineAssetAsync_003Ed__2))]
	public UniTask LoadSpineAssetAsync(string atlasPath, string skeletonPath, USpineSkeletonAnimationComponent spine)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadSpineAssetAsync_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.atlasPath = atlasPath;
		obj.skeletonPath = skeletonPath;
		obj.spine = spine;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadSpineAssetAsync_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Clear()
	{
		AtlasModule.Clear();
		SkeletonModule.Clear();
	}
}
