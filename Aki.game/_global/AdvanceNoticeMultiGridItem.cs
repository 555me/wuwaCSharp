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

public class AdvanceNoticeMultiGridItem : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AdvanceNoticeMultiGridItem _003C_003E4__this;

		private int[] _003CtabIdArray_003E5__2;

		private int _003CgridCount_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AdvanceNoticeMultiGridItem advanceNoticeMultiGridItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UActorComponent componentByClass = ((UActorComponent)advanceNoticeMultiGridItem.RootItem).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
					advanceNoticeMultiGridItem.AnimControllerComponent = (UUIInturnAnimController?)(object)((componentByClass is UUIInturnAnimController) ? componentByClass : null);
					List<UniTask> list = new List<UniTask>();
					AdvertisingPageInfo advertisingPageInfoById = AdvanceNoticeConfig.Instance.GetAdvertisingPageInfoById(advanceNoticeMultiGridItem.AdvertisingPageInfoId);
					_003CtabIdArray_003E5__2 = advertisingPageInfoById.GetTabIdArrayArray();
					_003CgridCount_003E5__3 = _003CtabIdArray_003E5__2.Length;
					for (int i = 0; i < _003CgridCount_003E5__3; i++)
					{
						AdvanceNoticeGridItem advanceNoticeGridItem = new AdvanceNoticeGridItem(advanceNoticeMultiGridItem.AdvertisingPageInfoId);
						advanceNoticeMultiGridItem.GridItemList.Add(advanceNoticeGridItem);
						list.Add(advanceNoticeGridItem.CreateThenShowByActorAsync(((UActorComponent)advanceNoticeMultiGridItem.GetItem(i)).GetOwner()));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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
				for (int j = 0; j < _003CgridCount_003E5__3; j++)
				{
					advanceNoticeMultiGridItem.GridItemList[j].RefreshByTabId(_003CtabIdArray_003E5__2[j]);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtabIdArray_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtabIdArray_003E5__2 = null;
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

	private readonly List<AdvanceNoticeGridItem> GridItemList = new List<AdvanceNoticeGridItem>();

	protected UUIInturnAnimController? AnimControllerComponent;

	public readonly int AdvertisingPageInfoId;

	public AdvanceNoticeMultiGridItem(int advertisingPageInfoId)
	{
		AdvertisingPageInfoId = advertisingPageInfoId;
	}

	protected override void OnRegisterComponent()
	{
		int gridCount = GetGridCount();
		for (int i = 0; i < gridCount; i++)
		{
			ComponentRegisterInfos.Add((i, typeof(UUIItem)));
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public int GetGridCount()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		AdvertisingPageInfo advertisingPageInfoById = AdvanceNoticeConfig.Instance.GetAdvertisingPageInfoById(AdvertisingPageInfoId);
		return advertisingPageInfoById.GetTabIdArrayArray().Length;
	}

	public void PlayAnim()
	{
		UUIInturnAnimController? animControllerComponent = AnimControllerComponent;
		if (animControllerComponent != null)
		{
			animControllerComponent.Play("", -1, false);
		}
	}
}
