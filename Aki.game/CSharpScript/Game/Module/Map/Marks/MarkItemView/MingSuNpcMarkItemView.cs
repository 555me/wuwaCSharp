using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.Marks.MarkItemView.Handles;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView;

public class MingSuNpcMarkItemView(MingSuNpcMarkItem holder) : ConfigMarkItemView(holder)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MingSuNpcMarkItemView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MingSuNpcMarkItemView mingSuNpcMarkItemView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = mingSuNpcMarkItemView.NpcIcon.CreateByResourceIdAsync("UiItem_MarkNpc", mingSuNpcMarkItemView.RootItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__2>(ref val2, ref this);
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

	private NpcIconPanel NpcIcon = new NpcIconPanel();

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__2))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		base.OnStart();
		UUIItem? iconItem = GetIconItem();
		if (iconItem != null)
		{
			iconItem.SetUIActive(false);
		}
		NpcIcon.SetUiActive(visibility: false);
	}

	protected override void OnViewRefresh()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		base.OnViewRefresh();
		MingSuNpcMarkItem mingSuNpcMarkItem = Holder as MingSuNpcMarkItem;
		MapMark value = mingSuNpcMarkItem.MarkConfig.Value;
		int num;
		if (value.RelativeSubType != 12)
		{
			value = mingSuNpcMarkItem.MarkConfig.Value;
			num = ((value.RelativeSubType == 11) ? 1 : 0);
		}
		else
		{
			num = 1;
		}
		bool isWithSeqNpc = (byte)num != 0;
		if (isWithSeqNpc)
		{
			NpcIcon.SetIcon(mingSuNpcMarkItem.IconPath, () =>
			{
				if (IsShow)
				{
					NpcIcon.SetUiActive(isWithSeqNpc);
					if (isWithSeqNpc)
					{
						ProcessSequence();
					}
				}
			});
			IsShowIcon = false;
		}
		UUIItem? iconItem = GetIconItem();
		if (iconItem != null)
		{
			iconItem.SetUIActive(!isWithSeqNpc);
		}
	}

	protected override void OnViewRecycle()
	{
		NpcIcon.SetUiActive(visibility: false);
	}

	private void ProcessSequence()
	{
		if (Holder.MarkId != 0 && Holder.MapType == EMapType.WorldMap)
		{
			HashSet<int> hashSet = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.MapNPCMarkShowSeq) ?? new HashSet<int>();
			if (!hashSet.Contains(Holder.MarkId))
			{
				NpcIcon.PlaySequence();
				hashSet.Add(Holder.MarkId);
			}
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.MapNPCMarkShowSeq, hashSet);
		}
	}

	protected override IMarkItemHandle CreateTopRightHandle(IMarkItemComponentContext markComponentContext)
	{
		return new MingSuNpcTopRightIconHandle(markComponentContext);
	}
}
