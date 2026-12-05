using System;
using Aki.Protocol;
using Google.Protobuf;

namespace CSharpScript.Game.NewWorld.SceneItem.Controller;

[Controller(0)]
public class SceneItemBuffController : ControllerBase
{
	private static SceneItemBuffController? _Instance;

	public static SceneItemBuffController Instance => _Instance;

	public void BuffOperate(int entityId, BuffOperateType type, Action<BuffOperateType, bool>? resultCb = null)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		long creatureDataId = CreatureModel.Instance.GetCreatureDataId(entityId);
		EntityBuffProducerOperateRequest val = EntityBuffProducerOperateRequest.Create();
		val.OpEntityId = creatureDataId;
		val.OpType = type;
		Net.Instance.Call((ERequestMessageId)25261, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			EntityBuffProducerOperateResponse val2 = (EntityBuffProducerOperateResponse)msg;
			bool arg = false;
			if ((int)val2.ErrorCode == 0)
			{
				arg = true;
			}
			long opEntityId = val2.OpEntityId;
			EntityHandle entity = CreatureModel.Instance.GetEntity(opEntityId);
			if (entity != null && entity.IsInit && resultCb != null)
			{
				resultCb(val2.OpType, arg);
			}
		}), 0);
	}

	public static SceneItemBuffController GetOrCreateInstance()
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
		_Instance = new SceneItemBuffController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SceneItemBuffController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
