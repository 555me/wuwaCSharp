using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WeeklyRogueTokenInfoPanel : UiPanelBase
{
	private enum EWeeklyRogueTokenInfoPanelDefine
	{
		ItemArtifact,
		TxtCoreToken,
		CoreTokenLayout,
		CoreTokenItem,
		TokenLayout,
		TokenItem,
		EmptyItem,
		TokenTips,
		ArtifactTips
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WeeklyRogueTokenInfoPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WeeklyRogueTokenInfoPanel weeklyRogueTokenInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					weeklyRogueTokenInfoPanel.ArtifactGrid = new WeeklyRogueArtifactGrid();
					weeklyRogueTokenInfoPanel.ArtifactGrid.OnSelectedChange = weeklyRogueTokenInfoPanel.OnTokenSelectedChange;
					list.Add(weeklyRogueTokenInfoPanel.ArtifactGrid.CreateThenShowByActorAsync(((UActorComponent)weeklyRogueTokenInfoPanel.GetItem(0)).GetOwner()));
					weeklyRogueTokenInfoPanel.CoreTokenLayout = new GenericLayout<WeeklyRogueTokenInfoGrid, int>((UUILayoutBase)(object)weeklyRogueTokenInfoPanel.GetHorizontalLayout(2), weeklyRogueTokenInfoPanel.CreateTokenItem);
					weeklyRogueTokenInfoPanel.TokenLayout = new GenericLayout<WeeklyRogueTokenInfoGrid, int>((UUILayoutBase)(object)weeklyRogueTokenInfoPanel.GetGridLayout(4), weeklyRogueTokenInfoPanel.CreateTokenItem);
					weeklyRogueTokenInfoPanel.TokenItem = new WeeklyRogueTokenItem();
					list.Add(weeklyRogueTokenInfoPanel.TokenItem.CreateByActorAsync(((UActorComponent)weeklyRogueTokenInfoPanel.GetItem(7)).GetOwner()));
					weeklyRogueTokenInfoPanel.ArtifactItem = new WeeklyRogueArtifactItem();
					list.Add(weeklyRogueTokenInfoPanel.ArtifactItem.CreateByActorAsync(((UActorComponent)weeklyRogueTokenInfoPanel.GetItem(8)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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
				weeklyRogueTokenInfoPanel.ArtifactItem.SetInteractive(bActive: false);
				weeklyRogueTokenInfoPanel.TokenItem.SetInteractive(bActive: false);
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

	protected GenericLayout<WeeklyRogueTokenInfoGrid, int>? CoreTokenLayout;

	protected WeeklyRogueArtifactGrid? ArtifactGrid;

	protected GenericLayout<WeeklyRogueTokenInfoGrid, int>? TokenLayout;

	protected WeeklyRogueTokenItem? TokenItem;

	protected WeeklyRogueArtifactItem? ArtifactItem;

	protected int SelectOnTokenId = -1;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIHorizontalLayout)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIGridLayout)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RefreshArtifact();
		RefreshCoreBuff();
		RefreshBuff();
		ArtifactGrid?.OnSelected(fireEvent: true);
	}

	private void OnTokenSelectedChange(int tokenId, bool selectOn)
	{
		if (selectOn)
		{
			RefreshSelectOn(tokenId);
		}
	}

	private bool OnCanExecuteChange(object data, bool isForceSelected, EToggleState state)
	{
		return (int)data > 0;
	}

	private WeeklyRogueTokenInfoGrid CreateTokenItem()
	{
		WeeklyRogueTokenInfoGrid weeklyRogueTokenInfoGrid = new WeeklyRogueTokenInfoGrid();
		weeklyRogueTokenInfoGrid.BindOnCanExecuteChange(OnCanExecuteChange);
		weeklyRogueTokenInfoGrid.OnSelectedChange = OnTokenSelectedChange;
		return weeklyRogueTokenInfoGrid;
	}

	private void RefreshSelectOn(int tokenId)
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		RogueWeeklyBuffPool value;
		if (SelectOnTokenId > 0)
		{
			Nullable rogueWeeklyBuffPool = WeeklyRogueConfig.Instance.GetRogueWeeklyBuffPool(SelectOnTokenId);
			if (!rogueWeeklyBuffPool.HasValue)
			{
				return;
			}
			value = rogueWeeklyBuffPool.Value;
			switch (value.BuffType)
			{
			case 1:
				ArtifactGrid?.OnDeselected(fireEvent: false);
				break;
			case 2:
				CoreTokenLayout?.GetLayoutItemByKey(SelectOnTokenId)?.OnDeselected(fireEvent: false);
				break;
			default:
				TokenLayout?.GetLayoutItemByKey(SelectOnTokenId)?.OnDeselected(fireEvent: false);
				break;
			}
		}
		Nullable rogueWeeklyBuffPool2 = WeeklyRogueConfig.Instance.GetRogueWeeklyBuffPool(tokenId);
		if (rogueWeeklyBuffPool2.HasValue)
		{
			value = rogueWeeklyBuffPool2.Value;
			if (value.BuffType == 1)
			{
				TokenItem?.SetActive(visibility: false);
				ArtifactItem?.UpdateByConfigId(tokenId);
				ArtifactItem?.SetActive(visibility: true);
			}
			else
			{
				ArtifactItem?.SetActive(visibility: false);
				TokenItem?.UpdateByConfigId(tokenId);
				TokenItem?.SetActive(visibility: true);
			}
			SelectOnTokenId = tokenId;
		}
	}

	private void RefreshArtifact()
	{
		int artifactBuffId = WeeklyRogueModel.Instance.GetArtifactBuffId();
		ArtifactGrid?.Refresh(artifactBuffId, isSelected: true, 0);
	}

	private void RefreshCoreBuff()
	{
		int artifactBuffId = WeeklyRogueModel.Instance.GetArtifactBuffId();
		List<int> coreTokenIdListByArtifactId = WeeklyRogueModel.Instance.GetCoreTokenIdListByArtifactId(artifactBuffId);
		List<int> buffIdListByType = WeeklyRogueModel.Instance.GetBuffIdListByType(EWeeklyRogueBuffType.CoreToken);
		List<int> list = new List<int>();
		for (int i = 0; i < coreTokenIdListByArtifactId.Count; i++)
		{
			if (i < buffIdListByType.Count)
			{
				list.Add(buffIdListByType[i]);
			}
			else
			{
				list.Add(0);
			}
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "WeRogueOverviewCoreBuff", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { buffIdListByType.Count, coreTokenIdListByArtifactId.Count }));
		CoreTokenLayout?.RefreshByData(list);
	}

	private void RefreshBuff()
	{
		List<int> buffIdListByType = WeeklyRogueModel.Instance.GetBuffIdListByType(EWeeklyRogueBuffType.Token);
		List<int> buffIdListByType2 = WeeklyRogueModel.Instance.GetBuffIdListByType(EWeeklyRogueBuffType.Modifier);
		buffIdListByType.AddRange(buffIdListByType2);
		TokenLayout?.SetActive(buffIdListByType.Count > 0);
		if (buffIdListByType.Count > 0)
		{
			TokenLayout?.RefreshByData(buffIdListByType);
		}
		GetItem(6).SetUIActive(buffIdListByType.Count == 0);
	}
}
