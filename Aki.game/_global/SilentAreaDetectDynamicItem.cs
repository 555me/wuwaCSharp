using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SilentAreaDetectDynamicItem : UiPanelBase, IDynamicScrollItem<ISilentAreaDetectionDynamicData>
{
	public enum ESilentAreaDefine
	{
		SilentCategoryItem,
		SilentResultItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SilentAreaDetectDynamicItem _003C_003E4__this;

		public UUIItem actor;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SilentAreaDetectDynamicItem silentAreaDetectDynamicItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = silentAreaDetectDynamicItem.CreateByActorAsync(((UActorComponent)actor).GetOwner(), null, usePool: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__6>(ref val2, ref this);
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

	protected ISilentAreaDetectionDynamicData? Data;

	private SilentCategoryItem? SilentCategoryItem;

	private SilentResultItem? SilentResultItem;

	private Action<int, UUIExtendToggle, bool>? OnCategoryCallback;

	private Action<int, UUIExtendToggle>? OnResultCallback;

	[AsyncStateMachine(typeof(_003CInit_003Ed__6))]
	public UniTask Init(UUIItem actor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.actor = actor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		if (SilentCategoryItem == null)
		{
			SilentCategoryItem = new SilentCategoryItem(GetItem(0));
		}
		if (SilentResultItem == null)
		{
			SilentResultItem = new SilentResultItem(GetItem(1));
		}
	}

	public AUIBaseActor GetUsingItem(ISilentAreaDetectionDynamicData data)
	{
		if (data.SilentAreaDetectionData != null)
		{
			AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
			return (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
		}
		AActor owner2 = ((UActorComponent)GetItem(0)).GetOwner();
		return (AUIBaseActor)(object)((owner2 is AUIBaseActor) ? owner2 : null);
	}

	public void Update(ISilentAreaDetectionDynamicData data, int index)
	{
		Data = data;
		SilentResultItem.SetActive(visibility: false);
		SilentCategoryItem.SetActive(visibility: false);
		if (data.SilentAreaDetectionData != null)
		{
			SilentResultItem.SetActive(visibility: true);
			SilentResultItem.Update(data.SilentAreaDetectionData);
			SilentResultItem.BindResultCallback(OnResultCallback);
		}
		else
		{
			SilentCategoryItem.SetActive(visibility: true);
			SilentCategoryItem.Update(data.SilentAreaTitleData, data.IsShow);
			SilentCategoryItem.BindCategoryCallback(OnCategoryCallback);
		}
	}

	public void BindClickCategoryCallback(Action<int, UUIExtendToggle, bool> onCategoryCallback)
	{
		OnCategoryCallback = onCategoryCallback;
	}

	public void BindClickResultCallback(Action<int, UUIExtendToggle> onResultCallback)
	{
		OnResultCallback = onResultCallback;
	}

	public void ClearItem()
	{
		Destroy();
	}

	protected override void OnBeforeDestroy()
	{
		if (SilentCategoryItem != null)
		{
			SilentCategoryItem.Destroy();
			SilentCategoryItem = null;
		}
		if (SilentResultItem != null)
		{
			SilentResultItem.Destroy();
			SilentResultItem = null;
		}
	}
}
