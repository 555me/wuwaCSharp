using System;
using CSharpScript.Game.Input;
using CSharpScript.Game.KuroSimpleCombat;
using UnrealEngine;

public class TowerDefenseInputController
{
	public static bool OnStart()
	{
		return true;
	}

	public static bool OnStop()
	{
		RemoveInputLayer();
		return true;
	}

	private static TowerDefenseInputLayer? GetInputLayer()
	{
		EntityHandle possessedPlayerEntity = TowerDefensePlayerController.GetPossessedPlayerEntity();
		if (possessedPlayerEntity != null)
		{
			return InputController.Instance.GetInputLayer(possessedPlayerEntity.Id, EInputLayer.TowerDefense) as TowerDefenseInputLayer;
		}
		return null;
	}

	public static bool AddInputLayer()
	{
		TowerDefenseInputLayer inputLayer = GetInputLayer();
		if (inputLayer != null)
		{
			RemoveInputLayer();
		}
		if (InputController.Instance.CreateInputLayer(EInputLayer.TowerDefense) is TowerDefenseInputLayer layer)
		{
			EntityHandle possessedPlayerEntity = TowerDefensePlayerController.GetPossessedPlayerEntity();
			if (possessedPlayerEntity != null)
			{
				InputController.Instance.AddInputLayer(possessedPlayerEntity.Id, layer);
			}
			else
			{
				KscLog.Warn(KscLog.EModule.Input, (ELogAuthor)85, (UObject?)(object)KscEnv.Instance.KscWorld, "塔防输入层加入异常,无法绑定实体", default(ReadOnlySpan<(string, object)>));
			}
			return true;
		}
		KscLog.Warn(KscLog.EModule.Input, (ELogAuthor)85, (UObject?)(object)KscEnv.Instance.KscWorld, "塔防输入层加入异常", default(ReadOnlySpan<(string, object)>));
		return false;
	}

	public static bool RemoveInputLayer()
	{
		TowerDefenseInputLayer inputLayer = GetInputLayer();
		if (inputLayer != null)
		{
			InputController.Instance.RemoveInputLayer(inputLayer);
			inputLayer.Clear();
			return true;
		}
		KscLog.Warn(KscLog.EModule.Input, (ELogAuthor)85, (UObject?)(object)KscEnv.Instance.KscWorld, "塔防输入层移除异常", default(ReadOnlySpan<(string, object)>));
		return false;
	}
}
