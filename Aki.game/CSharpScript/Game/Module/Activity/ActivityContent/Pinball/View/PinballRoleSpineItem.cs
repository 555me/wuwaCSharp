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

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View;

public class PinballRoleSpineItem : UiPanelBase
{
	private enum EComponent
	{
		RoleShadowSpine,
		RoleSpine
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass7_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRefreshRole_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass7_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0061: Unknown result type (might be due to invalid IL or missing references)
				//IL_0066: Unknown result type (might be due to invalid IL or missing references)
				//IL_006d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0029: Unknown result type (might be due to invalid IL or missing references)
				//IL_002e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Unknown result type (might be due to invalid IL or missing references)
				//IL_004a: Unknown result type (might be due to invalid IL or missing references)
				//IL_004b: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass7_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.RefreshRoleAsync(obj.roleId, obj.spineAnim, obj.bLoop);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefreshRole_003Eb__0_003Ed>(ref val2, ref this);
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

		public PinballRoleSpineItem _003C_003E4__this;

		public int roleId;

		public string spineAnim;

		public bool bLoop;

		[AsyncStateMachine(typeof(_003C_003CRefreshRole_003Eb__0_003Ed))]
		internal UniTask _003CRefreshRole_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRefreshRole_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRefreshRole_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadRoleSpineAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int roleId;

		public PinballRoleSpineItem _003C_003E4__this;

		private Awaiter<(USpineAtlasAsset, USpineSkeletonDataAsset)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballRoleSpineItem pinballRoleSpineItem = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<(USpineAtlasAsset, USpineSkeletonDataAsset)> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e5;
				}
				Nullable pinballRoleConfigById = PinballConfig.Instance.GetPinballRoleConfigById(roleId);
				if (pinballRoleConfigById.HasValue)
				{
					pinballRoleSpineItem.CancelLoadRoleSpine();
					PinballRoleConfig value = pinballRoleConfigById.Value;
					pinballRoleSpineItem.SpineAtlasPromise = new LoadAsyncPromise<USpineAtlasAsset>(value.SpineAtlasPath, (EResourceLoadPriority)100);
					value = pinballRoleConfigById.Value;
					pinballRoleSpineItem.SpineSkeletonDataPromise = new LoadAsyncPromise<USpineSkeletonDataAsset>(value.SpineSkeletonDataPath, (EResourceLoadPriority)100);
					val = UniTask.WhenAll<USpineAtlasAsset, USpineSkeletonDataAsset>(pinballRoleSpineItem.SpineAtlasPromise.Promise, pinballRoleSpineItem.SpineSkeletonDataPromise.Promise).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(USpineAtlasAsset, USpineSkeletonDataAsset)>, _003CLoadRoleSpineAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_00e5;
				}
				result = false;
				goto end_IL_000e;
				IL_00e5:
				var (val2, val3) = val.GetResult();
				if (val2 == null || val3 == null)
				{
					result = false;
				}
				else
				{
					USpineSkeletonAnimationComponent spine = pinballRoleSpineItem.GetSpine(0);
					USpineSkeletonAnimationComponent spine2 = pinballRoleSpineItem.GetSpine(1);
					if (spine == null || spine2 == null || !((UnrealObject)spine).IsValid() || !((UnrealObject)spine2).IsValid())
					{
						result = false;
					}
					else
					{
						((USpineSkeletonComponent)spine).Atlas = val2;
						((USpineSkeletonComponent)spine).SkeletonData = val3;
						((USpineSkeletonComponent)spine2).Atlas = val2;
						((USpineSkeletonComponent)spine2).SkeletonData = val3;
						pinballRoleSpineItem.SpineAtlasPromise = null;
						pinballRoleSpineItem.SpineSkeletonDataPromise = null;
						result = true;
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
	private struct _003CRefreshRoleAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int roleId;

		public PinballRoleSpineItem _003C_003E4__this;

		public string spineAnim;

		public bool bLoop;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballRoleSpineItem pinballRoleSpineItem = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_008a;
				}
				if (roleId <= 0)
				{
					Log.Instance.Error((ELogModule)330, (ELogAuthor)44, "[PinballRoleSpineItem]  角色id无效", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					if (!pinballRoleSpineItem.IsLoading)
					{
						pinballRoleSpineItem.IsLoading = true;
						pinballRoleSpineItem.RoleId = roleId;
						pinballRoleSpineItem.RoleSpineAnim = spineAnim;
						goto IL_008a;
					}
					Log.Instance.Error((ELogModule)330, (ELogAuthor)44, "[PinballRoleSpineItem]  正在加载角色资源，无法刷新", default(ReadOnlySpan<(string, object)>));
				}
				goto end_IL_000e;
				IL_008a:
				bool result;
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = pinballRoleSpineItem.LoadRoleSpineAsync(roleId).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRefreshRoleAsync_003Ed__8>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					result = val.GetResult();
				}
				finally
				{
					if (num < 0)
					{
						pinballRoleSpineItem.IsLoading = false;
					}
				}
				if (result)
				{
					pinballRoleSpineItem.SetSpineAnim(pinballRoleSpineItem.RoleSpineAnim, bLoop);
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

	protected int RoleId;

	protected string RoleSpineAnim;

	private bool IsLoading;

	private LoadAsyncPromise<USpineAtlasAsset>? SpineAtlasPromise;

	private LoadAsyncPromise<USpineSkeletonDataAsset>? SpineSkeletonDataPromise;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (1, typeof(USpineSkeletonAnimationComponent));
		ComponentRegisterInfos = list;
	}

	public void RefreshRole(int roleId, string spineAnim = "Idle_Fight", bool bLoop = true)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass7_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass7_0();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.roleId = roleId;
		CS_0024_003C_003E8__locals5.spineAnim = spineAnim;
		CS_0024_003C_003E8__locals5.bLoop = bLoop;
		UiAsyncTask task = new UiAsyncTask("PinballRoleSpineItem", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass7_0._003C_003CRefreshRole_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass7_0._003C_003CRefreshRole_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals5;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass7_0._003C_003CRefreshRole_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		UniTaskExtensions.Forget(RunAsyncTask(task));
	}

	[AsyncStateMachine(typeof(_003CRefreshRoleAsync_003Ed__8))]
	public UniTask RefreshRoleAsync(int roleId, string spineAnim = "Idle_Fight", bool bLoop = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRoleAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleId = roleId;
		obj.spineAnim = spineAnim;
		obj.bLoop = bLoop;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRoleAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadRoleSpineAsync_003Ed__9))]
	public UniTask<bool> LoadRoleSpineAsync(int roleId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadRoleSpineAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.roleId = roleId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadRoleSpineAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CancelLoadRoleSpine()
	{
		if (SpineAtlasPromise != null)
		{
			SpineAtlasPromise.CancelAsyncLoad();
			SpineAtlasPromise = null;
		}
		if (SpineSkeletonDataPromise != null)
		{
			SpineSkeletonDataPromise.CancelAsyncLoad();
			SpineSkeletonDataPromise = null;
		}
	}

	public void SetSpineAnim(string anim, bool bLoop = true)
	{
		if (!IsLoading)
		{
			GetSpine(0).SetAnimation(0, anim, bLoop);
			GetSpine(1).SetAnimation(0, anim, bLoop);
		}
	}
}
