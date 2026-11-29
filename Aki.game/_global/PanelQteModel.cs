using System;
using AkiClient.Game.Aki.Data.Fight.UI;
using UnrealEngine;

[Model(0)]
public class PanelQteModel : ModelBase
{
	private readonly PanelQteTimeDilation TimeDilation = new PanelQteTimeDilation();

	public bool? IsInQte;

	private int? HandleId;

	private Number LeftTime = Number.op_Implicit(0);

	private Number EndWorldTime = Number.op_Implicit(0);

	private UDataTable? CommonDt;

	private PanelQteContext? Context;

	private PanelQteResultHandler? ResultHandler;

	public bool IsHideAllBattleUi;

	public int[]? HideBattleUiChildren;

	public bool DisableFightInput;

	public EntityHandle? CurRoleEntity;

	private static PanelQteModel? _Instance;

	public static PanelQteModel Instance => _Instance;

	protected override bool OnInit()
	{
		IsInQte = false;
		HandleId = 0;
		TimeDilation.Init();
		ResultHandler = new PanelQteResultHandler();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		CommonDt = null;
		return true;
	}

	protected override bool OnClear()
	{
		IsInQte = null;
		HandleId = null;
		TimeDilation.Clear();
		ResultHandler = null;
		return true;
	}

	public int StartQte(PanelQteContext context)
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		HandleId = HandleId.GetValueOrDefault() + 1;
		IsInQte = true;
		Context = context;
		context.QteHandleId = HandleId.Value;
		TimeDilation.Start(context);
		if (context.Config.Duration > 0f)
		{
			LeftTime = Number.op_Implicit(context.Config.Duration * (float)TimeUtil.Instance.InverseMillisecond);
			Number worldTimeDilation = TimeDilation.GetWorldTimeDilation();
			if (worldTimeDilation != Number.op_Implicit(0))
			{
				EndWorldTime = Number.op_Implicit(Time.Instance.WorldTime) + LeftTime * worldTimeDilation;
			}
		}
		else
		{
			LeftTime = Number.op_Implicit(0);
			EndWorldTime = Number.op_Implicit(0);
		}
		return HandleId.Value;
	}

	public bool StopQte(int handleId)
	{
		if (IsInQte != true || HandleId != handleId)
		{
			return false;
		}
		IsInQte = false;
		TimeDilation.Stop();
		return true;
	}

	public void ForceStopQte()
	{
		if (HandleId.HasValue)
		{
			StopQte(HandleId.Value);
		}
	}

	public PanelQteContext? GetContext()
	{
		return Context;
	}

	public Number GetWorldTimeDilation()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return TimeDilation.GetWorldTimeDilation();
	}

	public Number GetLeftTime()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return LeftTime;
	}

	public Number GetLeftTimeNoScale()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if (LeftTime <= Number.op_Implicit(0))
		{
			return Number.op_Implicit(0);
		}
		if (IsInQte != true)
		{
			return Number.op_Implicit(0);
		}
		Number worldTimeDilation = TimeDilation.GetWorldTimeDilation();
		if (worldTimeDilation == Number.op_Implicit(0))
		{
			return LeftTime;
		}
		return LeftTime / worldTimeDilation;
	}

	public void ResetLeftTime(int handleId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (HandleId != handleId)
		{
			return;
		}
		if (LeftTime > Number.op_Implicit(0))
		{
			Number worldTimeDilation = TimeDilation.GetWorldTimeDilation();
			if (worldTimeDilation != Number.op_Implicit(0))
			{
				EndWorldTime = Number.op_Implicit(Time.Instance.WorldTime) + LeftTime * worldTimeDilation;
			}
		}
		else
		{
			EndWorldTime = Number.op_Implicit(0);
		}
	}

	public void UpdateTime(float delta)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if (!(LeftTime <= Number.op_Implicit(0)) && IsInQte == true)
		{
			if (TimeDilation.GetWorldTimeDilation() == Number.op_Implicit(0))
			{
				LeftTime -= Number.op_Implicit(delta);
			}
			else
			{
				LeftTime = EndWorldTime - Number.op_Implicit(Time.Instance.WorldTime);
			}
			if (LeftTime <= Number.op_Implicit(0) && HandleId.HasValue)
			{
				PanelQteController.Instance.StopQte(HandleId.Value);
			}
		}
	}

	public SPanelQte? GetPanelQteConfig(int qteId)
	{
		if (CommonDt == null)
		{
			CommonDt = ResourceSystem.Instance.GetLoadedAsset<UDataTable>("/Game/Aki/Data/Fight/UI/DT_PanelQte.DT_PanelQte");
		}
		SPanelQte? dataTableRow = DataTableUtil.GetDataTableRow<SPanelQte>(CommonDt, qteId.ToString());
		if ((UnrealScriptStructProxy)(object)dataTableRow == (UnrealScriptStructProxy)null)
		{
			Log.Instance.Error((ELogModule)199, (ELogAuthor)17, "找不到界面QTE配置", new ReadOnlySpan<(string, object)>(("qteId", (object)qteId)));
		}
		return dataTableRow;
	}

	public bool SetQteResult(int handleId, bool success)
	{
		if (HandleId != handleId)
		{
			return false;
		}
		Context.Success = success;
		return true;
	}

	public void HandleResult()
	{
		ResultHandler.Handle(Context);
	}

	public bool IsQteSuccess()
	{
		return Context?.Success ?? false;
	}

	public static PanelQteModel GetOrCreateInstance()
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
		_Instance = new PanelQteModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PanelQteModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public PanelQteModel()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
	}
}
