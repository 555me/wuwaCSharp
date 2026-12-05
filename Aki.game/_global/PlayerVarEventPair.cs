using System;
using AkiClient.Game.Aki.Character.Monster.Common;
using UnrealEngine;

public class PlayerVarEventPair : LevelVarEventPair
{
	public override bool Init(SAiLevelVar levelVar, UKuroBooleanEventBinder boolEventBinder)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		base.Init(levelVar, boolEventBinder);
		OneOf<bool, string, double> worldState = WorldModel.Instance.GetWorldState(levelVar.VarName);
		if (!worldState.HasValue || worldState.IsT2)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Key", levelVar.VarName);
			buffer[1] = ("Value", worldState);
			instance.Error((ELogModule)95, (ELogAuthor)32, "添加监听的玩家变量类型不正确或未找到", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (worldState.IsT1)
		{
			CurrentValue = new OneOf<bool, int>(worldState.AsT1);
		}
		else if (worldState.IsT3)
		{
			CurrentValue = new OneOf<bool, int>((int)worldState.AsT3);
		}
		IsInit = true;
		return true;
	}

	public override bool Init(SAiLevelVar levelVar, UKuroIntEventBinder intEventBinder)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		base.Init(levelVar, intEventBinder);
		OneOf<bool, string, double> worldState = WorldModel.Instance.GetWorldState(levelVar.VarName);
		if (!worldState.HasValue || worldState.IsT2)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Key", levelVar.VarName);
			buffer[1] = ("Value", worldState);
			instance.Error((ELogModule)95, (ELogAuthor)32, "添加监听的玩家变量类型不正确或未找到", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (worldState.IsT1)
		{
			CurrentValue = new OneOf<bool, int>(worldState.AsT1);
		}
		else if (worldState.IsT3)
		{
			CurrentValue = new OneOf<bool, int>((int)worldState.AsT3);
		}
		IsInit = true;
		return true;
	}

	public void OnReceivePlayerVar()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInit)
		{
			return;
		}
		OneOf<bool, string, double> worldState = WorldModel.Instance.GetWorldState(LevelVar.VarName);
		if (worldState.HasValue)
		{
			if (worldState.IsT3)
			{
				CurrentValue = new OneOf<bool, int>((int)worldState.AsT3);
			}
			else if (worldState.IsT1)
			{
				CurrentValue = new OneOf<bool, int>(worldState.AsT1);
			}
		}
	}
}
