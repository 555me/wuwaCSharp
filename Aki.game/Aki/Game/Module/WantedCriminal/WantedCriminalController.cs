using System;
using System.Collections.Generic;
using Aki.Protocol;
using Google.Protobuf;

namespace Aki.Game.Module.WantedCriminal;

[Controller(0)]
public class WantedCriminalController : ControllerBase
{
	private static WantedCriminalController? _Instance;

	private WantedCriminalModel Model => WantedCriminalModel.Instance;

	public static WantedCriminalController Instance => _Instance;

	protected override bool OnInit()
	{
		Net.Instance.Register((ENotifyMessageId)23418, (Action<IMessage, CallbackStatus>)OnWantedPosterItemNotify);
		return true;
	}

	protected override bool OnClear()
	{
		Net.Instance.UnRegister((ENotifyMessageId)23418);
		((ModelBase)Model).Clear();
		return true;
	}

	private void OnWantedPosterItemNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		WantedPosterItemNotify val = (WantedPosterItemNotify)msg;
		if (val == null)
		{
			return;
		}
		List<WantedItemRecord> list = new List<WantedItemRecord>();
		foreach (WantedPosterItemData datum in val.Data)
		{
			list.Add(new WantedItemRecord
			{
				ItemId = datum.ItemId,
				ObtainCount = datum.ObtainCount,
				TotalCount = datum.TotalCount
			});
		}
		Model.ApplyObtainRecords(list);
	}

	public static WantedCriminalController GetOrCreateInstance()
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
		_Instance = new WantedCriminalController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WantedCriminalController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
