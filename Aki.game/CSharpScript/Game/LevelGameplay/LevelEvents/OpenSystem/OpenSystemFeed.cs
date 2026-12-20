using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Module.ItemDeliver;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents.OpenSystem;

public class OpenSystemFeed : OpenSystemBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteOpenView_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public GeneralContext context;

		public OpenSystemBoard inParams;

		public OpenSystemFeed _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Expected Obj, but got Unknown
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			OpenSystemFeed openSystemFeed = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0213;
				}
				if (!(context is EntityContext entityContext))
				{
					result = false;
				}
				else
				{
					Entity val2 = EntitySystem.Instance.Get(entityContext.EntityId.Value);
					if (!ObjectSystem.Instance.IsValid((ObjectBase)(object)val2))
					{
						Log.Instance.Error((ELogModule)176, (ELogAuthor)30, "无效的投喂动物对象", new ReadOnlySpan<(string, object)>(("EntityId", (object)entityContext.EntityId)));
						result = false;
					}
					else
					{
						Nullable config = ConfigFeedingAnimalById.GetConfig(inParams.BoardId, true);
						List<IHandInItem> list = new List<IHandInItem>();
						IHandInItem val3 = new IHandInItem
						{
							HandInType = (EHandInItemType)0,
							ItemIds = new List<int>(),
							Count = 1
						};
						List<int> itemIds = val3.ItemIds;
						FeedingAnimal value = config.Value;
						itemIds.AddRange(value.GetItemIdsBytes());
						list.Add(val3);
						string text = "";
						text = val2.GetComponent<PawnInfoManageComponent>()?.PawnName ?? "";
						AnimalPerformComponent component = val2.GetComponent<AnimalPerformComponent>();
						if (component != null)
						{
							value = config.Value;
							int[] itemIdsArray = value.GetItemIdsArray();
							value = config.Value;
							component.InitFeedingAnimalConfig(itemIdsArray, value.GameplayTags());
							component.SetUiOpenPerformance(openSystemFeed.GetViewName(inParams).Value, inParams.BoardId);
							val = ItemDeliverController.Instance.OpenItemDeliverViewByHandInItem(list, text, null, null, context).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecuteOpenView_003Ed__1>(ref val, ref this);
								return;
							}
							goto IL_0213;
						}
						Log.Instance.Error((ELogModule)176, (ELogAuthor)51, "动物实体获取AnimalPerformComp失败", new ReadOnlySpan<(string, object)>(("EntityId", (object)entityContext.EntityId)));
						result = false;
					}
				}
				goto end_IL_000e;
				IL_0213:
				result = val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	public OpenSystemFeed(LevelEventOpenSystem eventBase)
		: base(eventBase)
	{
	}

	[AsyncStateMachine(typeof(_003CExecuteOpenView_003Ed__1))]
	public override UniTask<bool> ExecuteOpenView(OpenSystemBoard inParams, GeneralContext context)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteOpenView_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.inParams = inParams;
		obj.context = context;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteOpenView_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override EUiViewName? GetViewName(OpenSystemBoard? inParams = null, GeneralContext? context = null)
	{
		return EUiViewName.ItemDeliverView;
	}
}
