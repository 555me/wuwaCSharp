using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Character.MobilityKit.Mech.uiABP;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MechaTestPanel : UiPanelBase
{
	private enum EComponent
	{
		StateText,
		CameraText,
		IdleButton,
		DiyButton,
		HeadButton,
		UpperBodyButton,
		LowerBodyButton,
		WeaponButton,
		PropellerButton,
		ChangeInput,
		ChangeButton,
		DyeColorInput,
		DyeColorButton,
		ChromaInput,
		ChromaButton,
		ChangePartInput,
		ChangePartButton
	}

	private readonly (EComponent Button, EPerformanceMechaState State, string Desc)[] ButtonInfos = new (EComponent, EPerformanceMechaState, string)[7]
	{
		(EComponent.IdleButton, EPerformanceMechaState.MechaIdle, "首页待机"),
		(EComponent.DiyButton, EPerformanceMechaState.MechaDiy, "Diy"),
		(EComponent.HeadButton, EPerformanceMechaState.MechaPart_Head, "头部部件"),
		(EComponent.UpperBodyButton, EPerformanceMechaState.MechaPart_UpperBody, "上身部件"),
		(EComponent.LowerBodyButton, EPerformanceMechaState.MechaPart_LowerBody, "下身部件"),
		(EComponent.WeaponButton, EPerformanceMechaState.MechaPart_Weapon, "武器部件"),
		(EComponent.PropellerButton, EPerformanceMechaState.MechaPart_Propeller, "推进器部件")
	};

	private readonly Dictionary<EComponent, ButtonItem> ButtonItems = new Dictionary<EComponent, ButtonItem>();

	private EPerformanceMechaState CurState = EPerformanceMechaState.MechaIdle;

	private Action<EMechaStateType>? CameraSwitcher;

	private Func<MechaSuitData>? SuitDataGetter;

	private Action<int>? MechaChanger;

	private SkeletalObserverHandle? ModelHandle;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUITextInputComponent)),
			(10, typeof(UUIItem)),
			(11, typeof(UUITextInputComponent)),
			(12, typeof(UUIItem)),
			(13, typeof(UUITextInputComponent)),
			(14, typeof(UUIItem)),
			(15, typeof(UUITextInputComponent)),
			(16, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		(EComponent, EPerformanceMechaState, string)[] buttonInfos = ButtonInfos;
		for (int i = 0; i < buttonInfos.Length; i++)
		{
			(EComponent, EPerformanceMechaState, string) tuple = buttonInfos[i];
			ButtonItem buttonItem = new ButtonItem(GetItem((int)tuple.Item1));
			buttonItem.SetText(tuple.Item3);
			EPerformanceMechaState state = tuple.Item2;
			buttonItem.SetFunction((int _) =>
			{
				SetState(state);
			});
			ButtonItems[tuple.Item1] = buttonItem;
		}
		CreateActionButton(EComponent.ChangeButton, "换机体", OnChangeMecha);
		CreateActionButton(EComponent.ChangePartButton, "换部件", OnChangePart);
		CreateActionButton(EComponent.DyeColorButton, "上染色", OnApplyDyeColor);
		CreateActionButton(EComponent.ChromaButton, "上炫彩", OnApplyChroma);
	}

	protected override void OnBeforeDestroy()
	{
		foreach (ButtonItem value in ButtonItems.Values)
		{
			value.Destroy();
		}
		ButtonItems.Clear();
		ModelHandle = null;
	}

	public void SetModelHandle(SkeletalObserverHandle? handle)
	{
		ModelHandle = handle;
	}

	public void SetCameraSwitcher(Action<EMechaStateType> cameraSwitcher)
	{
		CameraSwitcher = cameraSwitcher;
	}

	public void SetMechaChanger(Func<MechaSuitData> suitDataGetter, Action<int> mechaChanger)
	{
		SuitDataGetter = suitDataGetter;
		MechaChanger = mechaChanger;
	}

	public void SetState(EPerformanceMechaState state)
	{
		CurState = state;
		MechaSystemUtil.SetMechaState(ModelHandle, state);
		CameraSwitcher?.Invoke((EMechaStateType)state);
		Refresh();
	}

	private void Refresh()
	{
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText("当前状态：" + GetStateDesc(CurState), true);
		}
		UiCameraHandleData lastHandleData = UiCameraModel.Instance.GetLastHandleData();
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText("相机状态：" + lastHandleData?.GetHandleName(), true);
		}
		bool flag = CurState == EPerformanceMechaState.MechaDiy;
		bool flag2 = !flag && CurState != EPerformanceMechaState.MechaIdle;
		(EComponent, EPerformanceMechaState, string)[] buttonInfos = ButtonInfos;
		for (int i = 0; i < buttonInfos.Length; i++)
		{
			(EComponent, EPerformanceMechaState, string) tuple = buttonInfos[i];
			bool uiActive;
			if (tuple.Item1 == EComponent.IdleButton)
			{
				uiActive = flag;
			}
			else
			{
				uiActive = ((tuple.Item1 != EComponent.DiyButton) ? ((flag | flag2) && tuple.Item2 != CurState) : (!flag));
			}
			ButtonItems.GetValueOrDefault(tuple.Item1)?.SetUiActive(uiActive);
		}
	}

	private string GetStateDesc(EPerformanceMechaState state)
	{
		return GetStateInfo(state)?.Desc ?? state.ToString();
	}

	private void CreateActionButton(EComponent button, string desc, Action onClick)
	{
		ButtonItem buttonItem = new ButtonItem(GetItem((int)button));
		buttonItem.SetText(desc);
		buttonItem.SetFunction((int _) =>
		{
			onClick();
		});
		ButtonItems[button] = buttonItem;
	}

	private void OnChangeMecha()
	{
		int num = ParseInputId(EComponent.ChangeInput);
		if (!MechaSystemConfig.Instance.GetMechaModelConfig(num).HasValue)
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)98, "测试界面输入的机体Id不存在", new ReadOnlySpan<(string, object)>(("机体Id", (object)num)));
		}
		else
		{
			MechaChanger?.Invoke(num);
		}
	}

	private void OnApplyDyeColor()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		int dyeColorId = ParseInputId(EComponent.DyeColorInput);
		Nullable dyeColorConfig = MechaSystemConfig.Instance.GetDyeColorConfig(dyeColorId);
		if (!dyeColorConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)98, "测试界面输入的染色Id不存在", new ReadOnlySpan<(string, object)>(("染色Id", (object)dyeColorId)));
			return;
		}
		MechaDyeColor value = dyeColorConfig.Value;
		int zoneId = value.ZoneId;
		value = dyeColorConfig.Value;
		ApplyPaint(value.PartTypeId, (MechaPartPaintData paint) =>
		{
			paint.SetZoneColor(zoneId, dyeColorId);
		});
	}

	private void OnApplyChroma()
	{
		if (!TryParseInputPair(EComponent.ChromaInput, out var partTypeId, out var chromaId))
		{
			return;
		}
		if (!MechaSystemConfig.Instance.GetChromaConfig(chromaId).HasValue)
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)98, "测试界面输入的炫彩Id不存在", new ReadOnlySpan<(string, object)>(("炫彩Id", (object)chromaId)));
			return;
		}
		ApplyPaint(partTypeId, (MechaPartPaintData paint) =>
		{
			paint.SetChromaId(chromaId);
		});
	}

	private void OnChangePart()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		int num = ParseInputId(EComponent.ChangePartInput);
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(num);
		if (!partConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)98, "测试界面输入的部件Id不存在", new ReadOnlySpan<(string, object)>(("部件Id", (object)num)));
			return;
		}
		MechaSuitData suitData = GetSuitData();
		if (suitData != null)
		{
			MechaPart value = partConfig.Value;
			int partTypeId = value.PartTypeId;
			suitData.SetPartId(partTypeId, num);
			MechaSystemUtil.ReplaceMechaPart(ModelHandle, new MechaPartLoadParam
			{
				PartTypeId = partTypeId,
				PartId = num
			});
		}
	}

	private void ApplyPaint(int partTypeId, Action<MechaPartPaintData> apply)
	{
		MechaSuitData suitData = GetSuitData();
		if (suitData != null)
		{
			int partId = suitData.GetPartId(partTypeId);
			if (partId == 0)
			{
				Log.Instance.Error((ELogModule)357, (ELogAuthor)98, "测试界面输入的部位没有装配部件", new ReadOnlySpan<(string, object)>(("部位Id", (object)partTypeId)));
				return;
			}
			MechaPartPaintData orCreatePartPaint = suitData.GetOrCreatePartPaint(partId);
			apply(orCreatePartPaint);
			MechaSystemUtil.ReplaceMechaPart(ModelHandle, new MechaPartLoadParam
			{
				PartTypeId = partTypeId,
				PartId = partId,
				ChromaId = orCreatePartPaint.GetChromaId(),
				ZoneColors = orCreatePartPaint.GetZoneColors()
			});
		}
	}

	private MechaSuitData? GetSuitData()
	{
		return SuitDataGetter?.Invoke();
	}

	private int ParseInputId(EComponent input)
	{
		UUITextInputComponent? inputText = GetInputText((int)input);
		if (!int.TryParse(((inputText != null) ? inputText.GetText() : null)?.Trim(), out var result))
		{
			return 0;
		}
		return result;
	}

	private bool TryParseInputPair(EComponent input, out int partTypeId, out int configId)
	{
		partTypeId = 0;
		configId = 0;
		UUITextInputComponent? inputText = GetInputText((int)input);
		string text = ((inputText != null) ? inputText.GetText() : null);
		string[] array = text?.Split(',');
		if (array == null || array.Length != 2 || !int.TryParse(array[0].Trim(), out partTypeId) || !int.TryParse(array[1].Trim(), out configId))
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)98, "测试界面输入格式应为“部位Id,配置Id”", new ReadOnlySpan<(string, object)>(("输入", (object)text)));
			return false;
		}
		return true;
	}

	private (EComponent Button, EPerformanceMechaState State, string Desc)? GetStateInfo(EPerformanceMechaState state)
	{
		(EComponent, EPerformanceMechaState, string)[] buttonInfos = ButtonInfos;
		for (int i = 0; i < buttonInfos.Length; i++)
		{
			(EComponent, EPerformanceMechaState, string) value = buttonInfos[i];
			if (value.Item2 == state)
			{
				return value;
			}
		}
		return null;
	}
}
