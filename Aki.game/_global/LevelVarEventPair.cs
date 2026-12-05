using System;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.Monster.Common;
using UnrealEngine;

public class LevelVarEventPair
{
	public SAiLevelVar? LevelVar;

	public UKuroBooleanEventBinder? BoolEventBinder;

	public UKuroIntEventBinder? IntEventBinder;

	protected OneOf<bool, int> CurrentValueInternal;

	protected bool IsInit;

	protected OneOf<bool, int> CurrentValue
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return CurrentValueInternal;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			if (!CurrentValueInternal.Equals(value))
			{
				CurrentValueInternal = value;
				if (BoolEventBinder != null)
				{
					BoolEventBinder.Callback.Broadcast(value.AsT1);
				}
				else if (IntEventBinder != null)
				{
					IntEventBinder.Callback.Broadcast(value.AsT2);
				}
			}
		}
	}

	public virtual bool Init(SAiLevelVar levelVar, UKuroBooleanEventBinder boolEventBinder)
	{
		LevelVar = levelVar;
		BoolEventBinder = boolEventBinder;
		return true;
	}

	public virtual bool Init(SAiLevelVar levelVar, UKuroIntEventBinder intEventBinder)
	{
		LevelVar = levelVar;
		IntEventBinder = intEventBinder;
		return true;
	}

	public virtual void Clear()
	{
		LevelVar = null;
		BoolEventBinder = null;
		IntEventBinder = null;
	}

	protected bool ParseValue(VarDefinePb? treeValue, bool isInit = true)
	{
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		if (treeValue == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Key", LevelVar.VarName);
			buffer[1] = ("QuestId", LevelVar.Id);
			instance.Error((ELogModule)95, (ELogAuthor)32, "添加监听的变量未找到", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (BoolEventBinder != null)
		{
			if (!treeValue.HasBoolean)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("Key", LevelVar.VarName);
				buffer2[1] = ("QuestId", LevelVar.Id);
				instance2.Error((ELogModule)95, (ELogAuthor)32, "添加监听的变量类型不正确", (ReadOnlySpan<(string, object)>)buffer2);
				return false;
			}
			bool flag = Convert.ToBoolean(treeValue.Boolean);
			if (isInit)
			{
				CurrentValueInternal = OneOf<bool, int>.op_Implicit(flag);
			}
			else
			{
				CurrentValue = new OneOf<bool, int>(flag);
			}
			return true;
		}
		if (IntEventBinder != null)
		{
			if (!treeValue.HasInt)
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
				buffer3[0] = ("Key", LevelVar.VarName);
				buffer3[1] = ("QuestId", LevelVar.Id);
				instance3.Error((ELogModule)95, (ELogAuthor)32, "添加监听的变量类型不正确", (ReadOnlySpan<(string, object)>)buffer3);
				return false;
			}
			long num = treeValue.Int;
			if (isInit)
			{
				CurrentValueInternal = OneOf<bool, int>.op_Implicit((int)num);
			}
			else
			{
				CurrentValue = new OneOf<bool, int>((int)num);
			}
			return true;
		}
		return false;
	}
}
