using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlOccupationTitleItem : GridProxyAbstract<int>
{
	private enum EItemComponent
	{
		SprRole,
		TxtMainTitle,
		TxtSubTitle,
		TogItem,
		SpineRole
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadSpineAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DangoBrawlOccupationTitleItem _003C_003E4__this;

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
			DangoBrawlOccupationTitleItem dangoBrawlOccupationTitleItem = _003C_003E4__this;
			bool result2;
			try
			{
				Awaiter<(USpineAtlasAsset, USpineSkeletonDataAsset)> val;
				if (num != 0)
				{
					dangoBrawlOccupationTitleItem.CancelLoadSpine();
					dangoBrawlOccupationTitleItem.SpineAtlasPromise = new LoadAsyncPromise<USpineAtlasAsset>(atlasPath, (EResourceLoadPriority)100);
					dangoBrawlOccupationTitleItem.SpineSkeletonDataPromise = new LoadAsyncPromise<USpineSkeletonDataAsset>(skeletonPath, (EResourceLoadPriority)100);
					val = UniTask.WhenAll<USpineAtlasAsset, USpineSkeletonDataAsset>(dangoBrawlOccupationTitleItem.SpineAtlasPromise.Promise, dangoBrawlOccupationTitleItem.SpineSkeletonDataPromise.Promise).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(USpineAtlasAsset, USpineSkeletonDataAsset)>, _003CLoadSpineAsync_003Ed__17>(ref val, ref this);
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
				USpineSkeletonAnimationComponent spine = dangoBrawlOccupationTitleItem.GetSpine(4);
				if (item == null || item2 == null || spine == null || !((UnrealObject)spine).IsValid())
				{
					result2 = false;
				}
				else
				{
					((USpineSkeletonComponent)spine).Atlas = item;
					((USpineSkeletonComponent)spine).SkeletonData = item2;
					dangoBrawlOccupationTitleItem.LoadedAtlasPath = atlasPath;
					dangoBrawlOccupationTitleItem.LoadedSkeletonPath = skeletonPath;
					dangoBrawlOccupationTitleItem.SpineAtlasPromise = null;
					dangoBrawlOccupationTitleItem.SpineSkeletonDataPromise = null;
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
	private struct _003CRefreshSpineAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string atlasPath;

		public string skeletonPath;

		public DangoBrawlOccupationTitleItem _003C_003E4__this;

		public string spineAnim;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlOccupationTitleItem dangoBrawlOccupationTitleItem = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_007e;
				}
				bool flag;
				if (!string.IsNullOrEmpty(atlasPath) && !string.IsNullOrEmpty(skeletonPath))
				{
					dangoBrawlOccupationTitleItem.SpineAnim = spineAnim;
					if (atlasPath == dangoBrawlOccupationTitleItem.LoadedAtlasPath && skeletonPath == dangoBrawlOccupationTitleItem.LoadedSkeletonPath)
					{
						flag = true;
						goto IL_00f8;
					}
					if (!dangoBrawlOccupationTitleItem.IsLoading)
					{
						dangoBrawlOccupationTitleItem.IsLoading = true;
						goto IL_007e;
					}
				}
				goto end_IL_000e;
				IL_00f8:
				if (flag)
				{
					dangoBrawlOccupationTitleItem.PlaySpineAnim(dangoBrawlOccupationTitleItem.SpineAnim);
				}
				goto end_IL_000e;
				IL_007e:
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = dangoBrawlOccupationTitleItem.LoadSpineAsync(atlasPath, skeletonPath).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRefreshSpineAsync_003Ed__16>(ref val, ref this);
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
						dangoBrawlOccupationTitleItem.IsLoading = false;
					}
				}
				goto IL_00f8;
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

	private int OccupationId;

	public Action<int, int>? OnClickToggleBack;

	public Func<int, bool>? IsCurrentOccupation;

	private string LoadedAtlasPath = "";

	private string LoadedSkeletonPath = "";

	private string SpineAnim = "";

	private bool IsLoading;

	private LoadAsyncPromise<USpineAtlasAsset>? SpineAtlasPromise;

	private LoadAsyncPromise<USpineSkeletonDataAsset>? SpineSkeletonDataPromise;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (4, typeof(USpineSkeletonAnimationComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(3);
		if (extendToggle != null)
		{
			((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
		}
		if (extendToggle != null)
		{
			extendToggle.CanExecuteChange.Bind((Func<bool>)OnCanExecuteChange);
		}
	}

	protected override void OnBeforeDestroy()
	{
		CancelLoadSpine();
	}

	public override void Refresh(int id, bool isSelected, int gridIndex)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		OccupationId = id;
		Nullable occupationConfigById = DangoBrawlConfig.Instance.GetOccupationConfigById(OccupationId);
		DangoBrawlOccupation value = occupationConfigById.Value;
		int iconTitleLength = value.IconTitleLength;
		int num = 0;
		if (iconTitleLength > 1)
		{
			num = (int)PlayerInfoModel.Instance.GetPlayerGender();
		}
		value = occupationConfigById.Value;
		string path = value.IconTitle(num);
		SetSpriteByPath(path, GetSprite(0), setSize: false);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		value = occupationConfigById.Value;
		instance.SetLocalTextNew(text, value.Name);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(2);
		value = occupationConfigById.Value;
		instance2.SetLocalTextNew(text2, value.RoleName);
		(string, string) spineAtlasAndDataPath = GetSpineAtlasAndDataPath(occupationConfigById.Value);
		string item = spineAtlasAndDataPath.Item1;
		string item2 = spineAtlasAndDataPath.Item2;
		value = occupationConfigById.Value;
		string spineAnim = value.SpineAnim ?? "";
		RefreshSpine(item, item2, spineAnim);
		SetToggleState(isSelected);
	}

	private (string, string) GetSpineAtlasAndDataPath(DangoBrawlOccupation config)
	{
		int spineAtlasPathsLength = config.SpineAtlasPathsLength;
		int spineSkeletonDataPathsLength = config.SpineSkeletonDataPathsLength;
		if (spineAtlasPathsLength <= 0 || spineSkeletonDataPathsLength <= 0)
		{
			return ("", "");
		}
		int num = 0;
		if (spineAtlasPathsLength > 1)
		{
			num = (int)PlayerInfoModel.Instance.GetPlayerGender();
			if (num < 0 || num >= spineAtlasPathsLength)
			{
				num = 0;
			}
		}
		int num2 = ((num < spineSkeletonDataPathsLength) ? num : 0);
		return (config.SpineAtlasPaths(num) ?? "", config.SpineSkeletonDataPaths(num2) ?? "");
	}

	private void RefreshSpine(string atlasPath, string skeletonPath, string spineAnim)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RefreshSpineAsync(atlasPath, skeletonPath, spineAnim));
	}

	[AsyncStateMachine(typeof(_003CRefreshSpineAsync_003Ed__16))]
	private UniTask RefreshSpineAsync(string atlasPath, string skeletonPath, string spineAnim)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshSpineAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.atlasPath = atlasPath;
		obj.skeletonPath = skeletonPath;
		obj.spineAnim = spineAnim;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshSpineAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadSpineAsync_003Ed__17))]
	private UniTask<bool> LoadSpineAsync(string atlasPath, string skeletonPath)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadSpineAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.atlasPath = atlasPath;
		obj.skeletonPath = skeletonPath;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadSpineAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CancelLoadSpine()
	{
		SpineAtlasPromise?.CancelAsyncLoad();
		SpineSkeletonDataPromise?.CancelAsyncLoad();
		SpineAtlasPromise = null;
		SpineSkeletonDataPromise = null;
	}

	public void PlaySpine()
	{
		PlaySpineAnim(SpineAnim);
	}

	private void PlaySpineAnim(string anim)
	{
		if (!IsLoading && !string.IsNullOrEmpty(anim))
		{
			USpineSkeletonAnimationComponent spine = GetSpine(4);
			if (spine != null && ((UnrealObject)spine).IsValid())
			{
				spine.SetAnimation(0, anim, true);
			}
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState(state: true);
		PlaySpine();
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(state: false);
	}

	private void SetToggleState(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(state ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(3);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce(val, false, false, false);
		}
	}

	private bool OnCanExecuteChange()
	{
		Func<int, bool>? isCurrentOccupation = IsCurrentOccupation;
		if (isCurrentOccupation == null)
		{
			return true;
		}
		return !isCurrentOccupation(OccupationId);
	}

	private void OnToggleClick(EToggleState state)
	{
		OnClickToggleBack?.Invoke(GridIndex, OccupationId);
	}
}
