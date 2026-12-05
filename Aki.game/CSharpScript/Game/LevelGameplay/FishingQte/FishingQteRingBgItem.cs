using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.FishingQte;

public class FishingQteRingBgItem : UiPanelBase
{
	private class EBgComponents
	{
		public const int BgRing = 0;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSpawnBgArea_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FishingQteRingBgItem _003C_003E4__this;

		private FishingQteRingBgSingleItem _003CsingleBgItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_0227: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FishingQteRingBgItem fishingQteRingBgItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b1;
				}
				if (num != 1)
				{
					UUIItem item = fishingQteRingBgItem.GetItem(0);
					item.SetUIActive(false);
					UniTask val2;
					if (fishingQteRingBgItem.RingInfo.IsWholeRing)
					{
						_003CsingleBgItem_003E5__2 = new FishingQteRingBgSingleItem(1, 36, IsWholeRing: true);
						val2 = _003CsingleBgItem_003E5__2.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSpawnBgArea_003Ed__7>(ref val, ref this);
							return;
						}
						goto IL_00b1;
					}
					List<List<int>> list = new List<List<int>>(fishingQteRingBgItem.RingConfig.InvalidArea);
					list.Sort((List<int> a, List<int> b) => a[0] - b[0]);
					int startCellIndex = FishingQteDefine.fixedCellIndex(list[list.Count - 1][1] + 1);
					List<List<int>>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							List<int> current = enumerator.Current;
							int num2 = current[0];
							int num3 = current[1];
							fishingQteRingBgItem.RingInfo.AddValidArea(startCellIndex, FishingQteDefine.fixedCellIndex(num2 - 1));
							startCellIndex = FishingQteDefine.fixedCellIndex(num3 + 1);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					List<RingArea> validAreas = fishingQteRingBgItem.RingInfo.GetValidAreas();
					List<UniTask> list2 = new List<UniTask>();
					List<RingArea>.Enumerator enumerator2 = validAreas.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							RingArea current2 = enumerator2.Current;
							int startCellIndex2 = current2.StartCellIndex;
							int endCellIndex = current2.EndCellIndex;
							FishingQteRingBgSingleItem fishingQteRingBgSingleItem = new FishingQteRingBgSingleItem(startCellIndex2, endCellIndex, IsWholeRing: false);
							UUIItem val3 = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)fishingQteRingBgItem.RootItem);
							list2.Add(fishingQteRingBgSingleItem.CreateThenShowByActorAsync(((UActorComponent)val3).GetOwner()));
							fishingQteRingBgItem.BgItemList.Add(fishingQteRingBgSingleItem);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSpawnBgArea_003Ed__7>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				goto end_IL_000e;
				IL_00b1:
				val.GetResult();
				fishingQteRingBgItem.BgItemList.Add(_003CsingleBgItem_003E5__2);
				fishingQteRingBgItem.RingInfo.AddValidArea(1, 36);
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

	protected FishingQteRingInfo RingInfo;

	protected IFishingQteConfig RingConfig;

	protected List<FishingQteRingBgSingleItem> BgItemList = new List<FishingQteRingBgSingleItem>();

	public FishingQteRingBgItem(FishingQteRingInfo RingInfo, IFishingQteConfig RingConfig)
	{
		this.RingInfo = RingInfo;
		this.RingConfig = RingConfig;
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
	}

	protected override void OnBeforeDestroy()
	{
		BgItemList.Clear();
	}

	[AsyncStateMachine(typeof(_003CSpawnBgArea_003Ed__7))]
	public UniTask SpawnBgArea()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSpawnBgArea_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSpawnBgArea_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PlayAnim(string sequenceName)
	{
		foreach (FishingQteRingBgSingleItem bgItem in BgItemList)
		{
			bgItem.PlayAnim(sequenceName);
		}
	}
}
