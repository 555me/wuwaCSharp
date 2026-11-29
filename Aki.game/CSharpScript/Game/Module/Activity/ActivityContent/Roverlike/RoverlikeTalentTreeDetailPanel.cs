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

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeTalentTreeDetailPanel : UiPanelBase
{
	private class EComponentDefine
	{
		public const int TxtName = 0;

		public const int SprIcon = 1;

		public const int PnlCurLevel = 2;

		public const int PnlNextLevel = 3;

		public const int TxtCost = 4;

		public const int BtnUpgrade = 5;

		public const int TxtConfirm = 6;

		public const int PnlCostNor = 7;

		public const int TexCostIcon = 8;

		public const int PnlMaxLevel = 9;

		public const int PnlActivateCondition = 10;

		public const int TxtActivateCondition = 11;

		public const int PnlCost = 12;

		public const int TexIcon = 13;

		public const int TxtNameLevel = 14;

		public const int SprType = 15;

		public const int TxtType = 16;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoverlikeTalentTreeDetailPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoverlikeTalentTreeDetailPanel roverlikeTalentTreeDetailPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roverlikeTalentTreeDetailPanel.CurLevelItem = new RoverlikeTalentTreeLevelDescItem();
					roverlikeTalentTreeDetailPanel.NextLevelItem = new RoverlikeTalentTreeLevelDescItem();
					roverlikeTalentTreeDetailPanel.AddChild(roverlikeTalentTreeDetailPanel.CurLevelItem);
					roverlikeTalentTreeDetailPanel.AddChild(roverlikeTalentTreeDetailPanel.NextLevelItem);
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						roverlikeTalentTreeDetailPanel.CurLevelItem.OnlyCreateByActorAsync(((UActorComponent)roverlikeTalentTreeDetailPanel.GetItem(2)).GetOwner()),
						roverlikeTalentTreeDetailPanel.NextLevelItem.OnlyCreateByActorAsync(((UActorComponent)roverlikeTalentTreeDetailPanel.GetItem(3)).GetOwner())
					});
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

	private RoverlikeTalentNodeData? Data;

	private RoverlikeTalentTreeLevelDescItem? CurLevelItem;

	private RoverlikeTalentTreeLevelDescItem? NextLevelItem;

	public Action<RoverlikeTalentNodeData>? OnUnlockSuccess;

	private RoverlikeTalentTreeData? TreeData => RoverlikeActivityController.Instance.GetCurrentActivityData()?.TalentTreeData;

	protected override void OnRegisterComponent()
	{
		int num = 17;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUITexture));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUISprite));
		num2++;
		span[num2] = (16, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(OnClickBtnUpgrade));
		BtnBindInfo = list2;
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

	public void Refresh(RoverlikeTalentNodeData data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		RoverlikeTalentTreeData treeData = TreeData;
		if (treeData != null)
		{
			RoverRogueTalentTree headConfig = data.HeadConfig;
			LguiUtil.Instance.SetLocalTextNew(GetText(0), headConfig.Name);
			UUIText? text = GetText(14);
			if (text != null)
			{
				text.SetText($"{data.CurLevel}/{data.MaxLevel}", true);
			}
			int column = headConfig.Column;
			string textStringId;
			string text2;
			if (column <= 2)
			{
				textStringId = "RoverRogue_TalentTree_TypeLeft";
				text2 = "57a2b6";
			}
			else if (column <= 4)
			{
				textStringId = "RoverRogue_TalentTree_TypeMiddle";
				text2 = "bd655c";
			}
			else
			{
				textStringId = "RoverRogue_TalentTree_TypeRight";
				text2 = "5d4ac0";
			}
			LguiUtil.Instance.TrySetLocalTextNew(GetText(16), textStringId);
			UUISprite? sprite = GetSprite(15);
			if (sprite != null)
			{
				((UUIItem)sprite).SetColor(FColor.FromHex(text2));
			}
			Nullable currentLevelConfig = data.CurrentLevelConfig;
			object obj;
			if (!currentLevelConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				RoverRogueTalentTree valueOrDefault = currentLevelConfig.GetValueOrDefault();
				obj = valueOrDefault.Icon;
			}
			if (obj == null)
			{
				obj = headConfig.Icon;
			}
			string text3 = (string)obj;
			bool flag = text3.Contains("Atlas");
			UUITexture texture = GetTexture(13);
			((UUIItem)texture).SetUIActive(!flag);
			UUISprite sprite2 = GetSprite(1);
			((UUIItem)sprite2).SetUIActive(flag);
			if (flag)
			{
				SetSpriteByPath(text3, sprite2, setSize: false);
			}
			else
			{
				SetTextureByPath(text3, texture);
			}
			bool flag2 = data.CurLevel > 0;
			GetItem(2).SetUIActive(flag2);
			if (flag2)
			{
				CurLevelItem?.SetContent(data.CurLevel, data.CurrentDescTextId, data.CurrentDescParams);
			}
			bool flag3 = !data.IsMaxLevel;
			GetItem(3).SetUIActive(flag3);
			if (flag3)
			{
				NextLevelItem?.SetTitle((data.CurLevel > 0) ? "PrefabTextItem_124464148_Text" : "RoverRogue_TalentTreeUnlockShow");
				NextLevelItem?.SetContent(data.CurLevel + 1, data.NextLevelDescTextId, data.NextLevelDescParams);
			}
			int nextLevelCost = data.NextLevelCost;
			bool flag4 = treeData.GetTalentCoinNum() >= nextLevelCost;
			UUIText text4 = GetText(4);
			text4.SetText(nextLevelCost.ToString(), true);
			bool flag5 = !flag4;
			Nullable val = ((UUIItem)text4).changeColor;
			((UUIItem)text4).SetChangeColor(flag5, ref val);
			SetItemIcon(GetTexture(8), treeData.TalentPointItemId);
			LguiUtil.Instance.TrySetLocalTextNew(GetText(6), "RoverRogue_TalentTree_Activate");
			RefreshStatePanels(data, treeData);
		}
	}

	private void RefreshStatePanels(RoverlikeTalentNodeData data, RoverlikeTalentTreeData treeData)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		ERoverlikeTalentNodeState state = data.State;
		bool isServerUnlocked = data.IsServerUnlocked;
		if (state == ERoverlikeTalentNodeState.Lock && !isServerUnlocked)
		{
			SetCostActive(isActive: false);
			UUIItem val = ((ULGUIBehaviour)GetButton(5)).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(false);
			}
			GetItem(10).SetUIActive(true);
			GetItem(9).SetUIActive(false);
			return;
		}
		switch (state)
		{
		case ERoverlikeTalentNodeState.Lock:
		{
			SetCostActive(isActive: true);
			UUIItem val3 = ((ULGUIBehaviour)GetButton(5)).RootUIComp.Get();
			if (val3 != null)
			{
				val3.SetUIActive(true);
			}
			GetItem(10).SetUIActive(false);
			GetItem(9).SetUIActive(false);
			break;
		}
		case ERoverlikeTalentNodeState.Unlock:
		{
			SetCostActive(isActive: true);
			UUIItem val4 = ((ULGUIBehaviour)GetButton(5)).RootUIComp.Get();
			if (val4 != null)
			{
				val4.SetUIActive(true);
			}
			GetItem(10).SetUIActive(false);
			GetItem(9).SetUIActive(false);
			break;
		}
		default:
		{
			SetCostActive(isActive: false);
			UUIItem val2 = ((ULGUIBehaviour)GetButton(5)).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(false);
			}
			GetItem(10).SetUIActive(false);
			GetItem(9).SetUIActive(true);
			break;
		}
		}
	}

	private void SetCostActive(bool isActive)
	{
		GetItem(12).SetUIActive(isActive);
		GetItem(7).SetUIActive(isActive);
	}

	private void OnClickBtnUpgrade()
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		RoverlikeTalentNodeData data = Data;
		RoverlikeTalentTreeData treeData = TreeData;
		if (data == null || treeData == null)
		{
			return;
		}
		if (!treeData.IsTalentCanUnlock(data))
		{
			if (data.IsServerUnlocked && !data.IsMaxLevel && treeData.GetTalentCoinNum() < data.NextLevelCost)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("RoverRogue_InsufficientTalent");
			}
			return;
		}
		string nextDescTextId = data.NextLevelDescTextId;
		List<string> nextDescParams = data.NextLevelDescParams;
		RoverlikeController instance = RoverlikeController.Instance;
		RoverRogueTalentTree headConfig = data.HeadConfig;
		instance.RequestUnlockTalentNode(headConfig.Id, () =>
		{
			Refresh(data);
			OnUnlockSuccess?.Invoke(data);
			RoverlikeTalentUnlockViewParam param = new RoverlikeTalentUnlockViewParam
			{
				DescTextId = nextDescTextId,
				DescParams = new List<string>(nextDescParams)
			};
			UiManager.Instance.OpenView(EUiViewName.RoverlikeTalentTreeUnlockView, param);
		});
	}
}
