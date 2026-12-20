using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.Guarantee;
using CSharpScript.Game.Module.Battle;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventPreload : LevelEventBase
{
	public const int WAITE_ENTITY_PRELOAD_TIME = 60000;

	public LevelEventPreload(int id)
		: base(id)
	{
	}

	protected override void ExecuteInGm(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		FinishExecute(value: true);
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Invalid comparison between Unknown and I4
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Invalid comparison between Unknown and I4
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Invalid comparison between Unknown and I4
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		PreloadAction val = (PreloadAction)(object)((inParams is PreloadAction) ? inParams : null);
		if ((int)val.PreloadObjectType.Type == 2)
		{
			IPreloadCharacterType preloadObjectType = val.PreloadObjectType;
			PlayFlow flowData = ((IPreloadFlows)((preloadObjectType is IPreloadFlows) ? preloadObjectType : null)).FlowData;
			PreloadControllerNew.Instance.PreloadPlot(flowData.FlowListName, flowData.FlowId, flowData.StateId);
			FinishExecute(value: true);
		}
		else if ((int)val.PreloadObjectType.Type == 3)
		{
			IPreloadCharacterType preloadObjectType2 = val.PreloadObjectType;
			List<string> mp4s = ((IPreloadMp4s)((preloadObjectType2 is IPreloadMp4s) ? preloadObjectType2 : null)).Mp4s;
			if (mp4s == null || mp4s.Count < 1)
			{
				Log.Instance.Info((ELogModule)10, (ELogAuthor)46, "[VideoBp] Mp4数组异常", default(ReadOnlySpan<(string, object)>));
				FinishExecute(value: true);
				return;
			}
			VideoBpController.Instance.PreloadMp4s(mp4s);
			EventSystem.Instance.Emit(EEventName.AddGuaranteeAction, "LevelEventPreload", context, new GuaranteeActionInfo
			{
				Name = EGuaranteeAction.Preload,
				Params = (ActionParams?)(object)new GuaranteePreloadParams
				{
					Mp4Names = mp4s
				}
			}, (bool?)true);
			FinishExecute(value: true);
		}
		else
		{
			if ((int)val.PreloadObjectType.Type == 1 || (int)val.PreloadObjectType.Type == 0)
			{
				PreloadRole(val);
			}
			if ((int)val.PreloadObjectType.Type == 4)
			{
				PreloadLinkRes(val);
			}
		}
	}

	private void PreloadRole(PreloadAction @params)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		IPreloadCharacterType preloadObjectType = @params.PreloadObjectType;
		EPreloadObjectType type = preloadObjectType.Type;
		List<int> list = new List<int>();
		if ((int)type == 0)
		{
			foreach (ICharacterGroupNew item2 in ((IPreloadTrialCharacterForSkill)((preloadObjectType is IPreloadTrialCharacterForSkill) ? preloadObjectType : null)).CharacterGroupNew)
			{
				list.Add(item2.CharacterId);
			}
		}
		else if ((int)type == 1)
		{
			Nullable config = ConfigPhantomFormationById.GetConfig(((IPreloadPhantomCharacterForSkill)((preloadObjectType is IPreloadPhantomCharacterForSkill) ? preloadObjectType : null)).Id, true);
			if (config.HasValue)
			{
				PhantomFormation value = config.Value;
				Span<int> rolesBytes = value.GetRolesBytes();
				for (int i = 0; i < rolesBytes.Length; i++)
				{
					int item = rolesBytes[i];
					list.Add(item);
				}
			}
		}
		List<long> list2 = new List<long>();
		foreach (int item3 in list)
		{
			(long, EntityHandle)? preloadEntityData = SceneTeamModel.Instance.GetPreloadEntityData(item3);
			if (preloadEntityData.HasValue)
			{
				list2.Add(preloadEntityData.Value.Item1);
			}
		}
		if (list2.Count <= 0)
		{
			Log.Instance.Info((ELogModule)10, (ELogAuthor)49, "[PreloadRole] 无预加载实体", new ReadOnlySpan<(string, object)>(("RoleIdList", (object)list)));
			FinishExecute(value: true);
			return;
		}
		Log.Instance.Info((ELogModule)10, (ELogAuthor)49, "[PreloadRole] 开始等待实体加载", new ReadOnlySpan<(string, object)>(("CreatureDataIdList", (object)list2)));
		WaitEntityTask.Create("LevelEventPreloadRole.ExecuteNew", list2, (bool? result) =>
		{
			Log.Instance.Info((ELogModule)10, (ELogAuthor)49, "[PreloadRole] 实体加载结束", new ReadOnlySpan<(string, object)>(("Result", (object)result)));
			FinishExecute(value: true);
		});
	}

	private void PreloadLinkRes(PreloadAction @params)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		IPreloadCharacterType preloadObjectType = @params.PreloadObjectType;
		IPreloadLinkResource config = (IPreloadLinkResource)(object)((preloadObjectType is IPreloadLinkResource) ? preloadObjectType : null);
		Log.Instance.Info((ELogModule)10, (ELogAuthor)68, "[BattleLinkRes][LevelEventPreload][PreloadLinkRes] 资源预加载开始", new ReadOnlySpan<(string, object)>(("LinkResourceId", (object)config.LinkResourceId)));
		UniTaskExtensions.ContinueWith<bool>(BattleLinkController.Instance.PreloadRes(config.LinkResourceId), (Action<bool>)((bool r) =>
		{
			if (!r)
			{
				Log.Instance.Info((ELogModule)10, (ELogAuthor)68, "[BattleLinkRes][LevelEventPreload][PreloadLinkRes]资源预加载失败", new ReadOnlySpan<(string, object)>(("LinkResourceId", (object)config.LinkResourceId)));
			}
			else
			{
				Log.Instance.Info((ELogModule)10, (ELogAuthor)68, "[BattleLinkRes][LevelEventPreload][PreloadLinkRes]资源预加载完成", new ReadOnlySpan<(string, object)>(("LinkResourceId", (object)config.LinkResourceId)));
			}
			FinishExecute(value: true);
		}));
	}
}
