using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Game.Module.VehicleSystem.Data;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace Aki.Game.Module.VehicleSystem.View.Item;

public sealed class VehicleSwitchSelectedSystemPanelItem(VehicleSystemDisplayData displayData) : UiPanelBase
{
	private static class EComponents
	{
		public const int TxtName = 0;

		public const int TexVehicleCard = 1;

		public const int TexVehicleIcon = 2;

		public const int TexVehicleCardShadow1 = 3;

		public const int TexVehicleCardShadow2 = 4;

		public const int TexSelectedVehicleBg = 5;
	}

	private UUIText TxtName => GetText(0);

	private UUITexture TexVehicleCard => GetTexture(1);

	private UUITexture TexVehicleIcon => GetTexture(2);

	private UUITexture TexVehicleCardShadow1 => GetTexture(3);

	private UUITexture TexVehicleCardShadow2 => GetTexture(4);

	private UUITexture TexSelectedVehicleBg => GetTexture(5);

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override UniTask OnBeforeStartAsync()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		LguiUtil.Instance.SetLocalTextNew(TxtName, displayData.TitleTextId);
		return UniTask.WhenAll(new UniTask[5]
		{
			SetTextureAsync(displayData.IconPath, TexVehicleIcon),
			SetTextureAsync(displayData.CardBasePath, TexVehicleCard),
			SetTextureAsync(displayData.CardGhostPath, TexVehicleCardShadow1),
			SetTextureAsync(displayData.CardGhostPath, TexVehicleCardShadow2),
			SetTextureAsync(displayData.BackgroundWireframePath, TexSelectedVehicleBg)
		});
	}
}
