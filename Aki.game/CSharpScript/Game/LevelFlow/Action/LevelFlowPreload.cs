using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.LevelGamePlay.Guarantee;
using CSharpScript.Game.Module.Battle;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowPreload : LevelFlowActionBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPreloadLinkRes_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PreloadAction params_;

		public LevelFlowPreload _003C_003E4__this;

		private IPreloadLinkResource _003Cconfig_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Expected Obj, but got Unknown
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LevelFlowPreload levelFlowPreload = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003Cconfig_003E5__2 = (IPreloadLinkResource)params_.PreloadObjectType;
					Log.Instance.Info((ELogModule)10, (ELogAuthor)68, "[LevelFlowPreload][PreloadLinkRes] 开始Link资源预加载", new ReadOnlySpan<(string, object)>(("LinkResourceId", (object)_003Cconfig_003E5__2.LinkResourceId)));
				}
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = BattleLinkController.Instance.PreloadRes(_003Cconfig_003E5__2.LinkResourceId).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPreloadLinkRes_003Ed__5>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					bool result = val.GetResult();
					Log.Instance.Info((ELogModule)278, (ELogAuthor)68, result ? "[PreloadLinkRes]资源预加载完成" : "[PreloadLinkRes]资源预加载失败", new ReadOnlySpan<(string, object)>(("LinkResourceId", (object)_003Cconfig_003E5__2.LinkResourceId)));
				}
				catch
				{
					Log.Instance.Info((ELogModule)278, (ELogAuthor)68, "[PreloadLinkRes]资源预加载失败", new ReadOnlySpan<(string, object)>(("LinkResourceId", (object)_003Cconfig_003E5__2.LinkResourceId)));
				}
				finally
				{
					if (num < 0)
					{
						levelFlowPreload.FinishExecute(isSuccess: true);
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cconfig_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cconfig_003E5__2 = null;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private PreloadAction? PreloadActionParam;

	private const int WAITE_ENTITY_PRELOAD_TIME = 60000;

	public LevelFlowPreload Init(PreloadAction param)
	{
		PreloadActionParam = param;
		return this;
	}

	protected override void OnExecute()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Invalid comparison between Unknown and I4
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Invalid comparison between Unknown and I4
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Invalid comparison between Unknown and I4
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		PreloadAction preloadActionParam = PreloadActionParam;
		if (preloadActionParam != null && (int)preloadActionParam.PreloadObjectType.Type == 2)
		{
			IPreloadCharacterType preloadObjectType = preloadActionParam.PreloadObjectType;
			IPreloadFlows val = (IPreloadFlows)(object)((preloadObjectType is IPreloadFlows) ? preloadObjectType : null);
			if (val != null)
			{
				PlayFlow flowData = val.FlowData;
				PreloadControllerNew.Instance.PreloadPlot(flowData.FlowListName, flowData.FlowId, flowData.StateId);
				FinishExecute(isSuccess: true);
				return;
			}
		}
		if (preloadActionParam != null && (int)preloadActionParam.PreloadObjectType.Type == 3)
		{
			IPreloadCharacterType preloadObjectType2 = preloadActionParam.PreloadObjectType;
			IPreloadMp4s val2 = (IPreloadMp4s)(object)((preloadObjectType2 is IPreloadMp4s) ? preloadObjectType2 : null);
			if (val2 != null)
			{
				List<string> mp4s = val2.Mp4s;
				if (mp4s == null || mp4s.Count < 1)
				{
					Log.Instance.Info((ELogModule)278, (ELogAuthor)46, "[VideoBp] Mp4数组异常", default(ReadOnlySpan<(string, object)>));
					FinishExecute(isSuccess: true);
					return;
				}
				VideoBpController.Instance.PreloadMp4s(mp4s);
				EventSystem.Instance.Emit<string, GeneralContext, GuaranteeActionInfo, bool?>(EEventName.AddGuaranteeAction, "LevelEventPreload", null, new GuaranteeActionInfo
				{
					Name = EGuaranteeAction.Preload,
					Params = (ActionParams?)(object)new GuaranteePreloadParams
					{
						Mp4Names = mp4s
					}
				}, true);
				FinishExecute(isSuccess: true);
				return;
			}
		}
		if ((preloadActionParam != null && (int)preloadActionParam.PreloadObjectType.Type == 1) || (preloadActionParam != null && (int)preloadActionParam.PreloadObjectType.Type == 0))
		{
			PreloadRole(preloadActionParam);
		}
		if (preloadActionParam != null && (int)preloadActionParam.PreloadObjectType.Type == 4)
		{
			PreloadLinkRes(preloadActionParam);
		}
	}

	private void PreloadRole(PreloadAction params_)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		IPreloadCharacterType preloadObjectType = params_.PreloadObjectType;
		EPreloadObjectType type = preloadObjectType.Type;
		List<int> list = new List<int>();
		if ((int)type == 0)
		{
			foreach (ICharacterGroupNew item2 in ((IPreloadTrialCharacterForSkill)preloadObjectType).CharacterGroupNew)
			{
				list.Add(item2.CharacterId);
			}
		}
		else if ((int)type == 1)
		{
			Nullable config = ConfigPhantomFormationById.GetConfig(((IPreloadPhantomCharacterForSkill)preloadObjectType).Id, true);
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
			Log.Instance.Info((ELogModule)278, (ELogAuthor)49, "[PreloadRole] 无预加载实体", new ReadOnlySpan<(string, object)>(("RoleIdList", (object)string.Join(",", list))));
			FinishExecute(isSuccess: true);
			return;
		}
		Log.Instance.Info((ELogModule)278, (ELogAuthor)49, "[PreloadRole] 开始等待实体加载", new ReadOnlySpan<(string, object)>(("CreatureDataIdList", (object)string.Join(",", list2))));
		WaitEntityTask.Create("LevelEventPreloadRole.ExecuteNew", list2, (bool? result) =>
		{
			Log.Instance.Info((ELogModule)278, (ELogAuthor)49, "[PreloadRole] 实体加载结束", new ReadOnlySpan<(string, object)>(("Result", (object)result)));
			FinishExecute(isSuccess: true);
		});
	}

	[AsyncStateMachine(typeof(_003CPreloadLinkRes_003Ed__5))]
	private UniTask PreloadLinkRes(PreloadAction params_)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadLinkRes_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.params_ = params_;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadLinkRes_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
