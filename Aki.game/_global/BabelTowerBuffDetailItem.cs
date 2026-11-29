using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BabelTowerBuffDetailItem : UiPanelBase
{
	private class EComponents
	{
		public const int NameText = 0;

		public const int QualityBgTexture = 1;

		public const int ItemIconTexture = 2;

		public const int QualityNiagara = 3;

		public const int ContentItem = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BabelTowerBuffDetailItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BabelTowerBuffDetailItem babelTowerBuffDetailItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					babelTowerBuffDetailItem.StarAndDescItem = new BabelTowerBuffStarAndDescItem();
					UniTask val = babelTowerBuffDetailItem.StarAndDescItem.CreateThenShowByResourceIdAsync("UiItem_TipsBuff", babelTowerBuffDetailItem.GetItem(4));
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

	private BabelTowerBuffStarAndDescItem? StarAndDescItem;

	private IBabelTowerBuffItemData? Data;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUINiagara));
		ComponentRegisterInfos = list;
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

	public void Update(IBabelTowerBuffItemData data)
	{
		Data = data;
		Refresh();
	}

	public void Refresh()
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		if (Data != null)
		{
			string text = null;
			string text2 = null;
			string text3 = null;
			int num = 0;
			if (Data.IsDeTerm)
			{
				BabelTowerDeTerm value = ConfigBabelTowerDeTermById.GetConfig(Data.Id, true).Value;
				text = value.NameText;
				text2 = value.Texture;
				text3 = value.DesText;
				num = value.Star;
			}
			else
			{
				BabelTowerBuff value2 = ConfigBabelTowerBuffById.GetConfig(Data.Id, true).Value;
				text = value2.NameText;
				text2 = value2.Texture;
				text3 = value2.DesText;
				num = value2.Star;
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(0), text);
			StarAndDescItem.Refresh(num.ToString(), Data.ShowStar == true, text3);
			SetTextureByPath(text2, GetTexture(2));
			int num2 = BabelTowerModel.Instance.CoverStarNumToQualityId(num);
			string resourcePath = UiResourceConfig.Instance.GetResourcePath($"T_TipsQualityTypeLevel{num2}");
			SetTextureByPath(resourcePath, GetTexture(1));
			QualityInfo value3 = InventoryConfig.Instance.GetItemQualityConfig(num2).Value;
			FColor color = FColor.FromHex(value3.QualityColor);
			UUINiagara? uiNiagara = GetUiNiagara(3);
			((UUIItem)uiNiagara).SetColor(color);
			uiNiagara.ActivateSystem(true);
		}
	}
}
