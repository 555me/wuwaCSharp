using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ShipTowerStageItem : UiPanelBase
{
	private static class EChildType
	{
		public const int ItemLocked = 0;

		public const int ItemUnlocked = 1;

		public const int ItemPassed = 2;

		public const int TxtStageOrderId = 3;

		public const int TxtScore = 4;

		public const int TxtTitle = 5;

		public const int SpriteCurrent = 6;

		public const int TexScoreGrade = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerStageItem _003C_003E4__this;

		public int data;

		public UUIItem item;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerStageItem shipTowerStageItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					shipTowerStageItem.ItemDataId = data;
					UniTask val = shipTowerStageItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__2>(ref val2, ref this);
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

	protected int ItemDataId;

	[AsyncStateMachine(typeof(_003CInit_003Ed__2))]
	public UniTask Init(UUIItem item, int data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUISprite)),
			(7, typeof(UUITexture))
		};
	}

	protected override void OnBeforeShow()
	{
		UpdateData();
	}

	public void UpdateData()
	{
		ShipTowerStageData stageDataById = ShipTowerModel.Instance.GetStageDataById(ItemDataId);
		if (stageDataById != null)
		{
			bool flag = stageDataById.IsUnLocked();
			bool uIActive = stageDataById.IsPassed();
			bool uIActive2 = stageDataById.IsCurrent();
			GetItem(1).SetUIActive(flag);
			GetItem(0).SetUIActive(!flag);
			GetItem(2).SetUIActive(uIActive);
			GetText(3).SetText(stageDataById.OrderIndex.ToString(), true);
			GetText(5).ShowTextNew(stageDataById.TitleKey);
			((UUIItem)GetSprite(6)).SetUIActive(uIActive2);
			string stageGradeResIdByScore = stageDataById.GetStageGradeResIdByScore(stageDataById.CurrentScore);
			bool flag2 = stageGradeResIdByScore != null;
			UUITexture texture = GetTexture(7);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(flag2);
			}
			if (flag2 && stageGradeResIdByScore != null)
			{
				string resourcePath = UiResourceConfig.Instance.GetResourcePath(stageGradeResIdByScore);
				SetTextureByPath(resourcePath, texture);
			}
			bool flag3 = stageDataById.CurrentScore > 0;
			UUIText text = GetText(4);
			((UUIItem)text).SetUIActive(flag3);
			if (flag3)
			{
				string textStringId = "GhostShipPoint_Text";
				LguiUtil.Instance.SetLocalTextNew(text, textStringId, new _003C_003Ez__ReadOnlySingleElementList<object>(stageDataById.CurrentScore.ToString()));
			}
		}
	}
}
