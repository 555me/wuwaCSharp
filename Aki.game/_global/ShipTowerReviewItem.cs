using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ShipTowerReviewItem : GridProxyAbstract<ShipTowerReviewItemData>
{
	private static class EChildType
	{
		public const int TxtName = 0;

		public const int TxtScore = 1;

		public const int TextureGrade = 2;

		public const int LevelNumText = 3;

		public const int QuickPassItem = 4;

		public const int SpriteEndless = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerReviewItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerReviewItem shipTowerReviewItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiPanelBase)shipTowerReviewItem).OnBeforeStartAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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

	private ShipTowerReviewItemData ItemData;

	public Action<ShipTowerReviewItemData>? ClickCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUISprite))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Refresh(ShipTowerReviewItemData data, bool isSelected, int gridIndex)
	{
		Refresh(data);
	}

	public void Refresh(ShipTowerReviewItemData data)
	{
		ItemData = data;
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(ItemData.Title, true);
		}
		string textStringId = "GhostShipPointNoColor_Text";
		UUIText text2 = GetText(1);
		LguiUtil.Instance.SetLocalTextNew(text2, textStringId, new _003C_003Ez__ReadOnlySingleElementList<object>(ItemData.Score.ToString()));
		bool flag = ItemData.Grade != null;
		UUITexture texture = GetTexture(2);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag);
		}
		if (flag && ItemData.Grade != null)
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(ItemData.Grade);
			SetTextureByPath(resourcePath, texture);
		}
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(ItemData.IsQuickPass);
		}
		bool stageIsEndlessById = ShipTowerModel.Instance.GetStageIsEndlessById(ItemData.StageId);
		UUISprite? sprite = GetSprite(5);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(stageIsEndlessById);
		}
		UUIText? text3 = GetText(3);
		if (text3 != null)
		{
			((UUIItem)text3).SetUIActive(!stageIsEndlessById);
		}
		if (!stageIsEndlessById)
		{
			int stageOrderIndexById = ShipTowerModel.Instance.GetStageOrderIndexById(ItemData.StageId);
			UUIText? text4 = GetText(3);
			if (text4 != null)
			{
				text4.SetText(stageOrderIndexById.ToString(), true);
			}
		}
	}
}
