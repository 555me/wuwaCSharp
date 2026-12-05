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

public class BabelTowerTeamItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int Button = 0;

		public const int RecommendLevelText = 1;

		public const int RecommendElementText = 2;

		public const int RecommendElementItem1 = 3;

		public const int RecommendElementItem2 = 4;

		public const int TeamHorizontalScrollView = 5;

		public const int TeamItem = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BabelTowerTeamItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BabelTowerTeamItem babelTowerTeamItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0111;
					}
					babelTowerTeamItem.ElementItem1 = new CommonElementItem();
					babelTowerTeamItem.ElementItem2 = new CommonElementItem();
					val2 = babelTowerTeamItem.ElementItem1.CreateByActorAsync(((UActorComponent)babelTowerTeamItem.GetItem(3)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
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
				babelTowerTeamItem.ElementItem1.SetActive(visibility: true);
				val2 = babelTowerTeamItem.ElementItem2.CreateByActorAsync(((UActorComponent)babelTowerTeamItem.GetItem(4)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
					return;
				}
				goto IL_0111;
				IL_0111:
				val.GetResult();
				babelTowerTeamItem.ElementItem2.SetActive(visibility: true);
				babelTowerTeamItem.ElementItemArray.Add(babelTowerTeamItem.ElementItem1);
				babelTowerTeamItem.ElementItemArray.Add(babelTowerTeamItem.ElementItem2);
				babelTowerTeamItem.TeamLayout = new GenericLayout<BabelTowerTeamRoleItem, int>((UUILayoutBase)(object)babelTowerTeamItem.GetHorizontalLayout(5), babelTowerTeamItem.CreateTeamRoleItem);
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

	private CommonElementItem? ElementItem1;

	private CommonElementItem? ElementItem2;

	private readonly List<CommonElementItem> ElementItemArray = new List<CommonElementItem>();

	private GenericLayout<BabelTowerTeamRoleItem, int>? TeamLayout;

	public Action? OnClickBtnCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickButton));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickButton()
	{
		OnClickBtnCallBack?.Invoke();
	}

	private BabelTowerTeamRoleItem CreateTeamRoleItem()
	{
		return new BabelTowerTeamRoleItem();
	}

	public void RefreshItem(List<int> roleList, int instanceId)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		TeamLayout?.RefreshByData(roleList);
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		foreach (CommonElementItem item in ElementItemArray)
		{
			item.SetActive(visibility: false);
		}
		if (config.HasValue)
		{
			InstanceDungeon valueOrDefault = config.GetValueOrDefault();
			for (int i = 0; i < valueOrDefault.RecommendElementLength; i++)
			{
				int num = valueOrDefault.RecommendElement(i);
				if (num != 0)
				{
					ElementItemArray[i].SetActive(visibility: true);
					ElementItemArray[i].Refresh(num, isSelected: false, i);
				}
			}
		}
		int recommendLevel = InstanceDungeonConfig.Instance.GetRecommendLevel(instanceId, WorldLevelModel.Instance.CurWorldLevel);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "BossRushRecommendLevel", new _003C_003Ez__ReadOnlySingleElementList<object>(recommendLevel));
	}

	public void RefreshSkillBranchIcon()
	{
		if (TeamLayout == null)
		{
			return;
		}
		foreach (BabelTowerTeamRoleItem layoutItem in TeamLayout.GetLayoutItemList())
		{
			layoutItem.RefreshSkillBranchIcon();
		}
	}
}
