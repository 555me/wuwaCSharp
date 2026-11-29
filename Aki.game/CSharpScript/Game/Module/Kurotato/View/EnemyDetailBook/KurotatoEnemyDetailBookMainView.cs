using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Kurotato.Data;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.EnemyDetailBook;

public class KurotatoEnemyDetailBookMainView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponent
	{
		public const int CaptionItem = 0;

		public const int PanelTab = 1;

		public const int ToggleTab = 2;

		public const int MainScrollView = 3;

		public const int NodeEnemyItemGrid = 4;

		public const int PanelEnemyInfo = 5;

		public const int Content = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoEnemyDetailBookMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Expected Obj, but got Unknown
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoEnemyDetailBookMainView kurotatoEnemyDetailBookMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (kurotatoEnemyDetailBookMainView.OpenParam is IKurotatoEnemyDetailBookMainViewOpenParam kurotatoEnemyDetailBookMainViewOpenParam)
					{
						kurotatoEnemyDetailBookMainView.CurTargetLevel = kurotatoEnemyDetailBookMainViewOpenParam.TargetLevel;
						kurotatoEnemyDetailBookMainView.InitTargetWave = kurotatoEnemyDetailBookMainViewOpenParam.TargetWave;
						kurotatoEnemyDetailBookMainView.CurShowAllOrWave = ((kurotatoEnemyDetailBookMainViewOpenParam.TargetWave > 0) ? EKurotatoEnemyDetailBookTabAllOrWave.Wave : EKurotatoEnemyDetailBookTabAllOrWave.All);
					}
					kurotatoEnemyDetailBookMainView.CaptionItem = new PopupCaptionItem();
					kurotatoEnemyDetailBookMainView.EnemyInfoPanel = new KurotatoEnemyDetailBookInfoPanel(kurotatoEnemyDetailBookMainView);
					kurotatoEnemyDetailBookMainView.TabTogLayout = new GenericLayout<KurotatoEnemyDetailBookTabTog, EKurotatoEnemyDetailBookTabAllOrWave>((UUILayoutBase)(object)kurotatoEnemyDetailBookMainView.GetHorizontalLayout(1), kurotatoEnemyDetailBookMainView.CreateTabTogItem);
					kurotatoEnemyDetailBookMainView.ScrollView = new LoopScrollView<KurotatoEnemyDetailBookBigItem, KurotatoEnemyDetailBookBigItemData>(kurotatoEnemyDetailBookMainView.GetLoopScrollViewComponent(3), (AUIBaseActor)((UActorComponent)kurotatoEnemyDetailBookMainView.GetItem(4)).GetOwner(), kurotatoEnemyDetailBookMainView.CreateBigItem);
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						kurotatoEnemyDetailBookMainView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)kurotatoEnemyDetailBookMainView.GetItem(0)).GetOwner()),
						kurotatoEnemyDetailBookMainView.EnemyInfoPanel.CreateThenShowByActorAsync(((UActorComponent)kurotatoEnemyDetailBookMainView.GetItem(5)).GetOwner()),
						kurotatoEnemyDetailBookMainView.TabTogLayout.RefreshByDataAsync(kurotatoEnemyDetailBookMainView.TabTogDataList)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val2, ref this);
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
				kurotatoEnemyDetailBookMainView.CaptionItem.SetCloseCallBack(kurotatoEnemyDetailBookMainView.OnCloseClick);
				kurotatoEnemyDetailBookMainView.LevelSequencePlayer = new LevelSequencePlayer(kurotatoEnemyDetailBookMainView.RootItem);
				kurotatoEnemyDetailBookMainView.CreateBigItemDataList();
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

	private PopupCaptionItem? CaptionItem;

	private int CurTargetLevel = 1001;

	private EKurotatoEnemyDetailBookTabAllOrWave CurShowAllOrWave;

	private int InitTargetWave;

	private GenericLayout<KurotatoEnemyDetailBookTabTog, EKurotatoEnemyDetailBookTabAllOrWave>? TabTogLayout;

	private readonly List<EKurotatoEnemyDetailBookTabAllOrWave> TabTogDataList = new List<EKurotatoEnemyDetailBookTabAllOrWave>
	{
		EKurotatoEnemyDetailBookTabAllOrWave.All,
		EKurotatoEnemyDetailBookTabAllOrWave.Wave
	};

	protected LoopScrollView<KurotatoEnemyDetailBookBigItem, KurotatoEnemyDetailBookBigItemData>? ScrollView;

	protected Dictionary<EKurotatoEnemyDetailBookTabAllOrWave, List<KurotatoEnemyDetailBookBigItemData>> BigItemDataListMap = new Dictionary<EKurotatoEnemyDetailBookTabAllOrWave, List<KurotatoEnemyDetailBookBigItemData>>();

	private KurotatoEnemyData? CurSelectedDataInAll;

	private KurotatoEnemyData? CurSelectedDataInWave;

	private KurotatoEnemyDetailBookInfoPanel? EnemyInfoPanel;

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIInturnAnimController));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<KurotatoEnemyData>(EEventName.KurotatoEnemyDetailBookGridItemClick, OnClickGridItem);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<KurotatoEnemyData>(EEventName.KurotatoEnemyDetailBookGridItemClick, OnClickGridItem);
	}

	protected override void OnBeforeShow()
	{
		if (BigItemDataListMap.TryGetValue(EKurotatoEnemyDetailBookTabAllOrWave.Wave, out List<KurotatoEnemyDetailBookBigItemData> value) && value.Count > 0)
		{
			int num = Math.Max(InitTargetWave - 1, 0);
			if (num < value.Count)
			{
				List<KurotatoEnemyData> monsterGridItemDataList = value[num].GetMonsterGridItemDataList();
				if (monsterGridItemDataList.Count > 0)
				{
					CurSelectedDataInWave = monsterGridItemDataList[0];
				}
			}
		}
		if (BigItemDataListMap.TryGetValue(EKurotatoEnemyDetailBookTabAllOrWave.All, out List<KurotatoEnemyDetailBookBigItemData> value2) && value2.Count > 0)
		{
			List<KurotatoEnemyData> monsterGridItemDataList2 = value2[0].GetMonsterGridItemDataList();
			if (monsterGridItemDataList2.Count > 0)
			{
				CurSelectedDataInAll = monsterGridItemDataList2[0];
			}
		}
		if (InitTargetWave > 0)
		{
			OnClickTabTog(EKurotatoEnemyDetailBookTabAllOrWave.Wave);
		}
		else
		{
			OnClickTabTog(EKurotatoEnemyDetailBookTabAllOrWave.All);
		}
	}

	private KurotatoEnemyDetailBookTabTog CreateTabTogItem()
	{
		return new KurotatoEnemyDetailBookTabTog
		{
			OnTogClickCallBack = OnClickTabTog,
			CanExecuteChangeFunc = CanTabTogChange
		};
	}

	private KurotatoEnemyDetailBookBigItem CreateBigItem()
	{
		return new KurotatoEnemyDetailBookBigItem
		{
			CanGridItemExecuteChangeCb = CanGridItemExecuteChange
		};
	}

	private void OnClickTabTog(EKurotatoEnemyDetailBookTabAllOrWave data)
	{
		CurShowAllOrWave = data;
		TabTogLayout?.SelectGridProxy((int)data);
		LevelSequencePlayer?.StopSequenceByKey("Switch", needEvent: false, toLastFrame: true);
		LevelSequencePlayer?.PlayLevelSequenceByName("Switch");
		RefreshView();
	}

	private bool CanTabTogChange(int gridIndex)
	{
		return TabTogLayout?.GetSelectedGridIndex() != gridIndex;
	}

	private bool CanGridItemExecuteChange(KurotatoEnemyData data)
	{
		return CurShowAllOrWave switch
		{
			EKurotatoEnemyDetailBookTabAllOrWave.All => CurSelectedDataInAll != data, 
			EKurotatoEnemyDetailBookTabAllOrWave.Wave => CurSelectedDataInWave != data, 
			_ => false, 
		};
	}

	private void OnClickGridItem(KurotatoEnemyData data)
	{
		SetCurSelectedData(data);
		int displayGridStartIndex = ScrollView.GetDisplayGridStartIndex();
		int displayGridEndIndex = ScrollView.GetDisplayGridEndIndex();
		for (int i = displayGridStartIndex; i <= displayGridEndIndex; i++)
		{
			ScrollView.UnsafeGetGridProxy(i)?.CheckSelectedStateIsInBigItem(data);
		}
		RefreshDetailInfoView();
	}

	private void CreateBigItemDataList()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		List<KurotatoEnemyDetailBookBigItemData> list = new List<KurotatoEnemyDetailBookBigItemData>();
		List<KurotatoEnemyDetailBookBigItemData> list2 = new List<KurotatoEnemyDetailBookBigItemData>();
		for (int num = 3; num >= 1; num--)
		{
			KurotatoEnemyDetailBookBigItemDataAll kurotatoEnemyDetailBookBigItemDataAll = new KurotatoEnemyDetailBookBigItemDataAll(CurTargetLevel, num);
			if (kurotatoEnemyDetailBookBigItemDataAll.GetMonsterGridItemDataList().Count > 0)
			{
				list.Add(kurotatoEnemyDetailBookBigItemDataAll);
			}
		}
		List<KurotatoWave> waveByLevelId = KurotatoConfig.Instance.GetWaveByLevelId(CurTargetLevel);
		if (waveByLevelId == null || waveByLevelId.Count == 0)
		{
			return;
		}
		foreach (KurotatoWave item2 in waveByLevelId)
		{
			KurotatoWave current = item2;
			if (current.WaveType != 1)
			{
				int wave = current.Wave;
				KurotatoEnemyDetailBookBigItemDataWave item = new KurotatoEnemyDetailBookBigItemDataWave(CurTargetLevel, wave, InitTargetWave);
				list2.Add(item);
			}
		}
		BigItemDataListMap[EKurotatoEnemyDetailBookTabAllOrWave.All] = list;
		BigItemDataListMap[EKurotatoEnemyDetailBookTabAllOrWave.Wave] = list2;
	}

	private void SetCurSelectedData(KurotatoEnemyData? data)
	{
		switch (CurShowAllOrWave)
		{
		case EKurotatoEnemyDetailBookTabAllOrWave.All:
			CurSelectedDataInAll = data;
			break;
		case EKurotatoEnemyDetailBookTabAllOrWave.Wave:
			CurSelectedDataInWave = data;
			break;
		}
		foreach (KurotatoEnemyDetailBookBigItemData item in BigItemDataListMap[CurShowAllOrWave])
		{
			item.CurSelectedGridItemData = null;
			if (item.GetMonsterGridItemDataList().Contains(data))
			{
				item.CurSelectedGridItemData = data;
			}
		}
	}

	private void RefreshView()
	{
		List<KurotatoEnemyDetailBookBigItemData> data = BigItemDataListMap[CurShowAllOrWave];
		ScrollView.RefreshByData(data, keepContentPosition: false, () =>
		{
			switch (CurShowAllOrWave)
			{
			case EKurotatoEnemyDetailBookTabAllOrWave.All:
				OnClickGridItem(CurSelectedDataInAll);
				break;
			case EKurotatoEnemyDetailBookTabAllOrWave.Wave:
				OnClickGridItem(CurSelectedDataInWave);
				ScrollView.ScrollToGridIndexLate(Math.Max(InitTargetWave - 1, 0), playGridAnim: false);
				break;
			}
		});
	}

	private void RefreshDetailInfoView()
	{
		KurotatoEnemyData monsterData = ((CurShowAllOrWave == EKurotatoEnemyDetailBookTabAllOrWave.All) ? CurSelectedDataInAll : CurSelectedDataInWave);
		EnemyInfoPanel?.RefreshMonsterInfoShow(monsterData);
	}

	private void OnCloseClick()
	{
		CloseMe();
	}
}
