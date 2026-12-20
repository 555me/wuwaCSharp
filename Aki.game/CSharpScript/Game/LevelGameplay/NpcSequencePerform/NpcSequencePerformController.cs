using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.NpcSequencePerform;

[Controller(0)]
public class NpcSequencePerformController : ControllerBase
{
	private static NpcSequencePerformController? _Instance;

	private NpcSequencePerformModel Model => NpcSequencePerformModel.Instance;

	public static NpcSequencePerformController Instance => _Instance;

	protected override bool OnInit()
	{
		if (!EventSystem.Instance.Has(EEventName.ClearWorld, OnClearWorld))
		{
			EventSystem.Instance.Add(EEventName.ClearWorld, (Action)OnClearWorld);
		}
		return true;
	}

	protected override bool OnClear()
	{
		if (EventSystem.Instance.Has(EEventName.ClearWorld, OnClearWorld))
		{
			EventSystem.Instance.Remove(EEventName.ClearWorld, (Action)OnClearWorld);
		}
		ExitAll("控制器清理");
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		ExitAll("离开关卡");
		return true;
	}

	protected override bool OnChangeMode()
	{
		ExitAll("切换模式");
		return true;
	}

	private void OnClearWorld()
	{
		ExitAll("世界清理");
	}

	public bool Set(string key, ISetNpcSequencePerform? perform, string reason)
	{
		if (GameModeModel.Instance.IsMulti)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Key", key);
			buffer[1] = ("Reason", reason);
			instance.Error((ELogModule)189, (ELogAuthor)27, "[NpcSequencePerform] 联机模式下不支持 NPC Sequence 组合表演，Set 被拒绝", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (string.IsNullOrEmpty(key))
		{
			Log.Instance.Error((ELogModule)189, (ELogAuthor)27, "[NpcSequencePerform] Key 为空，Set 被拒绝", new ReadOnlySpan<(string, object)>(("Reason", (object)reason)));
			return false;
		}
		NpcSequencePerformRequest npcSequencePerformRequest = CreateRequest(key, perform, out string error);
		if (npcSequencePerformRequest == null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
			buffer2[0] = ("Key", key);
			buffer2[1] = ("Sequence", (perform != null) ? perform.Sequence : null);
			buffer2[2] = ("Error", error);
			buffer2[3] = ("Reason", reason);
			instance2.Error((ELogModule)189, (ELogAuthor)27, "[NpcSequencePerform] 配置无效，Set 被拒绝", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		foreach (int actor in npcSequencePerformRequest.Actors)
		{
			NpcSequencePerformInstance instanceByActor = Model.GetInstanceByActor(actor);
			if (instanceByActor != null && instanceByActor.Key != key)
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray5<(string, object)> buffer3 = default;
				buffer3[0] = ("Key", key);
				buffer3[1] = ("OwnerKey", instanceByActor.Key);
				buffer3[2] = ("PbDataId", actor);
				buffer3[3] = ("Sequence", npcSequencePerformRequest.SequencePath);
				buffer3[4] = ("Reason", reason);
				instance3.Error((ELogModule)189, (ELogAuthor)27, "[NpcSequencePerform] 演员已属于其他 Key 的表演，Set 被拒绝；同一组演员切换表演请用同一个 Key 下发", (ReadOnlySpan<(string, object)>)buffer3);
				return false;
			}
		}
		Log instance4 = Log.Instance;
		_003C_003Ey__InlineArray7<(string, object)> buffer4 = default;
		buffer4[0] = ("Key", key);
		buffer4[1] = ("RequestId", npcSequencePerformRequest.RequestId);
		buffer4[2] = ("Sequence", npcSequencePerformRequest.SequencePath);
		buffer4[3] = ("PlayItems", npcSequencePerformRequest.GetPlayItemsText());
		buffer4[4] = ("Actors", npcSequencePerformRequest.GetActorsText());
		buffer4[5] = ("BlendOutCount", npcSequencePerformRequest.BlendOuts.Count);
		buffer4[6] = ("Reason", reason);
		instance4.Info((ELogModule)189, (ELogAuthor)27, "[NpcSequencePerform] 收到 Set", (ReadOnlySpan<(string, object)>)buffer4);
		NpcSequencePerformInstance instanceByKey = Model.GetInstanceByKey(key);
		if (instanceByKey == null || instanceByKey.State == ENpcSequencePerformState.Released)
		{
			CreateInstance(npcSequencePerformRequest, null, reason);
			return true;
		}
		return instanceByKey.HandleSet(npcSequencePerformRequest, reason);
	}

	public bool HasPerform(string key)
	{
		if (!string.IsNullOrEmpty(key))
		{
			return Model.GetInstanceByKey(key) != null;
		}
		return false;
	}

	public void Remove(string key, string reason)
	{
		NpcSequencePerformInstance npcSequencePerformInstance = (string.IsNullOrEmpty(key) ? null : Model.GetInstanceByKey(key));
		if (npcSequencePerformInstance != null)
		{
			npcSequencePerformInstance.LogInfo("收到 Remove", reason);
			npcSequencePerformInstance.HandleRemove(reason);
		}
	}

	public void ForceExit(string key, string reason)
	{
		(string.IsNullOrEmpty(key) ? null : Model.GetInstanceByKey(key))?.Exit(ENpcSequencePerformExitReason.ForceExit, reason, 0);
	}

	public void ForceExitByEntity(Entity? entity, string reason)
	{
		if (entity == null || Model.ActorToInstance.Count == 0)
		{
			return;
		}
		int num = entity.GetComponent<CreatureDataComponent>()?.GetPbDataId() ?? 0;
		if (num != 0)
		{
			NpcSequencePerformInstance instanceByActor = Model.GetInstanceByActor(num);
			if (instanceByActor != null)
			{
				instanceByActor.LogInfo("剧情接管演员，强制退出表演", $"{reason} PbDataId={num}");
				instanceByActor.Exit(ENpcSequencePerformExitReason.ForceExit, $"{reason} PbDataId={num}", num);
			}
		}
	}

	private void ExitAll(string reason)
	{
		if (Model.KeyToInstance.Count == 0)
		{
			return;
		}
		foreach (NpcSequencePerformInstance item in new List<NpcSequencePerformInstance>(Model.KeyToInstance.Values))
		{
			item.Exit(ENpcSequencePerformExitReason.WorldExit, reason, 0);
		}
		Model.KeyToInstance.Clear();
		Model.ActorToInstance.Clear();
		Model.PlayerToInstance.Clear();
	}

	private void CreateInstance(NpcSequencePerformRequest request, ULevelSequence? preloadedSequence, string reason)
	{
		NpcSequencePerformInstance npcSequencePerformInstance = new NpcSequencePerformInstance(this, Model.CreateGeneration(), request);
		Model.KeyToInstance[request.Key] = npcSequencePerformInstance;
		npcSequencePerformInstance.Start(preloadedSequence, reason);
	}

	internal void OnInstanceReleased(NpcSequencePerformInstance instance, NpcSequencePerformRequest? pendingStart, ULevelSequence? preloadedSequence)
	{
		if (Model.GetInstanceByKey(instance.Key) == instance)
		{
			Model.KeyToInstance.Remove(instance.Key);
		}
		if (pendingStart == null)
		{
			return;
		}
		if (GameModeModel.Instance.IsMulti)
		{
			instance.LogWarn("联机模式下不启动待启动请求", $"NewRequestId={pendingStart.RequestId}");
			return;
		}
		NpcSequencePerformInstance instanceByKey = Model.GetInstanceByKey(pendingStart.Key);
		if (instanceByKey != null && instanceByKey.State != ENpcSequencePerformState.Released)
		{
			instanceByKey.HandleSet(pendingStart, "旧实例释放后的待启动请求");
		}
		else
		{
			CreateInstance(pendingStart, preloadedSequence, "旧实例释放后按待启动请求创建新实例");
		}
	}

	internal NpcSequencePerformInstance? GetActorOwner(int pbDataId)
	{
		return Model.GetInstanceByActor(pbDataId);
	}

	internal void RegisterActor(int pbDataId, NpcSequencePerformInstance instance)
	{
		Model.ActorToInstance[pbDataId] = instance;
	}

	internal void UnregisterActor(int pbDataId, NpcSequencePerformInstance instance)
	{
		if (Model.GetInstanceByActor(pbDataId) == instance)
		{
			Model.ActorToInstance.Remove(pbDataId);
		}
	}

	internal void RegisterPlayer(int playerIndex, NpcSequencePerformInstance instance)
	{
		if (playerIndex >= 0)
		{
			Model.PlayerToInstance[playerIndex] = instance;
		}
	}

	internal void UnregisterPlayer(int playerIndex, NpcSequencePerformInstance instance)
	{
		if (playerIndex >= 0 && Model.GetInstanceByPlayer(playerIndex) == instance)
		{
			Model.PlayerToInstance.Remove(playerIndex);
		}
	}

	private NpcSequencePerformRequest? CreateRequest(string key, ISetNpcSequencePerform? perform, out string error)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		error = "";
		if (perform == null)
		{
			error = "PerformType 不是 Sequence 配置";
			return null;
		}
		string sequence = perform.Sequence;
		if (string.IsNullOrEmpty(sequence))
		{
			error = "Sequence 为空";
			return null;
		}
		List<INpcGroupSequencePlaySetting> playSettings = perform.PlaySettings;
		if (playSettings == null || playSettings.Count == 0)
		{
			error = "PlaySettings 为空";
			return null;
		}
		INpcGroupSequenceStaticEntityBinding binding = perform.Binding;
		if (binding == null || (int)((INpcGroupSequenceBindingBase)binding).Type != 0)
		{
			error = "Binding 不是 StaticEntity";
			return null;
		}
		List<int> actors = binding.Actors;
		if (actors == null || actors.Count == 0)
		{
			error = "Binding.Actors 为空";
			return null;
		}
		NpcSequencePerformRequest npcSequencePerformRequest = new NpcSequencePerformRequest(Model.CreateRequestId(), key, sequence);
		for (int i = 0; i < actors.Count; i++)
		{
			int num = actors[i];
			if (num <= 0)
			{
				error = $"Binding.Actors[{i}] 无效：{num}";
				return null;
			}
			if (npcSequencePerformRequest.Actors.Contains(num))
			{
				error = $"Binding.Actors 中有重复的演员：{num}";
				return null;
			}
			npcSequencePerformRequest.Actors.Add(num);
		}
		for (int j = 0; j < playSettings.Count; j++)
		{
			INpcGroupSequencePlaySetting val = playSettings[j];
			if (val == null || string.IsNullOrEmpty(val.Mark))
			{
				error = $"PlaySettings[{j}].Mark 为空";
				return null;
			}
			npcSequencePerformRequest.PlayItems.Add(new NpcSequencePlayItem(val.Mark, val.IsLoop, val.IsWaitCurrentSequenceFinish));
			if (val.IsLoop && j + 1 < playSettings.Count)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("Key", key);
				buffer[1] = ("LoopIndex", j);
				buffer[2] = ("LoopMark", val.Mark);
				buffer[3] = ("FilteredCount", playSettings.Count - j - 1);
				instance.Warn((ELogModule)189, (ELogAuthor)27, "[NpcSequencePerform] 循环项之后不允许再配置其他项，已过滤其后全部项", (ReadOnlySpan<(string, object)>)buffer);
				break;
			}
		}
		List<INpcGroupSequenceBlendAnim> blendOutAnim = perform.BlendOutAnim;
		if (blendOutAnim != null)
		{
			for (int k = 0; k < blendOutAnim.Count; k++)
			{
				INpcGroupSequenceBlendAnim val2 = blendOutAnim[k];
				if (val2 != null)
				{
					int target = val2.Target;
					INpcGroupSequenceMontageBlendAnimType blendType = val2.BlendType;
					string text = "";
					if (target < 1 || target > npcSequencePerformRequest.Actors.Count)
					{
						text = $"Target={target} 不在 1 到演员数 {npcSequencePerformRequest.Actors.Count} 之间";
					}
					else if (blendType == null || (int)((INpcGroupSequenceBlendAnimTypeBase)blendType).Type != 0)
					{
						text = "混出类型不支持";
					}
					else if (npcSequencePerformRequest.GetBlendOut(target) != null)
					{
						text = $"演员 {target} 重复配置了混出，只取第一项";
					}
					if (!string.IsNullOrEmpty(text))
					{
						Log instance2 = Log.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
						buffer2[0] = ("Key", key);
						buffer2[1] = ("Index", k);
						buffer2[2] = ("Detail", text);
						instance2.Error((ELogModule)189, (ELogAuthor)27, "[NpcSequencePerform] BlendOutAnim 配置无效，忽略该项", (ReadOnlySpan<(string, object)>)buffer2);
					}
					else
					{
						npcSequencePerformRequest.BlendOuts.Add(new NpcSequenceBlendOutConfig(target, blendType.MontageId));
					}
				}
			}
		}
		return npcSequencePerformRequest;
	}

	public static NpcSequencePerformController GetOrCreateInstance()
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
		_Instance = new NpcSequencePerformController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static NpcSequencePerformController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
