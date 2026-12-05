using System;
using UnrealEngine;

[Controller(0)]
public class SimpleNpcLoadController : ControllerBase
{
	private Queue<TsSimpleNpc>? SimpleNpcLoadList;

	private static SimpleNpcLoadController? _Instance;

	public static SimpleNpcLoadController Instance => _Instance;

	protected override bool OnInit()
	{
		int num = 256;
		SimpleNpcLoadList = new Queue<TsSimpleNpc>(num);
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		return true;
	}

	protected override void OnTick(float deltaTime)
	{
		if (!GameModeModel.Instance.WorldDone || SimpleNpcLoadList == null || SimpleNpcLoadList.Size == 0)
		{
			return;
		}
		TsSimpleNpc tsSimpleNpc = SimpleNpcLoadList.Pop();
		if (ObjectUtils.IsValid((UObject)(object)tsSimpleNpc) && tsSimpleNpc.Mesh != null)
		{
			if (tsSimpleNpc.LoadModelByDA())
			{
				tsSimpleNpc.SetDefaultCollision();
			}
			tsSimpleNpc.StartFlowLogic();
		}
	}

	public void AddSimpleNpc(TsSimpleNpc npc)
	{
		if (SimpleNpcLoadList != null)
		{
			SimpleNpcLoadList.Push(npc);
		}
	}

	public static SimpleNpcLoadController GetOrCreateInstance()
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
		_Instance = new SimpleNpcLoadController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SimpleNpcLoadController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
