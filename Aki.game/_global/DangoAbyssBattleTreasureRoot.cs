using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DangoAbyssBattleTreasureRoot : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoAbyssBattleTreasureRoot _003C_003E4__this;

		public Dictionary<int, int> rewardItemMap;

		public float fullTime;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoAbyssBattleTreasureRoot dangoAbyssBattleTreasureRoot = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					float width = dangoAbyssBattleTreasureRoot.CurrentCopyRootItem.Width;
					int num2 = -1;
					List<DangoAbyssBattleTreasureItem>.Enumerator enumerator = dangoAbyssBattleTreasureRoot.DangoAbyssBattleTreasureItemList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							enumerator.Current.GetRootItem().SetUIActive(false);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					Dictionary<int, int>.Enumerator enumerator2 = rewardItemMap.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							KeyValuePair<int, int> current = enumerator2.Current;
							num2++;
							int key = current.Key;
							float num3 = 1f - (fullTime - (float)key) / fullTime;
							if (dangoAbyssBattleTreasureRoot.DangoAbyssBattleTreasureItemList.Count > num2)
							{
								dangoAbyssBattleTreasureRoot.DangoAbyssBattleTreasureItemList[num2].RewardId = key;
								dangoAbyssBattleTreasureRoot.DangoAbyssBattleTreasureItemList[num2].NeedPercentage = num3 * 100f;
								float anchorOffsetX = num3 * width;
								dangoAbyssBattleTreasureRoot.DangoAbyssBattleTreasureItemList[num2].GetRootItem().SetAnchorOffsetX(anchorOffsetX);
								dangoAbyssBattleTreasureRoot.DangoAbyssBattleTreasureItemList[num2].GetRootItem().SetUIActive(true);
							}
							else
							{
								UUIItem val = LguiUtil.Instance.CopyItem(dangoAbyssBattleTreasureRoot.CurrentCopyTemplateItem, (USceneComponent?)(object)dangoAbyssBattleTreasureRoot.CurrentCopyRootItem);
								dangoAbyssBattleTreasureRoot.RewardItemList.Add(val);
								DangoAbyssBattleTreasureItem dangoAbyssBattleTreasureItem = new DangoAbyssBattleTreasureItem();
								dangoAbyssBattleTreasureRoot.DangoAbyssBattleTreasureItemList.Add(dangoAbyssBattleTreasureItem);
								dangoAbyssBattleTreasureItem.NeedPercentage = num3 * 100f;
								dangoAbyssBattleTreasureItem.RewardId = key;
								float anchorOffsetX2 = num3 * width;
								val.SetAnchorOffsetX(anchorOffsetX2);
								list.Add(dangoAbyssBattleTreasureItem.CreateThenShowByActorAsync(((UActorComponent)val).GetOwner()));
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					dangoAbyssBattleTreasureRoot.CurrentCopyTemplateItem.SetUIActive(false);
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__5>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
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

	private UUIItem? CurrentCopyRootItem;

	private UUIItem? CurrentCopyTemplateItem;

	private readonly List<UUIItem> RewardItemList = new List<UUIItem>();

	private readonly List<DangoAbyssBattleTreasureItem> DangoAbyssBattleTreasureItemList = new List<DangoAbyssBattleTreasureItem>();

	public void InitItem(UUIItem rootItem, UUIItem templateItem)
	{
		CurrentCopyRootItem = rootItem;
		CurrentCopyTemplateItem = templateItem;
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__5))]
	public UniTask Init(Dictionary<int, int> rewardItemMap, float fullTime)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.rewardItemMap = rewardItemMap;
		obj.fullTime = fullTime;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshRewardItem(float progress)
	{
		foreach (DangoAbyssBattleTreasureItem dangoAbyssBattleTreasureItem in DangoAbyssBattleTreasureItemList)
		{
			dangoAbyssBattleTreasureItem.RefreshByCurrentPercentage(progress);
		}
	}
}
