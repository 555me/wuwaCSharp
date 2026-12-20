using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class WheelTowerBuffCardPanel
{
	public class BuffCard : GridProxyAbstract<int>
	{
		private int BuffId = -1;

		private Action<int, int>? OnToggleClicked;

		protected override void OnRegisterComponent()
		{
			int num = 5;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIExtendToggle));
			num2++;
			span[num2] = (1, typeof(UUITexture));
			num2++;
			span[num2] = (2, typeof(UUIText));
			num2++;
			span[num2] = (3, typeof(UUIText));
			num2++;
			span[num2] = (4, typeof(UUIItem));
			ComponentRegisterInfos = list;
			num2 = 1;
			List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
			CollectionsMarshal.SetCount(list2, num2);
			Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
			num = 0;
			span2[num] = (0, new Action<EToggleState>(OnToggleClick));
			BtnBindInfo = list2;
		}

		public override void Refresh(int data, bool isSelected, int gridIndex)
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			BuffId = data;
			Nullable buffConfigById = WheelTowerConfig.Instance.GetBuffConfigById(data);
			if (buffConfigById.HasValue)
			{
				NewTowerBuff value = buffConfigById.Value;
				SetTextureShowUntilLoaded(value.Icon, GetTexture(1));
				UUIText? text = GetText(2);
				if (text != null)
				{
					value = buffConfigById.Value;
					text.ShowTextNew(value.Name);
				}
				LguiUtil instance = LguiUtil.Instance;
				UUIText? text2 = GetText(3);
				value = buffConfigById.Value;
				string desc = value.Desc;
				value = buffConfigById.Value;
				instance.SetLocalTextNew(text2, desc, value.DescParam());
				UUIItem? item = GetItem(4);
				if (item != null)
				{
					item.SetUIActive(WheelTowerModel.Instance.SelectedBuff == data);
				}
				SetToggleSelect(isSelected: false, isSkipAnim: true);
			}
		}

		public override void OnDeselected(bool fireEvent)
		{
			SetToggleSelect(isSelected: false);
		}

		public void SetToggleCallback(Action<int, int> callback)
		{
			OnToggleClicked = callback;
		}

		public void SetToggleSelect(bool isSelected, bool isSkipAnim = false)
		{
			GetExtendToggle(0).SetToggleStateForce((EToggleState)(isSelected ? 1 : 0), false, false, isSkipAnim);
		}

		private void OnToggleClick(EToggleState state)
		{
			OnToggleClicked?.Invoke(BuffId, GridIndex);
		}
	}
}
