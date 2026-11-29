using System;
using System.Collections.Generic;
using System.Diagnostics;
using CSharpScript.Game.Utils.CombatDebug;
using UnrealEngine;

public class CombatDebugDrawController : ControllerBase
{
	public bool DebugMonsterMovePath;

	public bool DebugMonsterControl;

	public bool IsDrawEntityBoxEnabled = true;

	public bool IsDrawEntityBoxInfoEnabled;

	protected FLinearColor RedColor;

	protected FLinearColor GreenColor;

	protected FLinearColor BlueColor;

	protected FLinearColor YellowColor;

	protected FLinearColor EntityBoxColor;

	protected FLinearColor EntityBoxColorInvincible;

	protected FLinearColor EntityBoxColorCollisionDisabled;

	protected FLinearColor EntityBoxInfoColor;

	private readonly Vector LocationCache1 = Vector.Create();

	private readonly Vector LocationCache2 = Vector.Create();

	private readonly Dictionary<int, string> ActiveEntityIdCache = new Dictionary<int, string>();

	private readonly Dictionary<int, Entity> PlayerIdToEntity = new Dictionary<int, Entity>();

	private static CombatDebugDrawController? _Instance;

	public static CombatDebugDrawController Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		RedColor = new FLinearColor(1f, 0f, 0f, 1f);
		GreenColor = new FLinearColor(0f, 1f, 0f, 1f);
		BlueColor = new FLinearColor(0f, 0f, 1f, 1f);
		YellowColor = new FLinearColor(1f, 1f, 0f, 1f);
		EntityBoxColor = new FLinearColor(0.8f, 0.8f, 0f, 0.5f);
		EntityBoxColorInvincible = new FLinearColor(0.5f, 0.5f, 1f, 1f);
		EntityBoxColorCollisionDisabled = new FLinearColor(0.5f, 0.5f, 0.5f, 0.5f);
		EntityBoxInfoColor = new FLinearColor(0.8f, 0.8f, 1f, 0.5f);
		return true;
	}

	protected override void OnTick(float delta)
	{
		_ = DebugMonsterControl;
		foreach (KeyValuePair<int, string> activeEntityId in DebugEntitySelection.Instance.GetActiveEntityIds(ActiveEntityIdCache))
		{
			activeEntityId.Deconstruct(out var _, out var _);
		}
	}

	[Conditional("DEBUG")]
	private void DrawMonsterControl()
	{
	}

	[Conditional("DEBUG")]
	private void DrawEntityBox(int entityId, string channelNames)
	{
	}

	public static CombatDebugDrawController GetOrCreateInstance()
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
		_Instance = new CombatDebugDrawController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CombatDebugDrawController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
