using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using Google.Protobuf;

[Controller(0)]
public class InfoDisplayController : ControllerBase
{
	public enum EInfoDisplayViewEnum
	{
		TypeOne = 1,
		TypeTwo,
		TypeThree,
		TypeFour,
		TypeFive
	}

	private double LastOpenTime;

	public const int INFO_DISPLAY_ITEM_TYPE = 12;

	private static InfoDisplayController? _Instance;

	public static InfoDisplayController Instance => _Instance;

	public bool OpenInfoDisplay(int reactId, TOpenViewCallBack? finishCallback = null, object? param = null, bool inPlot = false, ELayerType? layerType = null, string? extraTopDesc = null)
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.InfoDisplayTypeOneView) || UiManager.Instance.IsViewOpen(EUiViewName.InfoDisplayTypeTwoView) || UiManager.Instance.IsViewOpen(EUiViewName.InfoDisplayTypeThreeView) || UiManager.Instance.IsViewOpen(EUiViewName.InfoDisplayTypeFourNewView) || UiManager.Instance.IsViewOpen(EUiViewName.InfoDisplayTypeFiveView))
		{
			return false;
		}
		int? intConfig = ConfigCommonParamById.GetIntConfig("infodisplay_use_item_cd");
		if (LastOpenTime != 0.0)
		{
			double num = Time.Instance.Now - LastOpenTime;
			if (intConfig.HasValue && num <= (double)(intConfig.Value * 1000))
			{
				GenericPromptController.Instance.ShowPromptByCode("InDisplayCd");
				return false;
			}
		}
		InfoDisplayModel.Instance.ClearGroupInfo();
		InfoDisplayModel.Instance.SetCurrentOpenInformationId(reactId);
		InfoDisplayModel.Instance.SetExtraTopDesc(extraTopDesc);
		int infoDisplayType = InfoDisplayModuleConfig.Instance.GetInfoDisplayType(reactId);
		EUiViewName? infoDisplayViewName = GetInfoDisplayViewName(infoDisplayType);
		if (infoDisplayViewName.HasValue)
		{
			if (inPlot)
			{
				UiManager.Instance.OpenViewByPlot(infoDisplayViewName.Value, param, finishCallback);
			}
			else if (layerType.HasValue)
			{
				UiManager.Instance.OpenViewWithLayer(infoDisplayViewName.Value, layerType.Value, null, finishCallback);
			}
			else
			{
				UiManager.Instance.OpenView(infoDisplayViewName.Value, null, finishCallback);
			}
		}
		LastOpenTime = Time.Instance.Now;
		return true;
	}

	private EUiViewName? GetInfoDisplayViewName(int type)
	{
		return type switch
		{
			1 => (EUiViewName?)EUiViewName.InfoDisplayTypeOneView, 
			2 => EUiViewName.InfoDisplayTypeTwoView, 
			3 => EUiViewName.InfoDisplayTypeThreeView, 
			4 => EUiViewName.InfoDisplayTypeFourNewView, 
			5 => EUiViewName.InfoDisplayTypeFiveView, 
			_ => null, 
		};
	}

	public bool OpenInfoDisplayGroup(int groupId, TOpenViewCallBack? finishCallback = null, object? param = null, bool inPlot = false, ELayerType? layerType = null)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigInfoDisplayGroupById.GetConfig(groupId, true);
		if (config.HasValue)
		{
			InfoDisplayGroup value = config.Value;
			if (value.InfoListLength != 0)
			{
				List<int> list = new List<int>();
				int num = 0;
				while (true)
				{
					int num2 = num;
					value = config.Value;
					if (num2 >= value.InfoListLength)
					{
						break;
					}
					value = config.Value;
					list.Add(value.InfoList(num));
					num++;
				}
				int infoDisplayType = InfoDisplayModuleConfig.Instance.GetInfoDisplayType(list[0]);
				if (infoDisplayType != 1 && infoDisplayType != 3)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("groupId", groupId);
					buffer[1] = ("type", infoDisplayType);
					instance.Error((ELogModule)163, (ELogAuthor)75, "信息展示组配置错误，仅支持类型1和3", (ReadOnlySpan<(string, object)>)buffer);
					return false;
				}
				foreach (int item in list)
				{
					int infoDisplayType2 = InfoDisplayModuleConfig.Instance.GetInfoDisplayType(item);
					if (infoDisplayType2 != infoDisplayType)
					{
						Log instance2 = Log.Instance;
						_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
						buffer2[0] = ("groupId", groupId);
						buffer2[1] = ("infoId", item);
						buffer2[2] = ("type", infoDisplayType2);
						buffer2[3] = ("groupType", infoDisplayType);
						instance2.Error((ELogModule)163, (ELogAuthor)75, "信息展示组配置错误，组内信息类型不一致", (ReadOnlySpan<(string, object)>)buffer2);
						return false;
					}
				}
				bool flag = OpenInfoDisplay(list[0], finishCallback, param, inPlot, layerType);
				if (flag)
				{
					InfoDisplayModel.Instance.SetGroupInfo(list);
				}
				return flag;
			}
		}
		Log.Instance.Error((ELogModule)163, (ELogAuthor)75, "信息展示组配置不存在或信息列表为空", new ReadOnlySpan<(string, object)>(("groupId", (object)groupId)));
		return false;
	}

	public bool OpenInfoDisplayByItem(int itemId, string? extraTopDesc = null)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Nullable itemConfig = InventoryConfig.Instance.GetItemConfig(itemId);
		if (itemConfig.HasValue)
		{
			ItemInfo value = itemConfig.Value;
			if (value.Parameters().TryGetValue(12, out var value2) && value2 != 0)
			{
				OpenInfoDisplay(value2, null, null, inPlot: false, null, extraTopDesc);
				return true;
			}
		}
		return false;
	}

	public void OpenInfoDisplayImgView()
	{
		UiManager.Instance.OpenView(EUiViewName.InfoDisplayImgView);
	}

	public void OpenInfoDisplayAttachmentBigImgView()
	{
		UiManager.Instance.OpenView(EUiViewName.InfoDisplayAttachmentBigImgView);
	}

	protected override bool OnInit()
	{
		OnAddEvents();
		return true;
	}

	protected override bool OnClear()
	{
		OnRemoveEvents();
		return true;
	}

	protected void OnAddEvents()
	{
		EventSystem.Instance.Add<int, int>(EEventName.OnItemUse, OnItemUse);
	}

	protected void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnItemUse, (Delegate)new Action<int, int>(OnItemUse));
	}

	private void OnItemUse(int configId, int useCount)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		Nullable itemConfig = InventoryConfig.Instance.GetItemConfig(configId);
		if (!itemConfig.HasValue)
		{
			return;
		}
		ItemInfo value = itemConfig.Value;
		if (value.Parameters().Count > 0)
		{
			value = itemConfig.Value;
			if (value.Parameters().TryGetValue(12, out var value2) && value2 != 0)
			{
				Instance.OpenInfoDisplay(value2);
			}
		}
	}

	public void RequestReadDisplayInfo(int displayId)
	{
		ReadDisplayInfoRequest val = ReadDisplayInfoRequest.Create();
		val.DisplayId = displayId;
		Net.Instance.Call((ERequestMessageId)22933, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			ReadDisplayInfoResponse val2 = (ReadDisplayInfoResponse)msg;
			if (val2 != null && (int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 20372);
			}
		}), 0);
	}

	public static InfoDisplayController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new InfoDisplayController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static InfoDisplayController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
