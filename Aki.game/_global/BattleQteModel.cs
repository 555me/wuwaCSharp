using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Qte;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

[Model(0)]
public class BattleQteModel : ModelBase
{
	private const string DT_BATTLE_QTE_PATH = "/Game/Aki/Data/Qte/DT_BattleQte.DT_BattleQte";

	private int BattleHandleIdCounter;

	private int BattleHandleId;

	private UDataTable? BattleQteDt;

	private Dictionary<int, BattleQteContext>? BattleContexts;

	private static BattleQteModel? _Instance;

	public static BattleQteModel Instance => _Instance;

	protected override bool OnInit()
	{
		if (!EventSystem.Instance.Has<int?>(EEventName.CommonQteEnd, OnCommonQteEnd))
		{
			EventSystem.Instance.Add<int?>(EEventName.CommonQteEnd, OnCommonQteEnd);
		}
		return true;
	}

	protected override bool OnClear()
	{
		if (EventSystem.Instance.Has<int?>(EEventName.CommonQteEnd, OnCommonQteEnd))
		{
			EventSystem.Instance.Remove<int?>(EEventName.CommonQteEnd, OnCommonQteEnd);
		}
		return true;
	}

	private void OnCommonQteEnd(int? commonQteHandleId)
	{
		BattleQteContext battleQteContext = GetBattleQteContext(GetBattleQteHandleId());
		if (battleQteContext != null && commonQteHandleId == battleQteContext.CommonQteHandleId)
		{
			BattleContexts?.Remove(battleQteContext.BattleQteHandleId);
			ClearBattleQteHandleId();
		}
	}

	protected override bool OnLeaveLevel()
	{
		BattleContexts?.Clear();
		BattleQteDt = null;
		return true;
	}

	public BattleQteContext? CreateBattleQteContext(int battleQteId, long messageId, EntityHandle entityHandle, EBattleQteSource source)
	{
		SBattleQte battleQteConfig = GetBattleQteConfig(battleQteId);
		if ((UnrealScriptStructProxy)(object)battleQteConfig == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		return new BattleQteContext
		{
			BattleQteHandleId = BattleHandleIdCounter++,
			CommonQteId = battleQteConfig.QteId,
			BattleQteId = battleQteId,
			MessageId = messageId,
			EntityHandle = entityHandle,
			BattleQteSource = source
		};
	}

	public SBattleQte? GetBattleQteConfig(int battleQteId)
	{
		if (BattleQteDt == null)
		{
			BattleQteDt = ResourceSystem.Instance.GetLoadedAsset<UDataTable>("/Game/Aki/Data/Qte/DT_BattleQte.DT_BattleQte");
		}
		SBattleQte? dataTableRow = DataTableUtil.GetDataTableRow<SBattleQte>(BattleQteDt, battleQteId.ToString());
		if ((UnrealScriptStructProxy)(object)dataTableRow == (UnrealScriptStructProxy)null)
		{
			Log.Instance.Error((ELogModule)200, (ELogAuthor)68, "找不到战斗QTE配置", new ReadOnlySpan<(string, object)>(("BattleQteId", (object)battleQteId)));
		}
		return dataTableRow;
	}

	public void SetCurrentBattleQte(BattleQteContext context)
	{
		BattleHandleId = context.BattleQteHandleId;
		if (BattleContexts == null)
		{
			BattleContexts = new Dictionary<int, BattleQteContext>();
		}
		BattleContexts[context.BattleQteHandleId] = context;
	}

	public int GetBattleQteHandleId()
	{
		return BattleHandleId;
	}

	public void ClearBattleQteHandleId()
	{
		BattleHandleId = -1;
	}

	public BattleQteContext? GetBattleQteContext(int qteHandleId)
	{
		if (BattleContexts != null && BattleContexts.TryGetValue(qteHandleId, out BattleQteContext value))
		{
			return value;
		}
		return null;
	}

	public static BattleQteModel GetOrCreateInstance()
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
		_Instance = new BattleQteModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BattleQteModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
