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

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlRoleUnlockView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponent
	{
		BtnMask,
		UISpineActor,
		TexType,
		TxtType
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass13_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRefreshRoleSpine_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass13_0 _003C_003E4__this;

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
				_003C_003Ec__DisplayClass13_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.RefreshRoleSpineAsync(obj.roleId);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefreshRoleSpine_003Eb__0_003Ed>(ref val2, ref this);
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

		public DangoBrawlRoleUnlockView _003C_003E4__this;

		public int roleId;

		[AsyncStateMachine(typeof(_003C_003CRefreshRoleSpine_003Eb__0_003Ed))]
		internal UniTask _003CRefreshRoleSpine_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRefreshRoleSpine_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRefreshRoleSpine_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadRoleSpineAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int roleId;

		public DangoBrawlRoleUnlockView _003C_003E4__this;

		private Awaiter<(USpineAtlasAsset, USpineSkeletonDataAsset)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlRoleUnlockView dangoBrawlRoleUnlockView = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<(USpineAtlasAsset, USpineSkeletonDataAsset)> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f9;
				}
				Nullable roleConfigById = DangoBrawlConfig.Instance.GetRoleConfigById(roleId);
				DangoBrawlRole value = roleConfigById.Value;
				string unlockSpineAtlasPath = value.UnlockSpineAtlasPath;
				value = roleConfigById.Value;
				string unlockSpineSkeletonDataPath = value.UnlockSpineSkeletonDataPath;
				bool flag = string.IsNullOrEmpty(unlockSpineAtlasPath);
				bool flag2 = string.IsNullOrEmpty(unlockSpineSkeletonDataPath);
				if (!(flag | flag2))
				{
					dangoBrawlRoleUnlockView.CancelLoadRoleSpine();
					dangoBrawlRoleUnlockView.SpineAtlasPromise = new LoadAsyncPromise<USpineAtlasAsset>(unlockSpineAtlasPath, (EResourceLoadPriority)100);
					dangoBrawlRoleUnlockView.SpineSkeletonDataPromise = new LoadAsyncPromise<USpineSkeletonDataAsset>(unlockSpineSkeletonDataPath, (EResourceLoadPriority)100);
					val = UniTask.WhenAll<USpineAtlasAsset, USpineSkeletonDataAsset>(dangoBrawlRoleUnlockView.SpineAtlasPromise.Promise, dangoBrawlRoleUnlockView.SpineSkeletonDataPromise.Promise).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(USpineAtlasAsset, USpineSkeletonDataAsset)>, _003CLoadRoleSpineAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_00f9;
				}
				result = false;
				goto end_IL_000e;
				IL_00f9:
				(USpineAtlasAsset, USpineSkeletonDataAsset) result2 = val.GetResult();
				USpineAtlasAsset item = result2.Item1;
				USpineSkeletonDataAsset item2 = result2.Item2;
				USpineSkeletonAnimationComponent spine = dangoBrawlRoleUnlockView.GetSpine(1);
				if (item == null || item2 == null || spine == null || !((UnrealObject)spine).IsValid())
				{
					result = false;
				}
				else
				{
					((USpineSkeletonComponent)spine).Atlas = item;
					((USpineSkeletonComponent)spine).SkeletonData = item2;
					dangoBrawlRoleUnlockView.SpineAtlasPromise = null;
					dangoBrawlRoleUnlockView.SpineSkeletonDataPromise = null;
					result = true;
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
	private struct _003CRefreshRoleSpineAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int roleId;

		public DangoBrawlRoleUnlockView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlRoleUnlockView dangoBrawlRoleUnlockView = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_006d;
				}
				if (roleId > 0 && !dangoBrawlRoleUnlockView.IsLoading)
				{
					Nullable roleConfigById = DangoBrawlConfig.Instance.GetRoleConfigById(roleId);
					if (roleConfigById.HasValue)
					{
						DangoBrawlRole value = roleConfigById.Value;
						dangoBrawlRoleUnlockView.SpineAnim = value.UnlockSpineAnim ?? "";
						dangoBrawlRoleUnlockView.IsLoading = true;
						goto IL_006d;
					}
				}
				goto end_IL_000e;
				IL_006d:
				bool result;
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = dangoBrawlRoleUnlockView.LoadRoleSpineAsync(roleId).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRefreshRoleSpineAsync_003Ed__14>(ref val, ref this);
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
						dangoBrawlRoleUnlockView.IsLoading = false;
					}
				}
				if (result)
				{
					dangoBrawlRoleUnlockView.PlaySpineAnim(dangoBrawlRoleUnlockView.SpineAnim);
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

	private int RoleId;

	private Action? OnCloseCallback;

	private string SpineAnim = "";

	private bool IsLoading;

	private LoadAsyncPromise<USpineAtlasAsset>? SpineAtlasPromise;

	private LoadAsyncPromise<USpineSkeletonDataAsset>? SpineSkeletonDataPromise;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickBtnMask));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		if (OpenParam is DangoBrawlRoleUnlockViewOpenData dangoBrawlRoleUnlockViewOpenData)
		{
			RoleId = dangoBrawlRoleUnlockViewOpenData.RoleId;
			OnCloseCallback = dangoBrawlRoleUnlockViewOpenData.OnCloseCallback;
		}
		RefreshView();
	}

	protected override void OnBeforeDestroy()
	{
		CancelLoadRoleSpine();
		Action? onCloseCallback = OnCloseCallback;
		OnCloseCallback = null;
		onCloseCallback?.Invoke();
	}

	private void RefreshView()
	{
		if (RoleId > 0)
		{
			RefreshOccupation();
			RefreshRoleSpine(RoleId);
		}
	}

	private void RefreshOccupation()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleConfigById = DangoBrawlConfig.Instance.GetRoleConfigById(RoleId);
		if (roleConfigById.HasValue)
		{
			DangoBrawlConfig instance = DangoBrawlConfig.Instance;
			DangoBrawlRole value = roleConfigById.Value;
			Nullable occupationConfigById = instance.GetOccupationConfigById(value.OccupationId);
			if (occupationConfigById.HasValue)
			{
				DangoBrawlOccupation value2 = occupationConfigById.Value;
				SetTextureByPath(value2.Icon, GetTexture(2));
				LguiUtil instance2 = LguiUtil.Instance;
				UUIText? text = GetText(3);
				value2 = occupationConfigById.Value;
				instance2.SetLocalTextNew(text, value2.Name);
			}
		}
	}

	private void RefreshRoleSpine(int roleId)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass13_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass13_0();
		CS_0024_003C_003E8__locals3._003C_003E4__this = this;
		CS_0024_003C_003E8__locals3.roleId = roleId;
		UiAsyncTask task = new UiAsyncTask("DangoBrawlRoleUnlockView", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass13_0._003C_003CRefreshRoleSpine_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass13_0._003C_003CRefreshRoleSpine_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals3;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass13_0._003C_003CRefreshRoleSpine_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		UniTaskExtensions.Forget(RunAsyncTask(task));
	}

	[AsyncStateMachine(typeof(_003CRefreshRoleSpineAsync_003Ed__14))]
	private UniTask RefreshRoleSpineAsync(int roleId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRoleSpineAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleId = roleId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRoleSpineAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadRoleSpineAsync_003Ed__15))]
	private UniTask<bool> LoadRoleSpineAsync(int roleId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadRoleSpineAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.roleId = roleId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadRoleSpineAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CancelLoadRoleSpine()
	{
		SpineAtlasPromise?.CancelAsyncLoad();
		SpineSkeletonDataPromise?.CancelAsyncLoad();
		SpineAtlasPromise = null;
		SpineSkeletonDataPromise = null;
	}

	private void PlaySpineAnim(string anim)
	{
		if (!IsLoading && !string.IsNullOrEmpty(anim))
		{
			USpineSkeletonAnimationComponent spine = GetSpine(1);
			if (spine != null && ((UnrealObject)spine).IsValid())
			{
				spine.SetAnimation(0, anim, true);
			}
		}
	}

	private void OnClickBtnMask()
	{
		CloseMe();
	}
}
