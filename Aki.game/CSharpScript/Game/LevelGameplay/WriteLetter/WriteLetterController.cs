using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Interaction;
using CSharpScript.Game.Module.Letter;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Ui;
using Google.Protobuf;

namespace CSharpScript.Game.LevelGamePlay.WriteLetter;

[Controller(0)]
public class WriteLetterController : ControllerBase
{
	private static WriteLetterController? _Instance;

	public static WriteLetterController Instance => _Instance;

	protected override bool OnInit()
	{
		OnRegisterNetEvent();
		return true;
	}

	protected override bool OnClear()
	{
		OnUnRegisterNetEvent();
		return true;
	}

	protected void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)26133, (Action<IMessage, CallbackStatus>)OnMiniWriteLetterLoginNotify);
	}

	protected void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)26133);
	}

	public void OpenWriteLetter(IWriteLetter gameplayConfig)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigWriteLetterById.GetConfig(gameplayConfig.Id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)7, "[WriteLetterController] 写信配置不存在", new ReadOnlySpan<(string, object)>(("WriteLetterId", (object)gameplayConfig.Id)));
			return;
		}
		WriteLetter value = config.Value;
		string text = value.Flow(0);
		value = config.Value;
		string text2 = value.Flow(1);
		value = config.Value;
		string text3 = value.Flow(2);
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2) || string.IsNullOrEmpty(text3))
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)7, "[WriteLetterController] 写信配置Flow为空", new ReadOnlySpan<(string, object)>(("WriteLetterId", (object)gameplayConfig.Id)));
			return;
		}
		WriteLetterViewOpenParam writeLetterViewOpenParam = ParseWriteLetterFlowInfo(text, text2, text3);
		if (writeLetterViewOpenParam == null)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)7, "[WriteLetterController] 写信Flow解析失败", new ReadOnlySpan<(string, object)>(("WriteLetterId", (object)gameplayConfig.Id)));
			return;
		}
		WriteLetterViewOpenParam writeLetterViewOpenParam2 = new WriteLetterViewOpenParam
		{
			FlowListName = writeLetterViewOpenParam.FlowListName,
			FlowId = writeLetterViewOpenParam.FlowId,
			StateId = writeLetterViewOpenParam.StateId
		};
		value = config.Value;
		writeLetterViewOpenParam2.LetterStyle = ParseWriteLetterStyle(value.Style);
		writeLetterViewOpenParam2.GameplayId = gameplayConfig.Id.ToString();
		writeLetterViewOpenParam2.LetterId = gameplayConfig.Id;
		WriteLetterViewOpenParam param = writeLetterViewOpenParam2;
		TsInteractionUtils.RegisterOpenViewName(EUiViewName.WriteLetterView);
		UiManager.Instance.OpenView(EUiViewName.WriteLetterView, param);
	}

	public bool OpenLetterBackupDisplayByConfig(int letterId, bool inPlot = false)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigWriteLetterById.GetConfig(letterId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)7, "[WriteLetterController] 写信配置不存在", new ReadOnlySpan<(string, object)>(("WriteLetterId", (object)letterId)));
			return false;
		}
		WriteLetter value = config.Value;
		string text = value.Flow(0);
		value = config.Value;
		string text2 = value.Flow(1);
		value = config.Value;
		string text3 = value.Flow(2);
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2) || string.IsNullOrEmpty(text3))
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)7, "[WriteLetterController] 写信配置Flow为空", new ReadOnlySpan<(string, object)>(("WriteLetterId", (object)letterId)));
			return false;
		}
		WriteLetterViewOpenParam writeLetterViewOpenParam = ParseWriteLetterFlowInfo(text, text2, text3);
		if (writeLetterViewOpenParam == null)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)7, "[WriteLetterController] 写信Flow解析失败", new ReadOnlySpan<(string, object)>(("WriteLetterId", (object)letterId)));
			return false;
		}
		List<ITalkItem> items = CollectDisplayTalkItems(writeLetterViewOpenParam.FlowListName, writeLetterViewOpenParam.FlowId, writeLetterViewOpenParam.StateId);
		LetterBackupDisplayViewOpenParam letterBackupDisplayViewOpenParam = new LetterBackupDisplayViewOpenParam
		{
			LetterId = letterId,
			Items = items
		};
		value = config.Value;
		letterBackupDisplayViewOpenParam.LetterStyle = ParseWriteLetterStyle(value.Style);
		LetterBackupDisplayViewOpenParam param = letterBackupDisplayViewOpenParam;
		if (inPlot)
		{
			UiManager.Instance.OpenViewByPlot(EUiViewName.LetterBackupDisplayView, param);
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.LetterBackupDisplayView, param);
		}
		return true;
	}

	public ELetterStyle GetLetterStyleByLetterId(int letterId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigWriteLetterById.GetConfig(letterId, true);
		if (!config.HasValue)
		{
			return ELetterStyle.A;
		}
		WriteLetter value = config.Value;
		return ParseWriteLetterStyle(value.Style);
	}

	public List<ITalkItem>? CollectDisplayTalkItemsByLetterId(int letterId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigWriteLetterById.GetConfig(letterId, true);
		if (!config.HasValue)
		{
			return null;
		}
		WriteLetter value = config.Value;
		string text = value.Flow(0);
		value = config.Value;
		string text2 = value.Flow(1);
		value = config.Value;
		string text3 = value.Flow(2);
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2) || string.IsNullOrEmpty(text3))
		{
			return null;
		}
		WriteLetterViewOpenParam writeLetterViewOpenParam = ParseWriteLetterFlowInfo(text, text2, text3);
		if (writeLetterViewOpenParam == null)
		{
			return null;
		}
		return CollectDisplayTalkItems(writeLetterViewOpenParam.FlowListName, writeLetterViewOpenParam.FlowId, writeLetterViewOpenParam.StateId);
	}

	private List<ITalkItem> CollectDisplayTalkItems(string flowListName, int flowId, int stateId)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		List<ActionInfo> flowStateActions = FlowConfig.Instance.GetFlowStateActions(flowListName, flowId, stateId);
		if (flowStateActions == null)
		{
			return new List<ITalkItem>();
		}
		List<ITalkItem> list = new List<ITalkItem>();
		foreach (ActionInfo item in flowStateActions)
		{
			if ((int)item.Name != 86)
			{
				continue;
			}
			ActionParams val = item.Params;
			ShowTalk val2 = (ShowTalk)(object)((val is ShowTalk) ? val : null);
			if (val2 == null)
			{
				continue;
			}
			foreach (ITalkItem item2 in val2.TalkItems ?? new List<ITalkItem>())
			{
				if ((item2.Options?.Count ?? 0) > 0)
				{
					continue;
				}
				ITalkItem obj = ((item2 is ITalkItemDialog) ? item2 : null);
				if (obj != null)
				{
					ITalkItemStyle style = ((ITalkItemDialog)obj).Style;
					if (((style != null) ? new Nullable(style.Type) : ((Nullable)null)) == (Nullable)0)
					{
						continue;
					}
				}
				list.Add(item2);
			}
		}
		return list;
	}

	public void RequestWriteLetterComplete(string gameplayId)
	{
		UiGamePlayRequest val = UiGamePlayRequest.Create();
		val.GamePlayKey = gameplayId;
		val.Type = (UiGamePlayType)10;
		Net.Instance.Call((ERequestMessageId)15059, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)null, 0);
	}

	public void RecordWriteLetterContent(int letterId, ITalkItem talkItem)
	{
		WriteLetterModel.Instance?.RecordLetterContent(letterId, talkItem);
	}

	public void RequestWriteLetterSaveContent(int letterId)
	{
		WriteLetterModel instance = WriteLetterModel.Instance;
		if (instance == null || !instance.HasLetterContent(letterId))
		{
			return;
		}
		MiniLetterContentPb letterContentPb = instance.GetLetterContentPb(letterId);
		if (letterContentPb == null)
		{
			return;
		}
		MiniWriteLetterSaveContentRequest val = MiniWriteLetterSaveContentRequest.Create();
		val.LetterContent.Add(letterContentPb);
		Net.Instance.Call((ERequestMessageId)22032, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			MiniWriteLetterSaveContentResponse val2 = (MiniWriteLetterSaveContentResponse)msg;
			if (val2 != null && (int)val2.ErrorId != 0)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("LetterId", letterId);
				buffer[1] = ("ErrorId", val2.ErrorId);
				instance2.Warn((ELogModule)10, (ELogAuthor)7, "[WriteLetterController] 保存信件内容失败", (ReadOnlySpan<(string, object)>)buffer);
			}
		}), 0);
	}

	private void OnMiniWriteLetterLoginNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MiniWriteLetterLoginNotify val = (MiniWriteLetterLoginNotify)msg;
		if (val != null)
		{
			WriteLetterModel.Instance?.SetLetterContentsFromProto((IReadOnlyList<MiniLetterContentPb>?)val.LetterContent);
		}
	}

	private ELetterStyle ParseWriteLetterStyle(string style)
	{
		string text = style.Trim();
		if (text == "Rover")
		{
			return ELetterStyle.A;
		}
		if (text == "Yangyang")
		{
			return ELetterStyle.B;
		}
		Log.Instance.Warn((ELogModule)10, (ELogAuthor)7, "[WriteLetterController] 未识别的Style，回退A", new ReadOnlySpan<(string, object)>(("Style", (object)style)));
		return ELetterStyle.A;
	}

	private WriteLetterViewOpenParam? ParseWriteLetterFlowInfo(string flowListNameRaw, string flowIdRaw, string stateIdRaw)
	{
		string text = flowListNameRaw.Trim();
		if (string.IsNullOrEmpty(text) || !int.TryParse(flowIdRaw, out var result) || !int.TryParse(stateIdRaw, out var result2))
		{
			return null;
		}
		return new WriteLetterViewOpenParam
		{
			FlowListName = text,
			FlowId = result,
			StateId = result2,
			LetterStyle = ELetterStyle.A
		};
	}

	public static WriteLetterController GetOrCreateInstance()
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
		_Instance = new WriteLetterController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WriteLetterController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
