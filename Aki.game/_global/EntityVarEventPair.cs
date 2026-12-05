using System;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.Monster.Common;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class EntityVarEventPair : LevelVarEventPair
{
	private Entity? Entity;

	public override bool Init(SAiLevelVar levelVar, UKuroBooleanEventBinder boolEventBinder)
	{
		base.Init(levelVar, boolEventBinder);
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(levelVar.Id);
		if (entityByPbDataId?.Entity == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Key", levelVar.VarName);
			buffer[1] = ("EntityId", levelVar.Id);
			instance.Error((ELogModule)95, (ELogAuthor)32, "添加监听的变量来源实体未找到", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		CreatureDataComponent component = ((Entity)entityByPbDataId.Entity).GetComponent<CreatureDataComponent>();
		if (component == null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("Key", levelVar.VarName);
			buffer2[1] = ("EntityId", levelVar.Id);
			instance2.Error((ELogModule)95, (ELogAuthor)32, "未找到对应实体的CreatureDataComponent", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		VarDefinePb entityVar = component.GetEntityVar(levelVar.VarName);
		if (entityVar == null)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("Key", levelVar.VarName);
			buffer3[1] = ("EntityId", levelVar.Id);
			instance3.Error((ELogModule)95, (ELogAuthor)32, "添加监听的变量未找到", (ReadOnlySpan<(string, object)>)buffer3);
			return false;
		}
		ParseValue(entityVar);
		Entity = (Entity?)(object)entityByPbDataId.Entity;
		EventSystem.Instance.AddWithTarget((object)Entity, EEventName.EntityVarUpdate, (Delegate)new Action<string, VarDefinePb>(OnReceiveEntityVar));
		IsInit = true;
		return true;
	}

	public override bool Init(SAiLevelVar levelVar, UKuroIntEventBinder intEventBinder)
	{
		base.Init(levelVar, intEventBinder);
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(levelVar.Id);
		if (entityByPbDataId?.Entity == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Key", levelVar.VarName);
			buffer[1] = ("EntityId", levelVar.Id);
			instance.Error((ELogModule)95, (ELogAuthor)32, "添加监听的变量来源实体未找到", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		CreatureDataComponent component = ((Entity)entityByPbDataId.Entity).GetComponent<CreatureDataComponent>();
		if (component == null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("Key", levelVar.VarName);
			buffer2[1] = ("EntityId", levelVar.Id);
			instance2.Error((ELogModule)95, (ELogAuthor)32, "未找到对应实体的CreatureDataComponent", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		VarDefinePb entityVar = component.GetEntityVar(levelVar.VarName);
		if (entityVar == null)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("Key", levelVar.VarName);
			buffer3[1] = ("EntityId", levelVar.Id);
			instance3.Error((ELogModule)95, (ELogAuthor)32, "添加监听的变量未找到", (ReadOnlySpan<(string, object)>)buffer3);
			return false;
		}
		ParseValue(entityVar);
		Entity = (Entity?)(object)entityByPbDataId.Entity;
		EventSystem.Instance.AddWithTarget((object)Entity, EEventName.EntityVarUpdate, (Delegate)new Action<string, VarDefinePb>(OnReceiveEntityVar));
		IsInit = true;
		return true;
	}

	public override void Clear()
	{
		base.Clear();
		if (Entity != null && EventSystem.Instance.HasWithTarget((object)Entity, EEventName.EntityVarUpdate, (Delegate)new Action<string, VarDefinePb>(OnReceiveEntityVar)))
		{
			EventSystem.Instance.RemoveWithTarget((object)Entity, EEventName.EntityVarUpdate, (Delegate)new Action<string, VarDefinePb>(OnReceiveEntityVar));
		}
	}

	private void OnReceiveEntityVar(string name, VarDefinePb variable)
	{
		if (!(name != LevelVar.VarName))
		{
			ParseValue(variable, isInit: false);
		}
	}
}
